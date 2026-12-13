using CP.Realtime;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct JoinMysekaiRoomResponse
	{
		[global::MessagePack.KeyAttribute("RoomID")]
		public string roomId;

		[global::MessagePack.KeyAttribute("RoomCreateTime")]
		public uint roomCreateTime;

		[global::MessagePack.KeyAttribute("PlayerProperty")]
		public global::CP.Realtime.DynamicPropertyPayload playerProperty;

		[global::MessagePack.KeyAttribute("RoomProperty")]
		public global::CP.Realtime.DynamicPropertyPayload roomProperty;

		[global::MessagePack.KeyAttribute("OwnerID")]
		public string ownerId;

		[global::MessagePack.KeyAttribute("UserID")]
		public string userId;

		[global::MessagePack.KeyAttribute("MysekaiOwnerUserID")]
		public string mysekaiOwnerUserID;

		[global::MessagePack.KeyAttribute("Players")]
		public global::CP.Realtime.RoomSyncPlayer[] players;
	}
}
