using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai.Service
{
	public sealed class MysekaiTutorialService : global::Sekai.Service.ServiceBase
	{
		private int _cachedSectionId;

		private global::Sekai.ApiData.UserMysekaiGamedata _cachedGamedata;

		private int _cachedMissionSheetId;

		public global::Sekai.ApiData.UserMysekaiTutorialResponse Response { get; private set; }

		public global::Sekai.ApiData.UserMysekaiGamedata CachedGameData => _cachedGamedata;

		public bool IsSekaiRankUp => _cachedGamedata.mysekaiRank < global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank;

		public int CachedMissionSheetId => _cachedMissionSheetId;

		public bool IsMissionComplete
		{
			get
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet != null)
				{
					return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId > _cachedMissionSheetId;
				}
				return false;
			}
		}

		public bool IsObtainResoureces
		{
			get
			{
				global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedResources = Response.obtainedResources;
				if (obtainedResources != null)
				{
					return obtainedResources.Count > 0;
				}
				return false;
			}
		}

		public bool IsFixturePossessionLevelUp => _cachedGamedata.mysekaiFixturePossessionLevel < global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiFixturePossessionLevel;

		public bool IsMaterialPossessionLevelUp => _cachedGamedata.mysekaiMaterialPossessionLevel < global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiMaterialPossessionLevel;

		public async global::Cysharp.Threading.Tasks.UniTask<bool> Execute(int sectionId)
		{
			_cachedGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet != null)
			{
				_cachedMissionSheetId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId;
			}
			status = global::Sekai.Service.ServiceBase.Status.None;
			_cachedSectionId = sectionId;
			global::Sekai.Api.PutUserMysekaiTutorialApi caller = new global::Sekai.Api.PutUserMysekaiTutorialApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, sectionId);
			global::Sekai.APIExecutor.Instance.Execute(caller, OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => status == global::Sekai.Service.ServiceBase.Status.Success);
			global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool> asyncUniTaskMethodBuilder = default;
			_ = asyncUniTaskMethodBuilder;
			return status == global::Sekai.Service.ServiceBase.Status.Success;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiTutorialResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				Response = apiCore.Response;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateMysekaiTodayPhenomena(apiCore.Response.mysekaiPhenomenaId);
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateMissionRequireData();
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}
	}
}
