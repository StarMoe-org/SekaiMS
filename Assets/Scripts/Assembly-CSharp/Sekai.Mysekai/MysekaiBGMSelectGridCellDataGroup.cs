namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectGridCellDataGroup : IMysekaiBGMSelectListFancyCellData
	{
		public MysekaiBGMSelectGridCellData[] CellDataList { get; }

		public bool IsSelected => CellDataList?.Any((MysekaiBGMSelectGridCellData x) => x.CommonData.IsSelected) ?? false;

		public MysekaiBGMSelectGridCellDataGroup(MysekaiBGMSelectGridCellData[] cellDataList)
		{
			CellDataList = cellDataList;
		}
	}
}
