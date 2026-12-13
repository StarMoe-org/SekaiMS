using CP.Realtime;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct MysekaiRoomSyncPlayerMaximal
	{
		[global::MessagePack.KeyAttribute("UserID")]
		public string userId;

		[global::MessagePack.KeyAttribute("IsOwner")]
		public bool isOwner;

		[global::MessagePack.KeyAttribute("PlayerProperty")]
		public global::CP.Realtime.DynamicPropertyPayload playerProperty;

		[global::MessagePack.KeyAttribute("NetworkObjects")]
		public global::CP.Realtime.NetworkObject[] networkObjects;
	}
}
