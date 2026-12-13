using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct RoomIdPayload
	{
		[global::MessagePack.KeyAttribute("RoomID")]
		public string roomId;
	}
}
