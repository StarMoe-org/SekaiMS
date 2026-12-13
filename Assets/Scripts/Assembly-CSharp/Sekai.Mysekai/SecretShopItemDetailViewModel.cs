using System;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using Sekai.Utility;

namespace Sekai.Mysekai
{
	public sealed class SecretShopItemDetailViewModel : global::System.IDisposable
	{
		public readonly global::Sekai.ApiData.MasterMysekaiBlueprint MasterMysekaiBlueprint;

		public readonly string BlueprintName;

		public readonly string GridSize;

		public readonly int FirstPutCost;

		public readonly int SecondPutCost;

		public readonly int ConsumeJewelQuantity;

		public readonly bool HasBlueprint;

		public readonly global::Sekai.UI.UIPartsHashTagViewModel[] HashTagViewModels;

		public readonly string PickupTitle;

		public readonly string PickupBreadcrumb;

		public readonly bool IsResourceItem;

		public readonly string ResourceItemName;

		public readonly int ResourceItemQuantity;

		public readonly string ResourceDescription;

		public readonly string ShopDescription;

		public readonly int OwnedResourceItemCount;

		public readonly global::Sekai.ResourceBoxDetail ThumbnailDetail;

		public readonly bool IsAvailable;

		public readonly bool IsUnlimited;

		public readonly int RemainingExchangeCount;

		private readonly MysekaiBlueprintShopItemModel _shopItemModel;

		private readonly MysekaiSecretShopResourceItemModel _resourceItemModel;

		private global::System.Action<global::Sekai.Mysekai.MysekaiBlueprintShopItemModel> _onPurchase;

		private global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel> _onPurchaseResourceItem;

