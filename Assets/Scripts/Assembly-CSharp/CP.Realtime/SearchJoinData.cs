using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct SearchJoinData
	{
		[global::MessagePack.KeyAttribute("IsCreate")]
		public bool isCreate;

		[global::MessagePack.KeyAttribute("EntryCondition")]
		public EntryMatchmakeConditionPayload entryCondition;

		[global::MessagePack.KeyAttribute("SearchCondition")]
		public SearchMatchmakeConditionPayload searchCondition;

		[global::MessagePack.KeyAttribute("InitialData")]
		public RoomInitialData initialData;

		[global::MessagePack.KeyAttribute("Retry")]
		public bool retry;
	}
}
