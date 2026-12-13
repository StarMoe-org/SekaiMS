using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct UseRoomDoorPayload
	{
		[global::MessagePack.KeyAttribute("userId")]
		public string userId;

		[global::MessagePack.KeyAttribute("isOpen")]
		public bool isOpen;

		[global::MessagePack.KeyAttribute("siteId")]
		public int siteId;
	}
}
