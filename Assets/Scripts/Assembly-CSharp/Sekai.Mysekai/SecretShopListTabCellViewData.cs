namespace Sekai.Mysekai
{
	public class SecretShopListTabCellViewData : global::Sekai.UIPartsTabListCellBase.ViewData
	{
		public readonly SecretShopListView.SecretShopTabType TabType;

		public readonly string Text;

		public SecretShopListTabCellViewData(SecretShopListView.SecretShopTabType tabType, string text, global::Sekai.UIPartsTabListCellBase.ViewData[] subTabListViewData = null)
			: base((int)tabType, subTabListViewData)
		{
			Text = text;
			TabType = tabType;
		}
	}
}
