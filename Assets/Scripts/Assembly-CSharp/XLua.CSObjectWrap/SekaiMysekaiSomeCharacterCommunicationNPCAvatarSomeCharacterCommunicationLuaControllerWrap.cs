using System;
using Sekai.Mysekai.SomeCharacterCommunication;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class SekaiMysekaiSomeCharacterCommunicationNPCAvatarSomeCharacterCommunicationLuaControllerWrap
	{
		public static void __Register(global::System.IntPtr L)
		{
			global::XLua.ObjectTranslator translator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
			global::System.Type typeFromHandle = typeof(global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController);
			global::XLua.Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 0, 0);
			global::XLua.Utils.RegisterFunc(L, -3, "SetUpAndPlayAsync", _m_SetUpAndPlayAsync);
			global::XLua.Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
			global::XLua.Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			global::XLua.Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 11, 2, 2);
			global::XLua.Utils.RegisterFunc(L, -4, "InitializeEnv", _m_InitializeEnv_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "DisposeEnv", _m_DisposeEnv_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "WaitTime", _m_WaitTime_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeAnimation", _m_ChangeAnimation_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeNPCEye", _m_ChangeNPCEye_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeNPCMouth", _m_ChangeNPCMouth_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ShowEmoticon", _m_ShowEmoticon_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "HideEmoticon", _m_HideEmoticon_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "GetCharacterUnitIds", _m_GetCharacterUnitIds_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeAnimationWithSuffixAsync", _m_ChangeAnimationWithSuffixAsync_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -2, "IsDisposed", _g_get_IsDisposed);
			global::XLua.Utils.RegisterFunc(L, -2, "ExecuteCount", _g_get_ExecuteCount);
			global::XLua.Utils.RegisterFunc(L, -1, "IsDisposed", _s_set_IsDisposed);
			global::XLua.Utils.RegisterFunc(L, -1, "ExecuteCount", _s_set_ExecuteCount);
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
				if (global::XLua.LuaDLL.Lua.lua_gettop(L) == 1)
				{
					objectTranslator.Push(L, new global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController());
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController constructor!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_InitializeEnv_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.InitializeEnv();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_DisposeEnv_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.DisposeEnv();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_SetUpAndPlayAsync(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController nPCAvatarSomeCharacterCommunicationLuaController = obj as global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController nPCAvatarSomeCharacterCommunicationLuaController2 = obj as global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController;
				switch (global::XLua.LuaDLL.Lua.lua_gettop(L))
				{
				case 3:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || !objectTranslator.Assignable<global::System.Action>(L, 3))
					{
						break;
					}
					objectTranslator.Push(L, nPCAvatarSomeCharacterCommunicationLuaController2.SetUpAndPlayAsync(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), objectTranslator.GetDelegate<global::System.Action>(L, 3)));
					return 1;
				case 2:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					objectTranslator.Push(L, nPCAvatarSomeCharacterCommunicationLuaController2.SetUpAndPlayAsync(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2)));
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.SetUpAndPlayAsync!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Dispose(global::System.IntPtr L)
		{
			try
			{
				((global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController)global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_WaitTime_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).PushAny(L, global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.WaitTime((float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 1)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ChangeAnimation_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.ChangeAnimation(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3), global::XLua.LuaDLL.Lua.lua_toboolean(L, 4), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 5));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ChangeNPCEye_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.ChangeNPCEye(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ChangeNPCMouth_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.ChangeNPCMouth(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ShowEmoticon_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.ShowEmoticon(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_HideEmoticon_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.HideEmoticon(global::XLua.LuaDLL.Lua.lua_toint64(L, 1));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_GetCharacterUnitIds_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).Push(L, global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.GetCharacterUnitIds());
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ChangeAnimationWithSuffixAsync_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.ChangeAnimationWithSuffixAsync(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3), global::XLua.LuaDLL.Lua.lua_toboolean(L, 4), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 5), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 6));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _g_get_IsDisposed(global::System.IntPtr L)
		{
			try
			{
				global::XLua.LuaDLL.Lua.lua_pushboolean(L, global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.IsDisposed);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _g_get_ExecuteCount(global::System.IntPtr L)
		{
			try
			{
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.ExecuteCount);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _s_set_IsDisposed(global::System.IntPtr L)
		{
			bool isDisposed;
			try
			{
				isDisposed = global::XLua.LuaDLL.Lua.lua_toboolean(L, 1);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.IsDisposed = isDisposed;
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _s_set_ExecuteCount(global::System.IntPtr L)
		{
			int executeCount;
			try
			{
				executeCount = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.ExecuteCount = executeCount;
			return 0;
		}
	}
}
