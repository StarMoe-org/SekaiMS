namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectListCellData : MysekaiBGMSelectListCellDataBase, IMysekaiBGMSelectListFancyCellData
	{
		public bool IsSelected
		{
			get
			{
				MysekaiBGMSelectListCellCommonData commonData = CommonData;
				if (commonData != null)
				{
					return commonData.IsSelected;
				}
				return false;
			}
		}

		public MysekaiBGMSelectListCellData(MysekaiBGMSelectListCellCommonData commonData)
			: base(commonData)
		{
		}
	}
}
