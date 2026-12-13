using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class OnHousingEditLayoutResponseEventData : MysekaiEventDataBase
	{
		public int SiteId { get; private set; }

		public global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse Response { get; private set; }

		public OnHousingEditLayoutResponseEventData(int siteId, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse response)
			: base(MysekaiEventType.OnHousingEditLayoutResponse)
		{
			Response = response;
			SiteId = siteId;
		}
	}
}
