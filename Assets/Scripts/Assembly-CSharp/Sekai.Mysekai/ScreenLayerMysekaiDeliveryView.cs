using System;
using System.Collections.Generic;
using Sekai.Mysekai.ActionButton;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiDeliveryView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private MysekaiMenuUIContent _menuUIContent;

		[global::UnityEngine.SerializeField]
		internal MysekaiDeliveryGaugeContents _deliveryGaugeContents;

		[global::UnityEngine.SerializeField]
		private MysekaiDeliveryCharacterCellGroup _characterCellGroup;

		[global::UnityEngine.SerializeField]
		private DeliveryActionButton _deliveryActionButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ActionButton.MysekaiActionButtonBase _informationButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ActionButton.MysekaiDashActionButton _dashButton;

		public void Setup()
		{
			SetupCommonUIContent();
			SetupButtons();
			MysekaiUtility.ShowMysekaiMultiplayUI();
		}

		public void Dispose()
		{
			_deliveryActionButton.Dispose();
			_characterCellGroup.Dispose();
			_deliveryGaugeContents.Dispose();
		}

		public void SetupCellGroup(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell.ViewData> cellViewDataList)
		{
			_characterCellGroup.Setup(cellViewDataList);
		}

		public void UpdateCellGroup(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell.ViewData> cellViewDataList)
		{
			_characterCellGroup.UpdateView(cellViewDataList);
		}

		public void SetupDeliveryGaugeContents(float currentGaugeFill, int remainingCount, int memberBonus)
		{
			_deliveryGaugeContents.Setup(currentGaugeFill, remainingCount, memberBonus);
		}

		public void SetActiveDeliveryContents(bool isActive)
		{
			_deliveryActionButton.gameObject.SetActive(isActive);
			_characterCellGroup.SetActive(isActive);
			_deliveryGaugeContents.SetActive(isActive);
		}

		public void SetActiveInformationButton(bool isActive)
		{
			_informationButton.ShowObject(isActive);
		}

		public void SetEnabledCharacterCellGroup(bool isEnabled)
		{
			_characterCellGroup.SetEnabled(isEnabled);
		}

		private void ShowDashButton()
		{
			_dashButton.ShowWithAnimation();
		}

		private void HideDashButton()
		{
			_dashButton.HideWithAnimation();
		}

		public void UpdateDeliveryGauge(float currentGaugeFill, int beforeRequirePoint, int afterRequirePoint, int beforeDeliveryPoint, int afterDeliveryPoint, float animationTime)
		{
			_deliveryGaugeContents.UpdateFill(currentGaugeFill, animationTime);
			_deliveryGaugeContents.UpdateRemainingPoint(beforeRequirePoint, afterRequirePoint, animationTime);
			_deliveryGaugeContents.UpdateAddedDeliveryPoint(beforeDeliveryPoint, afterDeliveryPoint, animationTime);
		}

		public void HideAddDeliveryText()
		{
			_deliveryGaugeContents.HideAddDeliveryText();
		}

		public void RegisterDeliveryStartAction(global::System.Action onTapStart)
		{
			_deliveryActionButton.RegisterDeliveryStartAction(onTapStart);
		}

		public void RegisterDeliveryEndAction(global::System.Action onTapEnd)
		{
			_deliveryActionButton.RegisterDeliveryEndAction(onTapEnd);
		}

		public void RemoveAllAndAddInformationListener(global::System.Action action)
		{
			_informationButton.RemoveAllAndAddListener(action);
		}

		public void RegisterCharacterChangeAction(global::System.Action<int> action)
		{
			_characterCellGroup.RegisterCharacterChangeAction(action);
		}

		public void UpdateEnableButtons(DeliveryActionStateType state, MysekaiBirthdayDeliveryViewData selectedData)
		{
			_characterCellGroup.SetEnabled(state == DeliveryActionStateType.Idle);
			_menuUIContent.EnableMenuButton(state == DeliveryActionStateType.Idle);
			_menuUIContent.EnableSiteMap(state == DeliveryActionStateType.Idle);
			bool canDelivery = selectedData.CanDelivery;
			_deliveryActionButton.enabled = canDelivery && (uint)state < 2u;
			EnableInformationButton(state == DeliveryActionStateType.Idle);
		}

		public void EnableMenuButton(bool isEnable)
		{
			_menuUIContent.EnableMenuButton(isEnable);
		}

		public void EnableSiteMap(bool isEnable)
		{
			_menuUIContent.EnableSiteMap(isEnable);
		}

		public void EnableDeliveryButton(bool isEnable)
		{
			_deliveryActionButton.enabled = isEnable;
		}

		public void EnableInformationButton(bool isEnable)
		{
			_informationButton.Button.enabled = isEnable;
		}

		private void SetupCommonUIContent()
		{
			MysekaiMenuUIContent.ContentData contentData = new MysekaiMenuUIContent.ContentData(null, showsSiteMapButton: true);
			_menuUIContent.Setup(contentData);
		}

		private void SetupButtons()
		{
			_dashButton.Setup(null, null);
			_deliveryActionButton.Setup();
			_informationButton.Setup(null, null);
			_dashButton.ShowWithAnimation();
		}

		private void UnregisterAllButtonsAction()
		{
			_deliveryActionButton.Dispose();
		}
	}
}
