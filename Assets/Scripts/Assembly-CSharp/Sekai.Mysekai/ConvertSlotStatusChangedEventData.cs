namespace Sekai.Mysekai
{
	public sealed class ConvertSlotStatusChangedEventData : MysekaiEventDataBase
	{
		public enum StatusChangedEnum
		{
			None,
			OnComplete,
			OnReset,
			OnResetAll
		}

		public readonly StatusChangedEnum StatusChanged;

		public ConvertSlotStatusChangedEventData(StatusChangedEnum statusChanged)
			: base(MysekaiEventType.ConvertSlotStatusChanged)
		{
			StatusChanged = statusChanged;
		}
	}
}
