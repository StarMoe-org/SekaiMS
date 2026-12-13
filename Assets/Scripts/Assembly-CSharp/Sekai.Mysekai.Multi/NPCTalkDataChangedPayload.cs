using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NPCTalkDataChangedPayload
	{
		[global::MessagePack.KeyAttribute("0")]
		public int[] TalkIds;
	}
}
