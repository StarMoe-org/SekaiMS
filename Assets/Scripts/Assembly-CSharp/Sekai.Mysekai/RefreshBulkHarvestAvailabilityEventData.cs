namespace Sekai.Mysekai
{
	public class RefreshBulkHarvestAvailabilityEventData : MysekaiEventDataBase
	{
		public int SiteId { get; private set; }

		public RefreshBulkHarvestAvailabilityEventData(int siteId)
			: base(MysekaiEventType.RefreshBulkHarvestAvailability)
		{
			SiteId = siteId;
		}
	}
}
