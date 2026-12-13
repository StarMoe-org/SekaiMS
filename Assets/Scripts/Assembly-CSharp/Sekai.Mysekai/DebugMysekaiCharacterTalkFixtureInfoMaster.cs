using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugMysekaiCharacterTalkFixtureInfoMaster
	{
		[global::MessagePack.KeyAttribute("characterUnitId")]
		public int characterUnitId;

		[global::MessagePack.KeyAttribute("mysekaiFixtureIds")]
		public int[] mysekaiFixtureIds;
	}
}
