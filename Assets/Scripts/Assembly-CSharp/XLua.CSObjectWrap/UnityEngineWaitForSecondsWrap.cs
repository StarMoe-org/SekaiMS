using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineWaitForSecondsWrap
	{
		public static void __Register(global::System.IntPtr L)
		{
			global::XLua.ObjectTranslator translator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
			global::System.Type typeFromHandle = typeof(global::UnityEngine.WaitForSeconds);
			global::XLua.Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
			global::XLua.Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			global::XLua.Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
			global::XLua.Utils.EndClassRegister(typeFromHandle, L, translator);
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int __CreateInstance(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				if (global::XLua.LuaDLL.Lua.lua_gettop(L) == 2 && global::XLua.LuaDLL.Lua.lua_type(L, 2) == global::XLua.LuaTypes.LUA_TNUMBER)
				{
					objectTranslator.Push(L, new global::UnityEngine.WaitForSeconds((float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2)));
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to UnityEngine.WaitForSeconds constructor!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}
	}
}
