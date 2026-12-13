using System;

namespace Sekai.Mysekai
{
	public sealed class MysekaiSecretShopModel : global::System.IDisposable
	{
		private SecretShopListViewModel _listViewModel;

		public SecretShopListViewModel CreateSecretShopListViewModel(global::System.Action<global::Sekai.Mysekai.MysekaiBlueprintShopItemModel> onSelected, global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel> onSelectedResourceItem = null)
		{
			SecretShopListViewModel listViewModel = _listViewModel;
			if (listViewModel != null)
			{
				listViewModel.DisposeListItemViewModelsIfNeeded();
				listViewModel.DisposeResourceListItemViewModelsIfNeeded();
			}
			_listViewModel = new SecretShopListViewModel(onSelected, onSelectedResourceItem);
			return _listViewModel;
		}

		public SecretShopItemDetailViewModel CreateSecretShopItemDetailViewModel(MysekaiBlueprintShopItemModel shopItemModel, global::System.Action<global::Sekai.Mysekai.MysekaiBlueprintShopItemModel> onPurchase)
		{
			return new SecretShopItemDetailViewModel(shopItemModel, onPurchase);
		}

		public SecretShopItemDetailViewModel CreateSecretShopItemDetailViewModel(MysekaiSecretShopResourceItemModel shopItemModel, global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel> onPurchase)
		{
			return new SecretShopItemDetailViewModel(shopItemModel, onPurchase);
		}

		public SecretShopResultViewModel CreateSecretShopResultViewModel(MysekaiBlueprintShopItemModel shopItemModel)
		{
			return new SecretShopResultViewModel(shopItemModel);
		}

		public SecretShopResultViewModel CreateSecretShopResultViewModel(MysekaiSecretShopResourceItemModel shopItemModel)
		{
			return new SecretShopResultViewModel(shopItemModel);
		}

		public SecretShopHasBlueprintConfirmViewModel CreateSecretShopHasBlueprintConfirmViewModel(int blueprintId)
		{
			return new SecretShopHasBlueprintConfirmViewModel(blueprintId);
		}

		public SecretShopPurchaseConfirmViewModel CreateSecretShopPurchaseConfirmViewModel(MysekaiBlueprintShopItemModel shopItemModel, global::System.Action<global::Sekai.Mysekai.MysekaiBlueprintShopItemModel> onPurchase, global::System.Action toCrystalShop)
		{
			return new SecretShopPurchaseConfirmViewModel(shopItemModel, onPurchase, toCrystalShop);
		}

		public SecretShopPurchaseConfirmViewModel CreateSecretShopPurchaseConfirmViewModel(MysekaiSecretShopResourceItemModel shopItemModel, global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel, int> onPurchase, global::System.Action toCrystalShop)
		{
			return new SecretShopPurchaseConfirmViewModel(shopItemModel, onPurchase, toCrystalShop);
		}

		public void Dispose()
		{
			SecretShopListViewModel listViewModel = _listViewModel;
			if (listViewModel != null)
			{
				listViewModel.DisposeListItemViewModelsIfNeeded();
				listViewModel.DisposeResourceListItemViewModelsIfNeeded();
			}
		}
	}
}
