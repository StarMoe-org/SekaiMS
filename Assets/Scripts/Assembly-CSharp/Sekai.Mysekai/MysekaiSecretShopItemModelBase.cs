namespace Sekai.Mysekai
{
	public abstract class MysekaiSecretShopItemModelBase
	{
		public abstract string ShopItemName { get; }

		public abstract int ConsumeJewelQuantity { get; }

		public abstract bool IsAvailable { get; }
	}
}
