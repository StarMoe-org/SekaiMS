namespace Sekai.Mysekai
{
	public class HarvestCollectItemNoticeViewData : NoticeViewDataBase
	{
		public string ItemName { get; set; }

		public int GetCount { get; set; }

		public string ImageAssetBundleName { get; set; }

		public string ImageResourceName { get; set; }

		public bool IsLimit { get; set; }

		public bool IsNew { get; set; }

		public bool IsRare { get; set; }
	}
}
