using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct RecreateRoomPayload
	{
		[global::MessagePack.KeyAttribute("InitialData")]
		public RoomInitialData initialData;

		[global::MessagePack.KeyAttribute("AnnounceRoomID")]
		public string announceRoomId;
	}
}
