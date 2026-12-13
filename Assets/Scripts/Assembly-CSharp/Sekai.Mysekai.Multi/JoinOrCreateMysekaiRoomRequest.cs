using CP.Realtime;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct JoinOrCreateMysekaiRoomRequest
	{
		[global::MessagePack.KeyAttribute("RoomID")]
		public string roomId;

		[global::MessagePack.KeyAttribute("PlayerProperty")]
		public global::CP.Realtime.DynamicPropertyPayload playerProperty;
	}
}
