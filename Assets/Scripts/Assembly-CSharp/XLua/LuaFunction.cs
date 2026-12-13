using System;
using XLua.LuaDLL;

namespace XLua
{
	public class LuaFunction : LuaBase
	{
		public LuaFunction(int reference, LuaEnv luaenv)
			: base(reference, luaenv)
		{
		}

		public void Action<T>(T a)
		{
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, a);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 1, 0, errfunc) != 0)
			{
				luaEnv.ThrowExceptionFromError(num);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public TResult Func<T, TResult>(T a)
		{
			TResult v = default;
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, a);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 1, 1, errfunc) != 0)
			{
				luaEnv.ThrowExceptionFromError(num);
				throw null;
			}
			try
			{
				translator.Get(l, -1, out v);
				return v;
			}
			catch (global::System.Exception ex)
			{
				throw ex;
			}
			finally
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public void Action<T1, T2>(T1 a1, T2 a2)
		{
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, a1);
			translator.PushByType(l, a2);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 2, 0, errfunc) != 0)
			{
				luaEnv.ThrowExceptionFromError(num);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public TResult Func<T1, T2, TResult>(T1 a1, T2 a2)
		{
			TResult v = default;
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, a1);
			translator.PushByType(l, a2);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 2, 1, errfunc) != 0)
			{
				luaEnv.ThrowExceptionFromError(num);
				throw null;
			}
			try
			{
				translator.Get(l, -1, out v);
				return v;
			}
			catch (global::System.Exception ex)
			{
				throw ex;
			}
			finally
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public object[] Call(object[] args, global::System.Type[] returnTypes)
		{
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int oldTop = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int num = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			uint nArgs;
			if (args != null)
			{
				int num2 = args.Length;
				if (num2 < 1)
				{
					nArgs = (uint)num2;
				}
				else
				{
					long num3 = 0L;
					uint num4 = (uint)num2;
					while (true)
					{
						if ((uint)num3 >= num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (translator == null)
						{
							throw new global::System.NullReferenceException();
						}
						translator.PushAny(l, args[(nint)num3]);
						int num5 = args.Length;
						if (num3 + 1L >= num5)
						{
							break;
						}
						num3++;
						num4 = (uint)num5;
					}
					nArgs = (uint)num2;
				}
			}
			else
			{
				nArgs = 0u;
			}
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, (int)nArgs, -1, num) == 0)
			{
				global::XLua.LuaDLL.Lua.lua_remove(l, num);
				if (returnTypes != null)
				{
					return translator.popValues(l, oldTop, returnTypes);
				}
				return translator.popValues(l, oldTop);
			}
			luaEnv.ThrowExceptionFromError(oldTop);
			throw null;
		}

		public object[] Call(params object[] args)
		{
			return Call(args, null);
		}

		public T Cast<T>()
		{
			if (typeof(T).IsSubclassOf(typeof(global::System.Delegate)))
			{
				global::System.IntPtr l = luaEnv.L;
				ObjectTranslator translator = luaEnv.translator;
				push(l);
				T result = (T)translator.GetObject(l, -1, typeof(T));
				global::XLua.LuaDLL.Lua.lua_pop(luaEnv.L, 1);
				return result;
			}
			throw new global::System.InvalidOperationException(typeof(T).Name + " is not a delegate type");
		}

		public void SetEnv(LuaTable env)
		{
			global::System.IntPtr l = luaEnv.L;
			int newTop = global::XLua.LuaDLL.Lua.lua_gettop(l);
			push(l);
			env.push(l);
			int num = global::XLua.LuaDLL.Lua.lua_setfenv(l, -2);
			global::XLua.LuaDLL.Lua.lua_settop(l, newTop);
		}

		internal override void push(global::System.IntPtr L)
		{
			global::XLua.LuaDLL.Lua.lua_getref(L, luaReference);
		}

		public override string ToString()
		{
			return "function :" + luaReference;
		}
	}
}
