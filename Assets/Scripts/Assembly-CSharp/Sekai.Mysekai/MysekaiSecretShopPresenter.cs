using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;

using Sekai.Extensions;
using Sekai.Mysekai.Service;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiSecretShopPresenter : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private MysekaiSecretShopView _mysekaiSecretShopView;

		private readonly MysekaiSecretShopModel _mysekaiSecretShopModel = new MysekaiSecretShopModel();

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public void Setup()
		{
			LoadAssetBundle();
			_mysekaiSecretShopView.Setup();
			_mysekaiSecretShopView.ShowListView();
			_mysekaiSecretShopView.HideItemDetailView();
		}

		private void LoadAssetBundle()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui/mysekai_secret_shop") != null)
			{
				return;
			}
			throw new global::System.ArgumentNullException("AssetBundle:mysekai/ui/mysekai_secret_shopのロードに失敗しました。");
		}

		public void RefreshItemListView()
		{
			_mysekaiSecretShopView.RefreshListView(_mysekaiSecretShopModel.CreateSecretShopListViewModel(OnSelectedShopItem, OnSelectedResourceShopItem));
		}

		public async global::Cysharp.Threading.Tasks.UniTask StartupProcessAsync()
		{
			global::Sekai.HeaderUtility.HideHeader(isAnim: false);
			await PlayStartUpAnimationAsync();
			if (MysekaiUtility.HasMysekaiColorfulPass())
			{
				await PlayConnectingAnimationAsync();
				global::Sekai.HeaderUtility.ShowHeader();
			}
			else
			{
				ShowNotHavePermissionToLogInDialog();
			}
		}

		private void ShowNotHavePermissionToLogInDialog()
		{
			MysekaiSecretShopNotHavePermissionToLogInDialog mysekaiSecretShopNotHavePermissionToLogInDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiSecretShopNotHavePermissionToLogInDialog>(global::Sekai.DialogType.MysekaiSecretShopNotHavePermissionToLogInDialog, ToCrystalShopMysekaiColorfulPass, ExitScreen, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Manual, allowCloseExternal: false);
			try
			{
				mysekaiSecretShopNotHavePermissionToLogInDialog.Setup();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				mysekaiSecretShopNotHavePermissionToLogInDialog.Close();
				ExitScreen();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayStartUpAnimationAsync()
		{
			await _mysekaiSecretShopView.PlayStartUpAnimationAsync();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayCloseAnimationAsync(global::System.Action callBack)
		{
			await _mysekaiSecretShopView.PlayCloseAnimationAsync();
			callBack?.Invoke();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayConnectingAnimationAsync()
		{
			await _mysekaiSecretShopView.PlayConnectingAnimationAsync();
		}

		private void SkipConnectingAnimation()
		{
			_mysekaiSecretShopView.SkipConnectingAnimation();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayResultAnimationAsync()
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			await _mysekaiSecretShopView.PlayResultAnimationAsync(cancellationTokenSource.Token);
		}

		private void OnSelectedShopItem(MysekaiBlueprintShopItemModel shopItemModel)
		{
			ChangeToItemDetailView(shopItemModel);
		}

		private void OnSelectedResourceShopItem(MysekaiSecretShopResourceItemModel shopItemModel)
		{
			ChangeToResourceItemDetailView(shopItemModel);
		}

		private void ChangeToListView()
		{
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
			_mysekaiSecretShopView.HideItemDetailView();
			_mysekaiSecretShopView.DisposePreviewInDetailView();
			_mysekaiSecretShopView.ShowListView();
		}

		private void ChangeToItemDetailView(MysekaiBlueprintShopItemModel shopItemModel)
		{
			MysekaiSecretShopModel mysekaiSecretShopModel = _mysekaiSecretShopModel;
			try
			{
				SecretShopItemDetailViewModel viewModel = mysekaiSecretShopModel.CreateSecretShopItemDetailViewModel(shopItemModel, PurchaseConfirmProcess);
				_mysekaiSecretShopView.RefreshItemDetailView(viewModel);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = (bool _) =>
			{
				ChangeToListView();
			};
			_mysekaiSecretShopView.HideListView();
			_mysekaiSecretShopView.ShowItemDetailView();
		}

		private void ChangeToResourceItemDetailView(MysekaiSecretShopResourceItemModel shopItemModel)
		{
			MysekaiSecretShopModel mysekaiSecretShopModel = _mysekaiSecretShopModel;
			try
			{
				SecretShopItemDetailViewModel viewModel = mysekaiSecretShopModel.CreateSecretShopItemDetailViewModel(shopItemModel, ResourcePurchaseConfirmProcess);
				_mysekaiSecretShopView.RefreshItemDetailView(viewModel);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = (bool _) =>
			{
				ChangeToListView();
			};
			_mysekaiSecretShopView.HideListView();
			_mysekaiSecretShopView.ShowItemDetailView();
		}

		private void PurchaseConfirmProcess(MysekaiBlueprintShopItemModel shopItemModel)
		{
			if (MysekaiUtility.HasMysekaiColorfulPass())
			{
				if (MysekaiSecretShopUtility.HasBlueprint(shopItemModel.BlueprintId))
				{
					ShowHasBlueprintConfirmDialog(shopItemModel);
				}
				else
				{
					ShowPurchaseConfirmDialog(shopItemModel);
				}
			}
			else
			{
				MysekaiSecretShopUtility.ShowNotPurchaseExpiredPassDialog(ExitScreen);
			}
		}

		private void ShowHasBlueprintConfirmDialog(MysekaiBlueprintShopItemModel shopItemModel)
		{
			MysekaiBlueprintShopItemModel mysekaiBlueprintShopItemModel = shopItemModel;
			SecretShopHasBlueprintConfirmViewModel viewModel = _mysekaiSecretShopModel.CreateSecretShopHasBlueprintConfirmViewModel(mysekaiBlueprintShopItemModel.BlueprintId);
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiSecretShopHasBlueprintConfirmDialog>(global::Sekai.DialogType.MysekaiSecretShopHasBlueprintConfirmDialog, () =>
			{
				ShowPurchaseConfirmDialog(shopItemModel);
			}, null).Setup(viewModel);
		}

		private void ShowPurchaseConfirmDialog(MysekaiBlueprintShopItemModel shopItemModel)
		{
			if (MysekaiUtility.HasMysekaiColorfulPass())
			{
				MysekaiSecretShopModel mysekaiSecretShopModel = _mysekaiSecretShopModel;
				try
				{
					SecretShopPurchaseConfirmViewModel viewModel = mysekaiSecretShopModel.CreateSecretShopPurchaseConfirmViewModel(shopItemModel, OnPurchase, ToCrystalShop);
					global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiSecretShopPurchaseConfirmDialog>(global::Sekai.DialogType.MysekaiSecretShopPurchaseConfirmDialog, null, null).Setup(viewModel);
					return;
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					return;
				}
			}
			MysekaiSecretShopUtility.ShowNotPurchaseExpiredPassDialog(ExitScreen);
		}

		private bool CheckColorfulPassOrShowExpiredDialog()
		{
			bool flag = MysekaiUtility.HasMysekaiColorfulPass();
			if (!flag)
			{
				MysekaiSecretShopUtility.ShowNotPurchaseExpiredPassDialog(ExitScreen);
			}
			return flag;
		}

		private void ResourcePurchaseConfirmProcess(MysekaiSecretShopResourceItemModel shopItemModel)
		{
			if (CheckColorfulPassOrShowExpiredDialog())
			{
				ShowResourcePurchaseConfirmDialog(shopItemModel);
			}
		}

		private void ShowResourcePurchaseConfirmDialog(MysekaiSecretShopResourceItemModel shopItemModel)
		{
			MysekaiSecretShopModel mysekaiSecretShopModel = _mysekaiSecretShopModel;
			try
			{
				SecretShopPurchaseConfirmViewModel viewModel = mysekaiSecretShopModel.CreateSecretShopPurchaseConfirmViewModel(shopItemModel, OnPurchaseResourceItem, ToCrystalShop);
				global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiSecretShopResourcePurchaseConfirmDialog>(global::Sekai.DialogType.MysekaiSecretShopResourcePurchaseConfirmDialog, null, null).Setup(viewModel);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnPurchase(MysekaiBlueprintShopItemModel shopItemModel)
		{
			if (MysekaiUtility.HasMysekaiColorfulPass())
			{
				PurchaseProcessAsync(shopItemModel).Forget();
			}
			else
			{
				MysekaiSecretShopUtility.ShowNotPurchaseExpiredPassDialog(ExitScreen);
			}
		}

		private void OnPurchaseResourceItem(MysekaiSecretShopResourceItemModel shopItemModel, int count)
		{
			if (CheckColorfulPassOrShowExpiredDialog())
			{
				PurchaseResourceProcessAsync(shopItemModel, count).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PurchaseProcessAsync(MysekaiBlueprintShopItemModel shopItemModel)
		{
			MysekaiGetResourceSubWindowDialog getResourceSubWindowDialog = null;
			global::System.Threading.CancellationTokenSource purchaseCancellationTokenSource = null;
			try
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
				purchaseCancellationTokenSource = _cancellationTokenSource;
				global::Sekai.UserResource obtainedResource = await new global::Sekai.Mysekai.Service.MysekaiBlueprintShopBlueprintAPIService().ExecuteAsync(shopItemModel.BlueprintId);
				SecretShopResultViewModel viewModel = _mysekaiSecretShopModel.CreateSecretShopResultViewModel(shopItemModel);
				global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
				await _mysekaiSecretShopView.RefreshResultViewAsync(viewModel, cancellationTokenSource.Token);
				_mysekaiSecretShopView.DisposePreviewInDetailView();
				await PlayResultAnimationAsync();
				getResourceSubWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiGetResourceSubWindowDialog>(null, OnClosedGetResourceDialog, allowCloseExternal: true, global::Sekai.DialogType.MysekaiGetResourceSubWindowDialog);
				await getResourceSubWindowDialog.Setup(obtainedResource);
			}
			catch (global::System.Exception ex)
			{
				bool flag = ex is global::System.OperationCanceledException;
				if (!flag)
				{
				}
				if (flag)
				{
					if (getResourceSubWindowDialog != null)
					{
						getResourceSubWindowDialog.Close();
					}
					return;
				}
				global::CP.LogUtility.LogException(ex);
				if (getResourceSubWindowDialog != null)
				{
					getResourceSubWindowDialog.Close();
				}
			}
			finally
			{
				if (purchaseCancellationTokenSource == _cancellationTokenSource)
				{
					global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PurchaseResourceProcessAsync(MysekaiSecretShopResourceItemModel shopItemModel, int count)
		{
			global::System.Threading.CancellationTokenSource purchaseCancellationTokenSource = null;
			try
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
				purchaseCancellationTokenSource = _cancellationTokenSource;
				global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedResources = await new global::Sekai.Mysekai.Service.MysekaiShopExchangeAPIService().ExecuteAsync(shopItemModel.MysekaiShopId, count);
				SecretShopResultViewModel viewModel = _mysekaiSecretShopModel.CreateSecretShopResultViewModel(shopItemModel);
				global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
				await _mysekaiSecretShopView.RefreshResultViewAsync(viewModel, cancellationTokenSource.Token);
				_mysekaiSecretShopView.DisposePreviewInDetailView();
				await PlayResultAnimationAsync();
				global::System.Collections.Generic.List<global::Sekai.UserResource> list = obtainedResources;
				if (list != null && list.Count > 0)
				{
					global::Sekai.ChainDialogPlayer chainDialogPlayer = global::Sekai.ScreenManager.Instance.CreateChainDialogPlayer();
					foreach (global::Sekai.UserResource item in obtainedResources)
					{
						chainDialogPlayer.ChainSubWindowDialog<MysekaiGetResourceSubWindowDialog>(null, null, allowCloseExternal: true, global::Sekai.DialogType.MysekaiGetResourceSubWindowDialog).Setup(item).Forget();
					}
					chainDialogPlayer.Play(null, OnClosedGetResourceDialog);
				}
				else
				{
					OnClosedGetResourceDialog();
				}
			}
			catch (global::System.Exception ex)
			{
				bool flag = ex is global::System.OperationCanceledException;
				if (!flag)
				{
				}
				if (!flag)
				{
					global::CP.LogUtility.LogException(ex);
				}
			}
			finally
			{
				if (purchaseCancellationTokenSource == _cancellationTokenSource)
				{
					global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
				}
			}
		}

		private void OnClosedGetResourceDialog()
		{
			_mysekaiSecretShopView.SkipConnectingAnimation();
			RefreshItemListView();
			ChangeToListView();
		}

		private void ToCrystalShop()
		{
			
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
		}

		private void ToCrystalShopMysekaiColorfulPass()
		{
			
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
		}

		private void ExitScreen()
		{
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
			global::Sekai.ScreenManager.Instance.BackUIScreen();
		}

		private void DisposeAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("mysekai/ui/mysekai_secret_shop");
		}

		public void Dispose()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			DisposeAssetBundle();
			_mysekaiSecretShopView.Dispose();
			_mysekaiSecretShopModel.Dispose();
		}
	}
}
