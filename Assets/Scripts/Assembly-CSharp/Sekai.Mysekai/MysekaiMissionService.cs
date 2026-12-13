using System;
using System.Collections.Generic;
using CP;
using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class MysekaiMissionService
	{
		private global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest _request;

		private global::Sekai.ApiData.UserMysekaiGamedata _cachedGamedata;

		private int _missionSheetId;

		public global::Sekai.ApiData.UserMysekaiGamedata CachedGameData => _cachedGamedata;

		public bool IsSekaiRankUp => _cachedGamedata.mysekaiRank < global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank;

		public bool IsTracdeMachineLevelUp => _cachedGamedata.mysekaiConvertFixtureLevel < global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiConvertFixtureLevel;

		public bool IsFixturePossessionLevelUp => _cachedGamedata.mysekaiFixturePossessionLevel < global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiFixturePossessionLevel;

		public bool IsMaterialPossessionLevelUp => _cachedGamedata.mysekaiMaterialPossessionLevel < global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiMaterialPossessionLevel;

		public bool IsCompleteSheet
		{
			get
			{
				global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest request = _request;
				if (request != null)
				{
					if (request.mysekaiNormalMissionIds == null)
					{
						return false;
					}
					global::Sekai.ApiData.MasterMysekaiNormalMission mission = MysekaiMissionUtility.GetParentMission(_missionSheetId);
					return _request.mysekaiNormalMissionIds.Any((int x) => mission.id == x);
				}
				return false;
			}
		}

		public MysekaiMissionService()
		{
			_request = new global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest();
		}

		public void Receive(int missionSheetId, int normalMissionId, global::System.Action<bool, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse> onFinish)
		{
			_missionSheetId = missionSheetId;
			_request.mysekaiNormalMissionIds = new global::System.Collections.Generic.List<int>(1);
			_request.mysekaiNormalMissionIds.Add(normalMissionId);
			ExecuteRewardApi(_request, onFinish);
		}

		public void BulkReceive(int missionSheetId, global::System.Collections.Generic.List<int> normalMissionIds, global::System.Action<bool, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse> onFinish)
		{
			global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest request = _request;
			_missionSheetId = missionSheetId;
			request.mysekaiNormalMissionIds = normalMissionIds;
			ExecuteRewardApi(_request, onFinish);
		}

		private void ExecuteRewardApi(global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest request, global::System.Action<bool, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse> onFinish)
		{
			_cachedGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata;
			bool isTutorial = MysekaiTutorialManager.IsTutorial;
			long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
			global::Sekai.APIExecutor instance;
			global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse>.OnAPIEventHandler onCallBackResponse;
			global::Sekai.APICaller<global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse> caller;
			if (isTutorial)
			{
				global::Sekai.Api.PostUserMysekaiTutorialNormalMissionRewardApi postUserMysekaiTutorialNormalMissionRewardApi = new global::Sekai.Api.PostUserMysekaiTutorialNormalMissionRewardApi(userId, request);
				instance = global::Sekai.APIExecutor.Instance;
				onCallBackResponse = (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse> x) =>
				{
					if (x.CurrentState == global::Sekai.APIState.SuccessComplete)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(x.Response.updatedResources);
						onFinish?.Invoke(arg1: true, x.Response);
					}
					else
					{
						onFinish?.Invoke(arg1: false, null);
					}
				};
				caller = postUserMysekaiTutorialNormalMissionRewardApi;
			}
			else
			{
				global::Sekai.Api.PostUserMysekaiNormalMissionRewardApi postUserMysekaiNormalMissionRewardApi = new global::Sekai.Api.PostUserMysekaiNormalMissionRewardApi(userId, request);
				instance = global::Sekai.APIExecutor.Instance;
				onCallBackResponse = (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiNormalMissionRewardRequest, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse> x) =>
				{
					if (x.CurrentState == global::Sekai.APIState.SuccessComplete)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(x.Response.updatedResources);
						onFinish?.Invoke(arg1: true, x.Response);
					}
					else
					{
						onFinish?.Invoke(arg1: false, null);
					}
				};
				caller = postUserMysekaiNormalMissionRewardApi;
			}
			global::Sekai.APICoreParam aPICoreParam = instance.Execute(caller, onCallBackResponse, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
		}
	}
}
