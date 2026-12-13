using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public class LoginHelper : global::Sekai.Service.ServiceBase
	{
		public enum ExecuteStatus
		{
			None,
			Executing,
			Success,
			Error
		}

		public ExecuteStatus CurrentStatus { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiResponse> Execute()
		{
			global::Sekai.ApiData.UserMysekaiResponse response = null;
			CurrentStatus = ExecuteStatus.Executing;
			global::Sekai.Service.ServiceBase.Status status;
			global::Sekai.ApiData.UserMysekaiResponse result;
			if (MysekaiTutorialUtility.RequireTutorial)
			{
				base.status = global::Sekai.Service.ServiceBase.Status.None;
				global::Sekai.Api.PostUserMysekaiTutorialApi caller = new global::Sekai.Api.PostUserMysekaiTutorialApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId);
				global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishPostMysekaiTutorialAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)base.status >> 1 << 1 == 2);
				status = base.status;
				if (status != global::Sekai.Service.ServiceBase.Status.Error)
				{
					response = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.CreateTutorialMysekaiResponse();
					result = response;
					return result;
				}
			}
			else
			{
				MysekaiTutorialManager.Initialize(0, null, 0);
				base.status = global::Sekai.Service.ServiceBase.Status.None;
				global::Sekai.Api.PostUserMysekaiApi caller2 = new global::Sekai.Api.PostUserMysekaiApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId);
				global::Sekai.APIExecutor.Instance.Execute(caller2, (global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiResponse> apiCore) =>
				{
					LoginHelper loginHelper = this;
					global::Sekai.APIState currentState = apiCore.CurrentState;
					loginHelper.status = ((currentState != global::Sekai.APIState.SuccessComplete) ? global::Sekai.Service.ServiceBase.Status.Error : global::Sekai.Service.ServiceBase.Status.Success);
					if (currentState == global::Sekai.APIState.SuccessComplete)
					{
						if (apiCore.Response.updatedResources != null)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
						}
						global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateMysekaiTodayPhenomena(apiCore.Response.mysekaiPhenomenaSchedules);
						global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.EnabledMysekai(apiCore.Response.isEnabled);
					}
					response = apiCore.Response;
				}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)base.status >> 1 << 1 == 2);
				status = base.status;
				if (status != global::Sekai.Service.ServiceBase.Status.Error)
				{
					CurrentStatus = ExecuteStatus.Success;
					result = response;
					return result;
				}
			}
			CurrentStatus = (ExecuteStatus)status;
			result = null;
			return result;
		}

		private void OnFinishPostMysekaiTutorialAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiTutorialPostResponse> apiCore)
		{
			global::Sekai.Service.ServiceBase.Status status;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				global::Sekai.ApiData.UserMysekaiTutorialPostResponse response = apiCore.Response;
				if (response.updatedResources != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
					response = apiCore.Response;
				}
				MysekaiTutorialManager.Initialize(response.mysekaiTutorialSectionId, response.userMysekaiTutorialMysekaiStaminaLimits, response.mysekaiTutorialMysekaiStaminaLimitGroupId);
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateMysekaiTodayPhenomena(apiCore.Response.mysekaiPhenomenaId);
				status = global::Sekai.Service.ServiceBase.Status.Success;
			}
			else
			{
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
			base.status = status;
		}
	}
}
