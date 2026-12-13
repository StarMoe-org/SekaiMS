using System.Collections;
using System.Collections.Generic;
using Sekai.Mysekai.NPCAloneAction;
using Sekai.Mysekai.SomeCharacterCommunication;
using Sekai.Mysekai.Talk;
using UnityEngine;

namespace XLua.CSObjectWrap
{
	public class XLua_Gen_Initer_Register__
	{
		private static void wrapInit0(global::XLua.LuaEnv luaenv, global::XLua.ObjectTranslator translator)
		{
			translator.DelayWrapLoader(typeof(global::System.Collections.Generic.List<int>), SystemCollectionsGenericList_1_SystemInt32_Wrap.__Register);
			translator.DelayWrapLoader(typeof(global::UnityEngine.WaitForSeconds), UnityEngineWaitForSecondsWrap.__Register);
			translator.DelayWrapLoader(typeof(global::System.Collections.IEnumerator), SystemCollectionsIEnumeratorWrap.__Register);
			translator.DelayWrapLoader(typeof(global::Sekai.Mysekai.Talk.MySekaiTalkEngine), SekaiMysekaiTalkMySekaiTalkEngineWrap.__Register);
			translator.DelayWrapLoader(typeof(global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController), SekaiMysekaiNPCAloneActionNPCAloneActionControllerWrap.__Register);
			translator.DelayWrapLoader(typeof(global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController), SekaiMysekaiSomeCharacterCommunicationNPCAvatarSomeCharacterCommunicationLuaControllerWrap.__Register);
		}

		private static void Init(global::XLua.LuaEnv luaenv, global::XLua.ObjectTranslator translator)
		{
			wrapInit0(null, translator);
			translator.AddInterfaceBridgeCreator(typeof(global::System.Collections.IEnumerator), SystemCollectionsIEnumeratorBridge.__Create);
		}

		static XLua_Gen_Initer_Register__()
		{
			global::XLua.LuaEnv.AddIniter(Init);
		}
	}
}
