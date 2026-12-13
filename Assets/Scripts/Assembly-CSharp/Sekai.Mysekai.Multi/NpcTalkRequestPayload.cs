using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NpcTalkRequestPayload
	{
		[global::MessagePack.KeyAttribute("userId")]
		public string userId;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("isEnd")]
		public bool isEnd;
	}
}
