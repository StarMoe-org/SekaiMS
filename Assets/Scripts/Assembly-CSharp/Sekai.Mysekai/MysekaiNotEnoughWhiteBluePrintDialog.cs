namespace Sekai.Mysekai
{
	public sealed class MysekaiNotEnoughWhiteBluePrintDialog : global::Sekai.Common2ButtonDialog
	{
		public void Setup()
		{
			positiveButton.enabled = MysekaiUtility.IsAllowedToOpenCrystalShop();
		}
	}
}
