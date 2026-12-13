using CP;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiSecretShopResourcePurchaseConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _ownedCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost _selectCost;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _consumedJewelQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _currentTotalJewelQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _currentPaidJewelQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _notEnoughJewelText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _possessionLimitText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _toJewelShopButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _specifiedCommercialTransactionLawArticleButton;

		private SecretShopPurchaseConfirmViewModel _viewModel;

		public void Setup(SecretShopPurchaseConfirmViewModel viewModel)
		{
			if (viewModel != null)
			{
				if (!viewModel.IsResourceItem)
				{
					global::CP.LogUtility.LogError("指定陳列商品用のViewModelではないため購入確認ダイアログを表示できません.");
					Close();
					return;
				}
				_viewModel = viewModel;
				CreateThumbnail(viewModel.ThumbnailDetail);
				_itemNameText.SetText(viewModel.ResourceItemName);
				int currentOwnedCount = viewModel.CurrentOwnedCount;
				_ownedCountText.SetText(currentOwnedCount.ToString());
				int currentTotalJewelQuantity = viewModel.CurrentTotalJewelQuantity;
				_currentTotalJewelQuantityText.SetText(currentTotalJewelQuantity.ToString());
				int currentPaidJewelQuantity = viewModel.CurrentPaidJewelQuantity;
				_currentPaidJewelQuantityText.SetText(currentPaidJewelQuantity.ToString());
				_toJewelShopButton.RemoveAllAndAddListener(ToJewelShop);
				_specifiedCommercialTransactionLawArticleButton.RemoveAllAndAddListener(ShowSpecifiedCommercialTransactionLawArticleDialog);
				int maxNum;
				if (viewModel.IsBlockedByMaterialPossessionLimit)
				{
					maxNum = 1;
				}
				else
				{
					int maxPurchasableCount = viewModel.MaxPurchasableCount;
					maxNum = ((maxPurchasableCount <= 1) ? 1 : maxPurchasableCount);
				}
				global::Sekai.UI.UIPartsSelectCost.ViewData data = new global::Sekai.UI.UIPartsSelectCost.ViewData(viewModel.SelectedCount, 1, maxNum, OnCountChanged);
				_selectCost.Setup(data);
				_selectCost.SetSliderPositionOneValueMax();
				_selectCost.DisableSliderSE();
				RefreshView();
			}
			else
			{
				global::CP.LogUtility.LogError("指定陳列商品用のViewModelではないため購入確認ダイアログを表示できません.");
				Close();
			}
		}

		protected override void OnFinishOpenAnimationCallback()
		{
			base.OnFinishOpenAnimationCallback();
			_selectCost.ApplySliderSESetting();
		}

		private void CreateThumbnail(global::Sekai.ResourceBoxDetail detail)
		{
			global::Sekai.UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(new global::Sekai.UserResource(detail), _thumbnailRoot.transform);
			global::Sekai.UIPartsItemThumbnail uIPartsItemThumbnail = ((uIPartsThumbnail is null) ? null : (uIPartsThumbnail as global::Sekai.UIPartsItemThumbnail));
			if (!(uIPartsItemThumbnail == null))
			{
				uIPartsItemThumbnail.Stretch();
				uIPartsItemThumbnail.Interactable = true;
			}
		}

		private void RefreshView()
		{
			SecretShopPurchaseConfirmViewModel viewModel = _viewModel;
			messageBodyTextMesh.SetText(viewModel.PurchaseDescription);
			SecretShopPurchaseConfirmViewModel viewModel2 = _viewModel;
			_consumedJewelQuantityText.SetText(viewModel2.RequiredJewelQuantity.ToString());
			bool isEnoughCost = _viewModel.IsEnoughCost;
			SecretShopPurchaseConfirmViewModel viewModel3 = _viewModel;
			bool flag = !isEnoughCost && !viewModel3.IsBlockedByMaterialPossessionLimit;
			global::Sekai.UI.CustomTextMesh currentTotalJewelQuantityText = _currentTotalJewelQuantityText;
			bool isEnoughCost2 = viewModel3.IsEnoughCost;
			global::UnityEngine.Color fONT_COLOR_BLACK = global::Sekai.ColorUtility.FONT_COLOR_BLACK;
			global::UnityEngine.Color fONT_COLOR_PINK = global::Sekai.ColorUtility.FONT_COLOR_PINK2;
			currentTotalJewelQuantityText.color = ((!isEnoughCost2) ? fONT_COLOR_PINK : fONT_COLOR_BLACK);
			_notEnoughJewelText.SetActive(flag);
			SecretShopPurchaseConfirmViewModel viewModel4 = _viewModel;
			_possessionLimitText.SetActive(viewModel4.IsBlockedByMaterialPossessionLimit);
			positiveButton.SetActive((byte)(sbyte)((flag ? 1u : 0u) ^ 1u) != 0);
			SecretShopPurchaseConfirmViewModel viewModel5 = _viewModel;
			positiveButton.enabled = viewModel5.CanPurchase;
			_toJewelShopButton.SetActive(flag);
		}

		private void OnCountChanged(int count)
		{
			_viewModel.OnCountChanged(count);
			RefreshView();
		}

		private void ShowSpecifiedCommercialTransactionLawArticleDialog()
		{
			
		}

		protected override void OnClickOK()
		{
			_viewModel.InvokeOnPurchase();
			base.OnClickOK();
		}

		private void ToJewelShop()
		{
			_viewModel.InvokeToCrystalShop();
			Close();
		}

		public override void Close()
		{
			_viewModel?.Dispose();
			base.Close();
		}
	}
}
