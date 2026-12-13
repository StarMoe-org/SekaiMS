namespace Sekai.Mysekai
{
	public sealed class MysekaiEditSaveConfirmationDialog : global::Sekai.CommonMultiButtonDialog
	{
		protected override void OnHardwareBackKeyProcess()
		{
			Close();
		}
	}
}
