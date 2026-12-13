using CP.Realtime;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct MysekaiRoomSyncDataMinimal
	{
		[global::MessagePack.KeyAttribute("OwnerID")]
		public string ownerId;

		[global::MessagePack.KeyAttribute("RoomProperty")]
		public global::CP.Realtime.DynamicPropertyPayload roomProperty;

		[global::MessagePack.KeyAttribute("MySyncPlayer")]
		public global::CP.Realtime.RoomSyncPlayer mySyncPlayer;

		[global::MessagePack.KeyAttribute("UserIDs")]
		public string[] userIds;
	}
}
