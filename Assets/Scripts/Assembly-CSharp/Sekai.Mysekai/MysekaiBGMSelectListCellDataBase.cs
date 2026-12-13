namespace Sekai.Mysekai
{
	public abstract class MysekaiBGMSelectListCellDataBase : IMysekaiBGMSelectListCellData
	{
		public MysekaiBGMSelectListCellCommonData CommonData { get; }

		public bool ShowsSpectrumAnalyzer
		{
			get
			{
				MysekaiBGMSelectListCellCommonData mysekaiBGMSelectListCellCommonData = CommonData;
				if (mysekaiBGMSelectListCellCommonData.IsPlaying)
				{
					return mysekaiBGMSelectListCellCommonData.IsSelected;
				}
				return false;
			}
		}

		protected MysekaiBGMSelectListCellDataBase(MysekaiBGMSelectListCellCommonData commonData)
		{
			CommonData = commonData;
		}

		public void InvokeOnSelected()
		{
			MysekaiBGMSelectListCellCommonData mysekaiBGMSelectListCellCommonData = CommonData;
			mysekaiBGMSelectListCellCommonData.OnSelected?.Invoke(mysekaiBGMSelectListCellCommonData.RecordId);
		}
	}
}
