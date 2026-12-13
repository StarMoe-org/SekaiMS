using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct OnlineStatusPayload
	{
		[global::MessagePack.KeyAttribute("IsOnline")]
		public bool isOnline;
	}
}
