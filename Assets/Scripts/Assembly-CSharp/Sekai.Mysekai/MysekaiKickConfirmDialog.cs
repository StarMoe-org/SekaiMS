namespace Sekai.Mysekai
{
	public class MysekaiKickConfirmDialog : global::Sekai.CommonMultiButtonDialog
	{
		protected override void OnHardwareBackKeyProcess()
		{
			Close();
		}
	}
}
