using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Mysekai.Site;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public class MysekaiPresetService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse> SendApplyPresetCell(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest> editList, int groupID, int slotID)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest> changedHousingEditLayoutRequest in MysekaiPresetUtility.ChangedHousingEditLayoutRequestList)
			{
				editList.Add(changedHousingEditLayoutRequest.Value);
			}
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest userMysekaiSiteHousingPresetSlotApplyRequest = new global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest();
			userMysekaiSiteHousingPresetSlotApplyRequest.layouts = editList;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest> layouts = userMysekaiSiteHousingPresetSlotApplyRequest.layouts;
			for (int num = 0; num < layouts.Count; num++)
			{
				int num2 = -1;
				while (num2 + 1 < layouts[num].userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts.Count)
				{
					int? mysekaiPhenomenaId = userMysekaiSiteHousingPresetSlotApplyRequest.layouts[num].mysekaiPhenomenaId;
					if (mysekaiPhenomenaId.HasValue && mysekaiPhenomenaId.Value == 0)
					{
						userMysekaiSiteHousingPresetSlotApplyRequest.layouts[num].mysekaiPhenomenaId = null;
					}
					layouts = userMysekaiSiteHousingPresetSlotApplyRequest.layouts;
					num2++;
				}
				layouts = userMysekaiSiteHousingPresetSlotApplyRequest.layouts;
			}
			global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse response = null;
			global::Sekai.Api.PostUserMysekaiHousingPresetSlotApplyApi caller = new global::Sekai.Api.PostUserMysekaiHousingPresetSlotApplyApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, groupID, slotID, userMysekaiSiteHousingPresetSlotApplyRequest);
			global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse> x) =>
			{
				response = x.Response;
				OnFinishAPI(x);
			}, OnInterruption, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return response;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotApplyRequest, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
		}

		private void OnInterruption()
		{
			status = global::Sekai.Service.ServiceBase.Status.Error;
		}

		public void SendSetPresetCell(string encodeThumbnail, int groupID, int slotID, global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest, global::Sekai.SuiteUser>.OnAPIEventHandler openSetPresetConfirmationDialog)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
			if (masterMysekaiSite != null)
			{
				global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest userMysekaiSiteHousingPresetSaveRequest = new global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest();
				int id = masterMysekaiSite.id;
				userMysekaiSiteHousingPresetSaveRequest.thumbnail = encodeThumbnail;
				userMysekaiSiteHousingPresetSaveRequest.mysekaiSiteId = id;
				global::Sekai.Api.PostUserMysekaiHousingPresetSlotApi caller = new global::Sekai.Api.PostUserMysekaiHousingPresetSlotApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, groupID, slotID, userMysekaiSiteHousingPresetSaveRequest);
				global::Sekai.APICoreParam aPICoreParam = global::Sekai.APIExecutor.Instance.Execute(caller, openSetPresetConfirmationDialog, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
		}

		public void SendDeletePresetCell(int groupID, int slotID, global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser>.OnAPIEventHandler onDeletePresetCell)
		{
			global::Sekai.Api.DeleteUserMysekaiHousingPresetSlotApi caller = new global::Sekai.Api.DeleteUserMysekaiHousingPresetSlotApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, groupID, slotID);
			global::Sekai.APICoreParam aPICoreParam = global::Sekai.APIExecutor.Instance.Execute(caller, onDeletePresetCell, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
		}

		public void SendChangeNamePresetCell(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest> nameList)
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequest userMysekaiSiteHousingPresetSlotNameSaveRequest = new global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameSaveRequest();
			userMysekaiSiteHousingPresetSlotNameSaveRequest.userMysekaiSiteHousingPresetSlotNames = nameList;
			global::Sekai.Api.PostUserMysekaiHousingPresetSlotRenameApi caller = new global::Sekai.Api.PostUserMysekaiHousingPresetSlotRenameApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiSiteHousingPresetSlotNameSaveRequest);
			global::Sekai.APICoreParam aPICoreParam = global::Sekai.APIExecutor.Instance.Execute(caller, null, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
		}
	}
}
