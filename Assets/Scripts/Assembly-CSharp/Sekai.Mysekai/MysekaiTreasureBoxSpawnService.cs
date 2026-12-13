using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public class MysekaiTreasureBoxSpawnService : global::Sekai.Service.ServiceBase
	{
		public enum ExecuteStatus
		{
			None,
			Executing,
			Success,
			Error
		}

		public ExecuteStatus CurrentStatus { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask Execute(global::Sekai.Api.PatchUserMysekaiSpawnApi patchUserMysekaiSpawnApi)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			CurrentStatus = ExecuteStatus.Executing;
			global::Sekai.APIExecutor.Instance.Execute(patchUserMysekaiSpawnApi, OnFinishPatchSpawnAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false, enableExecutingTap: true);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			CurrentStatus = ((status == global::Sekai.Service.ServiceBase.Status.Error) ? ExecuteStatus.Error : ExecuteStatus.Success);
		}

		private void OnFinishPatchSpawnAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestSpawnRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
			}
			else
			{
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}
	}
}
