using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugMysekaiHarvestPostRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestTermId")]
		public int mysekaiSiteHarvestTermId;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaId")]
		public int mysekaiPhenomenaId;

		public DebugMysekaiHarvestPostRequest(int mysekaiSiteId, int mysekaiSiteHarvestTermId, int mysekaiPhenomenaId)
		{
			this.mysekaiSiteId = mysekaiSiteId;
			this.mysekaiSiteHarvestTermId = mysekaiSiteHarvestTermId;
			this.mysekaiPhenomenaId = mysekaiPhenomenaId;
		}
	}
}
