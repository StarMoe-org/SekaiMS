using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFixtureSlotCellTimerView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _baseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _timerText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _shortenSlotButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _shortenSlotLockedButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon _shortenSlotLockedBalloon;

		private MysekaiConvertFurnitureSlotModel _slotModel;

		private global::System.Action _onShortenSlot;

		public void Setup(MysekaiConvertFurnitureSlotModel slotModel, global::System.Action onShortenSlot)
		{
			_slotModel = slotModel;
			MysekaiConvertSlotState slotState = slotModel.SlotState;
			if ((uint)slotState <= 3u)
			{
				switch (slotState)
				{
				case MysekaiConvertSlotState.Complete:
					SetupInComplete();
					break;
				case MysekaiConvertSlotState.Processing:
					SetupInProcessing();
					break;
				case MysekaiConvertSlotState.Ready:
					SetupInReady();
					break;
				default:
					SetupInLocked();
					break;
				}
			}
			_onShortenSlot = onShortenSlot;
			SetupShortenSlotButton();
		}

		public void Refresh(MysekaiConvertFurnitureSlotModel slotModel)
		{
			if (slotModel.SlotState == MysekaiConvertSlotState.Processing)
			{
				RefreshInProcessing();
			}
		}

		private void SetupInLocked()
		{
			_baseImage.SetOpacity(0.1f);
			_timerText.SetText(global::Sekai.WordingManager.Get("WORD_THREE_HYPHEN"));
			_shortenSlotButton.SetActive(isActive: false);
		}

		private void SetupInReady()
		{
			_baseImage.SetOpacity(0.1f);
			_timerText.SetText(global::Sekai.WordingManager.Get("WORD_THREE_HYPHEN"));
			_shortenSlotButton.SetActive(isActive: false);
		}

		private void SetupInProcessing()
		{
			_baseImage.SetOpacity(1f);
			_shortenSlotButton.SetActive(isActive: true);
			RefreshInProcessing();
		}

		private void RefreshInProcessing()
		{
			MysekaiConvertFurnitureSlotModel slotModel = _slotModel;
			_timerText.SetText(slotModel.RemainingTimeToCompleteConvert.ToTimeString());
		}

		private void SetupInComplete()
		{
			_baseImage.SetOpacity(0.1f);
			_timerText.SetText(global::Sekai.WordingManager.Get("WORD_THREE_HYPHEN"));
			_shortenSlotButton.SetActive(isActive: false);
		}

		private void SetupShortenSlotButton()
		{
			MysekaiConvertFurnitureSlotModel slotModel = _slotModel;
			_shortenSlotButton.enabled = slotModel.IsReleasedShorten;
			_shortenSlotButton.RemoveAllAndAddListener(OnShortenSlot);
			_shortenSlotLockedButton.RemoveAllAndAddListener(ShowShortenLockedBalloon);
			_shortenSlotLockedBalloon.Initialize();
		}

		private void OnShortenSlot()
		{
			_onShortenSlot?.Invoke();
		}

		private void ShowShortenLockedBalloon()
		{
			string text = string.Format(global::Sekai.WordingManager.Get("WORD_CONVERT_MACHINE_LEVEL"), _slotModel.ReleasedShortenFixtureLevel);
			_shortenSlotLockedBalloon.Setup(text);
			_shortenSlotLockedBalloon.Show();
		}

		public void PlayConvertStart(MysekaiConvertFurnitureSlotModel slotModel)
		{
			_baseImage.SetOpacity(1f);
			_shortenSlotButton.SetActive(isActive: false);
			MysekaiConvertFurnitureSlotModel slotModel2 = _slotModel;
			_timerText.SetText(slotModel2.RemainingTimeToCompleteConvert.ToTimeString());
		}

		public void Dispose()
		{
			_onShortenSlot = null;
		}
	}
}
