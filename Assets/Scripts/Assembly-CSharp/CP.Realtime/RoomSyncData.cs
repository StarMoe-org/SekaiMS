using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct RoomSyncData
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

		[global::MessagePack.KeyAttribute("Players")]
		public RoomSyncPlayer[] players;

		[global::MessagePack.KeyAttribute("NetworkObjects")]
		public NetworkObject[] networkObjects;
	}
}
