using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public class MysekaiSketchService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask SendSketchApi(int fixtureID, global::System.Action<global::Sekai.APIState, int> onFinish, global::System.Action onInterruption)
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprints().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiBlueprint x) => x.craftTargetId == fixtureID);
			if (masterMysekaiBlueprint != null)
			{
				global::Sekai.ApiData.UserMysekaiHousingSketchRequest userMysekaiHousingSketchRequest = new global::Sekai.ApiData.UserMysekaiHousingSketchRequest();
				userMysekaiHousingSketchRequest.mysekaiOwnerUserId = long.Parse(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId);
				userMysekaiHousingSketchRequest.mysekaiSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteId;
				userMysekaiHousingSketchRequest.mysekaiBlueprintId = masterMysekaiBlueprint.id;
				global::Sekai.Api.PostUserMysekaiHousingSketchApi caller = new global::Sekai.Api.PostUserMysekaiHousingSketchApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiHousingSketchRequest);
				global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingSketchRequest, global::Sekai.SuiteUser> core) =>
				{
					SketchFinish(core, onFinish);
				}, onInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
				Check();
			}
			else
			{
				global::CP.LogUtility.LogError("blueprint is null !!  craftTargetId: " + fixtureID);
			}
		}

		private void SketchFinish(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingSketchRequest, global::Sekai.SuiteUser> apicore, global::System.Action<global::Sekai.APIState, int> callBack)
		{
			if (apicore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apicore.Response);
				if (callBack == null)
				{
					return;
				}
			}
			else
			{
				httpStatusCode = apicore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
				global::CP.LogUtility.LogError(status.ToString() + " " + httpStatusCode + " " + apicore.HttpInfo.ResultInfo.ErrorMessage);
				if (callBack == null)
				{
					return;
				}
			}
			callBack(arg1: apicore.CurrentState, arg2: apicore.Request.mysekaiBlueprintId);
		}

		public async global::Cysharp.Threading.Tasks.UniTask SendExhibitionSketchApi(int fixtureID, int mysekaiHousingExhibitionId, global::System.Action<global::Sekai.APIState, int> onFinish, global::System.Action onInterruption)
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprints().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiBlueprint x) => x.craftTargetId == fixtureID);
			if (masterMysekaiBlueprint != null)
			{
				global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest userMysekaiHousingExhibitionSketchRequest = new global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest();
				userMysekaiHousingExhibitionSketchRequest.mysekaiSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteId;
				userMysekaiHousingExhibitionSketchRequest.mysekaiBlueprintId = masterMysekaiBlueprint.id;
				global::Sekai.Api.PostUserMysekaiHousingExhibitionSketchApi caller = new global::Sekai.Api.PostUserMysekaiHousingExhibitionSketchApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, mysekaiHousingExhibitionId, userMysekaiHousingExhibitionSketchRequest);
				global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest, global::Sekai.SuiteUser> core) =>
				{
					ExhibitionSketchFinish(core, onFinish);
				}, onInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
				Check();
			}
			else
			{
				global::CP.LogUtility.LogError("blueprint is null !!  craftTargetId: " + fixtureID);
			}
		}

		private void ExhibitionSketchFinish(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingExhibitionSketchRequest, global::Sekai.SuiteUser> apicore, global::System.Action<global::Sekai.APIState, int> callBack)
		{
			if (apicore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apicore.Response);
				if (callBack == null)
				{
					return;
				}
			}
			else
			{
				httpStatusCode = apicore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
				global::CP.LogUtility.LogError(status.ToString() + " " + httpStatusCode + " " + apicore.HttpInfo.ResultInfo.ErrorMessage);
				if (callBack == null)
				{
					return;
				}
			}
			callBack(arg1: apicore.CurrentState, arg2: apicore.Request.mysekaiBlueprintId);
		}
	}
}
