using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureSlotCellView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _fadeCanvasGroup;

		[global::UnityEngine.SerializeField]
		private MysekaiConvertFixtureSlotCellGaugeView _gaugeView;

		[global::UnityEngine.SerializeField]
		private MysekaiConvertFixtureSlotCellTimerView _timerView;

		[global::UnityEngine.SerializeField]
		private MysekaiConvertFixtureSlotCellButtonView _buttonView;

		private MysekaiConvertFurnitureSlotModel _slotModel;

		private MysekaiConvertSlotState _slotState = MysekaiConvertSlotState.Ready;

		private global::System.Action<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel> _onSelected;

		private global::System.Action<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel> _onShortenSlot;

		public int SlotId => _slotModel.SlotId;

		public bool IsLocked => _slotState == MysekaiConvertSlotState.Locked;

		public void SetupEffect()
		{
			_gaugeView.SetupEffect();
		}

		public void Setup(MysekaiConvertFurnitureSlotModel slotModel, global::System.Action<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel> onSelected, global::System.Action<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel> onShortenSlot)
		{
			_slotModel = slotModel;
			_onSelected = onSelected;
			_onShortenSlot = onShortenSlot;
			_slotState = _slotModel.SlotState;
			SetupView();
		}

		public void UpdateSlotView()
		{
			MysekaiConvertFurnitureSlotModel slotModel = _slotModel;
			if (slotModel != null)
			{
				MysekaiConvertSlotState slotState = _slotState;
				MysekaiConvertSlotState slotState2 = slotModel.SlotState;
				if (slotState == slotState2)
				{
					RefreshView();
					return;
				}
				_slotState = slotState2;
				SetupView();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayConvertStartAsync()
		{
			_timerView.PlayConvertStart(null);
			_buttonView.PlayConvertStart();
			await _gaugeView.PlayConvertStartAsync(_slotModel);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayReceiveAsync(float fromProgress, float toProgress)
		{
			await _gaugeView.PlayReceiveAsync(fromProgress, toProgress);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayShortenAsync(float currentProgress)
		{
			await _gaugeView.PlayShortenAsync(currentProgress);
		}

		private void OnChangedState(MysekaiConvertSlotState slotState)
		{
			_slotState = slotState;
			SetupView();
		}

		private void SetupView()
		{
			_gaugeView.Setup(_slotModel, OnSelected);
			_timerView.Setup(_slotModel, OnShortenSlot);
			_buttonView.Setup(_slotModel, OnSelected);
		}

		private void RefreshView()
		{
			_gaugeView.Refresh(_slotModel);
			_timerView.Refresh(_slotModel);
			_buttonView.Refresh(_slotModel);
		}

		private void OnSelected()
		{
			_onSelected?.Invoke(_slotModel);
		}

		private void OnShortenSlot()
		{
			_onShortenSlot?.Invoke(_slotModel);
		}

		public void Show()
		{
			_fadeCanvasGroup.alpha = 1f;
		}

		public void Hide()
		{
			_fadeCanvasGroup.alpha = 0f;
		}

		public void Dispose()
		{
			_gaugeView.Dispose();
			_timerView.Dispose();
			_buttonView.Dispose();
			_onSelected = null;
			_onShortenSlot = null;
		}
	}
}
