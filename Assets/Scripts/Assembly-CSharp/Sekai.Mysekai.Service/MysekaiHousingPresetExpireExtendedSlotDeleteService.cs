using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiHousingPresetExpireExtendedSlotDeleteService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask ExecuteAsync(global::System.Threading.CancellationToken ct)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			global::Sekai.Api.DeleteUserMysekaiHousingPresetExpireExtendedSlotApi caller = new global::Sekai.Api.DeleteUserMysekaiHousingPresetExpireExtendedSlotApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			Check();
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser> apiCore)
		{
			global::Sekai.Service.ServiceBase.Status status;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
			base.status = status;
		}
	}
}
