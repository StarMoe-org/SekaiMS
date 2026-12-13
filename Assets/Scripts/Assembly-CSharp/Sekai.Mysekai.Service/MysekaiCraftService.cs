using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiCraftService : global::Sekai.Service.ServiceBase
	{
		private global::System.Action _onSuccess;

		public async global::Cysharp.Threading.Tasks.UniTask Execute(int blueprintId, int? quantity, int? textureId = null, int? cardId = null, bool? isSpecialTraining = null, int? mysekaiBlueprintTermId = null, global::System.Action onSuccess = null)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			_onSuccess = onSuccess;
			global::Sekai.ApiData.UserMysekaiCraftRequest userMysekaiCraftRequest = new global::Sekai.ApiData.UserMysekaiCraftRequest();
			userMysekaiCraftRequest.blueprintId = blueprintId;
			userMysekaiCraftRequest.textureId = textureId;
			bool hasValue = ((int?)quantity).HasValue;
			int valueOrDefault = ((int?)quantity).GetValueOrDefault();
			userMysekaiCraftRequest.quantity = ((!hasValue) ? 1 : valueOrDefault);
			if (((bool?)isSpecialTraining).HasValue)
			{
				userMysekaiCraftRequest.isSpecialTraining = isSpecialTraining;
			}
			if (((int?)cardId).HasValue)
			{
				userMysekaiCraftRequest.cardId = cardId;
			}
			if (((int?)mysekaiBlueprintTermId).HasValue)
			{
				userMysekaiCraftRequest.mysekaiBlueprintTermId = mysekaiBlueprintTermId;
			}
			if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
			{
				global::Sekai.Api.PostUserMysekaiTutorialCraftApi caller = new global::Sekai.Api.PostUserMysekaiTutorialCraftApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiCraftRequest);
				global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			else
			{
				global::Sekai.Api.PostUserMysekaiCraftApi caller2 = new global::Sekai.Api.PostUserMysekaiCraftApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiCraftRequest);
				global::Sekai.APIExecutor.Instance.Execute(caller2, OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiCraftRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				global::System.Action onSuccess = _onSuccess;
				status = global::Sekai.Service.ServiceBase.Status.Success;
				onSuccess();
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}
	}
}
