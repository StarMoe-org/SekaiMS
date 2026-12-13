using CP.Realtime;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct MysekaiRoomSyncPlayer
	{
		[global::MessagePack.KeyAttribute("UserID")]
		public string userId;

		[global::MessagePack.KeyAttribute("PlayerProperty")]
		public global::CP.Realtime.DynamicPropertyPayload playerProperty;
	}
}
