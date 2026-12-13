using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureShortenDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _confirmShortenText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _remainingTimeToCompleteConvertText;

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

		private MysekaiConvertFurnitureSlotModel _slotModel;

		public void Setup(MysekaiConvertFurnitureSlotModel slotModel)
		{
			_slotModel = slotModel;
			_toJewelShopButton.RemoveAllAndAddListener(ToJewelShop);
			RefreshView();
			_specifiedCommercialTransactionLawArticleButton.RemoveAllAndAddListener(ShowSpecifiedCommercialTransactionLawArticleDialog);
		}

		private void RefreshView()
		{
			string value = string.Format(global::Sekai.WordingManager.Get("MSG_CONVERT_SLOT_SHORTEN_CONFIRM"), _slotModel.ConsumedJewelQuantityForShorten.ToString(), _slotModel.ConvertItemModel.ObtainedItemName);
			_confirmShortenText.SetText(value);
			MysekaiConvertFurnitureSlotModel slotModel = _slotModel;
			_remainingTimeToCompleteConvertText.SetText(slotModel.RemainingTimeToCompleteConvert.ToTimeString());
			int consumedJewelQuantityForShorten = _slotModel.ConsumedJewelQuantityForShorten;
			_consumedJewelQuantityText.SetText(consumedJewelQuantityForShorten.ToString());
			int currentTotalJewel = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentTotalJewel;
			_currentTotalJewelQuantityText.SetText(currentTotalJewel.ToString());
			int currentPaidJewel = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentPaidJewel;
			_currentPaidJewelQuantityText.SetText(currentPaidJewel.ToString());
			global::Sekai.UI.CustomTextMesh currentTotalJewelQuantityText = _currentTotalJewelQuantityText;
			global::UnityEngine.Color fONT_COLOR_BLACK = global::Sekai.ColorUtility.FONT_COLOR_BLACK;
			global::UnityEngine.Color fONT_COLOR_PINK = global::Sekai.ColorUtility.FONT_COLOR_PINK2;
			currentTotalJewelQuantityText.color = ((consumedJewelQuantityForShorten > currentTotalJewel) ? fONT_COLOR_PINK : fONT_COLOR_BLACK);
			_notEnoughJewelText.SetActive(consumedJewelQuantityForShorten > currentTotalJewel);
			positiveButton.SetActive(consumedJewelQuantityForShorten <= currentTotalJewel);
			_toJewelShopButton.SetActive(consumedJewelQuantityForShorten > currentTotalJewel);
		}

		private void Refresh()
		{
			_slotModel.UpdateSlot();
			RefreshView();
		}

		protected override void Update()
		{
			base.Update();
			Refresh();
		}

		private void ToJewelShop()
		{
			Close();
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
		}

		private void ShowSpecifiedCommercialTransactionLawArticleDialog()
		{
			
		}
	}
}
