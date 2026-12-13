using System.Collections.Generic;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NpcPlacesPayload
	{
		[global::MessagePack.KeyAttribute("NpcSpawnFlags")]
		public global::System.Collections.Generic.Dictionary<int, int> npcPlaces;
	}
}
