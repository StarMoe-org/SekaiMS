using System.Collections.Generic;
using MessagePack;

namespace Sekai.Mysekai.ContentList
{
	public class ContentSortFilterConfig
	{
		[global::MessagePack.MessagePackObjectAttribute(false)]
		public class MysekaiInventorySortFilterConfig
		{
			[global::MessagePack.KeyAttribute("TabId")]
			public int TabId;

			[global::MessagePack.KeyAttribute("FreeWord")]
			public string FreeWord;

			[global::MessagePack.KeyAttribute("SortOrder")]
			public global::Sekai.SortOrderBy SortOrder = global::Sekai.SortOrderBy.Desc;

			[global::MessagePack.KeyAttribute("SortType")]
			public SortType SortType;
		}

		private global::Sekai.ApplicationLocalSettings applicationLocalSettings;

		public MysekaiInventorySortFilterConfig Config { get; set; }

		public void Load(ContentListType pageKey)
		{
			this.applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = this.applicationLocalSettings;
			if (applicationLocalSettings.mysekaiInventorySortFilterConfigs == null)
			{
				applicationLocalSettings.mysekaiInventorySortFilterConfigs = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ContentList.ContentListType, global::Sekai.Mysekai.ContentList.ContentSortFilterConfig.MysekaiInventorySortFilterConfig>();
				applicationLocalSettings = this.applicationLocalSettings;
			}
			if (!applicationLocalSettings.mysekaiInventorySortFilterConfigs.ContainsKey(pageKey))
			{
				this.applicationLocalSettings.mysekaiInventorySortFilterConfigs[pageKey] = CreateDefaultSortFilterConfig(pageKey);
			}
			Config = this.applicationLocalSettings.mysekaiInventorySortFilterConfigs[pageKey];
		}

		private MysekaiInventorySortFilterConfig CreateDefaultSortFilterConfig(ContentListType contentListType)
		{
			MysekaiInventorySortFilterConfig mysekaiInventorySortFilterConfig = new MysekaiInventorySortFilterConfig();
			mysekaiInventorySortFilterConfig.TabId = 0;
			mysekaiInventorySortFilterConfig.FreeWord = null;
			mysekaiInventorySortFilterConfig.SortOrder = (global::Sekai.SortOrderBy)(((contentListType == ContentListType.Craft) ? 1 : 0) & 1);
			mysekaiInventorySortFilterConfig.SortType = (SortType)((((contentListType == ContentListType.Craft) ? 1 : 0) & 1) << 1);
			return mysekaiInventorySortFilterConfig;
		}

		public void Save(ContentListType pageKey)
		{
			applicationLocalSettings.mysekaiInventorySortFilterConfigs[pageKey] = Config;
			global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}
	}
}
