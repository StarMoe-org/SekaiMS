using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiGateReserveCancelService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask ExecuteAsync()
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.Api.PostUserMysekaiGateReserveCancelApi caller = new global::Sekai.Api.PostUserMysekaiGateReserveCancelApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser> apiCore)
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
