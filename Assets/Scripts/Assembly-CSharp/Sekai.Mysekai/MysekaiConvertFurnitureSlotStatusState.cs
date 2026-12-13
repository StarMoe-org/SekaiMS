using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureSlotStatusState : global::Sekai.FSM.IState, global::System.IDisposable
	{
		private MysekaiConvertFurnitureSlotView _slotView;

		private MysekaiConvertFurnitureSlotModel[] _slotModels;

		private global::System.Action<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel> _onSelectedSlot;

		private global::System.Action<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel> _onShortenSlot;

		private global::System.Collections.Generic.Dictionary<int, bool> _needsUpdateSlotDictionary = new global::System.Collections.Generic.Dictionary<int, bool>();

		private bool _isProcessingBefore;

		private bool IsProcessing => _slotModels.Any((MysekaiConvertFurnitureSlotModel x) => x.IsProcessing);

		public MysekaiConvertFurnitureSlotStatusState(MysekaiConvertFurnitureSlotModel[] slotModels, MysekaiConvertFurnitureSlotView slotView, global::System.Action<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel> onSelectedSlot, global::System.Action<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel> onShortenSlot)
		{
			_slotModels = slotModels;
			_slotView = slotView;
			_onSelectedSlot = onSelectedSlot;
			_onShortenSlot = onShortenSlot;
		}

		public void SetupAnimation()
		{
			_slotView.SetupAnimation();
		}

		public void SetNeedsUpdateSlot(int slotId, bool needs)
		{
			_needsUpdateSlotDictionary[slotId] = needs;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayConvertStartAsync(int slotId)
		{
			await _slotView.PlayConvertStartAsync(slotId);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlaySlotReceiveAsync(int slotId, float fromProgress, float toProgress)
		{
			await _slotView.PlaySlotReceiveAsync(slotId, fromProgress, toProgress);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayShortenAsync(int slotId, float currentProgress)
		{
			await _slotView.PlayShortenAsync(slotId, currentProgress);
		}

		public void OnEnter()
		{
			_slotView.Setup(_slotModels, OnSelectedSlot, OnShortenSlot);
			_slotView.Show();
			_needsUpdateSlotDictionary.Clear();
			_needsUpdateSlotDictionary = _slotModels.ToDictionary((MysekaiConvertFurnitureSlotModel x) => x.SlotId, (MysekaiConvertFurnitureSlotModel x) => true);
			_isProcessingBefore = IsProcessing;
			bool isProcessing = IsProcessing;
			MysekaiConvertFurnitureSlotView slotView = _slotView;
			if (isProcessing)
			{
				slotView.PlayAnimation();
				StartTradingSE();
			}
			else
			{
				slotView.PauseAnimation();
			}
		}

		public void OnUpdate()
		{
			UpdateSlot();
		}

		private void UpdateSlot()
		{
			MysekaiConvertFurnitureSlotModel[] slotModels = _slotModels;
			int num = slotModels.Length;
			bool isProcessingBefore = _isProcessingBefore;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					MysekaiConvertFurnitureSlotModel mysekaiConvertFurnitureSlotModel = slotModels[(nint)num2];
					if (_needsUpdateSlotDictionary.TryGetValue(mysekaiConvertFurnitureSlotModel.SlotId, out var value) && value)
					{
						mysekaiConvertFurnitureSlotModel.UpdateSlot();
						_slotView.UpdateSlotView(mysekaiConvertFurnitureSlotModel.SlotId);
					}
					if (num3 + 1 >= slotModels.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			bool flag = (_isProcessingBefore = IsProcessing);
			if (flag && !isProcessingBefore)
			{
				_slotView.PlayAnimation();
				StartTradingSE();
			}
			if (isProcessingBefore && !flag)
			{
				_slotView.PauseAnimation();
				StopTradingSE();
			}
		}

		public void OnExit()
		{
			_slotView.Hide();
		}

		private void OnSelectedSlot(MysekaiConvertFurnitureSlotModel slotModel)
		{
			_onSelectedSlot?.Invoke(slotModel);
		}

		private void OnShortenSlot(MysekaiConvertFurnitureSlotModel slotModel)
		{
			_onShortenSlot?.Invoke(slotModel);
		}

		private void StartTradingSE()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayEnvironmentSE("se_trading", 0f, 1f);
		}

		private void StopTradingSE()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopEnvironmentSE(0f);
		}

		public void Dispose()
		{
			StopTradingSE();
			_slotView.Dispose();
			_onSelectedSlot = null;
			_onShortenSlot = null;
			_needsUpdateSlotDictionary.Clear();
		}
	}
}
