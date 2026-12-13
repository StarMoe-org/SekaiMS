using CP;

namespace Sekai.Mysekai.Event
{
	public class ChangeSiteEventData : global::Sekai.Mysekai.MysekaiEventDataBase
	{
		public global::Sekai.MysekaiSiteType NextType { get; private set; }

		public int NextSiteId { get; private set; }

		public float SiteScale { get; private set; }

		public int NextPhenomenaId { get; private set; }

		public ChangeSiteEventData NextEvent { get; private set; }

		public ChangeSiteEventData(int nextSiteId, int nextPhenomenaId, ChangeSiteEventData nextEvent = null)
			: base(global::Sekai.Mysekai.MysekaiEventType.ChangeSite)
		{
			NextSiteId = nextSiteId;
			global::Sekai.MysekaiSiteType siteType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(nextSiteId).SiteType;
			NextEvent = nextEvent;
			NextPhenomenaId = nextPhenomenaId;
			NextType = siteType;
		}

		public ChangeSiteEventData(int nextSiteId, ChangeSiteEventData nextEvent = null)
			: base(global::Sekai.Mysekai.MysekaiEventType.DebugSiteChange)
		{
			NextSiteId = nextSiteId;
			global::Sekai.MysekaiSiteType siteType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(nextSiteId).SiteType;
			NextEvent = nextEvent;
			NextPhenomenaId = 1;
			NextType = siteType;
		}

		public ChangeSiteEventData(global::Sekai.MysekaiSiteType nextType, int nextPhenomenaId, ChangeSiteEventData nextEvent = null)
			: base(global::Sekai.Mysekai.MysekaiEventType.ChangeSite)
		{
			NextType = nextType;
			NextPhenomenaId = nextPhenomenaId;
			int id = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(nextType).id;
			NextEvent = nextEvent;
			NextSiteId = id;
		}
	}
}
