using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFixtureSlotCellButtonView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string BUTTON_BG_FILE_NAME = "btn_trade_bg";

		private const string BUTTON_OFF_FILE_NAME = "btn_trade_off";

		private const string BUTTON_ON_FILE_NAME = "btn_trade_on";

		private const string BUTTON_EFFECT_FILE_NAME = "btn_trade_interact_1";

		private const string BUTTON_INTERACT_FILE_NAME = "btn_trade_interact_2";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _baseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _offImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _onImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _effectImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _interactImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _unReceiveableContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _receiveableContent;

		private global::System.Action _onSelected;

		public void Setup(MysekaiConvertFurnitureSlotModel slotModel, global::System.Action onSelected)
		{
			SetupImage();
			MysekaiConvertSlotState slotState = slotModel.SlotState;
			if ((uint)slotState <= 3u)
			{
				switch (slotState)
				{
				case MysekaiConvertSlotState.Complete:
					SetupInComplete();
					break;
				case MysekaiConvertSlotState.Processing:
					SetupInProcessing(slotModel.CurrentCompletedConvertCount > 0);
					break;
				case MysekaiConvertSlotState.Ready:
					SetupInReady();
					break;
				default:
					SetupInLocked();
					break;
				}
			}
			_onSelected = onSelected;
			_selectedButton.RemoveAllAndAddListener(OnSelected);
		}

		private void SetupImage()
		{
			_baseImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>("mysekai/ui/mysekai_convert_furniture", "btn_trade_bg");
			_offImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>("mysekai/ui/mysekai_convert_furniture", "btn_trade_off");
			_onImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>("mysekai/ui/mysekai_convert_furniture", "btn_trade_on");
			_effectImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>("mysekai/ui/mysekai_convert_furniture", "btn_trade_interact_1");
			_interactImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>("mysekai/ui/mysekai_convert_furniture", "btn_trade_interact_2");
		}

		public void Refresh(MysekaiConvertFurnitureSlotModel slotModel)
		{
			if (slotModel.SlotState == MysekaiConvertSlotState.Processing)
			{
				RefreshInProcessing(slotModel.CurrentCompletedConvertCount > 0);
			}
		}

		private void SetupInLocked()
		{
			_offImage.enabled = true;
			_onImage.enabled = false;
			_effectImage.enabled = false;
			_unReceiveableContent.SetActive(value: false);
			_receiveableContent.SetActive(value: false);
			_selectedButton.enabled = false;
		}

		private void SetupInReady()
		{
			_offImage.enabled = true;
			_onImage.enabled = false;
			_effectImage.enabled = false;
			_unReceiveableContent.SetActive(value: false);
			_receiveableContent.SetActive(value: false);
			_selectedButton.enabled = false;
		}

		private void SetupInProcessing(bool isReceivable)
		{
			_effectImage.enabled = false;
			RefreshInProcessing(isReceivable);
		}

		private void RefreshInProcessing(bool isReceivable)
		{
			_onImage.enabled = isReceivable;
			_offImage.enabled = !isReceivable;
			_receiveableContent.SetActive(isReceivable);
			_unReceiveableContent.SetActive(!isReceivable);
			_selectedButton.enabled = isReceivable;
		}

		private void SetupInComplete()
		{
			_offImage.enabled = false;
			_onImage.enabled = true;
			_effectImage.enabled = true;
			_unReceiveableContent.SetActive(value: false);
			_receiveableContent.SetActive(value: true);
			_selectedButton.enabled = true;
		}

		private void OnSelected()
		{
			_onSelected?.Invoke();
		}

		public void PlayConvertStart()
		{
			_offImage.enabled = true;
			_onImage.enabled = false;
			_unReceiveableContent.SetActive(value: true);
			_receiveableContent.SetActive(value: false);
			_selectedButton.enabled = false;
		}

		public void Dispose()
		{
			_onSelected = null;
			DisposeImage();
		}

		private void DisposeImage()
		{
			_baseImage.texture = null;
			_offImage.texture = null;
			_onImage.texture = null;
			_effectImage.texture = null;
			_interactImage.texture = null;
		}
	}
}
