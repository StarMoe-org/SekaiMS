using CP;
using Cysharp.Text;
using Sekai.Constants;

namespace Sekai.Mysekai
{
	public sealed class SecretShopResultViewModel
	{
		private const string SECRET_SHOP_BREADCRUMB_COMPLETE_WORDING_KEY = "WORD_SECRET_SHOP_BREADCRUMB_COMPLETE";

		private const string WEEKLY_PICKUP_WORDING_KEY = "WORD_SECRET_WEEKLY_PICKUP";

		private const string DAILY_PICKUP_WORDING_KEY = "WORD_SECRET_DAILY_PICKUP";

		private const string MATERIAL_BREADCRUMB_WORDING_KEY = "WORD_SECRET_SHOP_BREADCRUMB_MATERIAL";

		private const string TOOL_BREADCRUMB_WORDING_KEY = "WORD_SECRET_SHOP_BREADCRUMB_TOOL";

		public readonly string PickupTitle;

		public readonly bool IsResourceItem;

		public readonly string ThumbnailBundleName;

		public readonly string ThumbnailAssetName;

		public SecretShopResultViewModel(MysekaiBlueprintShopItemModel shopItemModel)
		{
			PickupTitle = GetPickupTitle(shopItemModel.BlueprintShopItemLotteryType);
		}

		public SecretShopResultViewModel(MysekaiSecretShopResourceItemModel shopItemModel)
		{
			IsResourceItem = true;
			PickupTitle = GetResourcePickupTitle(shopItemModel.RepresentativeDetail);
			string thumbnailAssetName;
			if (MysekaiSecretShopUtility.TryGetResourceThumbnailAsset(shopItemModel.RepresentativeDetail, out var bundleName, out var assetName))
			{
				ThumbnailBundleName = bundleName;
				thumbnailAssetName = assetName;
			}
			else
			{
				ThumbnailBundleName = string.Empty;
				thumbnailAssetName = string.Empty;
			}
			ThumbnailAssetName = thumbnailAssetName;
		}

		private string GetResourcePickupTitle(global::Sekai.ResourceBoxDetail detail)
		{
			string key;
			if (detail != null)
			{
				global::Sekai.Constants.ResourceType resourceType = detail.ResourceType;
				if ((uint)(resourceType + -41) >= 2u)
				{
					if (resourceType == global::Sekai.Constants.ResourceType.mysekai_tool)
					{
						key = "WORD_SECRET_SHOP_BREADCRUMB_TOOL";
					}
					else
					{
						global::CP.LogUtility.LogError($"指定陳列商品に未対応のリソース種別が指定されました: resourceType={resourceType}, resourceId={detail.resourceId}");
						key = "WORD_SECRET_SHOP_BREADCRUMB_TOOL";
					}
				}
				else
				{
					key = "WORD_SECRET_SHOP_BREADCRUMB_MATERIAL";
				}
			}
			else
			{
				global::CP.LogUtility.LogError("指定陳列商品のResourceBoxDetailが存在しません.");
				key = "WORD_SECRET_SHOP_BREADCRUMB_TOOL";
			}
			return global::Cysharp.Text.ZString.Concat(global::Sekai.WordingManager.Get(key), global::Sekai.WordingManager.Get("WORD_SECRET_SHOP_BREADCRUMB_COMPLETE"));
		}

		private string GetPickupTitle(global::Sekai.MysekaiBlueprintShopItemLotteryType shopItemLotteryType)
		{
			string key;
			switch (shopItemLotteryType)
			{
			case global::Sekai.MysekaiBlueprintShopItemLotteryType.daily:
				key = "WORD_SECRET_DAILY_PICKUP";
				break;
			default:
				global::CP.LogUtility.LogError("未定義のMysekaiBlueprintShopItemLotteryTypeが設定されました.");
				return string.Empty;
			case global::Sekai.MysekaiBlueprintShopItemLotteryType.weekly:
				key = "WORD_SECRET_WEEKLY_PICKUP";
				break;
			}
			return global::Cysharp.Text.ZString.Concat(global::Sekai.WordingManager.Get(key), global::Sekai.WordingManager.Get("WORD_SECRET_SHOP_BREADCRUMB_COMPLETE"));
		}
	}
}
