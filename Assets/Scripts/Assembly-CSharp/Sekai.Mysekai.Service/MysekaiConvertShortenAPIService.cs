using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiConvertShortenAPIService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask Execute(global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel slotModel)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.ApiData.UserMysekaiConvertShortenRequest userMysekaiConvertShortenRequest = new global::Sekai.ApiData.UserMysekaiConvertShortenRequest();
			userMysekaiConvertShortenRequest.consumeJewelQuantity = slotModel.ConsumedJewelQuantityForShorten;
			global::Sekai.Api.PostUserMysekaiConvertShortenApi caller = new global::Sekai.Api.PostUserMysekaiConvertShortenApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, slotModel.SlotId, userMysekaiConvertShortenRequest);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertShortenRequest, global::Sekai.SuiteUser> apiCore)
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
