using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct MysekaiRoomMigratePayload
	{
		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;
	}
}
