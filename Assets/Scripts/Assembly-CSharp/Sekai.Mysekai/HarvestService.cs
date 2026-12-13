using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public class HarvestService : global::Sekai.Service.ServiceBase
	{
		public enum ExecuteStatus
		{
			None,
			Executing,
			Success,
			Error
		}

		public ExecuteStatus CurrentStatus { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask Execute(global::Sekai.Api.PostUserMysekaiHarvestApi postUserMysekaiHarvestApi, global::System.Threading.CancellationToken cancellationToken, global::System.Action onSuccess = null, long? apiStartTimestamp = null)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			CurrentStatus = ExecuteStatus.Executing;
			global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiHarvestHarvestResponse>.OnAPIEventHandler onCallBackResponse = (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiHarvestHarvestResponse> apiCore) =>
			{
				HarvestService harvestService = this;
				if (harvestService == null)
				{
					throw new global::System.NullReferenceException();
				}
				harvestService.OnFinishPostMysekaiHarvestAPI(apiCore, onSuccess, apiStartTimestamp);
			};
			global::Sekai.APIExecutor.Instance.Execute(postUserMysekaiHarvestApi, onCallBackResponse, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false, enableExecutingTap: true);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			CurrentStatus = ((status == global::Sekai.Service.ServiceBase.Status.Error) ? ExecuteStatus.Error : ExecuteStatus.Success);
		}

		public async global::Cysharp.Threading.Tasks.UniTask Execute(global::Sekai.Api.PostUserMysekaiTutorialHarvestApi postUserMysekaiHarvestApi, global::System.Threading.CancellationToken cancellationToken, global::System.Action onSuccess = null, long? apiStartTimestamp = null)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			CurrentStatus = ExecuteStatus.Executing;
			global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse>.OnAPIEventHandler onCallBackResponse = (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse> apiCore) =>
			{
				HarvestService harvestService = this;
				if (harvestService == null)
				{
					throw new global::System.NullReferenceException();
				}
				harvestService.OnFinishPostMysekaiHarvestAPI(apiCore, onSuccess, apiStartTimestamp);
			};
			global::Sekai.APIExecutor.Instance.Execute(postUserMysekaiHarvestApi, onCallBackResponse, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: false, enableExecutingTap: true);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			CurrentStatus = ((status == global::Sekai.Service.ServiceBase.Status.Error) ? ExecuteStatus.Error : ExecuteStatus.Success);
		}

		private void OnFinishPostMysekaiHarvestAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse> apiCore, global::System.Action onSuccess, long? apiStartTimestamp)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				onSuccess?.Invoke();
				global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse response = apiCore.Response;
				UpdateHarvestUser(response.updatedResources, response.playerRankRewards, apiStartTimestamp);
				MysekaiTutorialManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance;
				global::Sekai.ApiData.UserMysekaiTutorialHarvestResponse response2 = apiCore.Response;
				instance.StaminaLimited.Update(response2.userMysekaiTutorialMysekaiStaminaLimit);
				HarvestUserDataManager.Instance.SetHarvestInBreakTime(apiCore.Response.isInBreakTime);
			}
			else
			{
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}

		private void OnFinishPostMysekaiHarvestAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHarvestRequest, global::Sekai.ApiData.UserMysekaiHarvestHarvestResponse> apiCore, global::System.Action onSuccess, long? apiStartTimestamp)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				onSuccess?.Invoke();
				global::Sekai.ApiData.UserMysekaiHarvestHarvestResponse response = apiCore.Response;
				UpdateHarvestUser(response.updatedResources, response.playerRankRewards, apiStartTimestamp);
				global::Sekai.ApiData.UserMysekaiHarvestRequest request = apiCore.Request;
				UpdateHarvestObject(request.mysekaiSiteId, request.mysekaiSiteHarvestFixtureTarget);
				HarvestUserDataManager.Instance.SetHarvestInBreakTime(apiCore.Response.isInBreakTime);
			}
			else
			{
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}

		private void UpdateHarvestUser(global::Sekai.SuiteUser updatedResources, global::System.Collections.Generic.List<global::Sekai.UserResource> playerRankRewards, long? apiStartTimestamp)
		{
			int oldCurrentPoint = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventBreakTime()?.currentPoint ?? 0;
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(updatedResources);
			UpdateBreakTimeStacksAfterHarvest(oldCurrentPoint, apiStartTimestamp);
			if (!playerRankRewards.IsNullOrEmpty())
			{
				MysekaiPlayerRankUpData.UpdateData(updatedResources.userGamedata.rank, playerRankRewards);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateHarvestUser, new UpdateHarvestUserEventData());
		}

		private void UpdateBreakTimeStacksAfterHarvest(int oldCurrentPoint, long? apiStartTimestamp)
		{
			if (!apiStartTimestamp.HasValue)
			{
				return;
			}
			global::Sekai.UserEventBreakTime userEventBreakTime = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventBreakTime();
			if (userEventBreakTime != null)
			{
				int currentPoint = userEventBreakTime.currentPoint;
				if (currentPoint > oldCurrentPoint)
				{
					HarvestUserDataManager.Instance.RemoveReflectedBreakTimeStacks(currentPoint, ((long?)apiStartTimestamp).Value);
				}
			}
		}

		private void UpdateHarvestObject(int siteId, global::Sekai.ApiData.MysekaiSiteHarvestFixtureTarget fixtureTarget)
		{
			UpdateHarvestObjectEventData eventData = new UpdateHarvestObjectEventData(siteId, fixtureTarget.positionX, fixtureTarget.positionZ);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateHarvestObject, eventData);
		}
	}
}
