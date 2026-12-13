using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct AddMatchingForGroupPayload
	{
		[global::MessagePack.KeyAttribute("GroupID")]
		public string groupId;

		[global::MessagePack.KeyAttribute("EntryCondition")]
		public GroupMatchmakeEntryCondition entryCondition;
	}
}
