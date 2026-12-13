using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiConvertStartAPIService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask Execute(int slotId, global::Sekai.Mysekai.IMysekaiConvertItemModel convertItemModel)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.ApiData.UserMysekaiConvertStartRequest userMysekaiConvertStartRequest = new global::Sekai.ApiData.UserMysekaiConvertStartRequest();
			userMysekaiConvertStartRequest.mysekaiConvertItemId = convertItemModel.Id;
			userMysekaiConvertStartRequest.convertCount = convertItemModel.ConvertCount;
			userMysekaiConvertStartRequest.choiceId = convertItemModel.ChoiceId;
			global::Sekai.Api.PostUserMysekaiConvertStartApi caller = new global::Sekai.Api.PostUserMysekaiConvertStartApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, slotId, userMysekaiConvertStartRequest);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertStartRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
		}

		private void OnInterruption()
		{
			status = global::Sekai.Service.ServiceBase.Status.Error;
		}
	}
}
