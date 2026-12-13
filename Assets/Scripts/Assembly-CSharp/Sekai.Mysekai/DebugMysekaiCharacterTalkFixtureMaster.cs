using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugMysekaiCharacterTalkFixtureMaster
	{
		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkFixtureInfos")]
		public DebugMysekaiCharacterTalkFixtureInfoMaster[] mysekaiCharacterTalkFixtureInfos;
	}
}
