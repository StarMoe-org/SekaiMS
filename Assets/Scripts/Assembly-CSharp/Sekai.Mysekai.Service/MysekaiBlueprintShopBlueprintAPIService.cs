using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiBlueprintShopBlueprintAPIService : global::Sekai.Service.ServiceBase
	{
		private global::Sekai.UserResource _obtainedResource;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserResource> ExecuteAsync(int mysekaiBlueprintId)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.Api.PostUserMysekaiBlueprintShopBlueprintApi caller = new global::Sekai.Api.PostUserMysekaiBlueprintShopBlueprintApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, mysekaiBlueprintId);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return _obtainedResource;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiBlueprintShopPurchaseResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				_obtainedResource = apiCore.Response.obtainResource;
			}
		}

		private void OnInterruption()
		{
			status = global::Sekai.Service.ServiceBase.Status.Error;
		}
	}
}
