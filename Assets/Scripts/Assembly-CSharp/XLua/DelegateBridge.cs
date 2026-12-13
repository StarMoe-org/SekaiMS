using System;
using System.Collections;
using Sekai.Mysekai;
using XLua.LuaDLL;

namespace XLua
{
	public class DelegateBridge : DelegateBridgeBase
	{
		internal static DelegateBridge[] DelegateBridgeList;

		public static bool Gen_Flag;

		public void __Gen_Delegate_Imp0()
		{
			global::System.IntPtr rawL = luaEnv.rawL;
			int num = global::XLua.LuaDLL.Lua.pcall_prepare(rawL, errorFuncRef, luaReference);
			PCall(rawL, 0, 0, num);
			global::XLua.LuaDLL.Lua.lua_settop(rawL, num + -1);
		}

		public global::System.Collections.IEnumerator __Gen_Delegate_Imp1()
		{
			global::System.IntPtr rawL = luaEnv.rawL;
			int num = global::XLua.LuaDLL.Lua.pcall_prepare(rawL, errorFuncRef, luaReference);
			ObjectTranslator translator = luaEnv.translator;
			PCall(rawL, 0, 1, num);
			object obj = translator.GetObject(rawL, num + 1, typeof(global::System.Collections.IEnumerator));
			global::XLua.LuaDLL.Lua.lua_settop(rawL, num + -1);
			global::System.Collections.IEnumerator enumerator;
			if (obj != null)
			{
				enumerator = obj as global::System.Collections.IEnumerator;
				if (enumerator == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				enumerator = null;
			}
			return enumerator;
		}

		static DelegateBridge()
		{
			DelegateBridgeList = new DelegateBridge[0];
			Gen_Flag = true;
		}

		public override global::System.Delegate GetDelegateByType(global::System.Type type)
		{
			if (type == typeof(global::System.Action))
			{
				return new global::System.Action(__Gen_Delegate_Imp0);
			}
			if (!(type == typeof(global::Sekai.Mysekai.XLuaGlobalDelegate.FuncIEnumerator)))
			{
				return null;
			}
			return new global::Sekai.Mysekai.XLuaGlobalDelegate.FuncIEnumerator(__Gen_Delegate_Imp1);
		}

		public DelegateBridge(int reference, LuaEnv luaenv)
			: base(reference, luaenv)
		{
		}

		public void PCall(global::System.IntPtr L, int nArgs, int nResults, int errFunc)
		{
			if (global::XLua.LuaDLL.Lua.lua_pcall(L, nArgs, nResults, errFunc) != 0)
			{
				luaEnv.ThrowExceptionFromError(errFunc + -1);
			}
		}

		public void Action()
		{
			global::System.IntPtr l = luaEnv.L;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 0, 0, errfunc) != 0)
			{
				luaEnv.ThrowExceptionFromError(num);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public void Action<T1>(T1 p1)
		{
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, p1);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 1, 0, errfunc) != 0)
			{
				luaEnv.ThrowExceptionFromError(num);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public void Action<T1, T2>(T1 p1, T2 p2)
		{
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, p1);
			translator.PushByType(l, p2);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 2, 0, errfunc) != 0)
			{
				luaEnv.ThrowExceptionFromError(num);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public void Action<T1, T2, T3>(T1 p1, T2 p2, T3 p3)
		{
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, p1);
			translator.PushByType(l, p2);
			translator.PushByType(l, p3);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 3, 0, errfunc) != 0)
			{
				luaEnv.ThrowExceptionFromError(num);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public void Action<T1, T2, T3, T4>(T1 p1, T2 p2, T3 p3, T4 p4)
		{
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, p1);
			translator.PushByType(l, p2);
			translator.PushByType(l, p3);
			translator.PushByType(l, p4);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 4, 0, errfunc) != 0)
			{
				luaEnv.ThrowExceptionFromError(num);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public TResult Func<TResult>()
		{
			TResult v = default;
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 0, 1, errfunc) != 0)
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

		public TResult Func<T1, TResult>(T1 p1)
		{
			TResult v = default;
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, p1);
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

		public TResult Func<T1, T2, TResult>(T1 p1, T2 p2)
		{
			TResult v = default;
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, p1);
			translator.PushByType(l, p2);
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

		public TResult Func<T1, T2, T3, TResult>(T1 p1, T2 p2, T3 p3)
		{
			TResult v = default;
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, p1);
			translator.PushByType(l, p2);
			translator.PushByType(l, p3);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 3, 1, errfunc) != 0)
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

		public TResult Func<T1, T2, T3, T4, TResult>(T1 p1, T2 p2, T3 p3, T4 p4)
		{
			TResult v = default;
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int errfunc = global::XLua.LuaDLL.Lua.load_error_func(l, luaEnv.errorFuncRef);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, p1);
			translator.PushByType(l, p2);
			translator.PushByType(l, p3);
			translator.PushByType(l, p4);
			if (global::XLua.LuaDLL.Lua.lua_pcall(l, 4, 1, errfunc) != 0)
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
	}
}
