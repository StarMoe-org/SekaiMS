namespace Sekai
{
	public class MysekaiMusicRecordSelectLastConfig
	{
		protected MysekaiMusicRecordSelectLastSettingData _settingData;

		protected ApplicationLocalSettings _applicationLocalSettings;

		public MysekaiMusicRecordSelectLastSettingData SettingDataConfig
		{
			get
			{
				return _settingData;
			}
			set
			{
				_settingData = value;
			}
		}

		protected void Setup()
		{
			_settingData = new MysekaiMusicRecordSelectLastSettingData();
		}

		public MysekaiMusicRecordSelectLastConfig()
		{
			Setup();
			Load();
		}

		public void Load()
		{
			_applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			MysekaiMusicRecordSelectLastSettingData mysekaiMusicRecordSelectLastSettingData = _applicationLocalSettings.MysekaiMusicRecordSelectLastSettingData;
			if (mysekaiMusicRecordSelectLastSettingData == null)
			{
				mysekaiMusicRecordSelectLastSettingData = new MysekaiMusicRecordSelectLastSettingData();
			}
			_settingData = mysekaiMusicRecordSelectLastSettingData;
		}

		public void Save()
		{
			_applicationLocalSettings.MysekaiMusicRecordSelectLastSettingData = _settingData;
			ApplicationLocalSettings.SaveToStorage(_applicationLocalSettings);
		}
	}
}
