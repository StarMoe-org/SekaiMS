using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public class PostHousingExhibitionService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask SendRandomVisitApi(global::System.Action<global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse>> onFinish, global::System.Action onInterruption)
		{
			global::Sekai.Api.PostUserMysekaiHousingExhibitionEntryForRandomVisitApi caller = new global::Sekai.Api.PostUserMysekaiHousingExhibitionEntryForRandomVisitApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId);
			global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse> res) =>
			{
				RandomVisitApiFinish(res, onFinish);
			}, onInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void RandomVisitApiFinish(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse> apicore, global::System.Action<global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse>> callBack)
		{
			if (apicore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				callBack?.Invoke(apicore);
			}
			else
			{
				httpStatusCode = apicore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask SendIdSearchVisitApi(int mysekaiHousingExhibitionId, global::System.Action<global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse>> onFinish, global::System.Action onInterruption)
		{
			global::Sekai.Api.PostUserMysekaiHousingExhibitionEntryApi caller = new global::Sekai.Api.PostUserMysekaiHousingExhibitionEntryApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, mysekaiHousingExhibitionId);
			global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse> core) =>
			{
				IdSearchVisitApiFinish(core, onFinish);
			}, onInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void IdSearchVisitApiFinish(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse> apicore, global::System.Action<global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse>> callBack)
		{
			if (apicore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				callBack?.Invoke(apicore);
			}
			else
			{
				httpStatusCode = apicore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}
	}
}
