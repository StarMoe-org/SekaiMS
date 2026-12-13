using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugMysekaiSiteHarvestSpawnInfo
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestFixtureId")]
		public int mysekaiSiteHarvestFixtureId;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestSpawnSpots")]
		public MasterMysekaiSiteHarvestSpawnSpot[] mysekaiSiteHarvestSpawnSpots;
	}
}
