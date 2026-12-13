using System;
using System.Threading;
using Sekai.Mysekai.NPCAloneAction;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class SekaiMysekaiNPCAloneActionNPCAloneActionControllerWrap
	{
		public static void __Register(global::System.IntPtr L)
		{
			global::XLua.ObjectTranslator translator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
			global::System.Type typeFromHandle = typeof(global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController);
			global::XLua.Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 0, 0);
			global::XLua.Utils.RegisterFunc(L, -3, "Execute", _m_Execute);
			global::XLua.Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
			global::XLua.Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			global::XLua.Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 17, 0, 0);
			global::XLua.Utils.RegisterFunc(L, -4, "InitializeEnv", _m_InitializeEnv_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeAnimation", _m_ChangeAnimation_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ShowEmoticon", _m_ShowEmoticon_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "HideEmoticon", _m_HideEmoticon_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ShowTweet", _m_ShowTweet_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "HideTweet", _m_HideTweet_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "WaitTime", _m_WaitTime_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "GetPhenomenaId", _m_GetPhenomenaId_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "GetCurrentSiteType", _m_GetCurrentSiteType_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "WaitLookAtBody", _m_WaitLookAtBody_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "LookAtBody", _m_LookAtBody_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "LookAtPlayer", _m_LookAtPlayer_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeNPCEye", _m_ChangeNPCEye_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeNPCMouth", _m_ChangeNPCMouth_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "IsEnd", _m_IsEnd_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeAnimationWithSuffixAsync", _m_ChangeAnimationWithSuffixAsync_xlua_st_);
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
					objectTranslator.Push(L, new global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController());
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to Sekai.Mysekai.NPCAloneAction.NPCAloneActionController constructor!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_InitializeEnv_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.InitializeEnv();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Execute(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController nPCAloneActionController = obj as global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController nPCAloneActionController2 = obj as global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController;
				switch (global::XLua.LuaDLL.Lua.lua_gettop(L))
				{
				case 3:
				{
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || !objectTranslator.Assignable<global::System.Threading.CancellationToken>(L, 3))
					{
						break;
					}
					int characterUnitId = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
					objectTranslator.Get(L, 3, out global::System.Threading.CancellationToken v);
					objectTranslator.Push(L, nPCAloneActionController2.Execute(characterUnitId, v));
					return 1;
				}
				case 2:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					objectTranslator.Push(L, nPCAloneActionController2.Execute(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2)));
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.Execute!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Dispose(global::System.IntPtr L)
		{
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				int characterUnitId = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				((global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController)obj).Dispose(characterUnitId);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ChangeAnimation_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.ChangeAnimation(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3), global::XLua.LuaDLL.Lua.lua_toboolean(L, 4), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 5));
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
				global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.ShowEmoticon(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), global::XLua.LuaDLL.Lua.lua_toboolean(L, 3));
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
				global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.HideEmoticon(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ShowTweet_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.ShowTweet(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_HideTweet_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.HideTweet(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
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
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				int characterUnitId = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
				double num = global::XLua.LuaDLL.Lua.lua_tonumber(L, 2);
				bool flag = global::XLua.LuaDLL.Lua.lua_toboolean(L, 3);
				objectTranslator.PushAny(L, global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.WaitTime(characterUnitId, (float)num, enableClickSkip: false));
			}
			catch (global::System.Exception ex)
			{
				int num2 = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_GetPhenomenaId_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.GetPhenomenaId());
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_GetCurrentSiteType_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.GetCurrentSiteType(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_WaitLookAtBody_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).PushAny(L, global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.WaitLookAtBody(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_LookAtBody_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.LookAtBody(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_LookAtPlayer_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).PushAny(L, global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.LookAtPlayer(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ChangeNPCEye_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.ChangeNPCEye(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2));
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
				global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.ChangeNPCMouth(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_IsEnd_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.LuaDLL.Lua.lua_pushboolean(L, global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.IsEnd(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1)));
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
				global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.ChangeAnimationWithSuffixAsync(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3), global::XLua.LuaDLL.Lua.lua_toboolean(L, 4), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 5), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 6));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
