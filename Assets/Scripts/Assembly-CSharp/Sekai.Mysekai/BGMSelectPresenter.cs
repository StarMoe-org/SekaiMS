using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;

namespace Sekai.Mysekai
{
	public class BGMSelectPresenter
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.MasterMusicVocalModel, bool> _003C_003E9__21_1;

			public static global::System.Func<global::Sekai.MasterMusicVocalModel, bool> _003C_003E9__23_0;

			public static global::System.Func<global::Sekai.MasterMusicVocalModel, global::System.Collections.Generic.IEnumerable<global::Sekai.MasterMusicVocalCharacterModel>> _003C_003E9__23_1;

			public static global::System.Func<global::Sekai.MasterMusicVocalCharacterModel, bool> _003C_003E9__23_2;

			public static global::System.Func<global::Sekai.MasterMusicVocalCharacterModel, bool> _003C_003E9__23_3;

			public static global::System.Func<global::Sekai.MasterMusicVocalCharacterModel, int> _003C_003E9__23_4;

			public static global::System.Func<global::Sekai.Mysekai.MysekaiMusicRecordModel, int> _003C_003E9__31_0;

			public static global::System.Func<global::Sekai.Mysekai.MysekaiMusicRecordModel, int> _003C_003E9__31_1;

			public static global::System.Func<global::Sekai.Mysekai.MysekaiMusicRecordModel, long> _003C_003E9__31_2;

			public static global::System.Func<global::Sekai.Mysekai.MysekaiMusicRecordModel, int> _003C_003E9__31_3;

			public static global::System.Func<global::Sekai.Mysekai.MysekaiMusicRecordModel, string> _003C_003E9__31_4;

			public static global::System.Func<global::Sekai.Mysekai.MysekaiMusicRecordModel, int> _003C_003E9__31_5;

			internal bool _003CIsTabFilterExist_003Eb__21_1(global::Sekai.MasterMusicVocalModel vocal)
			{
				global::Sekai.MusicVocalType musicVocalType = vocal.MusicVocalType;
				return (musicVocalType == global::Sekai.MusicVocalType.sekai) | (musicVocalType == global::Sekai.MusicVocalType.instrumental);
			}

			internal bool _003CIsCharacterExist_003Eb__23_0(global::Sekai.MasterMusicVocalModel vocal)
			{
				return vocal.SpecialSeasonId == 0;
			}

			internal global::System.Collections.Generic.IEnumerable<global::Sekai.MasterMusicVocalCharacterModel> _003CIsCharacterExist_003Eb__23_1(global::Sekai.MasterMusicVocalModel vocal)
			{
				return vocal.Characters;
			}

			internal bool _003CIsCharacterExist_003Eb__23_2(global::Sekai.MasterMusicVocalCharacterModel y)
			{
				return y.CharacterType == global::Sekai.CharacterType.outside_character;
			}

			internal bool _003CIsCharacterExist_003Eb__23_3(global::Sekai.MasterMusicVocalCharacterModel character)
			{
				return character.CharacterType == global::Sekai.CharacterType.game_character;
			}

			internal int _003CIsCharacterExist_003Eb__23_4(global::Sekai.MasterMusicVocalCharacterModel character)
			{
				return character.CharacterId;
			}

			internal int _003CSortDisplayDataList_003Eb__31_0(MysekaiMusicRecordModel x)
			{
				return x.Seq;
			}

			internal int _003CSortDisplayDataList_003Eb__31_1(MysekaiMusicRecordModel x)
			{
				return x.SelectedId;
			}

			internal long _003CSortDisplayDataList_003Eb__31_2(MysekaiMusicRecordModel x)
			{
				return x.PublishedAt;
			}

			internal int _003CSortDisplayDataList_003Eb__31_3(MysekaiMusicRecordModel x)
			{
				return x.Seq;
			}

			internal string _003CSortDisplayDataList_003Eb__31_4(MysekaiMusicRecordModel x)
			{
				return x.Pronunciation;
			}

