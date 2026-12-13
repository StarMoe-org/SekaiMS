using System.Collections.Generic;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NpcSpawnFlagsPayload
	{
		[global::MessagePack.KeyAttribute("NpcSpawnFlags")]
		public global::System.Collections.Generic.Dictionary<int, bool> npcSpawnFlags;

		[global::MessagePack.KeyAttribute("ShowsEffect")]
		public bool showsEffect;
	}
}
