using System;
using System.Collections;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class SystemCollectionsIEnumeratorWrap
	{
		public static void __Register(global::System.IntPtr L)
		{
			global::XLua.ObjectTranslator translator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
			global::System.Type typeFromHandle = typeof(global::System.Collections.IEnumerator);
			global::XLua.Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 1, 0);
			global::XLua.Utils.RegisterFunc(L, -3, "MoveNext", _m_MoveNext);
			global::XLua.Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
			global::XLua.Utils.RegisterFunc(L, -2, "Current", _g_get_Current);
			global::XLua.Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			global::XLua.Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
			global::XLua.Utils.EndClassRegister(typeFromHandle, L, translator);
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int __CreateInstance(global::System.IntPtr L)
		{
			int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "System.Collections.IEnumerator does not have a constructor!");
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_MoveNext(global::System.IntPtr L)
		{
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(obj is global::System.Collections.IEnumerator))
				{
					throw new global::System.InvalidCastException();
				}
				if (!(obj is global::System.Collections.IEnumerator enumerator2))
				{
					throw new global::System.InvalidCastException();
				}
				global::XLua.LuaDLL.Lua.lua_pushboolean(L, enumerator2.MoveNext());
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Reset(global::System.IntPtr L)
		{
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(obj is global::System.Collections.IEnumerator))
				{
					throw new global::System.InvalidCastException();
				}
				if (!(obj is global::System.Collections.IEnumerator enumerator2))
				{
					throw new global::System.InvalidCastException();
				}
				enumerator2.Reset();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _g_get_Current(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(obj is global::System.Collections.IEnumerator { Current: var current }))
				{
					throw new global::System.InvalidCastException();
				}
				objectTranslator.PushAny(L, current);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}
	}
}
