namespace Sekai.Scenario
{
	public class ScenarioPlayerData
	{
		public bool IsAutoMode;

		public bool IsSkipMode;

		public bool IsHideUI;

		public bool IsAllSkip;

		public bool IsOnceSkipMode;

		public bool EnabledConsecutiveScenarioPlay;

		public bool IsConsecutiveScenarioPlay;

		public bool EnabledBookMark;

		public bool CanBookMark;

		public bool IsSettingBookMark;

		public ScenarioPlayerData()
		{
			CanBookMark = false;
			IsSettingBookMark = false;
			IsAutoMode = false;
			IsSkipMode = false;
			IsHideUI = false;
			IsAllSkip = false;
			IsOnceSkipMode = false;
			EnabledConsecutiveScenarioPlay = false;
			IsConsecutiveScenarioPlay = false;
			EnabledBookMark = false;
		}

		public void Initialize()
		{
			CanBookMark = false;
			IsSettingBookMark = false;
			IsAutoMode = false;
			IsSkipMode = false;
			IsHideUI = false;
			IsAllSkip = false;
			IsOnceSkipMode = false;
			EnabledConsecutiveScenarioPlay = false;
			IsConsecutiveScenarioPlay = false;
			EnabledBookMark = false;
		}
	}
}
