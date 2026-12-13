using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct RoomSyncPlayer
	{
		[global::MessagePack.KeyAttribute("UserID")]
		public string userId;

		[global::MessagePack.KeyAttribute("Index")]
		public int index;

		[global::MessagePack.KeyAttribute("PlayerProperty")]
		public DynamicPropertyPayload playerProperty;
	}
}
