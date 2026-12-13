using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct DirectJoinData
	{
		[global::MessagePack.KeyAttribute("RoomID")]
		public string roomId;

		[global::MessagePack.KeyAttribute("PlayerProperty")]
		public DynamicPropertyPayload playerProperty;
	}
}
