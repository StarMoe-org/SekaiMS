using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Mysekai.ContentList;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public class MysekaiInventoryService : global::Sekai.Service.ServiceBase
	{
		public async global::Cysharp.Threading.Tasks.UniTask SendDisassembleApi(object selectedObj, global::Sekai.Mysekai.ContentList.ContentListType contentListType, global::System.Action onCallback)
		{
			MysekaiInventoryUtility.ViewData viewData = MysekaiInventoryUtility.GetViewData(selectedObj);
			switch (contentListType)
			{
			case global::Sekai.Mysekai.ContentList.ContentListType.Tool:
			{
				global::Sekai.ApiData.UserMysekaiRecycleToolRequest userMysekaiRecycleToolRequest = new global::Sekai.ApiData.UserMysekaiRecycleToolRequest();
				userMysekaiRecycleToolRequest.mysekaiToolId = viewData.Id;
				userMysekaiRecycleToolRequest.quantity = MysekaiInventoryUtility.SelectedNum;
				global::Sekai.Api.PostUserMysekaiRecycleToolApi caller3 = new global::Sekai.Api.PostUserMysekaiRecycleToolApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiRecycleToolRequest);
				global::Sekai.APIExecutor.Instance.Execute(caller3, (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRecycleToolRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse> apiCore) =>
				{
					OnFinishAPI<global::Sekai.ApiData.UserMysekaiRecycleToolRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse>(apiCore: apiCore, contentListType: contentListType, onCallback: onCallback);
				}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				break;
			}
			case global::Sekai.Mysekai.ContentList.ContentListType.Material:
			{
				global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest userMysekaiRecycleMaterialRequest = new global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest();
				userMysekaiRecycleMaterialRequest.mysekaiMaterialId = viewData.Id;
				userMysekaiRecycleMaterialRequest.quantity = MysekaiInventoryUtility.SelectedNum;
				global::Sekai.Api.PostUserMysekaiRecycleMaterialApi caller2 = new global::Sekai.Api.PostUserMysekaiRecycleMaterialApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiRecycleMaterialRequest);
				global::Sekai.APIExecutor.Instance.Execute(caller2, (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse> apiCore) =>
				{
					OnFinishAPI<global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest, global::Sekai.ApiData.UserMysekaiRecycleResponse>(apiCore: apiCore, contentListType: contentListType, onCallback: onCallback);
				}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				break;
			}
			case global::Sekai.Mysekai.ContentList.ContentListType.Fixture:
			{
				global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest userMysekaiFixtureDisassembleRequest = new global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest();
				userMysekaiFixtureDisassembleRequest.mysekaiFixtureId = viewData.Id;
				userMysekaiFixtureDisassembleRequest.textureId = viewData.TextureId;
				userMysekaiFixtureDisassembleRequest.quantity = MysekaiInventoryUtility.SelectedNum;
				global::Sekai.Api.PostUserMysekaiDisassembleFixtureApi caller = new global::Sekai.Api.PostUserMysekaiDisassembleFixtureApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiFixtureDisassembleRequest);
				global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest, global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse> apiCore) =>
				{
					OnFinishAPI<global::Sekai.ApiData.UserMysekaiFixtureDisassembleRequest, global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse>(apiCore: apiCore, contentListType: contentListType, onCallback: onCallback);
				}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
				break;
			}
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void OnFinishAPI<A, B>(global::Sekai.APICore<A, B> apiCore, global::Sekai.Mysekai.ContentList.ContentListType contentListType, global::System.Action onCallback) where A : class
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = global::Sekai.Service.ServiceBase.Status.Success;
				UpdateUserData(apiCore, global::Sekai.Mysekai.ContentList.ContentListType.OutDoor, onCallback);
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = global::Sekai.Service.ServiceBase.Status.Error;
			}
		}

		private static void UpdateUserData<A, B>(global::Sekai.APICore<A, B> apiCore, global::Sekai.Mysekai.ContentList.ContentListType contentListType, global::System.Action onCallback) where A : class
		{
			B response = apiCore.Response;
			if (response != null)
			{
				if (response is global::Sekai.ApiData.UserMysekaiRecycleResponse)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll((response as global::Sekai.ApiData.UserMysekaiRecycleResponse).updatedResources);
					response = apiCore.Response;
					if (response == null)
					{
						MysekaiInventoryUtility.OpenCreateResponseDialog(apiCore, null);
						return;
					}
					if (!(response is global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse))
					{
						MysekaiInventoryUtility.OpenCreateResponseDialog(apiCore, null);
						return;
					}
				}
				else if (!(response is global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse))
				{
					MysekaiInventoryUtility.OpenCreateResponseDialog(apiCore, null);
					return;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll((response as global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse).updatedResources);
			}
			MysekaiInventoryUtility.OpenCreateResponseDialog(apiCore, null);
		}
	}
}
