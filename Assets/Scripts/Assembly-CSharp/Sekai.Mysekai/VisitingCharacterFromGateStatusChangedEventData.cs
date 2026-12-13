namespace Sekai.Mysekai
{
	public sealed class VisitingCharacterFromGateStatusChangedEventData : MysekaiEventDataBase
	{
		public enum StatusChangedEnum
		{
			None,
			Start,
			End
		}

		public readonly StatusChangedEnum StatusChanged;

		public VisitingCharacterFromGateStatusChangedEventData(StatusChangedEnum statusChanged)
			: base(MysekaiEventType.VisitingCharacterFromGateStatusChanged)
		{
			StatusChanged = statusChanged;
		}
	}
}
