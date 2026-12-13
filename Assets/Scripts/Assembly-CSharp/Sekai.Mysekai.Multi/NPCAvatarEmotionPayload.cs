using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NPCAvatarEmotionPayload
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("emotionName")]
		public string emotionName;

		[global::MessagePack.KeyAttribute("isPlaySE")]
		public bool isPlaySE;

		[global::MessagePack.KeyAttribute("isHide")]
		public bool isHide;
	}
}