		public SecretShopItemDetailViewModel(MysekaiBlueprintShopItemModel shopItemModel, global::System.Action<global::Sekai.Mysekai.MysekaiBlueprintShopItemModel> onPurchase)
		{
			global::Sekai.ApiData.MasterMysekaiBlueprintShop[] mysekaiBlueprintShop = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MysekaiBlueprintShop;
			string paramName;
			if (mysekaiBlueprintShop != null)
			{
				MysekaiBlueprintShopItemModel mysekaiBlueprintShopItemModel = shopItemModel;
				if (mysekaiBlueprintShopItemModel != null)
				{
					_shopItemModel = mysekaiBlueprintShopItemModel;
					object arg;
					string format;
					if (MysekaiSecretShopUtility.IsValidBlueprint(shopItemModel.BlueprintId))
					{
						ConsumeJewelQuantity = mysekaiBlueprintShop.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiBlueprintShop x) => global::CP.TextUtility.StringToEnum(x.mysekaiBlueprintShopItemLotteryType, global::Sekai.MysekaiBlueprintShopItemLotteryType.weekly) == shopItemModel.BlueprintShopItemLotteryType)?.consumeJewelQuantity ?? 0;
						MasterMysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(shopItemModel.BlueprintId);
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(MasterMysekaiBlueprint.craftTargetId);
						if (masterFixture != null)
						{
							BlueprintName = MysekaiResourceUtility.GetMysekaiBlueprintName(shopItemModel.BlueprintId);
							HashTagViewModels = MysekaiFixtureTagUtility.CreateHashTagViewModels(masterFixture);
							GridSize = MysekaiFixtureUtility.GetGridSizeText(masterFixture);
							int firstPutCost = masterFixture.firstPutCost;
							int secondPutCost = masterFixture.secondPutCost;
							FirstPutCost = firstPutCost;
							SecondPutCost = secondPutCost;
							HasBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasMysekaiBlueprint(shopItemModel.BlueprintId);
							PickupTitle = GetPickupTitle(shopItemModel.BlueprintShopItemLotteryType);
							PickupBreadcrumb = GetPickupBreadcrumb(shopItemModel.BlueprintShopItemLotteryType);
							_onPurchase = onPurchase;
							return;
						}
						arg = MasterMysekaiBlueprint.craftTargetId;
						format = "id:{0}の家具マスタが存在しません.";
					}
					else
					{
						arg = shopItemModel.BlueprintId;
						format = "id:{0}の設計図が無効です.";
					}
					throw new global::System.ArgumentNullException(string.Format(format, arg));
				}
				paramName = "アイテムモデルが存在しません.";
			}
			else
			{
				paramName = "ひみつのショップマスタが存在しません.";
			}
			throw new global::System.ArgumentNullException(paramName);
		}

		public SecretShopItemDetailViewModel(MysekaiSecretShopResourceItemModel shopItemModel, global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel> onPurchase)
		{
			if (shopItemModel != null)
			{
				_resourceItemModel = shopItemModel;
				IsResourceItem = true;
				ThumbnailDetail = shopItemModel.RepresentativeDetail;
				ResourceItemName = shopItemModel.ShopItemName;
				global::Sekai.ResourceBoxDetail thumbnailDetail = ThumbnailDetail;
				ResourceItemQuantity = thumbnailDetail.resourceQuantity;
				ResourceDescription = global::Sekai.Utility.ResourceBoxUtility.GetResourceDescription(thumbnailDetail.resourceId, thumbnailDetail.ResourceType);
				ShopDescription = shopItemModel.ResourceBox.description;
				OwnedResourceItemCount = MysekaiSecretShopUtility.GetOwnedResourceItemCount(ThumbnailDetail);
				ConsumeJewelQuantity = shopItemModel.ConsumeJewelQuantity;
				IsAvailable = shopItemModel.IsAvailable;
				IsUnlimited = shopItemModel.IsUnlimited;
				RemainingExchangeCount = shopItemModel.RemainingExchangeCount;
				PickupBreadcrumb = GetResourceBreadcrumb(shopItemModel.ShopType);
				_onPurchaseResourceItem = onPurchase;
				return;
			}
			throw new global::System.ArgumentNullException("shopItemModel");
		}

		private string GetResourceBreadcrumb(global::Sekai.MysekaiShopType mysekaiShopType)
		{
			string key;
			switch (mysekaiShopType)
			{
			case global::Sekai.MysekaiShopType.material:
				key = "WORD_SECRET_SHOP_BREADCRUMB_MATERIAL";
				break;
			default:
				global::CP.LogUtility.LogError("未定義のMysekaiShopTypeが設定されました.");
				return string.Empty;
			case global::Sekai.MysekaiShopType.tool:
				key = "WORD_SECRET_SHOP_BREADCRUMB_TOOL";
				break;
			}
			return global::Sekai.WordingManager.Get(key);
		}

		private string GetPickupTitle(global::Sekai.MysekaiBlueprintShopItemLotteryType shopItemLotteryType)
		{
			string key;
			switch (shopItemLotteryType)
			{
			case global::Sekai.MysekaiBlueprintShopItemLotteryType.weekly:
				key = "WORD_SECRET_WEEKLY_PICKUP";
				break;
			default:
				global::CP.LogUtility.LogError("未定義のMysekaiBlueprintShopItemLotteryTypeが設定されました.");
				return string.Empty;
			case global::Sekai.MysekaiBlueprintShopItemLotteryType.daily:
				key = "WORD_SECRET_DAILY_PICKUP";
				break;
			}
			return global::Sekai.WordingManager.Get(key);
		}

		private string GetPickupBreadcrumb(global::Sekai.MysekaiBlueprintShopItemLotteryType shopItemLotteryType)
		{
			string key;
			switch (shopItemLotteryType)
			{
			case global::Sekai.MysekaiBlueprintShopItemLotteryType.weekly:
				key = "WORD_SECRET_SHOP_BREADCRUMB_WEEKLY_PICKUP";
				break;
			default:
				global::CP.LogUtility.LogError("未定義のMysekaiBlueprintShopItemLotteryTypeが設定されました.");
				return string.Empty;
			case global::Sekai.MysekaiBlueprintShopItemLotteryType.daily:
				key = "WORD_SECRET_SHOP_BREADCRUMB_DAILY_PICKUP";
				break;
			}
			return global::Sekai.WordingManager.Get(key);
		}

		public void InvokeOnPurchase()
		{
			if (IsResourceItem)
			{
				_onPurchaseResourceItem?.Invoke(_resourceItemModel);
			}
			else
			{
				_onPurchase?.Invoke(_shopItemModel);
			}
		}

		public void Dispose()
		{
			_onPurchase = null;
			_onPurchaseResourceItem = null;
		}
	}
}
