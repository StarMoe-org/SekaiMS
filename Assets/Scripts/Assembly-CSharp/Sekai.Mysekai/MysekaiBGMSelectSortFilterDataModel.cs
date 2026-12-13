namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectSortFilterDataModel
	{
		public MysekaiBGMSelectTabType TabType { get; private set; }

		public string FreeWordFilterSetting { get; private set; } = string.Empty;

		public MysekaiBGMSelectSortType SortType { get; private set; }

		public bool IsSettingFreeWord => !string.IsNullOrEmpty(FreeWordFilterSetting);

		public void SetTabType(MysekaiBGMSelectTabType tabType)
		{
			TabType = tabType;
		}

		public void SetFreeWordFilterSetting(string freeWordFilterSetting)
		{
			FreeWordFilterSetting = freeWordFilterSetting;
		}

		public void SetSortType(MysekaiBGMSelectSortType sortType)
		{
			SortType = sortType;
		}
	}
}
