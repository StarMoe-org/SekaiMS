using System;
using System.Collections;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class SystemCollectionsIEnumeratorBridge : global::XLua.LuaBase, global::System.Collections.IEnumerator
	{
		object global::System.Collections.IEnumerator.Current
		{
			get
			{
				global::System.IntPtr l = luaEnv.L;
				int oldTop = global::XLua.LuaDLL.Lua.lua_gettop(l);
				global::XLua.ObjectTranslator translator = luaEnv.translator;
				global::XLua.LuaDLL.Lua.xlua_rawgeti(l, global::XLua.LuaIndexes.LUA_REGISTRYINDEX, luaReference);
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(l, "Current");
				if (global::XLua.LuaDLL.Lua.xlua_pgettable(l, -2) != 0)
				{
					luaEnv.ThrowExceptionFromError(oldTop);
					throw null;
				}
				object result = translator.GetObject(l, -1, typeof(object));
				global::XLua.LuaDLL.Lua.lua_settop(l, -3);
				return result;
			}
		}

		public static global::XLua.LuaBase __Create(int reference, global::XLua.LuaEnv luaenv)
		{
			return new SystemCollectionsIEnumeratorBridge(reference, luaenv);
		}

		public SystemCollectionsIEnumeratorBridge(int reference, global::XLua.LuaEnv luaenv)
			: base(reference, luaenv)
		{
		}

		bool global::System.Collections.IEnumerator.MoveNext()
		{
			global::System.IntPtr l = luaEnv.L;
			int num = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.xlua_rawgeti(l, global::XLua.LuaIndexes.LUA_REGISTRYINDEX, luaReference);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(l, "MoveNext");
			if (global::XLua.LuaDLL.Lua.xlua_pgettable(l, -2) != 0)
			{
				luaEnv.ThrowExceptionFromError(num + -1);
				throw null;
			}
			if (global::XLua.LuaDLL.Lua.lua_type(l, -1) != global::XLua.LuaTypes.LUA_TFUNCTION)
			{
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(l, "no such function MoveNext");
				luaEnv.ThrowExceptionFromError(num + -1);
				throw null;
			}
			global::XLua.LuaDLL.Lua.lua_pushvalue(l, -2);
			global::XLua.LuaDLL.Lua.lua_remove(l, -3);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 1, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num + -1);
				throw null;
			}
			bool result = global::XLua.LuaDLL.Lua.lua_toboolean(l, num + 1);
			global::XLua.LuaDLL.Lua.lua_settop(l, num + -1);
			return result;
		}

		void global::System.Collections.IEnumerator.Reset()
		{
			global::System.IntPtr l = luaEnv.L;
			int num = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.xlua_rawgeti(l, global::XLua.LuaIndexes.LUA_REGISTRYINDEX, luaReference);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(l, "Reset");
			if (global::XLua.LuaDLL.Lua.xlua_pgettable(l, -2) != 0)
			{
				luaEnv.ThrowExceptionFromError(num + -1);
				return;
			}
			if (global::XLua.LuaDLL.Lua.lua_type(l, -1) != global::XLua.LuaTypes.LUA_TFUNCTION)
			{
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(l, "no such function Reset");
				luaEnv.ThrowExceptionFromError(num + -1);
				return;
			}
			global::XLua.LuaDLL.Lua.lua_pushvalue(l, -2);
			global::XLua.LuaDLL.Lua.lua_remove(l, -3);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 1, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num + -1);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num + -1);
			}
		}
	}
}
