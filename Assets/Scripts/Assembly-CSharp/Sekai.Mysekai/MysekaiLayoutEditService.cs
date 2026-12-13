using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public sealed class MysekaiLayoutEditService : global::Sekai.Service.ServiceBase
	{
		private global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData _layoutData;

		private global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse _response;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse> PostUserMysekaiSaveLayout(int siteId, MysekaiSiteModel model, int? phenomenaId)
		{
			status = global::Sekai.Service.ServiceBase.Status.None;
			GridData[] gridDataAll = model.GetGridDataAll();
			global::Sekai.ApiData.UserMysekaiSiteHousingLayoutEdit userMysekaiSiteHousingLayoutEdit = new global::Sekai.ApiData.UserMysekaiSiteHousingLayoutEdit();
			userMysekaiSiteHousingLayoutEdit.mysekaiSiteHousingLayouts = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>();
			userMysekaiSiteHousingLayoutEdit.mysekaiFixtureSurfaceAppearances = new global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData>();
			global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest userMysekaiHousingEditLayoutRequest = new global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest();
			userMysekaiHousingEditLayoutRequest.userMysekaiSiteHousingLayout = userMysekaiSiteHousingLayoutEdit;
			userMysekaiHousingEditLayoutRequest.mysekaiSiteId = siteId;
			userMysekaiHousingEditLayoutRequest.mysekaiPhenomenaId = phenomenaId;
			if (gridDataAll.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData item = (_layoutData = global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData.CreateLayoutData(gridDataAll[(nint)num]));
					userMysekaiSiteHousingLayoutEdit.mysekaiSiteHousingLayouts.Add(item);
					if (num + 1L >= gridDataAll.Length)
					{
						break;
					}
					num++;
				}
			}
			if (model.SurfaceAppearanceFloorData != null && model.SurfaceAppearanceFloorData.mysekaiFixtureId != 0)
			{
				userMysekaiSiteHousingLayoutEdit.mysekaiFixtureSurfaceAppearances.Add(model.SurfaceAppearanceFloorData);
			}
			if (model.SurfaceAppearanceWallData != null && model.SurfaceAppearanceWallData.mysekaiFixtureId != 0)
			{
				userMysekaiSiteHousingLayoutEdit.mysekaiFixtureSurfaceAppearances.Add(model.SurfaceAppearanceWallData);
			}
			if (MysekaiTutorialManager.IsTutorial)
			{
				global::Sekai.Api.PostUserMysekaiTutorialLayoutApi caller = new global::Sekai.Api.PostUserMysekaiTutorialLayoutApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiHousingEditLayoutRequest);
				global::Sekai.APIExecutor.Instance.Execute(caller, OnTutorialCallBackResponse, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			else
			{
				global::Sekai.Api.PostUserMysekaiHousingLayoutApi caller2 = new global::Sekai.Api.PostUserMysekaiHousingLayoutApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiHousingEditLayoutRequest);
				global::Sekai.APIExecutor.Instance.Execute(caller2, OnCallBackResponse, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Ok, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return _response;
		}

		private void OnCallBackResponse(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				_response = apiCore.Response;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}

		private void OnTutorialCallBackResponse(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				_response = apiCore.Response;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}
	}
}
