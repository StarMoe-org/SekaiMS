using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public class BGMSelectModel
	{
		public global::Sekai.MusicVideoSortKey sortKey;

		public global::Sekai.MysekaiMusicRecordSelectLastConfig lastSelectedMusicSelectLastConfig;

		public global::Sekai.CategoryTabType categoryTabType;

		public global::Sekai.MusicViewDataBase settingMusicCellData;

		public global::Sekai.MusicViewDataBase selectMusicCellData;

		public global::Sekai.CategoryTabType[] categoryTabCellDataList;

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> musicAllCellDataList;

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> displayCellDataList;

		public MysekaiBGMSelectChangeVocalDialog _changeVocalDialog;

		public MysekaiBGMSelectSortFilterDataModel _sortFilterDataModel = new MysekaiBGMSelectSortFilterDataModel();

		public bool _isPlayingRecord;

		public int _mysekaiSiteId;

		public int _musicPlayFixtureId;

		public int _musicPlayFixtureColorId;

		public MysekaiRecordSettingDataList _recordSettingDataList;

		public BGMFilterData _filterData;

		public bool HasSelectedMusicRecordModel => selectMusicCellData != null;

		public bool IsSelectBgmPlaying { get; set; }
	}
}
