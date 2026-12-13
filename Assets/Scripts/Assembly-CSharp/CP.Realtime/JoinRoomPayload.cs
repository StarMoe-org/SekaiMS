using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct JoinRoomPayload
	{
		[global::MessagePack.KeyAttribute("RoomCreateTime")]
		public uint roomCreateTime;

		[global::MessagePack.KeyAttribute("RoomID")]
		public string roomId;

		[global::MessagePack.KeyAttribute("IsJoined")]
		public bool isJoined;

		[global::MessagePack.KeyAttribute("OwnerID")]
		public string ownerId;

		[global::MessagePack.KeyAttribute("RoomProperty")]
		public DynamicPropertyPayload roomProperty;

		[global::MessagePack.KeyAttribute("PlayerProperty")]
		public DynamicPropertyPayload playerProperty;

		[global::MessagePack.KeyAttribute("UserIDs")]
		public string[] userIds;

		[global::MessagePack.KeyAttribute("UserID")]
		public string userId;

		[global::MessagePack.KeyAttribute("PrivateRoomNumber")]
		public long privateRoomNumber;
	}
}
