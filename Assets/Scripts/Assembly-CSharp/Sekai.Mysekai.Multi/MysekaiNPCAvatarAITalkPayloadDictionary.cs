using System.Collections.Generic;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct MysekaiNPCAvatarAITalkPayloadDictionary
	{
		[global::MessagePack.KeyAttribute("npcAvatarAITalkDictionary")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload> npcAvatarAITalkDictionary;
	}
}
