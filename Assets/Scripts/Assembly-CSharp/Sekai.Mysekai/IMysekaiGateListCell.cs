namespace Sekai.Mysekai
{
	public interface IMysekaiGateListCell<T> where T : IMysekaiGateListCellData
	{
		void Setup(int index, T viewData);
	}
}
