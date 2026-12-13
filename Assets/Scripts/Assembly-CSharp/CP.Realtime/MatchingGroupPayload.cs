using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct MatchingGroupPayload
	{
		[global::MessagePack.KeyAttribute("MatchingName")]
		public string matchingName;

		[global::MessagePack.KeyAttribute("ScheduleID")]
		public int scheduleId;

		[global::MessagePack.KeyAttribute("ChannelNo")]
		public int channelNo;
	}
}
