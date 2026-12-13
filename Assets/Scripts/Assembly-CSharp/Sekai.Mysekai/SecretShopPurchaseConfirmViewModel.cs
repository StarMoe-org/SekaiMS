using System;
using CP;

namespace Sekai.Mysekai
{
	public sealed class SecretShopPurchaseConfirmViewModel : global::System.IDisposable
	{
		public readonly string ConfirmMessage;

		public readonly int ConsumedJewelQuantity;

		public readonly int CurrentTotalJewelQuantity;

		public readonly int CurrentPaidJewelQuantity;

		public readonly bool IsResourceItem;

		public readonly string ResourceItemName;

		public readonly global::Sekai.ResourceBoxDetail ThumbnailDetail;

		public readonly int CurrentOwnedCount;

		public readonly int MaxPurchasableCount;

		public bool IsBlockedByMaterialPossessionLimit;

		private readonly MysekaiBlueprintShopItemModel _shopItemModel;

		private readonly MysekaiSecretShopResourceItemModel _resourceItemModel;

		private global::System.Action<global::Sekai.Mysekai.MysekaiBlueprintShopItemModel> _onPurchase;

		private global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel, int> _onPurchaseResourceItem;

		private global::System.Action _toCrystalShop;

		public int SelectedCount { get; private set; } = 1;

		public int RequiredJewelQuantity
		{
			get
			{
				bool isResourceItem = IsResourceItem;
				int num = ConsumedJewelQuantity;
				if (isResourceItem)
				{
					num = SelectedCount * num;
				}
				return num;
			}
		}

		public bool IsEnoughCost
		{
			get
			{
				if (IsResourceItem)
				{
					return _resourceItemModel.CanAfford(SelectedCount);
				}
				return ConsumedJewelQuantity <= CurrentTotalJewelQuantity;
			}
		}

		public bool CanPurchase
		{
			get
			{
				if (IsEnoughCost)
				{
					if (IsBlockedByMaterialPossessionLimit)
					{
						return false;
					}
					if (IsResourceItem)
					{
						return MaxPurchasableCount > 0;
					}
					return true;
				}
				return false;
			}
		}

		public string PurchaseDescription
		{
			get
			{
				string format = global::Sekai.WordingManager.Get("FORMAT_SECRET_SHOP_RESOURCE_PURCHASE_CONFIRM");
				bool isResourceItem = IsResourceItem;
				int num = ConsumedJewelQuantity;
				if (isResourceItem)
				{
					num = SelectedCount * num;
				}
				return string.Format(format, num, ResourceItemName);
			}
		}

		public SecretShopPurchaseConfirmViewModel(MysekaiBlueprintShopItemModel blueprintShopItemModel, global::System.Action<global::Sekai.Mysekai.MysekaiBlueprintShopItemModel> onPurchase, global::System.Action toCrystalShop)
		{
			if (blueprintShopItemModel != null)
			{
				ConfirmMessage = string.Format(global::Sekai.WordingManager.Get("FORMAT_SECRET_SHOP_PURCHASE_CONFIRM"), blueprintShopItemModel.ConsumeJewelQuantity, blueprintShopItemModel.BlueprintName);
				ConsumedJewelQuantity = blueprintShopItemModel.ConsumeJewelQuantity;
				CurrentTotalJewelQuantity = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentTotalJewel;
				CurrentPaidJewelQuantity = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentPaidJewel;
				_shopItemModel = blueprintShopItemModel;
				_onPurchase = onPurchase;
				_toCrystalShop = toCrystalShop;
				return;
			}
			throw new global::System.ArgumentNullException("blueprintShopItemModel");
		}

		public SecretShopPurchaseConfirmViewModel(MysekaiSecretShopResourceItemModel resourceItemModel, global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel, int> onPurchase, global::System.Action toCrystalShop)
		{
			if (resourceItemModel != null)
			{
				IsResourceItem = true;
				ThumbnailDetail = resourceItemModel.RepresentativeDetail;
				ResourceItemName = resourceItemModel.ShopItemName;
				CurrentOwnedCount = MysekaiSecretShopUtility.GetOwnedResourceItemCount(ThumbnailDetail);
				ConsumedJewelQuantity = resourceItemModel.ConsumeJewelQuantity;
				CurrentTotalJewelQuantity = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentTotalJewel;
				CurrentPaidJewelQuantity = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentPaidJewel;
				int num = CalculateMaterialCapacityLimitedCount(resourceItemModel);
				MaxPurchasableCount = global::System.Math.Min(CalculateCostLimitedCount(resourceItemModel, CurrentTotalJewelQuantity), num);
				int materialQuantityPerExchange = resourceItemModel.MaterialQuantityPerExchange;
				IsBlockedByMaterialPossessionLimit = num < 1 && materialQuantityPerExchange > 0;
				_resourceItemModel = resourceItemModel;
				_onPurchaseResourceItem = onPurchase;
				_toCrystalShop = toCrystalShop;
				return;
			}
			throw new global::System.ArgumentNullException("resourceItemModel");
		}

		private static int CalculateCostLimitedCount(MysekaiSecretShopResourceItemModel resourceItemModel, int currentTotalJewelQuantity)
		{
			int remainingExchangeCount;
			int val;
			if (resourceItemModel.ConsumeJewelQuantity > 0)
			{
				int consumeJewelQuantity = resourceItemModel.ConsumeJewelQuantity;
				if (resourceItemModel.IsUnlimited)
				{
					int num = currentTotalJewelQuantity;
					int num2 = consumeJewelQuantity;
					int num3 = num;
					return num2 switch
					{
						0 => 0, 
						-1 => -num3, 
						_ => num3 / num2, 
					};
				}
				remainingExchangeCount = resourceItemModel.RemainingExchangeCount;
				int num4 = currentTotalJewelQuantity;
				int num5 = consumeJewelQuantity;
				int num6 = num4;
				val = num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				};
			}
			else
			{
				if (resourceItemModel.IsUnlimited)
				{
					return 1;
				}
				remainingExchangeCount = resourceItemModel.RemainingExchangeCount;
				val = 1;
			}
			return global::System.Math.Min(remainingExchangeCount, val);
		}

		private static int CalculateMaterialCapacityLimitedCount(MysekaiSecretShopResourceItemModel resourceItemModel)
		{
			if (resourceItemModel.MaterialQuantityPerExchange >= 1)
			{
				int remainingMaterialCapacity = MysekaiUserDataUtility.GetRemainingMaterialCapacity();
				int materialQuantityPerExchange = resourceItemModel.MaterialQuantityPerExchange;
				int num = remainingMaterialCapacity;
				int num2 = materialQuantityPerExchange;
				int num3 = num;
				return num2 switch
				{
					0 => 0, 
					-1 => -num3, 
					_ => num3 / num2, 
				};
			}
			return int.MaxValue;
		}

		public void OnCountChanged(int count)
		{
			SelectedCount = global::System.Math.Max(1, global::System.Math.Min(count, MaxPurchasableCount));
		}

		public void InvokeOnPurchase()
		{
			if (IsResourceItem)
			{
				global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel, int> onPurchaseResourceItem = _onPurchaseResourceItem;
				if (onPurchaseResourceItem != null)
				{
					onPurchaseResourceItem(arg2: SelectedCount, arg1: _resourceItemModel);
				}
			}
			else
			{
				_onPurchase?.Invoke(_shopItemModel);
			}
		}

		public void InvokeToCrystalShop()
		{
			_toCrystalShop?.Invoke();
		}

		public void Dispose()
		{
			_onPurchase = null;
			_onPurchaseResourceItem = null;
			_toCrystalShop = null;
		}
	}
}
