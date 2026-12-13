using CP;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertSlotStateDetector : MysekaiSingletonMonoBehaviour<MysekaiConvertSlotStateDetector>
	{
		private MysekaiConvertFurnitureSlotModel[] _slotModels;

		public bool HasCompleteSlot => _slotModels?.Any((MysekaiConvertFurnitureSlotModel x) => x.SlotState == MysekaiConvertSlotState.Complete) ?? false;

		public bool HasProcessingSlot => _slotModels?.Any((MysekaiConvertFurnitureSlotModel x) => x.SlotState == MysekaiConvertSlotState.Processing) ?? false;

		public override void OnInitialize()
		{
			base.OnInitialize();
			_slotModels = MysekaiConvertUtility.CreateConvertFurnitureSlotModels();
		}

		private void Setup()
		{
			_slotModels = MysekaiConvertUtility.CreateConvertFurnitureSlotModels();
		}

		private void Update()
		{
			Execute();
		}

		private void Execute()
		{
			int beforeCompleteCount = CountCompleteSlots();
			UpdateSlots();
			PublishEvents(beforeCompleteCount, CountCompleteSlots());
		}

		private void UpdateSlots()
		{
			MysekaiConvertFurnitureSlotModel[] slotModels = _slotModels;
			if (slotModels.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				slotModels[(nint)num].UpdateSlot();
				if (num2 + 1 >= slotModels.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private int CountCompleteSlots()
		{
			return _slotModels.Count((MysekaiConvertFurnitureSlotModel x) => x.SlotState == MysekaiConvertSlotState.Complete);
		}

		private void PublishEvents(int beforeCompleteCount, int afterCompleteCount)
		{
			if (beforeCompleteCount < afterCompleteCount)
			{
				PublishCompleteEvent();
			}
			if (afterCompleteCount < beforeCompleteCount)
			{
				PublishResetEvent();
				if (afterCompleteCount == 0)
				{
					PublishResetAllEvent();
				}
			}
		}

		private void PublishCompleteEvent()
		{
			ConvertSlotStatusChangedEventData eventData = new ConvertSlotStatusChangedEventData(ConvertSlotStatusChangedEventData.StatusChangedEnum.OnComplete);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ConvertSlotStatusChanged, eventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("se_trade_complete");
		}

		private void PublishResetEvent()
		{
			ConvertSlotStatusChangedEventData eventData = new ConvertSlotStatusChangedEventData(ConvertSlotStatusChangedEventData.StatusChangedEnum.OnReset);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ConvertSlotStatusChanged, eventData);
		}

		private void PublishResetAllEvent()
		{
			ConvertSlotStatusChangedEventData eventData = new ConvertSlotStatusChangedEventData(ConvertSlotStatusChangedEventData.StatusChangedEnum.OnResetAll);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ConvertSlotStatusChanged, eventData);
		}

		public override bool IsDontDestroy()
		{
			return false;
		}
	}
}
