using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct RoomSyncPlayerMaximal
	{
		[global::MessagePack.KeyAttribute("UserID")]
		public string userId;

		[global::MessagePack.KeyAttribute("IsOwner")]
		public bool isOwner;

		[global::MessagePack.KeyAttribute("Index")]
		public int index;

		[global::MessagePack.KeyAttribute("PlayerProperty")]
		public DynamicPropertyPayload playerProperty;

		[global::MessagePack.KeyAttribute("NetworkObjects")]
		public NetworkObject[] networkObjects;
	}
}
