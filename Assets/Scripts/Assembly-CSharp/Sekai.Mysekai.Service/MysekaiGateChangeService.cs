using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiGateChangeService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask<(bool, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse)> ExecuteAsync(global::Sekai.Mysekai.MysekaiGateModel mysekaiGateModel, global::System.Threading.CancellationToken ct)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.ApiData.UserMysekaiGateChangeGateRequest userMysekaiGateChangeGateRequest = new global::Sekai.ApiData.UserMysekaiGateChangeGateRequest();
			userMysekaiGateChangeGateRequest.afterMysekaiGateId = mysekaiGateModel.MysekaiGateId;
			long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
			global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse response = null;
			if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
			{
				global::Sekai.Api.PostUserMysekaiTutorialGateChangeApi caller = new global::Sekai.Api.PostUserMysekaiTutorialGateChangeApi(userId, userMysekaiGateChangeGateRequest);
				global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			else
			{
				global::Sekai.Api.PostUserMysekaiGateChangeApi caller2 = new global::Sekai.Api.PostUserMysekaiGateChangeApi(userId, userMysekaiGateChangeGateRequest);
				global::Sekai.APIExecutor.Instance.Execute(caller2, (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiGateChangeGateRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse> x) =>
				{
					OnFinishAPI(x);
					response = x.Response;
				}, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			Check();
			return (status == global::Sekai.Service.ServiceBase.Status.Success, response);
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiGateChangeGateRequest, global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiGateChangeGateRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
		}

		private void OnInterruption()
		{
			status = global::Sekai.Service.ServiceBase.Status.Error;
		}
	}
}
