namespace Sekai.Mysekai
{
	public class TutorialSetupEditSelectorEventData : MysekaiEventDataBase
	{
		public bool CanUseDeleteButton { get; private set; }

		public bool CanUseRotateButton { get; private set; }

		public bool CanUseDecideButton { get; private set; }

		public bool CanUseCancelButton { get; private set; }

		public TutorialSetupEditSelectorEventData(bool canUseDeleteButton, bool canUseRotateButton, bool canUseDecideButton, bool canUseCancelButton)
			: base(MysekaiEventType.TutorialSetupEditSelector)
		{
			CanUseDeleteButton = canUseDeleteButton;
			CanUseRotateButton = canUseRotateButton;
			CanUseDecideButton = canUseDecideButton;
			CanUseCancelButton = canUseCancelButton;
		}
	}
}
