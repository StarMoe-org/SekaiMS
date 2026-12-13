using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct JoinGroupPayload
	{
		[global::MessagePack.KeyAttribute("GroupID")]
		public string groupId;

		[global::MessagePack.KeyAttribute("MatchingName")]
		public string matchingName;

		[global::MessagePack.KeyAttribute("ScheduleID")]
		public int scheduleId;

		[global::MessagePack.KeyAttribute("ChannelNo")]
		public int channelNo;
	}
}
