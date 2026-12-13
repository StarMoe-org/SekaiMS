using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiSecretShopPurchaseConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _consumedJewelQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _currentTotalJewelQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _currentPaidJewelQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _notEnoughJewelText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _toJewelShopButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _specifiedCommercialTransactionLawArticleButton;

		private SecretShopPurchaseConfirmViewModel _viewModel;

		public void Setup(SecretShopPurchaseConfirmViewModel viewModel)
		{
			_viewModel = viewModel;
			_toJewelShopButton.RemoveAllAndAddListener(ToJewelShop);
			_specifiedCommercialTransactionLawArticleButton.RemoveAllAndAddListener(ShowSpecifiedCommercialTransactionLawArticleDialog);
			RefreshView();
		}

		private void RefreshView()
		{
			SecretShopPurchaseConfirmViewModel viewModel = _viewModel;
			messageBodyTextMesh.SetText(viewModel.ConfirmMessage);
			int consumedJewelQuantity = _viewModel.ConsumedJewelQuantity;
			_consumedJewelQuantityText.SetText(consumedJewelQuantity.ToString());
			int currentTotalJewelQuantity = _viewModel.CurrentTotalJewelQuantity;
			_currentTotalJewelQuantityText.SetText(currentTotalJewelQuantity.ToString());
			int currentPaidJewelQuantity = _viewModel.CurrentPaidJewelQuantity;
			_currentPaidJewelQuantityText.SetText(currentPaidJewelQuantity.ToString());
			SecretShopPurchaseConfirmViewModel viewModel2 = _viewModel;
			global::Sekai.UI.CustomTextMesh currentTotalJewelQuantityText = _currentTotalJewelQuantityText;
			bool isEnoughCost = viewModel2.IsEnoughCost;
			global::UnityEngine.Color fONT_COLOR_BLACK = global::Sekai.ColorUtility.FONT_COLOR_BLACK;
			global::UnityEngine.Color fONT_COLOR_PINK = global::Sekai.ColorUtility.FONT_COLOR_PINK2;
			currentTotalJewelQuantityText.color = ((!isEnoughCost) ? fONT_COLOR_PINK : fONT_COLOR_BLACK);
			SecretShopPurchaseConfirmViewModel viewModel3 = _viewModel;
			_notEnoughJewelText.SetActive(!viewModel3.IsEnoughCost);
			SecretShopPurchaseConfirmViewModel viewModel4 = _viewModel;
			positiveButton.SetActive(viewModel4.IsEnoughCost);
			SecretShopPurchaseConfirmViewModel viewModel5 = _viewModel;
			_toJewelShopButton.SetActive(!viewModel5.IsEnoughCost);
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
