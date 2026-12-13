using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct RoomSyncDataMinimal
	{
		[global::MessagePack.KeyAttribute("IsJoin")]
		public bool isJoin;

		[global::MessagePack.KeyAttribute("RoomCreateTime")]
		public uint roomCreateTime;

		[global::MessagePack.KeyAttribute("RoomID")]
		public string roomId;

		[global::MessagePack.KeyAttribute("OwnerID")]
		public string ownerId;

		[global::MessagePack.KeyAttribute("RoomProperty")]
		public DynamicPropertyPayload roomProperty;

		[global::MessagePack.KeyAttribute("MySyncPlayer")]
		public RoomSyncPlayer mySyncPlayer;

		[global::MessagePack.KeyAttribute("UserIDs")]
		public string[] userIds;
	}
}
