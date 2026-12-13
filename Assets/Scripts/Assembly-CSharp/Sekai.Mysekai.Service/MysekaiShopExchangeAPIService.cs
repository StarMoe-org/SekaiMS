using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiShopExchangeAPIService : global::Sekai.Service.ServiceBase
	{
		private global::System.Collections.Generic.List<global::Sekai.UserResource> _obtainedResources;

		public async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<global::Sekai.UserResource>> ExecuteAsync(int mysekaiShopId, int count)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
			global::Sekai.ApiData.UserMysekaiShopExchangeRequest userMysekaiShopExchangeRequest = new global::Sekai.ApiData.UserMysekaiShopExchangeRequest();
			userMysekaiShopExchangeRequest.mysekaiShopId = mysekaiShopId;
			userMysekaiShopExchangeRequest.count = count;
			global::Sekai.Api.PostUserMysekaiShopExchangeApi caller = new global::Sekai.Api.PostUserMysekaiShopExchangeApi(userId, userMysekaiShopExchangeRequest);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return _obtainedResources;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiShopExchangeRequest, global::Sekai.ApiData.UserMysekaiShopExchangeResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				_obtainedResources = apiCore.Response.obtainResources;
			}
		}

		private void OnInterruption()
		{
			status = global::Sekai.Service.ServiceBase.Status.Error;
		}
	}
}
