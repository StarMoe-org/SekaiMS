using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiConvertReceiveAPIService : global::Sekai.Service.ServiceBase
	{
		private global::Sekai.UserResource[] _obtainedResources;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserResource[]> Execute(int slotId, int receiveConvertCount)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.ApiData.UserMysekaiConvertReceiveRequest userMysekaiConvertReceiveRequest = new global::Sekai.ApiData.UserMysekaiConvertReceiveRequest();
			userMysekaiConvertReceiveRequest.receiveConvertCount = receiveConvertCount;
			global::Sekai.Api.PostUserMysekaiConvertReceiveApi caller = new global::Sekai.Api.PostUserMysekaiConvertReceiveApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, slotId, userMysekaiConvertReceiveRequest);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return _obtainedResources;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiConvertReceiveRequest, global::Sekai.ApiData.UserMysekaiConvertReceiveResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				_obtainedResources = apiCore.Response.obtainedResources.ToArray();
			}
		}

		private void OnInterruption()
		{
			status = global::Sekai.Service.ServiceBase.Status.Error;
		}
	}
}
