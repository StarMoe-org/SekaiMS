using System;
using CP;
using Sekai.ApiData;
using Sekai.Constants;

namespace Sekai.Mysekai
{
	public static class MysekaiSecretShopUtility
	{
		public static void ShowSecretShopScreen()
		{
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiSecretShop);
		}

		public static bool IsValidBlueprint(int blueprintId)
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(blueprintId);
			if (mysekaiBlueprint != null)
			{
				global::Sekai.MysekaiCraftType mysekaiCraftType = mysekaiBlueprint.MysekaiCraftType;
				if (mysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_fixture)
				{
					return mysekaiBlueprint != null;
				}
				return mysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_canvas;
			}
			return mysekaiBlueprint != null;
		}

		public static bool IsValidResourceItem(global::Sekai.MasterResourceBox resourceBox)
		{
			if (resourceBox == null)
			{
				return false;
			}
			if (resourceBox.IsExistDetails())
			{
				global::Sekai.ResourceBoxDetail[] details = resourceBox.details;
				int num = details.Length;
				if (num >= 1)
				{
					int num2 = 0;
					long num3 = 0L;
					global::Sekai.Constants.ResourceType resourceType;
					while (true)
					{
						if (0 - num + num2 == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						resourceType = details[(nint)num3].ResourceType;
						if ((uint)(resourceType + -41) > 2u)
						{
							return (uint)(resourceType + -41) < 3u;
						}
						if (0 - num + num2 == -1)
						{
							break;
						}
						num3 = (uint)(num2 + 1);
						num2++;
					}
					return (uint)(resourceType + -41) < 3u;
				}
				return true;
			}
			return false;
		}

		public static int GetOwnedResourceItemCount(global::Sekai.ResourceBoxDetail detail)
		{
			if (detail != null)
			{
				return GetOwnedResourceItemCount(detail.ResourceType, detail.resourceId);
			}
			return 0;
		}

		public static int GetOwnedResourceItemCount(global::Sekai.Constants.ResourceType resourceType, int resourceId)
		{
			int resourceId2 = resourceId;
			return resourceType switch
			{
				global::Sekai.Constants.ResourceType.mysekai_material => MysekaiUserDataUtility.GetMaterialCount(resourceId), 
				global::Sekai.Constants.ResourceType.mysekai_item => global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiItems.FirstOrDefault((global::Sekai.ApiData.UserMysekaiItem x) => x.mysekaiItemId == resourceId2)?.quantity ?? 0, 
				global::Sekai.Constants.ResourceType.mysekai_tool => global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools.FirstOrDefault((global::Sekai.ApiData.UserMysekaiTool x) => x.mysekaiToolId == resourceId2)?.quantity ?? 0, 
				_ => 0, 
			};
		}

		public static bool TryGetResourceThumbnailAsset(global::Sekai.ResourceBoxDetail detail, out string bundleName, out string assetName)
		{
			bundleName = string.Empty;
			assetName = string.Empty;
			if (detail != null)
			{
				switch (detail.ResourceType)
				{
				default:
					return false;
				case global::Sekai.Constants.ResourceType.mysekai_material:
				{
					global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(detail.resourceId);
					if (masterMysekaiMaterial == null)
					{
						return false;
					}
					assetName = masterMysekaiMaterial.iconAssetbundleName;
					bundleName = global::Sekai.AssetBundleNames.GetMysekaiMaterialPreview(assetName);
					return true;
				}
				case global::Sekai.Constants.ResourceType.mysekai_item:
				{
					global::Sekai.ApiData.MasterMysekaiItem mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(detail.resourceId);
					if (mysekaiItem == null)
					{
						return false;
					}
					assetName = mysekaiItem.iconAssetbundleName;
					bundleName = global::Sekai.AssetBundleNames.GetMysekaiItemPreview(assetName);
					return true;
				}
				case global::Sekai.Constants.ResourceType.mysekai_tool:
				{
					global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(detail.resourceId);
					if (mysekaiTool == null)
					{
						return false;
					}
					assetName = mysekaiTool.assetbundleName;
					bundleName = global::Sekai.AssetBundleNames.GetMysekaiToolPreview(assetName);
					return true;
				}
				}
			}
			return false;
		}

		public static bool HasBlueprint(int blueprintId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasMysekaiBlueprint(blueprintId);
		}

		public static void ShowNotPurchaseExpiredPassDialog(global::System.Action onClickOK)
		{
			global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "MSG_NOT_PURCHASE_SECRET_SHOP_EXPIRED_PASS", "WORD_OK", onClickOK, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Small);
		}
	}
}
