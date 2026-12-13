using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MysekaiFixtureShopItemFilterDialog : Common2ButtonDialog
	{
		private MysekaiFixtureShopFilterSettingData _data;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _toggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect _scrollRectFilter;

		[global::UnityEngine.SerializeField]
		private CharacterFilterContent _characterFilterContent;

		public async void Setup()
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			MysekaiFixtureShopFilterSettingData mysekaiFixtureShopFilterConfig = applicationLocalSettings.MysekaiFixtureShopFilterConfig;
			if (mysekaiFixtureShopFilterConfig == null)
			{
				applicationLocalSettings.MysekaiFixtureShopFilterConfig = new MysekaiFixtureShopFilterSettingData();
				mysekaiFixtureShopFilterConfig = applicationLocalSettings.MysekaiFixtureShopFilterConfig;
			}
			_data = mysekaiFixtureShopFilterConfig;
			InitializeComponent();
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
		}

		private void InitializeComponent()
		{
			MysekaiFixtureShopFilterSettingData data = _data;
			_toggleGroup.SelectedIndex = ((data.PossessionStateFilter != PossessionState.All) ? 1 : 0) & 1;
			int[] unCheckedCharacterIds = _data.UnCheckedCharacterIds;
			_characterFilterContent.Setup(CharacterUtility.UncheckedCharacterIdsToCheckedCharacterIds(unCheckedCharacterIds));
			_scrollRectFilter.content.anchoredPosition = global::UnityEngine.Vector2.zero;
		}

		protected override void OnClickOK()
		{
			global::Sekai.UI.CustomIndexToggleGroup toggleGroup = _toggleGroup;
			_data.PossessionStateFilter = (PossessionState)(((toggleGroup.SelectedIndex != 0) ? 1 : 0) & 1);
			CharacterFilterContent characterFilterContent = _characterFilterContent;
			_data.UnCheckedCharacterIds = CharacterUtility.CheckedCharacterIdsToUnCheckedCharacterIds(characterFilterContent.GetCheckedIds());
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.MysekaiFixtureShopFilterConfig = _data;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			base.OnClickOK();
		}

		public MysekaiFixtureShopFilterSettingData GetMysekaiFixtureShopFilterConfig()
		{
			return _data;
		}
	}
}
