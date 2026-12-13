namespace Sekai.Mysekai.ContentList
{
	public class MemberContentListSelector : ContentListSelector
	{
		public void SelectFirstItem()
		{
			GetContentList<MemberContentList>(ContentListType.Member).ListView.SetContentFirstIndex(0, snapSkip: true);
		}
	}
}
