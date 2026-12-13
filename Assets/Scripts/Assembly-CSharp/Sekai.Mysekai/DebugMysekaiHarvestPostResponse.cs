using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugMysekaiHarvestPostResponse
	{
		[global::MessagePack.KeyAttribute("internalMysekaiSiteHarvestSpawnInfos")]
		public DebugMysekaiSiteHarvestSpawnInfo[] internalMysekaiSiteHarvestSpawnInfos;
	}
}
