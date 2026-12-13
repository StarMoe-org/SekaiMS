namespace Sekai.Mysekai
{
	public interface IMysekaiBGMSelectListCellData
	{
		MysekaiBGMSelectListCellCommonData CommonData { get; }

		void InvokeOnSelected();
	}
}
