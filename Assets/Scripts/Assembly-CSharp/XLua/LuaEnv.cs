using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;
using XLua.LuaDLL;
using XLua.TemplateEngine;

namespace XLua
{
	public class LuaEnv : global::System.IDisposable
	{
		internal struct GCAction
		{
			public int Reference;

			public bool IsDelegate;
		}

		public delegate byte[] CustomLoader(ref string filepath);

		public const string CSHARP_NAMESPACE = "xlua_csharp_namespace";

		public const string MAIN_SHREAD = "xlua_main_thread";

		internal global::System.IntPtr rawL;

		private LuaTable _G;

		internal ObjectTranslator translator;

		internal int errorFuncRef = -1;

		private const int LIB_VERSION_EXPECT = 105;

		private static global::System.Collections.Generic.List<global::System.Action<global::XLua.LuaEnv, global::XLua.ObjectTranslator>> initers;

		private int last_check_point;

		private int max_check_per_tick = 20;

		private global::System.Func<object, bool> object_valid_checker = ObjectValidCheck;

		private bool disposed;

		private global::System.Collections.Generic.Queue<global::XLua.LuaEnv.GCAction> refQueue = new global::System.Collections.Generic.Queue<global::XLua.LuaEnv.GCAction>();

		private string init_xlua = " \n            local metatable = {}\n            local rawget = rawget\n            local setmetatable = setmetatable\n            local import_type = xlua.import_type\n            local import_generic_type = xlua.import_generic_type\n            local load_assembly = xlua.load_assembly\n\n            function metatable:__index(key) \n                local fqn = rawget(self,'.fqn')\n                fqn = ((fqn and fqn .. '.') or '') .. key\n\n                local obj = import_type(fqn)\n\n                if obj == nil then\n                    -- It might be an assembly, so we load it too.\n                    obj = { ['.fqn'] = fqn }\n                    setmetatable(obj, metatable)\n                elseif obj == true then\n                    return rawget(self, key)\n                end\n\n                -- Cache this lookup\n                rawset(self, key, obj)\n                return obj\n            end\n\n            function metatable:__newindex()\n                error('No such type: ' .. rawget(self,'.fqn'), 2)\n            end\n\n            -- A non-type has been called; e.g. foo = System.Foo()\n            function metatable:__call(...)\n                local n = select('#', ...)\n                local fqn = rawget(self,'.fqn')\n                if n > 0 then\n                    local gt = import_generic_type(fqn, ...)\n                    if gt then\n                        return rawget(CS, gt)\n                    end\n                end\n                error('No such type: ' .. fqn, 2)\n            end\n\n            CS = CS or {}\n            setmetatable(CS, metatable)\n\n            typeof = function(t) return t.UnderlyingSystemType end\n            cast = xlua.cast\n            if not setfenv or not getfenv then\n                local function getfunction(level)\n                    local info = debug.getinfo(level + 1, 'f')\n                    return info and info.func\n                end\n\n                function setfenv(fn, env)\n                  if type(fn) == 'number' then fn = getfunction(fn + 1) end\n                  local i = 1\n                  while true do\n                    local name = debug.getupvalue(fn, i)\n                    if name == '_ENV' then\n                      debug.upvaluejoin(fn, i, (function()\n                        return env\n                      end), 1)\n                      break\n                    elseif not name then\n                      break\n                    end\n\n                    i = i + 1\n                  end\n\n                  return fn\n                end\n\n                function getfenv(fn)\n                  if type(fn) == 'number' then fn = getfunction(fn + 1) end\n                  local i = 1\n                  while true do\n                    local name, val = debug.getupvalue(fn, i)\n                    if name == '_ENV' then\n                      return val\n                    elseif not name then\n                      break\n                    end\n                    i = i + 1\n                  end\n                end\n            end\n\n            xlua.hotfix = function(cs, field, func)\n                if func == nil then func = false end\n                local tbl = (type(field) == 'table') and field or {[field] = func}\n                for k, v in pairs(tbl) do\n                    local cflag = ''\n                    if k == '.ctor' then\n                        cflag = '_c'\n                        k = 'ctor'\n                    end\n                    local f = type(v) == 'function' and v or nil\n                    xlua.access(cs, cflag .. '__Hotfix0_'..k, f) -- at least one\n                    pcall(function()\n                        for i = 1, 99 do\n                            xlua.access(cs, cflag .. '__Hotfix'..i..'_'..k, f)\n                        end\n                    end)\n                end\n                xlua.private_accessible(cs)\n            end\n            xlua.getmetatable = function(cs)\n                return xlua.metatable_operation(cs)\n            end\n            xlua.setmetatable = function(cs, mt)\n                return xlua.metatable_operation(cs, mt)\n            end\n            xlua.setclass = function(parent, name, impl)\n                impl.UnderlyingSystemType = parent[name].UnderlyingSystemType\n                rawset(parent, name, impl)\n            end\n            \n            local base_mt = {\n                __index = function(t, k)\n                    local csobj = t['__csobj']\n                    local func = csobj['<>xLuaBaseProxy_'..k]\n                    return function(_, ...)\n                         return func(csobj, ...)\n                    end\n                end\n            }\n            base = function(csobj)\n                return setmetatable({__csobj = csobj}, base_mt)\n            end\n            ";

