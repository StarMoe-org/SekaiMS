using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class SecretShopListItemViewModel : global::System.IDisposable
	{
		public readonly string ShopItemName;

		public readonly bool IsAvailable;

		public readonly int ConsumeJewelQuantity;

		public readonly bool IsResourceItem;

		public readonly global::Sekai.ApiData.MasterMysekaiBlueprint MasterMysekaiBlueprint;

		public readonly bool IsBought;

		public readonly bool HasBlueprint;

		public readonly global::Sekai.MysekaiBlueprintShopItemLotteryType BlueprintShopItemLotteryType;

		public readonly global::Sekai.ResourceBoxDetail ThumbnailDetail;

		public readonly bool IsUnlimited;

		public readonly int RemainingExchangeCount;

		private readonly MysekaiSecretShopItemModelBase _shopItemModel;

		private global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopItemModelBase> _onSelected;

		public SecretShopListItemViewModel(MysekaiSecretShopItemModelBase shopItemModel, global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopItemModelBase> onSelected)
		{
			if (shopItemModel != null)
			{
				_shopItemModel = shopItemModel;
				_onSelected = onSelected;
				ShopItemName = shopItemModel.ShopItemName;
				ConsumeJewelQuantity = shopItemModel.ConsumeJewelQuantity;
				IsAvailable = shopItemModel.IsAvailable;
				if (shopItemModel is MysekaiBlueprintShopItemModel mysekaiBlueprintShopItemModel)
				{
					MasterMysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(mysekaiBlueprintShopItemModel.BlueprintId);
					IsBought = mysekaiBlueprintShopItemModel.IsBought;
					HasBlueprint = mysekaiBlueprintShopItemModel.HasBlueprint;
					BlueprintShopItemLotteryType = mysekaiBlueprintShopItemModel.BlueprintShopItemLotteryType;
					return;
				}
				if (shopItemModel is MysekaiSecretShopResourceItemModel mysekaiSecretShopResourceItemModel)
				{
					IsResourceItem = true;
					ThumbnailDetail = mysekaiSecretShopResourceItemModel.RepresentativeDetail;
					IsUnlimited = mysekaiSecretShopResourceItemModel.IsUnlimited;
					RemainingExchangeCount = mysekaiSecretShopResourceItemModel.RemainingExchangeCount;
					return;
				}
				throw new global::System.ArgumentException("未対応のひみつのショップ商品モデルです: " + shopItemModel.GetType().Name);
			}
			throw new global::System.ArgumentNullException("shopItemModel");
		}

		public void InvokeOnSelected()
		{
			_onSelected?.Invoke(_shopItemModel);
		}

		public void Dispose()
		{
			_onSelected = null;
		}
	}
}
