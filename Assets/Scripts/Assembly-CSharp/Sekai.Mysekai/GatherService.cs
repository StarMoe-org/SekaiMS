using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public class GatherService : global::Sekai.Service.ServiceBase
	{
		public enum ExecuteStatus
		{
			None,
			Executing,
			Success,
			Error
		}

		public ExecuteStatus CurrentStatus { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask Execute(global::Sekai.Api.PostUserMysekaiGatherApi gatherAPI, global::System.Threading.CancellationToken cancellationToken)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			CurrentStatus = ExecuteStatus.Executing;
			global::Sekai.APIExecutor.Instance.Execute(gatherAPI, OnFinishPostMysekaiGatherAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false, enableExecutingTap: true);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			CurrentStatus = ((status == global::Sekai.Service.ServiceBase.Status.Error) ? ExecuteStatus.Error : ExecuteStatus.Success);
		}

		public async global::Cysharp.Threading.Tasks.UniTask Execute(global::Sekai.Api.PostUserMysekaiTutorialGatherApi gatherAPI, global::System.Threading.CancellationToken cancellationToken)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			CurrentStatus = ExecuteStatus.Executing;
			global::Sekai.APIExecutor.Instance.Execute(gatherAPI, OnFinishPostMysekaiGatherAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false, enableExecutingTap: true);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			CurrentStatus = ((status == global::Sekai.Service.ServiceBase.Status.Error) ? ExecuteStatus.Error : ExecuteStatus.Success);
		}

		private void OnFinishPostMysekaiGatherAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestGatherRequest, global::Sekai.SuiteUser> apicore)
		{
			if (apicore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				if (apicore.Result.State == global::Sekai.APIState.SuccessComplete)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apicore.Response);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateHarvestUser, new UpdateHarvestUserEventData());
				}
			}
			else
			{
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}
	}
}