		internal global::System.Collections.Generic.List<global::XLua.LuaEnv.CustomLoader> customLoaders = new global::System.Collections.Generic.List<global::XLua.LuaEnv.CustomLoader>();

		internal global::System.Collections.Generic.Dictionary<string, global::XLua.LuaDLL.lua_CSFunction> buildin_initer = new global::System.Collections.Generic.Dictionary<string, global::XLua.LuaDLL.lua_CSFunction>();

		internal global::System.IntPtr L
		{
			get
			{
				if (!(rawL == (nint)0))
				{
					return rawL;
				}
				throw new global::System.InvalidOperationException("this lua env had disposed!");
			}
		}

		public LuaTable Global => _G;

		public int GcPause
		{
			get
			{
				int num = global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCSETPAUSE, 200);
				int num2 = global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCSETPAUSE, num);
				return num;
			}
			set
			{
				global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCSETPAUSE, value);
			}
		}

		public int GcStepmul
		{
			get
			{
				int num = global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCSETSTEPMUL, 200);
				int num2 = global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCSETSTEPMUL, num);
				return num;
			}
			set
			{
				global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCSETSTEPMUL, value);
			}
		}

		public int Memroy => global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCCOUNT, 0);

		public LuaEnv()
		{
			if (global::XLua.LuaDLL.Lua.xlua_get_lib_version() == 105)
			{
				LuaIndexes.LUA_REGISTRYINDEX = global::XLua.LuaDLL.Lua.xlua_get_registry_index();
				global::XLua.LuaDLL.Lua.luaopen_xlua(rawL = global::XLua.LuaDLL.Lua.luaL_newstate());
				int num = global::XLua.LuaDLL.Lua.luaopen_i64lib(rawL);
				translator = new ObjectTranslator(this, rawL);
				translator.createFunctionMetatable(rawL);
				translator.OpenLib(rawL);
				ObjectTranslatorPool.Instance.Add(rawL, translator);
				global::System.IntPtr intPtr = global::XLua.LuaDLL.Lua.lua_atpanic(rawL, StaticLuaCallbacks.Panic);
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(rawL, StaticLuaCallbacks.Print);
				string message;
				if (global::XLua.LuaDLL.Lua.xlua_setglobal(rawL, "print") == 0)
				{
					global::XLua.TemplateEngine.LuaTemplate.OpenLib(rawL);
					AddSearcher(StaticLuaCallbacks.LoadBuiltinLib, 2);
					AddSearcher(StaticLuaCallbacks.LoadFromCustomLoaders, 3);
					AddSearcher(StaticLuaCallbacks.LoadFromResource, 4);
					AddSearcher(StaticLuaCallbacks.LoadFromStreamingAssetsPath, -1);
					object[] array = DoString(init_xlua, "Init");
					init_xlua = null;
					AddBuildin("socket.core", StaticLuaCallbacks.LoadSocketCore);
					AddBuildin("socket", StaticLuaCallbacks.LoadSocketCore);
					AddBuildin("CS", StaticLuaCallbacks.LoadCS);
					global::XLua.LuaDLL.Lua.lua_newtable(rawL);
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(rawL, "__index");
					global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(rawL, StaticLuaCallbacks.MetaFuncIndex);
					global::XLua.LuaDLL.Lua.lua_rawset(rawL, -3);
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(rawL, "LuaIndexs");
					global::XLua.LuaDLL.Lua.lua_newtable(rawL);
					global::XLua.LuaDLL.Lua.lua_pushvalue(rawL, -3);
					int num2 = global::XLua.LuaDLL.Lua.lua_setmetatable(rawL, -2);
					global::XLua.LuaDLL.Lua.lua_rawset(rawL, LuaIndexes.LUA_REGISTRYINDEX);
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(rawL, "LuaNewIndexs");
					global::XLua.LuaDLL.Lua.lua_newtable(rawL);
					global::XLua.LuaDLL.Lua.lua_pushvalue(rawL, -3);
					int num3 = global::XLua.LuaDLL.Lua.lua_setmetatable(rawL, -2);
					global::XLua.LuaDLL.Lua.lua_rawset(rawL, LuaIndexes.LUA_REGISTRYINDEX);
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(rawL, "LuaClassIndexs");
					global::XLua.LuaDLL.Lua.lua_newtable(rawL);
					global::XLua.LuaDLL.Lua.lua_pushvalue(rawL, -3);
					int num4 = global::XLua.LuaDLL.Lua.lua_setmetatable(rawL, -2);
					global::XLua.LuaDLL.Lua.lua_rawset(rawL, LuaIndexes.LUA_REGISTRYINDEX);
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(rawL, "LuaClassNewIndexs");
					global::XLua.LuaDLL.Lua.lua_newtable(rawL);
					global::XLua.LuaDLL.Lua.lua_pushvalue(rawL, -3);
					int num5 = global::XLua.LuaDLL.Lua.lua_setmetatable(rawL, -2);
					global::XLua.LuaDLL.Lua.lua_rawset(rawL, LuaIndexes.LUA_REGISTRYINDEX);
					global::XLua.LuaDLL.Lua.lua_pop(rawL, 1);
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(rawL, "xlua_main_thread");
					int num6 = global::XLua.LuaDLL.Lua.lua_pushthread(rawL);
					global::XLua.LuaDLL.Lua.lua_rawset(rawL, LuaIndexes.LUA_REGISTRYINDEX);
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(rawL, "xlua_csharp_namespace");
					if (global::XLua.LuaDLL.Lua.xlua_getglobal(rawL, "CS") == 0)
					{
						global::XLua.LuaDLL.Lua.lua_rawset(rawL, LuaIndexes.LUA_REGISTRYINDEX);
						translator.Alias(typeof(global::System.Type), "System.MonoType");
						if (global::XLua.LuaDLL.Lua.xlua_getglobal(rawL, "_G") == 0)
						{
							translator.Get(rawL, -1, out _G);
							global::XLua.LuaDLL.Lua.lua_pop(rawL, 1);
							errorFuncRef = global::XLua.LuaDLL.Lua.get_error_func_ref(rawL);
							global::System.Collections.Generic.List<global::System.Action<global::XLua.LuaEnv, global::XLua.ObjectTranslator>> list = initers;
							if (list != null)
							{
								for (int num7 = 0; num7 < list.Count; num7++)
								{
									list[num7](this, translator);
									list = initers;
								}
							}
							translator.CreateArrayMetatable(rawL);
							translator.CreateDelegateMetatable(rawL);
							translator.CreateEnumerablePairs(rawL);
							return;
						}
						message = "get _G fail!";
					}
					else
					{
						message = "get CS fail!";
					}
				}
				else
				{
					message = "call xlua_setglobal fail!";
				}
				throw new global::System.Exception(message);
			}
			throw new global::System.InvalidProgramException("wrong lib version expect:" + 105 + " but got:" + global::XLua.LuaDLL.Lua.xlua_get_lib_version());
		}

		public static void AddIniter(global::System.Action<global::XLua.LuaEnv, global::XLua.ObjectTranslator> initer)
		{
			global::System.Collections.Generic.List<global::System.Action<global::XLua.LuaEnv, global::XLua.ObjectTranslator>> list = initers;
			if (list == null)
			{
				initers = new global::System.Collections.Generic.List<global::System.Action<global::XLua.LuaEnv, global::XLua.ObjectTranslator>>();
				list = initers;
			}
			list.Add(initer);
		}

		public T LoadString<T>(byte[] chunk, string chunkName = "chunk", LuaTable env = null)
		{
			if (typeof(T) != typeof(LuaFunction) && !typeof(T).IsSubclassOf(typeof(global::System.Delegate)))
			{
				throw new global::System.InvalidOperationException(typeof(T).Name + " is not a delegate type nor LuaFunction");
			}
			global::System.IntPtr l = L;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			if (global::XLua.LuaDLL.Lua.xluaL_loadbuffer(l, chunk, chunk.Length, chunkName) != 0)
			{
				ThrowExceptionFromError(num);
				throw null;
			}
			if (env != null)
			{
				env.push(l);
				int num2 = global::XLua.LuaDLL.Lua.lua_setfenv(l, -2);
			}
			object obj = translator.GetObject(l, -1, typeof(T));
			global::XLua.LuaDLL.Lua.lua_settop(l, num);
			T val;
			if (obj != null)
			{
				val = (T)((obj is T) ? obj : null);
				if (val == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val = default;
			}
			return val;
		}

		public T LoadString<T>(string chunk, string chunkName = "chunk", LuaTable env = null)
		{
			return LoadString<T>(global::System.Text.Encoding.UTF8.GetBytes(chunk), chunkName, env);
		}

		public LuaFunction LoadString(string chunk, string chunkName = "chunk", LuaTable env = null)
		{
			return LoadString<LuaFunction>(chunk, chunkName, env);
		}

		public object[] DoString(byte[] chunk, int size, string chunkName = "chunk", LuaTable env = null)
		{
			global::System.IntPtr l = L;
			int oldTop = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int num = global::XLua.LuaDLL.Lua.load_error_func(l, errorFuncRef);
			if (global::XLua.LuaDLL.Lua.xluaL_loadbuffer(l, chunk, size, chunkName) == 0)
			{
				if (env != null)
				{
					env.push(l);
					int num2 = global::XLua.LuaDLL.Lua.lua_setfenv(l, -2);
				}
				if (global::XLua.LuaDLL.Lua.lua_pcall(l, 0, -1, num) != 0)
				{
					ThrowExceptionFromError(oldTop);
					throw null;
				}
				global::XLua.LuaDLL.Lua.lua_remove(l, num);
				return translator.popValues(l, oldTop);
			}
			ThrowExceptionFromError(oldTop);
			throw null;
		}

		public object[] DoString(string chunk, string chunkName = "chunk", LuaTable env = null)
		{
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(chunk);
			return DoString(bytes, bytes.Length, chunkName, env);
		}

		private void AddSearcher(global::XLua.LuaDLL.lua_CSFunction searcher, int index)
		{
			global::System.IntPtr l = L;
			global::XLua.LuaDLL.Lua.xlua_getloaders(l);
			if (global::XLua.LuaDLL.Lua.lua_istable(l, -1))
			{
				uint num = global::XLua.LuaDLL.Lua.xlua_objlen(l, -1);
				if ((int)(num + 1) > ((index >= 0) ? index : (index + (int)num + 2)))
				{
					long num2 = (int)(num + 1);
					while (true)
					{
						global::XLua.LuaDLL.Lua.xlua_rawgeti(l, -1, num2 + -1L);
						global::XLua.LuaDLL.Lua.xlua_rawseti(l, -2, num2);
						if (num2 + -1L <= ((index >= 0) ? index : (index + (int)num + 2)))
						{
							break;
						}
						num2 += -1L;
					}
				}
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(l, searcher);
				global::XLua.LuaDLL.Lua.xlua_rawseti(l, -2, (index >= 0) ? index : (index + (int)num + 2));
				global::XLua.LuaDLL.Lua.lua_pop(l, 1);
				return;
			}
			throw new global::System.Exception("Can not set searcher!");
		}

		public void Alias(global::System.Type type, string alias)
		{
			translator.Alias(type, alias);
		}

		private static bool ObjectValidCheck(object obj)
		{
			if (obj != null)
			{
				if (!(obj is UnityEngine.Object))
				{
					return true;
				}
				UnityEngine.Object obj2 = obj as UnityEngine.Object;
				bool flag = obj is UnityEngine.Object;
				UnityEngine.Object obj3;
				if (!flag)
				{
					obj3 = null;
				}
				else
				{
					UnityEngine.Object obj4 = obj as UnityEngine.Object;
					obj3 = ((!flag) ? null : obj2);
				}
				return obj3 != null;
			}
			return true;
		}

		public void Tick()
		{
			global::System.IntPtr l = L;
			global::System.Collections.Generic.Queue<global::XLua.LuaEnv.GCAction> obj = refQueue;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				while (true)
				{
					global::System.Collections.Generic.Queue<global::XLua.LuaEnv.GCAction> queue = refQueue;
					if (queue.Count <= 0)
					{
						break;
					}
					GCAction gCAction = queue.Dequeue();
					translator.ReleaseLuaBase(l, gCAction.Reference, gCAction.IsDelegate);
				}
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
			}
			ObjectTranslator objectTranslator = translator;
			last_check_point = objectTranslator.objects.Check(last_check_point, max_check_per_tick, object_valid_checker, objectTranslator.reverseMap);
		}

		public void GC()
		{
			Tick();
		}

		public LuaTable NewTable()
		{
			global::System.IntPtr l = L;
			int newTop = global::XLua.LuaDLL.Lua.lua_gettop(l);
			global::XLua.LuaDLL.Lua.lua_newtable(l);
			object obj = translator.GetObject(l, -1, typeof(LuaTable));
			global::XLua.LuaDLL.Lua.lua_settop(l, newTop);
			if (obj != null)
			{
				bool flag = obj is LuaTable;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				LuaTable luaTable = obj as LuaTable;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			return obj as LuaTable;
		}

		public void Dispose()
		{
			int num = global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCCOLLECT, 0);
			System.GC.Collect();
			System.GC.WaitForPendingFinalizers();
			Dispose(dispose: true);
			System.GC.Collect();
			System.GC.WaitForPendingFinalizers();
		}

		public virtual void Dispose(bool dispose)
		{
			if (!disposed)
			{
				Tick();
				if (!translator.AllDelegateBridgeReleased())
				{
					throw new global::System.InvalidOperationException("try to dispose a LuaEnv with C# callback!");
				}
				ObjectTranslatorPool.Instance.Remove(L);
				global::XLua.LuaDLL.Lua.lua_close(L);
				translator = null;
				rawL = (nint)0;
				disposed = true;
			}
		}

		public void ThrowExceptionFromError(int oldTop)
		{
			object obj = translator.GetObject(L, -1);
			global::XLua.LuaDLL.Lua.lua_settop(L, oldTop);
			if (obj == null)
			{
				throw new LuaException("Unknown Lua Error".ToString());
			}
			if (obj is global::System.Exception)
			{
				throw (global::System.Exception)obj;
			}
			throw new LuaException(obj.ToString());
		}

		internal void equeueGCAction(GCAction action)
		{
			global::System.Collections.Generic.Queue<global::XLua.LuaEnv.GCAction> obj = refQueue;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				refQueue.Enqueue(action);
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public void AddLoader(CustomLoader loader)
		{
			customLoaders.Add(loader);
		}

		[DoNotGen]
		public void ResetLoader()
		{
			global::System.Collections.Generic.List<global::XLua.LuaEnv.CustomLoader> list = customLoaders;
			int count = list.Count;
			list.Clear();
		}

		public void AddBuildin(string name, global::XLua.LuaDLL.lua_CSFunction initer)
		{
			if (Utils.IsStaticPInvokeCSFunction(initer))
			{
				buildin_initer.Add(name, initer);
				return;
			}
			throw new global::System.Exception("initer must be static and has MonoPInvokeCallback Attribute!");
		}

		public void FullGc()
		{
			global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCCOLLECT, 0);
		}

		public void StopGc()
		{
			global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCSTOP, 0);
		}

		public void RestartGc()
		{
			global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCRESTART, 0);
		}

		public bool GcStep(int data)
		{
			return global::XLua.LuaDLL.Lua.lua_gc(L, LuaGCOptions.LUA_GCSTEP, data) != 0;
		}
	}
}
