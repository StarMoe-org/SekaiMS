using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Mysekai.ContentList;

namespace Sekai.Mysekai
{
	public static class MysekaiInventoryUtility
	{
		public class ViewData
		{
			public readonly int Id;

			public readonly int Quantity;

			public readonly string Name;

			public readonly int TextureId;

			public ViewData(int id, int quantity, string name, int textureId = 0)
			{
				Name = name;
				Id = id;
				Quantity = quantity;
				TextureId = textureId;
			}
		}

		public static global::System.Action<global::Sekai.SuiteUser> OnDisassemble;

		public static int SelectedNum { get; private set; }

		public static void SetSelectedNum(int num)
		{
			SelectedNum = num;
		}

		public static ViewData GetViewData(object selectedObj)
		{
			if (selectedObj != null)
			{
				if (selectedObj is UIPartsFixtureThumbnail.FixtureThumbnailData)
				{
					UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = selectedObj as UIPartsFixtureThumbnail.FixtureThumbnailData;
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureThumbnailData.MasterFixture.id);
					return new ViewData(textureId: fixtureThumbnailData.TextureId, id: masterFixture.id, quantity: fixtureThumbnailData.quantity, name: masterFixture.name);
				}
				bool flag = selectedObj is global::Sekai.UserResource;
				if (!flag)
				{
					return null;
				}
				global::Sekai.UserResource userResource = selectedObj as global::Sekai.UserResource;
				if (!flag)
				{
					return null;
				}
				object arg;
				string format;
				if (userResource.ResourceType == global::Sekai.Constants.ResourceType.mysekai_material)
				{
					global::Sekai.ApiData.MasterMysekaiMaterial masterMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(userResource.resourceId);
					global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial2) =>
					{
						global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial2 = masterMaterial;
						return userMysekaiMaterial2.mysekaiMaterialId == masterMysekaiMaterial2.id;
					});
					global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = masterMaterial;
					int id = masterMysekaiMaterial.id;
					if (userMysekaiMaterial != null)
					{
						return new ViewData(id, userMysekaiMaterial.quantity, masterMysekaiMaterial.name);
					}
					arg = id;
					format = "マテリアルのユーザデータが存在しませんでした{0}";
				}
				else
				{
					if (userResource.ResourceType != global::Sekai.Constants.ResourceType.mysekai_tool)
					{
						return null;
					}
					global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(userResource.resourceId);
					global::Sekai.ApiData.UserMysekaiTool userMysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools.FirstOrDefault((global::Sekai.ApiData.UserMysekaiTool userMysekaiTool2) =>
					{
						global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool2 = mysekaiTool;
						return userMysekaiTool2.mysekaiToolId == masterMysekaiTool2.id;
					});
					global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = mysekaiTool;
					int id = masterMysekaiTool.id;
					if (userMysekaiTool != null)
					{
						return new ViewData(id, userMysekaiTool.quantity, masterMysekaiTool.name);
					}
					arg = id;
					format = "ツールのユーザデータが存在しませんでした{0}";
				}
				throw new MysekaiInventoryUserDataNullException(string.Format(format, arg));
			}
			return null;
		}

		public static void OpenCreateResponseDialog<TRequest, TResponse>(global::Sekai.APICore<TRequest, TResponse> apiCore, global::System.Action onCallback) where TRequest : class
		{
			global::Sekai.SuiteUser updatedResources = null;
			TResponse response = apiCore.Response;
			if (response != null)
			{
				string empty = string.Empty;
				global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedResources;
				string rewardBodyKey;
				if (response is global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse)
				{
					global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse userMysekaiFixtureDisassembleResponse = response as global::Sekai.ApiData.UserMysekaiFixtureDisassembleResponse;
					obtainedResources = userMysekaiFixtureDisassembleResponse.obtainedResources;
					updatedResources = userMysekaiFixtureDisassembleResponse.updatedResources;
					if (obtainedResources == null)
					{
						global::CP.LogUtility.LogError("解体リサイクルのレスポンスが不正です");
						return;
					}
					rewardBodyKey = "WORD_FIXTURE_RECYCLE_RESULT";
				}
				else
				{
					if (!(response is global::Sekai.ApiData.UserMysekaiRecycleResponse))
					{
						global::CP.LogUtility.LogError("解体リサイクルのレスポンスが不正です");
						return;
					}
					global::Sekai.ApiData.UserMysekaiRecycleResponse userMysekaiRecycleResponse = response as global::Sekai.ApiData.UserMysekaiRecycleResponse;
					TRequest request = apiCore.Request;
					if (request != null)
					{
						if (!(request is global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest))
						{
							rewardBodyKey = ((request is global::Sekai.ApiData.UserMysekaiRecycleToolRequest) ? ((request is global::Sekai.ApiData.UserMysekaiRecycleToolRequest) ? "WORD_TOOL_RECYCLE_RESULT" : empty) : ((null != null) ? "WORD_TOOL_RECYCLE_RESULT" : empty));
						}
						else
						{
							global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest userMysekaiRecycleMaterialRequest = request as global::Sekai.ApiData.UserMysekaiRecycleMaterialRequest;
							rewardBodyKey = "WORD_MATERIAL_RECYCLE_RESULT";
						}
					}
					else
					{
						rewardBodyKey = ((null != null) ? "WORD_TOOL_RECYCLE_RESULT" : empty);
					}
					obtainedResources = userMysekaiRecycleResponse.obtainedResources;
					updatedResources = userMysekaiRecycleResponse.updatedResources;
					if (obtainedResources == null)
					{
						global::CP.LogUtility.LogError("解体リサイクルのレスポンスが不正です");
						return;
					}
				}
				if (updatedResources == null)
				{
					global::CP.LogUtility.LogError("解体リサイクルのレスポンスが不正です");
					return;
				}
				if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(updatedResources);
				}
				else
				{
					global::CP.LogUtility.LogError(apiCore.HttpInfo.ResultInfo.StatusCode + " " + apiCore.HttpInfo.ResultInfo.ErrorMessage);
				}
				global::Sekai.UIUtility.ShowRewardDialog(obtainedResources.ToArray(), rewardBodyKey, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadTopics(), () =>
				{
					OnCloseCreateResponseDialog(updatedResources);
				}, null, global::Sekai.DialogBase.OpenSE.MysekaiRecycling);
			}
			else
			{
				global::CP.LogUtility.LogError("解体リサイクルのレスポンスが不正です");
			}
		}

		private static void OnCloseCreateResponseDialog(global::Sekai.SuiteUser suiteUser)
		{
			OnDisassemble?.Invoke(suiteUser);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask SendDisassembleApi(object selectedObj, global::Sekai.Mysekai.ContentList.ContentListType contentListType, global::System.Action onCallback)
		{
			await new MysekaiInventoryService().SendDisassembleApi(selectedObj, contentListType, onCallback);
		}
	}
}
