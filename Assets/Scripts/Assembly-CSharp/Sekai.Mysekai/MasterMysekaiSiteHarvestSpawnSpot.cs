using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiSiteHarvestSpawnSpot
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestZoneId")]
		public int mysekaiSiteHarvestZoneId;

		[global::MessagePack.KeyAttribute("startX")]
		public int startX;

		[global::MessagePack.KeyAttribute("startZ")]
		public int startZ;

		[global::MessagePack.KeyAttribute("width")]
		public int width;

		[global::MessagePack.KeyAttribute("height")]
		public int height;
	}
}
