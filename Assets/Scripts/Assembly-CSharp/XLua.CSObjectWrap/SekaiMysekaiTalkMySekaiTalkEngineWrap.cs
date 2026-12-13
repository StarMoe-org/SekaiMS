using System;
using System.Collections.Generic;
using Sekai.ApiData;
using Sekai.Mysekai;
using Sekai.Mysekai.Talk;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class SekaiMysekaiTalkMySekaiTalkEngineWrap
	{
		public static void __Register(global::System.IntPtr L)
		{
			global::XLua.ObjectTranslator translator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
			global::System.Type typeFromHandle = typeof(global::Sekai.Mysekai.Talk.MySekaiTalkEngine);
			global::XLua.Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 1, 0);
			global::XLua.Utils.RegisterFunc(L, -3, "InitializeInMysekaiAsync", _m_InitializeInMysekaiAsync);
			global::XLua.Utils.RegisterFunc(L, -3, "InitializeInOutGameAsync", _m_InitializeInOutGameAsync);
			global::XLua.Utils.RegisterFunc(L, -3, "OnClick", _m_OnClick);
			global::XLua.Utils.RegisterFunc(L, -3, "DebugInitializeAsync", _m_DebugInitializeAsync);
			global::XLua.Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
			global::XLua.Utils.RegisterFunc(L, -3, "Skip", _m_Skip);
			global::XLua.Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
			global::XLua.Utils.RegisterFunc(L, -2, "CharacterList", _g_get_CharacterList);
			global::XLua.Utils.RegisterLazyFunc(L, -3, "InitializeAsync", typeFromHandle, global::XLua.LazyMemberTypes.Method, isStatic: false);
			global::XLua.Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			global::XLua.Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 43, 0, 0);
			global::XLua.Utils.RegisterFunc(L, -4, "InitializeEnv", _m_InitializeEnv_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "DisposeEnv", _m_DisposeEnv_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "DisposeFixture", _m_DisposeFixture_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "Text", _m_Text_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "WaitClick", _m_WaitClick_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeAnimation", _m_ChangeAnimation_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeAnimationWithSuffixAsync", _m_ChangeAnimationWithSuffixAsync_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "Label", _m_Label_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "WaitLookAtBody", _m_WaitLookAtBody_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "WaitLookAtCenter", _m_WaitLookAtCenter_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "LookAtCenter", _m_LookAtCenter_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "LookAtBody", _m_LookAtBody_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "Effect", _m_Effect_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "WaitRotate", _m_WaitRotate_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "WaitTime", _m_WaitTime_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "WaitTimeOnAutoMode", _m_WaitTimeOnAutoMode_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "Rotate", _m_Rotate_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "LookAtFixture", _m_LookAtFixture_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "WaitLookAtoFixture", _m_WaitLookAtoFixture_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "PlayVoice", _m_PlayVoice_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "PlaySe", _m_PlaySe_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "PlayBgm", _m_PlayBgm_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeNPCEye", _m_ChangeNPCEye_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeNPCMouth", _m_ChangeNPCMouth_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ShowEmoticon", _m_ShowEmoticon_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "HideEmoticon", _m_HideEmoticon_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "HideTalkWindow", _m_HideTalkWindow_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ShowTalkWindow", _m_ShowTalkWindow_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "PlayAnimation", _m_PlayAnimation_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ShowFixtureEffect", _m_ShowFixtureEffect_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "HideFixtureEffect", _m_HideFixtureEffect_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "PlayFixtureGimmick", _m_PlayFixtureGimmick_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "StopFixtureGimmick", _m_StopFixtureGimmick_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeFixtureTimeline", _m_ChangeFixtureTimeline_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeFixtureCharacterEye", _m_ChangeFixtureCharacterEye_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ChangeFixtureCharacterMouth", _m_ChangeFixtureCharacterMouth_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ShowFixtureEmoticon", _m_ShowFixtureEmoticon_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "HideFixtureEmoticon", _m_HideFixtureEmoticon_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "PlayFixtureVoice", _m_PlayFixtureVoice_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "LookAtToPlayer", _m_LookAtToPlayer_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "LookAtToNpc", _m_LookAtToNpc_xlua_st_);
			global::XLua.Utils.RegisterFunc(L, -4, "ResetDirection", _m_ResetDirection_xlua_st_);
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
					objectTranslator.Push(L, new global::Sekai.Mysekai.Talk.MySekaiTalkEngine());
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to Sekai.Mysekai.Talk.MySekaiTalkEngine constructor!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_InitializeEnv_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeEnv();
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
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.DisposeEnv();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_DisposeFixture_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.DisposeFixture();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_InitializeInMysekaiAsync(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::Sekai.Mysekai.Talk.MySekaiTalkEngine;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::Sekai.Mysekai.Talk.MySekaiTalkEngine mySekaiTalkEngine = obj as global::Sekai.Mysekai.Talk.MySekaiTalkEngine;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine mySekaiTalkEngine2 = obj as global::Sekai.Mysekai.Talk.MySekaiTalkEngine;
				object obj2 = objectTranslator.GetObject(L, 2, typeof(global::Sekai.Mysekai.IMySekaiTalkUIView));
				global::Sekai.Mysekai.IMySekaiTalkUIView mySekaiTalkUIView;
				if (obj2 != null)
				{
					mySekaiTalkUIView = obj2 as global::Sekai.Mysekai.IMySekaiTalkUIView;
					if (mySekaiTalkUIView == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					mySekaiTalkUIView = null;
				}
				object obj3 = objectTranslator.GetObject(L, 3, typeof(global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarPresenter>));
				global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarPresenter> list;
				if (obj3 != null)
				{
					list = obj3 as global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarPresenter>;
					if (list == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					list = null;
				}
				object obj4 = objectTranslator.GetObject(L, 4, typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalk));
				if (obj4 != null)
				{
					bool flag2 = obj4 is global::Sekai.ApiData.MasterMysekaiCharacterTalk;
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
					global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = obj4 as global::Sekai.ApiData.MasterMysekaiCharacterTalk;
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiTalk = obj4 as global::Sekai.ApiData.MasterMysekaiCharacterTalk;
				object obj5 = objectTranslator.GetObject(L, 5, typeof(global::Sekai.Mysekai.FixtureController));
				if (obj5 != null)
				{
					bool flag3 = obj5 is global::Sekai.Mysekai.FixtureController;
					if (!flag3)
					{
						throw new global::System.InvalidCastException();
					}
					global::Sekai.Mysekai.FixtureController fixtureController = obj5 as global::Sekai.Mysekai.FixtureController;
					if (!flag3)
					{
						throw new global::System.InvalidCastException();
					}
				}
				objectTranslator.Push(L, mySekaiTalkEngine2.InitializeInMysekaiAsync(mySekaiTalkUIView, list, masterMysekaiTalk, obj5 as global::Sekai.Mysekai.FixtureController));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_InitializeInOutGameAsync(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::Sekai.Mysekai.Talk.MySekaiTalkEngine;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::Sekai.Mysekai.Talk.MySekaiTalkEngine mySekaiTalkEngine = obj as global::Sekai.Mysekai.Talk.MySekaiTalkEngine;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine mySekaiTalkEngine2 = obj as global::Sekai.Mysekai.Talk.MySekaiTalkEngine;
				object obj2 = objectTranslator.GetObject(L, 2, typeof(global::Sekai.Mysekai.IMySekaiTalkUIView));
				global::Sekai.Mysekai.IMySekaiTalkUIView mySekaiTalkUIView;
				if (obj2 != null)
				{
					mySekaiTalkUIView = obj2 as global::Sekai.Mysekai.IMySekaiTalkUIView;
					if (mySekaiTalkUIView == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					mySekaiTalkUIView = null;
				}
				object obj3 = objectTranslator.GetObject(L, 3, typeof(global::Sekai.ApiData.MasterMysekaiCharacterTalk));
				if (obj3 != null)
				{
					bool flag2 = obj3 is global::Sekai.ApiData.MasterMysekaiCharacterTalk;
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
					global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = obj3 as global::Sekai.ApiData.MasterMysekaiCharacterTalk;
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiTalk = obj3 as global::Sekai.ApiData.MasterMysekaiCharacterTalk;
				object obj4 = objectTranslator.GetObject(L, 4, typeof(global::System.Collections.Generic.IEnumerable<int>));
				global::System.Collections.Generic.IEnumerable<int> enumerable;
				if (obj4 != null)
				{
					enumerable = obj4 as global::System.Collections.Generic.IEnumerable<int>;
					if (enumerable == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					enumerable = null;
				}
				objectTranslator.Push(L, mySekaiTalkEngine2.InitializeInOutGameAsync(mySekaiTalkUIView, masterMysekaiTalk, enumerable));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_OnClick(global::System.IntPtr L)
		{
			try
			{
				((global::Sekai.Mysekai.Talk.MySekaiTalkEngine)global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnClick();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_DebugInitializeAsync(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::Sekai.Mysekai.Talk.MySekaiTalkEngine;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::Sekai.Mysekai.Talk.MySekaiTalkEngine mySekaiTalkEngine = obj as global::Sekai.Mysekai.Talk.MySekaiTalkEngine;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine mySekaiTalkEngine2 = obj as global::Sekai.Mysekai.Talk.MySekaiTalkEngine;
				object obj2 = objectTranslator.GetObject(L, 2, typeof(global::Sekai.Mysekai.IMySekaiTalkUIView));
				global::Sekai.Mysekai.IMySekaiTalkUIView mySekaiTalkUIView;
				if (obj2 != null)
				{
					mySekaiTalkUIView = obj2 as global::Sekai.Mysekai.IMySekaiTalkUIView;
					if (mySekaiTalkUIView == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					mySekaiTalkUIView = null;
				}
				object obj3 = objectTranslator.GetObject(L, 3, typeof(global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarPresenter>));
				global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarPresenter> list;
				if (obj3 != null)
				{
					list = obj3 as global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarPresenter>;
					if (list == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					list = null;
				}
				string groupId = global::XLua.LuaDLL.Lua.lua_tostring(L, 4);
				string luaName = global::XLua.LuaDLL.Lua.lua_tostring(L, 5);
				object obj4 = objectTranslator.GetObject(L, 6, typeof(global::Sekai.Mysekai.FixtureController));
				if (obj4 != null)
				{
					bool flag2 = obj4 is global::Sekai.Mysekai.FixtureController;
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
					global::Sekai.Mysekai.FixtureController fixtureController = obj4 as global::Sekai.Mysekai.FixtureController;
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
				}
				objectTranslator.Push(L, mySekaiTalkEngine2.DebugInitializeAsync(mySekaiTalkUIView, list, groupId, luaName, obj4 as global::Sekai.Mysekai.FixtureController));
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
				((global::Sekai.Mysekai.Talk.MySekaiTalkEngine)global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Text_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.Text(global::XLua.LuaDLL.Lua.lua_tostring(L, 1));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_WaitClick_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).PushAny(L, global::Sekai.Mysekai.Talk.MySekaiTalkEngine.WaitClick());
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
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ChangeAnimation(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 4), global::XLua.LuaDLL.Lua.lua_toboolean(L, 5), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 6));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ChangeAnimationWithSuffixAsync_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ChangeAnimationWithSuffixAsync(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 4), global::XLua.LuaDLL.Lua.lua_toboolean(L, 5), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 6), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 7));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Label_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.Label(global::XLua.LuaDLL.Lua.lua_tostring(L, 1));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_WaitLookAtBody_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).PushAny(L, global::Sekai.Mysekai.Talk.MySekaiTalkEngine.WaitLookAtBody(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_toint64(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_WaitLookAtCenter_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).PushAny(L, global::Sekai.Mysekai.Talk.MySekaiTalkEngine.WaitLookAtCenter(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_LookAtCenter_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.LookAtCenter(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_LookAtBody_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.LookAtBody(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_toint64(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Effect_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).PushAny(L, global::Sekai.Mysekai.Talk.MySekaiTalkEngine.Effect(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_WaitRotate_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).PushAny(L, global::Sekai.Mysekai.Talk.MySekaiTalkEngine.WaitRotate(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_WaitTime_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).PushAny(L, global::Sekai.Mysekai.Talk.MySekaiTalkEngine.WaitTime((float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 1), global::XLua.LuaDLL.Lua.lua_toboolean(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_WaitTimeOnAutoMode_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).PushAny(L, global::Sekai.Mysekai.Talk.MySekaiTalkEngine.WaitTimeOnAutoMode((float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 1)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Rotate_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.Rotate(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_LookAtFixture_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.LookAtFixture(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_WaitLookAtoFixture_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).PushAny(L, global::Sekai.Mysekai.Talk.MySekaiTalkEngine.WaitLookAtoFixture(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_PlayVoice_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayVoice(global::XLua.LuaDLL.Lua.lua_tostring(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_PlaySe_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.PlaySe(global::XLua.LuaDLL.Lua.lua_tostring(L, 1));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_PlayBgm_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayBgm(global::XLua.LuaDLL.Lua.lua_tostring(L, 1));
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
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ChangeNPCEye(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3));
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
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ChangeNPCMouth(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3));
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
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ShowEmoticon(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3), global::XLua.LuaDLL.Lua.lua_toboolean(L, 4));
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
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.HideEmoticon(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_HideTalkWindow_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.HideTalkWindow();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ShowTalkWindow_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ShowTalkWindow();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_PlayAnimation_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayAnimation(global::XLua.LuaDLL.Lua.lua_toint64(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 4), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 5));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ShowFixtureEffect_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ShowFixtureEffect(global::XLua.LuaDLL.Lua.lua_tostring(L, 1), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_HideFixtureEffect_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.HideFixtureEffect(global::XLua.LuaDLL.Lua.lua_tostring(L, 1), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_PlayFixtureGimmick_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayFixtureGimmick(global::XLua.LuaDLL.Lua.lua_tostring(L, 1));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_StopFixtureGimmick_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.StopFixtureGimmick(global::XLua.LuaDLL.Lua.lua_tostring(L, 1), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ChangeFixtureTimeline_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ChangeFixtureTimeline(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ChangeFixtureCharacterEye_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ChangeFixtureCharacterEye(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ChangeFixtureCharacterMouth_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ChangeFixtureCharacterMouth(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ShowFixtureEmoticon_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ShowFixtureEmoticon(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.lua_tostring(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3), global::XLua.LuaDLL.Lua.lua_toboolean(L, 4));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_HideFixtureEmoticon_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.HideFixtureEmoticon(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Skip(global::System.IntPtr L)
		{
			try
			{
				((global::Sekai.Mysekai.Talk.MySekaiTalkEngine)global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Skip();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Dispose(global::System.IntPtr L)
		{
			try
			{
				((global::Sekai.Mysekai.Talk.MySekaiTalkEngine)global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_PlayFixtureVoice_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslatorPool.Instance.Find(L).Push(L, global::Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayFixtureVoice(global::XLua.LuaDLL.Lua.lua_tostring(L, 1), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_LookAtToPlayer_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.LookAtToPlayer(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_LookAtToNpc_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.LookAtToNpc(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 3));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ResetDirection_xlua_st_(global::System.IntPtr L)
		{
			try
			{
				global::Sekai.Mysekai.Talk.MySekaiTalkEngine.ResetDirection(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _g_get_CharacterList(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				objectTranslator.PushAny(L, ((global::Sekai.Mysekai.Talk.MySekaiTalkEngine)objectTranslator.FastGetCSObj(L, 1)).CharacterList);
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
