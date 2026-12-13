using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public class RecoverStamina : global::Sekai.Service.ServiceBase
	{
		public enum ExecuteStatus
		{
			None,
			Executing,
			Success,
			Error
		}

		private StaminaData _preStaminaData;

		public ExecuteStatus CurrentStatus { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask Execute(global::Sekai.Api.PostUserMysekaiBoostStaminaRecoveryApi postUserMysekaiHarvestApi)
		{
			CurrentStatus = ExecuteStatus.Executing;
			StaminaData preStaminaData = new StaminaData(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.normalStamina, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.enhanceStamina, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.boostStamina);
			status = global::Sekai.Service.ServiceBase.Status.None;
			_preStaminaData = preStaminaData;
			global::Sekai.APIExecutor.Instance.Execute(postUserMysekaiHarvestApi, OnFinishPostMysekaiRecoverBoostStaminaAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false, enableExecutingTap: true);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			CurrentStatus = ((status == global::Sekai.Service.ServiceBase.Status.Error) ? ExecuteStatus.Error : ExecuteStatus.Success);
		}

		private void OnFinishPostMysekaiRecoverBoostStaminaAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiStaminaRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateHarvestUser, new UpdateHarvestUserEventData());
					ShowCompleteRecoverBoostDialog();
				}
			}
			else
			{
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}

		private void ShowCompleteRecoverBoostDialog()
		{
			string messageBody = global::Sekai.WordingManager.Get("MSG_BOOST_STAMINA_RECOVER_COMPLETE");
			global::Sekai.SubWindowDialog subWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(messageBody, null, allowCloseExternal: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_RECOVERY");
		}
	}
}