			internal int _003CSortDisplayDataList_003Eb__31_5(MysekaiMusicRecordModel x)
			{
				return x.Seq;
			}
		}

		private readonly MysekaiBGMSelectView _mysekaiBGMSelectView;

		private readonly BGMSelectModel _bgmSelectModel;

		private global::System.Threading.CancellationTokenSource _recordAnimationTokenSource;

		public BGMSelectPresenter(MysekaiBGMSelectView view)
		{
			_mysekaiBGMSelectView = view;
			_bgmSelectModel = new BGMSelectModel();
		}

		private global::Sekai.CategoryTabType[] CreateFilteringTabDataList()
		{
			global::System.Collections.Generic.List<global::Sekai.CategoryTabType> list = new global::System.Collections.Generic.List<global::Sekai.CategoryTabType>();
			list.Add(global::Sekai.CategoryTabType.ALL);
			list.Add(global::Sekai.CategoryTabType.BGM);
			list.Add(global::Sekai.CategoryTabType.VOCALOID);
			list.Add(global::Sekai.CategoryTabType.LIGHT_MUSIC_CLUB);
			list.Add(global::Sekai.CategoryTabType.IDOL);
			list.Add(global::Sekai.CategoryTabType.STREET);
			list.Add(global::Sekai.CategoryTabType.THEME_PARK);
			list.Add(global::Sekai.CategoryTabType.SCHOOL_REFUSAL);
			list.Add(global::Sekai.CategoryTabType.OTHER);
			return list.ToArray();
		}

		public void Initialize(int mysekaiSiteId, int musicPlayFixtureId, int musicPlayFixtureColorId)
		{
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			bgmSelectModel._mysekaiSiteId = mysekaiSiteId;
			bgmSelectModel._musicPlayFixtureId = musicPlayFixtureId;
			bgmSelectModel._musicPlayFixtureColorId = musicPlayFixtureColorId;
			bgmSelectModel._recordSettingDataList = MysekaiRecordSettingDataList.GetOrCreateSettingDataList();
			LoadSettingFromSaveData();
			Resume(isInit: true);
		}

		public void Resume(bool isInit = false)
		{
			_bgmSelectModel._filterData = BGMFilterData.LoadFromStorage();
			UpdateFilterIcon();
			CreateData();
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			if (bgmSelectModel.selectMusicCellData != null)
			{
				if (bgmSelectModel.displayCellDataList.All((MysekaiMusicRecordModel x) =>
				{
					global::Sekai.MusicViewDataBase selectMusicCellData = _bgmSelectModel.selectMusicCellData;
					return x.SelectedId != selectMusicCellData.SelectedId;
				}))
				{
					bgmSelectModel = _bgmSelectModel;
					bgmSelectModel.selectMusicCellData = bgmSelectModel.displayCellDataList.FirstOrDefault();
				}
			}
			else
			{
				bgmSelectModel.selectMusicCellData = bgmSelectModel.displayCellDataList.FirstOrDefault();
			}
			SetupFilterContent();
			InitBGMPlayerView(isInit);
			SetSortOptions();
			SetFilterButton();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.SetFadeTime(0.3f);
			MysekaiBGMSelectView mysekaiBGMSelectView = _mysekaiBGMSelectView;
			global::Sekai.MysekaiMusicRecordSelectLastSettingData settingDataConfig = _bgmSelectModel.lastSelectedMusicSelectLastConfig.SettingDataConfig;
			mysekaiBGMSelectView.musicSelect.Initialize(settingDataConfig.MusicSelectViewMode, OnSelectMusic);
			MysekaiBGMSelectView mysekaiBGMSelectView2 = _mysekaiBGMSelectView;
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> displayCellDataList = _bgmSelectModel.displayCellDataList;
			mysekaiBGMSelectView2.musicSelect.Setup(displayCellDataList.ToArray(), global::Sekai.MusicDifficulty.none, global::Sekai.MusicPlayType.solo, global::Sekai.LiveType.none, _bgmSelectModel.selectMusicCellData, global::Sekai.MusicSelect.CellViewMode.MV);
		}

		private void SetFilterButton()
		{
			_mysekaiBGMSelectView.filterButton.RemoveAllAndAddListener(OnClickFilter);
		}

		public void Setup()
		{
			SetupBGMPlayerView();
			if (_bgmSelectModel._isPlayingRecord)
			{
				PlaySelectBgm();
			}
		}

		private void CreateData()
		{
			CreateTabData();
			_bgmSelectModel.displayCellDataList = CreateDisplayMusicData();
		}

		private void CreateSelectMusicCellData()
		{
			if (_bgmSelectModel.displayCellDataList.IsNullOrEmpty())
			{
				_bgmSelectModel.selectMusicCellData = null;
			}
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			global::Sekai.MusicViewDataBase selectMusicCellData = bgmSelectModel.selectMusicCellData;
			if (selectMusicCellData == null || selectMusicCellData.SelectedId == 0)
			{
				bool flag = bgmSelectModel.displayCellDataList.IsNullOrEmpty();
				BGMSelectModel bgmSelectModel2 = _bgmSelectModel;
				if (flag)
				{
					bgmSelectModel2.selectMusicCellData = null;
				}
				else
				{
					bgmSelectModel2.selectMusicCellData = bgmSelectModel2.displayCellDataList.First();
				}
			}
		}

		private void UpdateSettingBGMData()
		{
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			int num = bgmSelectModel.settingMusicCellData?.SelectedId ?? 0;
			foreach (MysekaiMusicRecordModel musicAllCellData in bgmSelectModel.musicAllCellDataList)
			{
				musicAllCellData.IsSettingBGM = _bgmSelectModel._isPlayingRecord && musicAllCellData.SelectedId == num;
			}
		}

		private void SetupFilterContent()
		{
			_mysekaiBGMSelectView.freeWordFilterContent.OnFiltered = (string freeWord) =>
			{
				UpdateMusicListView();
			};
		}

		private void SetSortOptions()
		{
			_mysekaiBGMSelectView.sortDropDown.ClearOptions();
			global::Sekai.UI.CustomDropdown sortDropDown = _mysekaiBGMSelectView.sortDropDown;
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(global::Sekai.WordingManager.Get("WORD_DEFAULT"));
			list.Add(global::Sekai.WordingManager.Get("WORD_PUBLISHED_ORDER"));
			list.Add(global::Sekai.WordingManager.Get("WORD_ALPHABETICAL_ORDER"));
			sortDropDown.AddOptions(list);
			_mysekaiBGMSelectView.sortDropDown.onValueChanged.RemoveAllListeners();
			MysekaiBGMSelectView mysekaiBGMSelectView = _mysekaiBGMSelectView;
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			mysekaiBGMSelectView.sortDropDown.value = (int)bgmSelectModel.sortKey;
			_mysekaiBGMSelectView.sortDropDown.onValueChanged.AddListener(OnChangeSort);
		}

		private void OnChangeSort(int index)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
			_bgmSelectModel.sortKey = (global::Sekai.MusicVideoSortKey)index;
			UpdateMusicListView();
		}

		private void UpdateFilterIcon()
		{
			if (!(_mysekaiBGMSelectView.filterOnImage == null) && !(_mysekaiBGMSelectView.filterOffImage == null))
			{
				bool flag = _bgmSelectModel._filterData?.IsFiltered ?? false;
				_mysekaiBGMSelectView.filterOnImage.enabled = flag;
				_mysekaiBGMSelectView.filterOffImage.enabled = !flag;
			}
		}

		private void OnClickFilter()
		{
			BGMFilterDialog bGMFilterDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<BGMFilterDialog>(global::Sekai.DialogType.BGMFilterDialog, OnConfirmBGMFilterDialog, null);
			if (!(bGMFilterDialog == null))
			{
				bGMFilterDialog.Setup();
			}
		}

		private void OnConfirmBGMFilterDialog()
		{
			global::Sekai.MysekaiMusicRecordSelectLastConfig lastSelectedMusicSelectLastConfig = _bgmSelectModel.lastSelectedMusicSelectLastConfig;
			global::Sekai.MusicSelect musicSelect = _mysekaiBGMSelectView.musicSelect;
			lastSelectedMusicSelectLastConfig.SettingDataConfig.MusicSelectViewMode = musicSelect.MusicSelectViewMode;
			Resume();
		}

		private void OnSelectMusic(global::Sekai.MusicViewDataBase musicData)
		{
			_bgmSelectModel.selectMusicCellData = musicData;
			_bgmSelectModel._isPlayingRecord = true;
			_mysekaiBGMSelectView.musicSelect.SetMysekaiSettingBGM();
			SetupBGMPlayerView();
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> CreateDisplayMusicData()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> list = SortDisplayDataList(GetFilteredCellDataList(_bgmSelectModel.categoryTabType), _bgmSelectModel.sortKey);
			foreach (MysekaiMusicRecordModel item in list)
			{
				BGMSelectModel bgmSelectModel = _bgmSelectModel;
				if (bgmSelectModel == null)
				{
					throw new global::System.NullReferenceException();
				}
				bool isSettingBGM;
				if (item == null)
				{
					isSettingBGM = false;
				}
				else
				{
					global::Sekai.MusicViewDataBase settingMusicCellData = bgmSelectModel.settingMusicCellData;
					isSettingBGM = settingMusicCellData != null && settingMusicCellData.SelectedId == item.SelectedId;
				}
				item.IsSettingBGM = isSettingBGM;
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> GetFilteredCellDataList(global::Sekai.CategoryTabType categoryTabType)
		{
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> musicAllCellDataList = bgmSelectModel.musicAllCellDataList;
			BGMFilterData filterData = bgmSelectModel._filterData;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel>();
			foreach (MysekaiMusicRecordModel item in musicAllCellDataList)
			{
				if (IsTabFilterExist(categoryTabType, item) && IsFilterDialogExist(categoryTabType, item, filterData))
				{
					list.Add(item);
				}
			}
			return list;
		}

		private bool IsTabFilterExist(global::Sekai.CategoryTabType categoryTabType, MysekaiMusicRecordModel data)
		{
			MysekaiMusicRecordModel mysekaiMusicRecordModel = data;
			if (mysekaiMusicRecordModel == null)
			{
				return false;
			}
			if (mysekaiMusicRecordModel.IsSoundTrack)
			{
				if (categoryTabType == global::Sekai.CategoryTabType.BGM || categoryTabType == global::Sekai.CategoryTabType.ALL)
				{
					if (!_mysekaiBGMSelectView.freeWordFilterContent.IsFiltered)
					{
						return true;
					}
					global::Sekai.FreeWordFilterContent freeWordFilterContent = _mysekaiBGMSelectView.freeWordFilterContent;
					if (data.ContainsWord(freeWordFilterContent.FreeWord))
					{
						return true;
					}
				}
			}
			else if (categoryTabType != global::Sekai.CategoryTabType.BGM && data.IsPublished)
			{
				if (_mysekaiBGMSelectView.freeWordFilterContent.IsFiltered)
				{
					global::Sekai.FreeWordFilterContent freeWordFilterContent2 = _mysekaiBGMSelectView.freeWordFilterContent;
					if (!data.ContainsWord(freeWordFilterContent2.FreeWord))
					{
						return false;
					}
				}
				global::Sekai.MasterMusicTag[] masterMusicTags = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicTags(global::Sekai.MusicUtility.GetMusicTagByCategoryType(categoryTabType));
				if (!masterMusicTags.IsNullOrEmpty() && !masterMusicTags.All((global::Sekai.MasterMusicTag tag) => data.MasterMusicAll.Music.Id != tag.musicId))
				{
					if (categoryTabType != global::Sekai.CategoryTabType.VOCALOID)
					{
						return true;
					}
					if (!data.MasterMusicAll.MusicVocals.Any((global::Sekai.MasterMusicVocalModel vocal) =>
					{
						global::Sekai.MusicVocalType musicVocalType = vocal.MusicVocalType;
						return (musicVocalType == global::Sekai.MusicVocalType.sekai) | (musicVocalType == global::Sekai.MusicVocalType.instrumental);
					}))
					{
						return true;
					}
				}
			}
			return false;
		}

		private static bool IsFilterDialogExist(global::Sekai.CategoryTabType categoryTabType, MysekaiMusicRecordModel musicRecordModel, BGMFilterData filterData)
		{
			if (filterData != null)
			{
				if (!filterData.IsFiltered || musicRecordModel.MusicTrackType != global::Sekai.MysekaiMusicTrackType.music_sound_track)
				{
					if (filterData.MusicSelectMusicFilterType == global::Sekai.MusicSelectMusicFilterType.NewlyWrittenMusic)
					{
						global::Sekai.MasterMusicAllModel masterMusicAll = musicRecordModel.MasterMusicAll;
						if (masterMusicAll == null)
						{
							return false;
						}
						global::Sekai.MasterMusicModel music = masterMusicAll.Music;
						if (music == null)
						{
							return false;
						}
						bool isNewlyWrittenMusic = music.IsNewlyWrittenMusic;
						bool? flag = null;
						flag = isNewlyWrittenMusic;
						if ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) < 256u)
						{
							return false;
						}
					}
					if (categoryTabType > global::Sekai.CategoryTabType.THEME_PARK)
					{
						if (categoryTabType == global::Sekai.CategoryTabType.BGM)
						{
							return true;
						}
					}
					else if (musicRecordModel.MusicTrackType == global::Sekai.MysekaiMusicTrackType.music_sound_track)
					{
						return true;
					}
					if (!IsCharacterExist(musicRecordModel, filterData))
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		private static bool IsCharacterExist(MysekaiMusicRecordModel musicRecordModel, BGMFilterData filterData)
		{
			if (musicRecordModel.MusicTrackType == global::Sekai.MysekaiMusicTrackType.music_sound_track)
			{
				return false;
			}
			global::System.Collections.Generic.List<global::Sekai.MasterMusicVocalCharacterModel> source = musicRecordModel.MasterMusicAll.MusicVocals.Where((global::Sekai.MasterMusicVocalModel vocal) => vocal.SpecialSeasonId == 0).SelectMany((global::Sekai.MasterMusicVocalModel vocal) => vocal.Characters).ToList();
			if (!filterData.VirtualSingerOutSide || !source.Any((global::Sekai.MasterMusicVocalCharacterModel y) => y.CharacterType == global::Sekai.CharacterType.outside_character))
			{
				if (filterData.UnCheckedCharacterIds.IsNullOrEmpty())
				{
					return true;
				}
				return !(from character in source
					where character.CharacterType == global::Sekai.CharacterType.game_character
					select character.CharacterId).Distinct().ToList().All(((global::System.Collections.Generic.IEnumerable<int>)filterData.UnCheckedCharacterIds).Contains<int>);
			}
			return true;
		}

		private void CreateTabData()
		{
			_bgmSelectModel.categoryTabCellDataList = CreateFilteringTabDataList();
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			if (!bgmSelectModel.categoryTabCellDataList.Contains(bgmSelectModel.categoryTabType))
			{
				BGMSelectModel bgmSelectModel2 = _bgmSelectModel;
				global::Sekai.MysekaiMusicRecordSelectLastConfig lastSelectedMusicSelectLastConfig = bgmSelectModel2.lastSelectedMusicSelectLastConfig;
				bgmSelectModel2.categoryTabType = global::Sekai.CategoryTabType.ALL;
				lastSelectedMusicSelectLastConfig.SettingDataConfig.CategoryTabType = global::Sekai.CategoryTabType.ALL;
			}
			_mysekaiBGMSelectView.categoryTabList.OnSelectCategory = OnSelectCellCategoryTabList;
			MysekaiBGMSelectView mysekaiBGMSelectView = _mysekaiBGMSelectView;
			BGMSelectModel bgmSelectModel3 = _bgmSelectModel;
			mysekaiBGMSelectView.categoryTabList.Initialize(bgmSelectModel3.categoryTabCellDataList, bgmSelectModel3.categoryTabType);
		}

		private void OnSelectCellCategoryTabList(global::Sekai.CategoryTabType tabType)
		{
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			bool flag = bgmSelectModel.categoryTabCellDataList.Contains(tabType);
			BGMSelectModel bgmSelectModel2 = _bgmSelectModel;
			if (flag)
			{
				bgmSelectModel.categoryTabType = tabType;
			}
			else
			{
				bgmSelectModel.categoryTabType = bgmSelectModel2.categoryTabCellDataList[0];
			}
			bgmSelectModel2.lastSelectedMusicSelectLastConfig.SettingDataConfig.CategoryTabType = bgmSelectModel2.categoryTabType;
			UpdateMusicListView(changeCategory: true);
		}

		private void SaveSelectedConfig()
		{
			global::Sekai.MysekaiMusicRecordSelectLastConfig mysekaiMusicRecordSelectLastConfig = new global::Sekai.MysekaiMusicRecordSelectLastConfig();
			global::Sekai.MusicSelect musicSelect = _mysekaiBGMSelectView.musicSelect;
			global::Sekai.MysekaiMusicRecordSelectLastSettingData settingDataConfig = mysekaiMusicRecordSelectLastConfig.SettingDataConfig;
			settingDataConfig.MusicSelectViewMode = musicSelect.MusicSelectViewMode;
			settingDataConfig.CategoryTabType = _bgmSelectModel.categoryTabType;
			mysekaiMusicRecordSelectLastConfig.Save();
		}

		private void LoadSettingFromSaveData()
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			bgmSelectModel.sortKey = applicationLocalSettings.MusicVideoSort;
			bgmSelectModel.lastSelectedMusicSelectLastConfig = new global::Sekai.MysekaiMusicRecordSelectLastConfig();
			BGMSelectModel bgmSelectModel2 = _bgmSelectModel;
			global::Sekai.CategoryTabType categoryTabType = bgmSelectModel2.lastSelectedMusicSelectLastConfig.SettingDataConfig.CategoryTabType;
			MysekaiBGMSelectSortFilterDataModel sortFilterDataModel = bgmSelectModel2._sortFilterDataModel;
			bgmSelectModel2.categoryTabType = categoryTabType;
			bgmSelectModel2.musicAllCellDataList = MysekaiBGMSelectUtility.CreateMusicRecordModelList(sortFilterDataModel);
			_bgmSelectModel.displayCellDataList = CreateDisplayMusicData();
			BGMSelectModel bgmSelectModel3 = _bgmSelectModel;
			(MysekaiMusicRecordModel, bool) defaultSelectedData = MysekaiBGMSelectUtility.GetDefaultSelectedData(bgmSelectModel3._mysekaiSiteId, bgmSelectModel3.musicAllCellDataList);
			BGMSelectModel bgmSelectModel4 = _bgmSelectModel;
			if (defaultSelectedData.Item2)
			{
				(bgmSelectModel4.settingMusicCellData, _) = defaultSelectedData;
			}
			else
			{
				bgmSelectModel4.settingMusicCellData = null;
			}
			(_bgmSelectModel.selectMusicCellData, _) = defaultSelectedData;
			_bgmSelectModel._isPlayingRecord = defaultSelectedData.Item2;
			CreateSelectMusicCellData();
		}

		private void InitBGMPlayerView(bool isInit)
		{
			if (isInit)
			{
				_mysekaiBGMSelectView.bgmPlayerView.Init(PlaySelectBgm, PlayDefaultBGM);
			}
			SetupBGMPlayerView();
		}

		private void SetupBGMPlayerView()
		{
			if (_mysekaiBGMSelectView.bgmPlayerView == null)
			{
				return;
			}
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			bool isSettingMusic;
			if (bgmSelectModel._isPlayingRecord)
			{
				global::Sekai.MusicViewDataBase settingMusicCellData = bgmSelectModel.settingMusicCellData;
				if (settingMusicCellData == null)
				{
					isSettingMusic = false;
				}
				else
				{
					global::Sekai.MusicViewDataBase selectMusicCellData = bgmSelectModel.selectMusicCellData;
					isSettingMusic = selectMusicCellData != null && settingMusicCellData.SelectedId == selectMusicCellData.SelectedId;
				}
			}
			else
			{
				isSettingMusic = false;
			}
			global::Sekai.MusicViewDataBase selectMusicCellData2 = bgmSelectModel.selectMusicCellData;
			MysekaiBGMPlayerViewDataModel mysekaiBGMPlayerViewDataModel = MysekaiBGMSelectUtility.CreateBGMPlayerViewDataModel((selectMusicCellData2 == null) ? null : (selectMusicCellData2 as MysekaiMusicRecordModel), isSettingMusic, OnSwitchPlayStatus, ShowChangeVocalDialog);
			_mysekaiBGMSelectView.bgmPlayerView.Setup(mysekaiBGMPlayerViewDataModel);
			global::Cysharp.Threading.Tasks.UniTask task;
			if (mysekaiBGMPlayerViewDataModel != null)
			{
				PlaySelectBgm();
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _recordAnimationTokenSource);
				MysekaiBGMSelectView mysekaiBGMSelectView = _mysekaiBGMSelectView;
				global::System.Threading.CancellationTokenSource recordAnimationTokenSource = _recordAnimationTokenSource;
				task = mysekaiBGMSelectView.bgmPlayerView.PlayResumeAsync(recordAnimationTokenSource.Token);
			}
			else
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _recordAnimationTokenSource);
				task = PlayOutAsync(_recordAnimationTokenSource.Token);
			}
			task.Forget();
		}

		public void Dispose()
		{
			if (_bgmSelectModel.settingMusicCellData != null)
			{
				PlaySettingBgm();
			}
			else
			{
				PlayDefaultBGM();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.SetFadeTime(1f);
			_bgmSelectModel._recordSettingDataList.SaveToStorage();
			_mysekaiBGMSelectView.bgmPlayerView.Dispose();
			UnloadAssetBundle();
			SaveSelectedConfig();
			_mysekaiBGMSelectView.freeWordFilterContent.Clear();
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> SortDisplayDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> cellDatas, global::Sekai.MusicVideoSortKey musicSelectSortType)
		{
			object source2;
			switch (musicSelectSortType)
			{
			default:
				source2 = cellDatas;
				break;
			case global::Sekai.MusicVideoSortKey.Default:
			{
				global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> source = cellDatas.OrderBy((MysekaiMusicRecordModel x) => x.Seq);
				global::System.Func<global::Sekai.Mysekai.MysekaiMusicRecordModel, int> func = (MysekaiMusicRecordModel x) => x.SelectedId;
				source2 = source.ThenBy(func);
				break;
			}
			case global::Sekai.MusicVideoSortKey.DeliveryOrder:
			{
				global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> source = cellDatas.OrderBy((MysekaiMusicRecordModel x) => x.PublishedAt);
				global::System.Func<global::Sekai.Mysekai.MysekaiMusicRecordModel, int> func = (MysekaiMusicRecordModel x) => x.Seq;
				source2 = source.ThenBy(func);
				break;
			}
			case global::Sekai.MusicVideoSortKey.AlphabeticalOrder:
			{
				global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> source = cellDatas.OrderBy((MysekaiMusicRecordModel x) => x.Pronunciation);
				global::System.Func<global::Sekai.Mysekai.MysekaiMusicRecordModel, int> func = (MysekaiMusicRecordModel x) => x.Seq;
				source2 = source.ThenBy(func);
				break;
			}
			}
			return ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel>)source2).ToList();
		}

		private void UpdateMusicListView(bool changeCategory = false)
		{
			_bgmSelectModel.displayCellDataList = CreateDisplayMusicData();
			UpdateHighlightedCellData(changeCategory);
			MysekaiBGMSelectView mysekaiBGMSelectView = _mysekaiBGMSelectView;
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> displayCellDataList = _bgmSelectModel.displayCellDataList;
			mysekaiBGMSelectView.musicSelect.UpdateMusicDataList(displayCellDataList.ToArray(), global::Sekai.MusicDifficulty.none, _bgmSelectModel.selectMusicCellData);
			SetupBGMPlayerView();
		}

		private void UpdateHighlightedCellData(bool changeCategory = false)
		{
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			global::Sekai.MusicViewDataBase selectMusicCellData = bgmSelectModel.selectMusicCellData;
			if (selectMusicCellData != null)
			{
				if (selectMusicCellData.MasterMusicAll == null)
				{
					bgmSelectModel.selectMusicCellData = null;
					return;
				}
				MysekaiMusicRecordModel mysekaiMusicRecordModel = bgmSelectModel.displayCellDataList.FirstOrDefault((MysekaiMusicRecordModel data) =>
				{
					global::Sekai.MasterMusicAllModel masterMusicAll = data.MasterMusicAll;
					if (masterMusicAll == null)
					{
						return false;
					}
					return data.MasterMusicVocal != null && masterMusicAll.Id == _bgmSelectModel.selectMusicCellData.MasterMusicAll.Id;
				});
				BGMSelectModel bgmSelectModel2 = _bgmSelectModel;
				if (mysekaiMusicRecordModel == null && !changeCategory)
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> list = SortDisplayDataList(bgmSelectModel2.musicAllCellDataList.ToList(), _bgmSelectModel.sortKey);
					int num = global::System.Array.FindIndex(list.ToArray(), (MysekaiMusicRecordModel t) => t == _bgmSelectModel.selectMusicCellData);
					if (num != -1)
					{
						MysekaiMusicRecordModel mysekaiMusicRecordModel4;
						if (num + 1 < list.Count)
						{
							int num2 = num + 1;
							MysekaiMusicRecordModel mysekaiMusicRecordModel2 = null;
							while (true)
							{
								MysekaiMusicRecordModel mysekaiMusicRecordModel3 = list[num2];
								global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.MysekaiMusicRecordModel> enumerator;
								global::System.Exception ex2;
								if (mysekaiMusicRecordModel3 != null && mysekaiMusicRecordModel3.MasterMusicAll != null)
								{
									enumerator = _bgmSelectModel.displayCellDataList.GetEnumerator();
									try
									{
										while (enumerator.MoveNext())
										{
											mysekaiMusicRecordModel4 = enumerator.Current;
											if (mysekaiMusicRecordModel4.MasterMusicAll != null && mysekaiMusicRecordModel4.MasterMusicVocal != null && mysekaiMusicRecordModel3.MasterMusicAll.Id == mysekaiMusicRecordModel4.MasterMusicAll.Id)
											{
												goto IL_02ff;
											}
										}
									}
									catch (global::System.Exception ex)
									{
										ex2 = ex;
										goto IL_0342;
									}
									ex2 = null;
									goto IL_0342;
								}
								mysekaiMusicRecordModel4 = mysekaiMusicRecordModel2;
								goto IL_03ae;
								IL_02ff:
								num2 = list.Count;
								if (enumerator != null)
								{
									ex2 = null;
									goto IL_036a;
								}
								ex2 = null;
								goto IL_0379;
								IL_03ae:
								if (num2 + 1 >= list.Count)
								{
									break;
								}
								num2++;
								mysekaiMusicRecordModel2 = mysekaiMusicRecordModel4;
								continue;
								IL_0379:
								if (ex2 == null)
								{
									goto IL_03ae;
								}
								throw ex2;
								IL_0342:
								if (enumerator != null)
								{
									mysekaiMusicRecordModel4 = mysekaiMusicRecordModel2;
								}
								else
								{
									mysekaiMusicRecordModel4 = mysekaiMusicRecordModel2;
									goto IL_0379;
								}
								IL_036a:
								enumerator.Dispose();
								goto IL_0379;
							}
						}
						else
						{
							mysekaiMusicRecordModel4 = null;
						}
						_bgmSelectModel.selectMusicCellData = mysekaiMusicRecordModel4;
					}
					else
					{
						_bgmSelectModel.selectMusicCellData = null;
					}
				}
				else
				{
					bgmSelectModel2.selectMusicCellData = mysekaiMusicRecordModel;
				}
			}
			else
			{
				bgmSelectModel.selectMusicCellData = null;
			}
		}

		public void LoadAssetBundle()
		{
			_mysekaiBGMSelectView.bgmPlayerView.LoadAssetBundle();
		}

		public void UnloadAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/ui/mysekai_bgm_select", unloadLoadedAssets: true);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
			global::Sekai.LruAssetCache.MusicJacket.Clear();
		}

		public void OnFinishStartAnimation()
		{
			if (_bgmSelectModel.selectMusicCellData != null)
			{
				UpdateSettingBGMData();
				SetupBGMPlayerView();
				if (_bgmSelectModel._isPlayingRecord)
				{
					_mysekaiBGMSelectView.bgmPlayerView.SetPlaying();
				}
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayOutAsync(global::System.Threading.CancellationToken token)
		{
			await _mysekaiBGMSelectView.bgmPlayerView.PlayPauseAsync(token);
			await _mysekaiBGMSelectView.bgmPlayerView.PlayOutAsync(token);
		}

		private void SwitchBGMStatus()
		{
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			bool isPlayingRecord = bgmSelectModel._isPlayingRecord;
			if (isPlayingRecord)
			{
				global::Sekai.MusicViewDataBase settingMusicCellData = bgmSelectModel.settingMusicCellData;
				global::Sekai.MusicViewDataBase selectMusicCellData = bgmSelectModel.selectMusicCellData;
				if (selectMusicCellData != settingMusicCellData)
				{
					bgmSelectModel.settingMusicCellData = selectMusicCellData;
				}
				else
				{
					bgmSelectModel._isPlayingRecord = (byte)(sbyte)((isPlayingRecord ? 1u : 0u) ^ 1u) != 0;
					bgmSelectModel.settingMusicCellData = null;
				}
			}
			else
			{
				bgmSelectModel.settingMusicCellData = bgmSelectModel.selectMusicCellData;
				bgmSelectModel._isPlayingRecord = true;
			}
			UpdateBGMStatus();
			_mysekaiBGMSelectView.musicSelect.SetMysekaiSettingBGM();
		}

		private void UpdateBGMStatus()
		{
			bool isPlayingRecord = _bgmSelectModel._isPlayingRecord;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _recordAnimationTokenSource);
			MysekaiBGMSelectView mysekaiBGMSelectView = _mysekaiBGMSelectView;
			global::System.Threading.CancellationTokenSource recordAnimationTokenSource = _recordAnimationTokenSource;
			MysekaiBGMPlayerView bgmPlayerView = mysekaiBGMSelectView.bgmPlayerView;
			global::System.Threading.CancellationToken token = recordAnimationTokenSource.Token;
			((!isPlayingRecord) ? bgmPlayerView.PlayPauseAsync(token) : bgmPlayerView.PlayResumeAsync(token)).Forget();
			UpdateSettingBGMData();
			SetupBGMPlayerView();
		}

		private void PlaySelectBgm()
		{
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			global::Sekai.MusicViewDataBase selectMusicCellData = bgmSelectModel.selectMusicCellData;
			if (selectMusicCellData != null)
			{
				bgmSelectModel.IsSelectBgmPlaying = true;
				PlayBgm(selectMusicCellData as MysekaiMusicRecordModel);
			}
		}

		private void PlaySettingBgm()
		{
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			global::Sekai.MusicViewDataBase settingMusicCellData = bgmSelectModel.settingMusicCellData;
			if (settingMusicCellData != null)
			{
				bgmSelectModel.IsSelectBgmPlaying = true;
				PlayBgm(settingMusicCellData as MysekaiMusicRecordModel);
			}
		}

		private void PlayBgm(MysekaiMusicRecordModel model)
		{
			if (model != null)
			{
				string item = model.BGMResourceInfo.Item1;
				string item2 = model.BGMResourceInfo.Item2;
				if ((!(item == null) || !(item2 == null)) && !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.IsPlayingBGM(item, item2))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.PlayBGMAsync(_bgmSelectModel._mysekaiSiteId, model).Forget();
				}
			}
		}

		private void PlayDefaultBGM()
		{
			_bgmSelectModel.IsSelectBgmPlaying = false;
			MysekaiBGMManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance;
			int mysekaiSiteId = _bgmSelectModel._mysekaiSiteId;
			instance.PlayDefaultBGMAsync(mysekaiSiteId, SiteEnvironmentUtility.GetSiteEnvironmentId(mysekaiSiteId)).Forget();
		}

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteMysekaiMusicPlaySetApiIfNeeded()
		{
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			global::Sekai.MusicViewDataBase settingMusicCellData = bgmSelectModel.settingMusicCellData;
			int mysekaiSiteId = bgmSelectModel._mysekaiSiteId;
			int musicPlayFixtureId = bgmSelectModel._musicPlayFixtureId;
			int musicPlayFixtureColorId = bgmSelectModel._musicPlayFixtureColorId;
			if (settingMusicCellData != null)
			{
				await MysekaiBGMSelectUtility.ExecuteMysekaiMusicPlaySetApiIfNeeded(mysekaiSiteId, musicPlayFixtureId, musicPlayFixtureColorId, settingMusicCellData as MysekaiMusicRecordModel);
			}
			else
			{
				await MysekaiBGMSelectUtility.ExecuteMysekaiMusicPlayEjectApiIfNeeded(mysekaiSiteId, musicPlayFixtureId, musicPlayFixtureColorId);
			}
		}

		private void OnSwitchPlayStatus()
		{
			SwitchBGMStatus();
			SetupBGMPlayerView();
		}

		private void ShowChangeVocalDialog()
		{
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			global::Sekai.MusicViewDataBase selectMusicCellData = bgmSelectModel.selectMusicCellData;
			if (!(selectMusicCellData is MysekaiMusicRecordModel))
			{
				throw new global::System.NullReferenceException();
			}
			if (((MysekaiMusicRecordModel)selectMusicCellData).MusicVocalId.HasValue)
			{
				bgmSelectModel._changeVocalDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiBGMSelectChangeVocalDialog>(null, null, allowCloseExternal: true, global::Sekai.DialogType.MysekaiBGMSelectChangeVocalDialog);
				SetupChangeVocalDialog(((MysekaiMusicRecordModel)selectMusicCellData).MusicVocalId.Value);
			}
		}

		private void SetupChangeVocalDialog(int selectedVocalId)
		{
			MysekaiBGMSelectChangeVocalListCellData[] cellDataList = MysekaiBGMSelectUtility.CreateBGMSelectChangeVocalListCellDataList(_bgmSelectModel.selectMusicCellData.MusicId, selectedVocalId, OnChangedVocal);
			_bgmSelectModel._changeVocalDialog.Setup(cellDataList);
		}

		private void OnChangedVocal(int vocalId)
		{
			BGMSelectModel bgmSelectModel = _bgmSelectModel;
			global::Sekai.MusicViewDataBase selectMusicCellData = bgmSelectModel.selectMusicCellData;
			MysekaiRecordSettingDataList recordSettingDataList = bgmSelectModel._recordSettingDataList;
			int selectedId = (selectMusicCellData as MysekaiMusicRecordModel).SelectedId;
			MysekaiRecordSettingData orCreateSettingData = recordSettingDataList.GetOrCreateSettingData(selectedId);
			orCreateSettingData.VocalId = vocalId;
			_bgmSelectModel._recordSettingDataList.UpdateSettingData(selectedId, orCreateSettingData);
			((MysekaiMusicRecordModel)selectMusicCellData).SetupMusicVocalInfo(vocalId);
			SetupChangeVocalDialog(vocalId);
			global::Sekai.MusicViewDataBase settingMusicCellData = _bgmSelectModel.settingMusicCellData;
			int num2;
			bool flag;
			if (settingMusicCellData != null)
			{
				int musicId = settingMusicCellData.MusicId;
				int? num = null;
				num = musicId;
				bool hasValue = num.HasValue;
				num2 = num.GetValueOrDefault();
				flag = hasValue;
			}
			else
			{
				flag = false;
				num2 = 0;
			}
			int musicId2 = selectMusicCellData.MusicId;
			if (flag && musicId2 == num2)
			{
				_bgmSelectModel.settingMusicCellData = selectMusicCellData;
			}
			_bgmSelectModel._isPlayingRecord = true;
			UpdateBGMStatus();
			SetupBGMPlayerView();
			BGMSelectModel bgmSelectModel2 = _bgmSelectModel;
			bgmSelectModel2.musicAllCellDataList = MysekaiBGMSelectUtility.CreateMusicRecordModelList(bgmSelectModel2._sortFilterDataModel);
			UpdateMusicListView();
			BGMSelectModel bgmSelectModel3 = _bgmSelectModel;
			if (bgmSelectModel3.settingMusicCellData == bgmSelectModel3.selectMusicCellData)
			{
				ExecuteMysekaiMusicPlaySetApiIfNeeded().Forget();
			}
		}
	}
}
