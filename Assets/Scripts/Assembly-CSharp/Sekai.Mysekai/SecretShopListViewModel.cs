using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class SecretShopListViewModel : global::System.IDisposable
	{
		public readonly global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SecretShopListItemViewModel> ListItemViewModels;

		public readonly global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SecretShopListItemViewModel> MaterialListItemViewModels;

		public readonly global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SecretShopListItemViewModel> ToolListItemViewModels;

		public SecretShopListViewModel(global::System.Action<global::Sekai.Mysekai.MysekaiBlueprintShopItemModel> onSelected, global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel> onSelectedResourceItem = null)
		{
			global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopItemModelBase> onSelected2 = (MysekaiSecretShopItemModelBase shopItemModel) =>
			{
				if (shopItemModel != null)
				{
					if (!(shopItemModel is MysekaiBlueprintShopItemModel))
					{
						if (shopItemModel is MysekaiSecretShopResourceItemModel)
						{
							onSelectedResourceItem?.Invoke((MysekaiSecretShopResourceItemModel)shopItemModel);
						}
					}
					else
					{
						onSelected?.Invoke((MysekaiBlueprintShopItemModel)shopItemModel);
					}
				}
			};
			ListItemViewModels = CreateSecretShopItemModels(onSelected2);
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel> source = CreateResourceItemModels();
			MaterialListItemViewModels = CreateResourceListItemViewModels(source.Where((MysekaiSecretShopResourceItemModel x) => !x.IsToolCategory), onSelected2);
			ToolListItemViewModels = CreateResourceListItemViewModels(source.Where((MysekaiSecretShopResourceItemModel x) => x.IsToolCategory), onSelected2);
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SecretShopListItemViewModel> CreateResourceListItemViewModels(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel> resourceItemModels, global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopItemModelBase> onSelected)
		{
			try
			{
				return resourceItemModels.Select((MysekaiSecretShopResourceItemModel x) => new SecretShopListItemViewModel(x, onSelected)).ToArray();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return (SecretShopListItemViewModel[])global::System.Linq.Enumerable.Empty<SecretShopListItemViewModel>();
			}
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SecretShopListItemViewModel> CreateSecretShopItemModels(global::System.Action<global::Sekai.Mysekai.MysekaiSecretShopItemModelBase> onSelected)
		{
			DisposeListItemViewModelsIfNeeded();
			try
			{
				return from x in CreateBlueprintShopItemModels()
					select new SecretShopListItemViewModel(x, onSelected);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return (SecretShopListItemViewModel[])global::System.Linq.Enumerable.Empty<SecretShopListItemViewModel>();
			}
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiBlueprintShopItemModel> CreateBlueprintShopItemModels()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiBlueprintShopItems?.Select(CreateBlueprintShopItemModel).OrderBy((MysekaiBlueprintShopItemModel x) => x.IsBought).ThenBy((MysekaiBlueprintShopItemModel x) => x.BlueprintShopItemLotteryType == global::Sekai.MysekaiBlueprintShopItemLotteryType.weekly)
				.ThenBy((MysekaiBlueprintShopItemModel x) => x.Seq);
		}

		private MysekaiBlueprintShopItemModel CreateBlueprintShopItemModel(global::Sekai.ApiData.UserMysekaiBlueprintShopItem userMysekaiBlueprintShopItem)
		{
			return new MysekaiBlueprintShopItemModel(userMysekaiBlueprintShopItem);
		}

		private global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiSecretShopResourceItemModel> CreateResourceItemModels()
		{
			try
			{
				global::Sekai.ApiData.MasterMysekaiShop[] masterMysekaiShops = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiShops();
				if (masterMysekaiShops != null)
				{
					return (from x in masterMysekaiShops
						where MysekaiSecretShopUtility.IsValidResourceItem(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("mysekai_shop", x.resourceBoxId))
						select new MysekaiSecretShopResourceItemModel(x) into x
						orderby !x.IsAvailable, x.Seq
						select x).ToArray();
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			return global::System.Array.Empty<MysekaiSecretShopResourceItemModel>();
		}

		internal void DisposeListItemViewModelsIfNeeded()
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SecretShopListItemViewModel> listItemViewModels = ListItemViewModels;
			if (listItemViewModels == null)
			{
				return;
			}
			foreach (SecretShopListItemViewModel item in listItemViewModels)
			{
				item?.Dispose();
			}
		}

		internal void DisposeResourceListItemViewModelsIfNeeded()
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SecretShopListItemViewModel> materialListItemViewModels = MaterialListItemViewModels;
			if (materialListItemViewModels != null)
			{
				foreach (SecretShopListItemViewModel item in materialListItemViewModels)
				{
					item?.Dispose();
				}
			}
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SecretShopListItemViewModel> toolListItemViewModels = ToolListItemViewModels;
			if (toolListItemViewModels == null)
			{
				return;
			}
			foreach (SecretShopListItemViewModel item2 in toolListItemViewModels)
			{
				item2?.Dispose();
			}
		}

		public void Dispose()
		{
			DisposeListItemViewModelsIfNeeded();
			DisposeResourceListItemViewModelsIfNeeded();
		}
	}
}
