namespace Sekai.Mysekai
{
	public class ChangeBulkHarvestTargetSettingEventData : MysekaiEventDataBase
	{
		public int SiteId { get; private set; }

		public ChangeBulkHarvestTargetSettingEventData(int siteId)
			: base(MysekaiEventType.ChangeBulkHarvestTargetSetting)
		{
			SiteId = siteId;
		}
	}
}
