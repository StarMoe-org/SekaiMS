using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct ScaleUpOrJoinPayload
	{
		[global::MessagePack.KeyAttribute("PlayerProperty")]
		public DynamicPropertyPayload playerProperty;

		[global::MessagePack.KeyAttribute("SearchCondition")]
		public SearchMatchmakeConditionPayload searchCondition;

		[global::MessagePack.KeyAttribute("Retry")]
		public bool retry;

		[global::MessagePack.KeyAttribute("AllowFellow")]
		public bool allowFellow;

		[global::MessagePack.KeyAttribute("Count")]
		public int count;
	}
}
