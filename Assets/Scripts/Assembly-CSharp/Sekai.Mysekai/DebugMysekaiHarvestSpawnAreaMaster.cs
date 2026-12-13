using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugMysekaiHarvestSpawnAreaMaster
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestSpawnSpots")]
		public MasterMysekaiSiteHarvestSpawnSpot[] mysekaiSiteHarvestSpawnSpots;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestUnavailableSpots")]
		public MasterMysekaiSiteHarvestUnavailableSpot[] mysekaiSiteHarvestUnavailableSpots;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestZones")]
		public MasterMysekaiSiteHarvestZone[] mysekaiSiteHarvestZones;
	}
}
