using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiGateSkinCreateService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask Execute(global::Sekai.Mysekai.MysekaiGateSkinModel mysekaiGateSkinModel)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.Api.PostUserMysekaiGateSkinCreateApi caller = new global::Sekai.Api.PostUserMysekaiGateSkinCreateApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, mysekaiGateSkinModel.MysekaiGateSkinId);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false);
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
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}
	}
}
