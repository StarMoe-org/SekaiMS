using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBlueprintShopItemModel : MysekaiSecretShopItemModelBase
	{
		public readonly int BlueprintId;

		public readonly string BlueprintName;

		public readonly int Seq;

		public readonly bool IsBought;

		public readonly bool HasBlueprint;

		public readonly global::Sekai.MysekaiBlueprintShopItemLotteryType BlueprintShopItemLotteryType;

		private readonly int _consumeJewelQuantity;

		public override string ShopItemName => BlueprintName;

		public override int ConsumeJewelQuantity => _consumeJewelQuantity;

		public override bool IsAvailable => !IsBought;

		public MysekaiBlueprintShopItemModel(global::Sekai.ApiData.UserMysekaiBlueprintShopItem userMysekaiBlueprintShopItem)
		{
			string paramName;
			if (userMysekaiBlueprintShopItem != null)
			{
				global::Sekai.ApiData.MasterMysekaiBlueprintShop[] mysekaiBlueprintShop = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MysekaiBlueprintShop;
				if (mysekaiBlueprintShop != null)
				{
					BlueprintName = MysekaiResourceUtility.GetMysekaiBlueprintName(BlueprintId = userMysekaiBlueprintShopItem.mysekaiBlueprintId);
					global::Sekai.ApiData.UserMysekaiBlueprintShopItem userMysekaiBlueprintShopItem2 = userMysekaiBlueprintShopItem;
					Seq = userMysekaiBlueprintShopItem2.seq;
					IsBought = userMysekaiBlueprintShopItem2.isBought;
					int consumeJewelQuantity = mysekaiBlueprintShop.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiBlueprintShop x) =>
					{
						global::Sekai.ApiData.UserMysekaiBlueprintShopItem userMysekaiBlueprintShopItem3 = userMysekaiBlueprintShopItem;
						return x.mysekaiBlueprintShopItemLotteryType == userMysekaiBlueprintShopItem3.mysekaiBlueprintShopItemLotteryType;
					})?.consumeJewelQuantity ?? 0;
					int blueprintId = BlueprintId;
					_consumeJewelQuantity = consumeJewelQuantity;
					HasBlueprint = MysekaiSecretShopUtility.HasBlueprint(blueprintId);
					BlueprintShopItemLotteryType = userMysekaiBlueprintShopItem.BlueprintShopItemLotteryType;
					return;
				}
				paramName = "mysekaiBlueprintShop";
			}
			else
			{
				paramName = "userMysekaiBlueprintShopItem";
			}
			throw new global::System.ArgumentNullException(paramName);
		}
	}
}
