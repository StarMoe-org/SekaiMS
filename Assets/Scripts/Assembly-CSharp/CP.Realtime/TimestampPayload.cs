using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct TimestampPayload
	{
		[global::MessagePack.KeyAttribute("Timestamp")]
		public long timestamp;
	}
}
