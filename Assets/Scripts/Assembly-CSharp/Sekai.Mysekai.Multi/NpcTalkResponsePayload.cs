using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NpcTalkResponsePayload
	{
		[global::MessagePack.KeyAttribute("userId")]
		public string userId;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("talkableNpc")]
		public bool talkableNpc;
	}
}
