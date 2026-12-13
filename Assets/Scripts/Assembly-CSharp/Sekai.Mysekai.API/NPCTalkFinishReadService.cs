using System;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.API
{
	public class NPCTalkFinishReadService : global::Sekai.Service.ServiceBase
	{
		private global::Sekai.ApiData.UserMysekaiCharacterTalkReadResponse _talkReadResponse;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiCharacterTalkReadResponse> ExecuteTalkReadTalkApi(int talkId)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.Api.PutUserMysekaiCharacterTalkReadApi caller = new global::Sekai.Api.PutUserMysekaiCharacterTalkReadApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, talkId);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<global::Sekai.ApiData.UserMysekaiCharacterTalkReadResponse> asyncUniTaskMethodBuilder = default;
			_ = asyncUniTaskMethodBuilder;
			return _talkReadResponse;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiCharacterTalkReadResponse> apiCore)
		{
			_talkReadResponse = null;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				_talkReadResponse = apiCore.Response;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}
	}
}
