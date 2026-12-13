namespace Sekai.Mysekai.Event
{
	public class OnCompleteChangedSiteEventData : global::Sekai.Mysekai.MysekaiEventDataBase
	{
		public global::Sekai.MysekaiSiteType CurrentType { get; private set; }

		public OnCompleteChangedSiteEventData(global::Sekai.MysekaiSiteType currentSiteType)
			: base(global::Sekai.Mysekai.MysekaiEventType.OnCompleteChangedSite)
		{
			CurrentType = currentSiteType;
		}
	}
}
