using System.Collections.Generic;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NPCFixtureTimelineOccuredPayloadDictionary
	{
		[global::MessagePack.KeyAttribute("PayloadList")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload> PayloadList;

		[global::MessagePack.KeyAttribute("currentSendCharacterId")]
		public int? currentSendCharacterId;
	}
}
