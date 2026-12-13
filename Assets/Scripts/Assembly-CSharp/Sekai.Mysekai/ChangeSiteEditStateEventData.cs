using Sekai.Mysekai.ContentList;

namespace Sekai.Mysekai
{
	public class ChangeSiteEditStateEventData : MysekaiEventDataBase
	{
		public readonly global::Sekai.Mysekai.ContentList.ContentListType NextTabType;

		public ChangeSiteEditStateEventData(global::Sekai.Mysekai.ContentList.ContentListType type)
			: base(MysekaiEventType.ChangeSiteEditState)
		{
			NextTabType = type;
		}
	}
}
