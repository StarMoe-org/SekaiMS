namespace Sekai.Mysekai
{
	public class TutorialSetupHomeButtonEventData : MysekaiEventDataBase
	{
		public bool VisibleMission { get; private set; }

		public bool EnableMenu { get; private set; }

		public bool EnableMap { get; private set; }

		public bool VisibleEdit { get; private set; }

		public bool IsOverwrite { get; private set; }

		public TutorialSetupHomeButtonEventData(bool visibleMission, bool enableMenu, bool visibleEdit, bool enableMap)
			: base(MysekaiEventType.TutorialSetupHomeButton)
		{
			VisibleMission = visibleMission;
			EnableMenu = enableMenu;
			VisibleEdit = visibleEdit;
			EnableMap = enableMap;
			IsOverwrite = true;
		}

		public TutorialSetupHomeButtonEventData()
			: base(MysekaiEventType.TutorialSetupHomeButton)
		{
			IsOverwrite = false;
		}
	}
}
