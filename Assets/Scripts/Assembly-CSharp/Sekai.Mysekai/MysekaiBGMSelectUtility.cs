using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Service;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public static class MysekaiBGMSelectUtility
	{
		public static void MoveScreenLayerMysekaiBGMSelect(int mysekaiSiteId, FixtureController musicPlayFixtureController)
		{
			if (MysekaiFixtureUtility.IsMusicPlay(musicPlayFixtureController.FixtureId))
			{
				ScreenLayerMysekaiBGMSelectBootData bootArg = new ScreenLayerMysekaiBGMSelectBootData(mysekaiSiteId, musicPlayFixtureController.FixtureId, musicPlayFixtureController.ColorId);
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiBGMSelect, bootArg);
			}
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting GetMusicPlayFixtureSetting(int mysekaiSiteId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMusicPlayFixtureSetting(mysekaiSiteId);
		}

		private static global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[] GetMusicPlayFixtureSettings()
		{
			global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[] array;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == global::Sekai.SceneManager.Scene.Mysekai)
			{
				if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
				{
					array = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMusicPlayFixtureSettings;
				}
				else
				{
					array = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.UserMysekaiMusicPlayFixtureSettings?.ToArray();
					if (array == null)
					{
						array = global::System.Array.Empty<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting>();
					}
				}
			}
			else
			{
				array = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMusicPlayFixtureSettings;
			}
			return array;
		}

		public static global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSettingList ConvertMusicPlaySettingsToFixtureSettingList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSetting> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSetting>();
			global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting[] musicPlayFixtureSettings = GetMusicPlayFixtureSettings();
			if (musicPlayFixtureSettings != null)
			{
				if (musicPlayFixtureSettings.Length < 1)
				{
					return new global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSettingList
					{
						SettingList = list
					};
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting userMysekaiMusicPlayFixtureSetting = musicPlayFixtureSettings[(nint)num];
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					int musicVocalId = userMysekaiMusicPlayFixtureSetting.musicVocalId;
					bool isInstrumental = userMysekaiMusicPlayFixtureSetting.isInstrumental;
					int mysekaiSiteId = userMysekaiMusicPlayFixtureSetting.mysekaiSiteId;
					int mysekaiMusicRecordId = userMysekaiMusicPlayFixtureSetting.mysekaiMusicRecordId;
					list.Add(new global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSetting
					{
						mysekaiSiteId = mysekaiSiteId,
						mysekaiMusicRecordId = mysekaiMusicRecordId,
						musicVocalId = musicVocalId,
						isInstrumental = isInstrumental
					});
					if (num2 + 1 >= musicPlayFixtureSettings.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return new global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSettingList
				{
					SettingList = list
				};
			}
			return new global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSettingList
			{
				SettingList = list
			};
		}

		public static (MysekaiMusicRecordModel, bool) GetDefaultSelectedData(int mysekaiSiteId, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> musicRecordModelList)
		{
			global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting musicPlayFixtureSetting = GetMusicPlayFixtureSetting(mysekaiSiteId);
			MysekaiMusicRecordModel mysekaiMusicRecordModel = ((musicPlayFixtureSetting != null) ? musicRecordModelList.FirstOrDefault((MysekaiMusicRecordModel x) =>
			{
				global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting userMysekaiMusicPlayFixtureSetting = musicPlayFixtureSetting;
				return x.SelectedId == userMysekaiMusicPlayFixtureSetting.mysekaiMusicRecordId;
			}) : null);
			bool item;
			if (mysekaiMusicRecordModel != null)
			{
				item = true;
			}
			else
			{
				mysekaiMusicRecordModel = musicRecordModelList.FirstOrDefault();
				item = false;
			}
			(MysekaiMusicRecordModel, bool) tuple = default;
			return (mysekaiMusicRecordModel, item);
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> CreateMusicRecordModelList(MysekaiBGMSelectSortFilterDataModel sortFilterDataModel)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel>();
			global::Sekai.ApiData.MasterMysekaiMusicRecord[] masterMysekaiMusicRecords = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiMusicRecords;
			int num = masterMysekaiMusicRecords.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MysekaiMusicRecordModel mysekaiMusicRecordModel;
					try
					{
						mysekaiMusicRecordModel = new MysekaiMusicRecordModel(masterMysekaiMusicRecords[(nint)num2].id);
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
						goto IL_01fa;
					}
					if (mysekaiMusicRecordModel.InPossession && (!sortFilterDataModel.IsSettingFreeWord || mysekaiMusicRecordModel.ContainsWord(sortFilterDataModel.FreeWordFilterSetting)))
					{
						MysekaiBGMSelectTabType tabType = sortFilterDataModel.TabType;
						if (tabType == MysekaiBGMSelectTabType.ALL)
						{
							list.Add(mysekaiMusicRecordModel);
							goto IL_01fa;
						}
						if (tabType == MysekaiBGMSelectTabType.SOUNDTRACK)
						{
							if (mysekaiMusicRecordModel.IsSoundTrack)
							{
								list.Add(mysekaiMusicRecordModel);
							}
						}
						else if (IsValidMusicRecordModel(mysekaiMusicRecordModel, tabType))
						{
							list.Add(mysekaiMusicRecordModel);
						}
					}
					IL_01fa:
					int num4 = masterMysekaiMusicRecords.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> source;
			global::System.Func<global::Sekai.Mysekai.MysekaiMusicRecordModel, int> keySelector;
			switch (sortFilterDataModel.SortType)
			{
			case MysekaiBGMSelectSortType.Default:
				source = from x in list
					orderby x.MusicTrackType, x.Seq
					select x;
				keySelector = (MysekaiMusicRecordModel x) => x.SelectedId;
				break;
			default:
				return list;
			case MysekaiBGMSelectSortType.AlphabeticalOrder:
				source = from x in list
					orderby x.MusicTrackType, x.Pronunciation
					select x;
				keySelector = (MysekaiMusicRecordModel x) => x.SelectedId;
				break;
			}
			return source.ThenBy(keySelector).ToList();
		}

		private static bool IsValidMusicRecordModel(MysekaiMusicRecordModel musicRecordModel, MysekaiBGMSelectTabType tabType)
		{
			if (!musicRecordModel.IsSoundTrack)
			{
				try
				{
					global::Sekai.CategoryTabType categoryTabType = ConvertCategoryTabType(tabType);
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicUtility).TypeHandle);
					global::Sekai.MusicTag musicTagByCategoryType = global::Sekai.MusicUtility.GetMusicTagByCategoryType(categoryTabType);
					return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicTags(musicTagByCategoryType).Any((global::Sekai.MasterMusicTag x) =>
					{
						MysekaiMusicRecordModel mysekaiMusicRecordModel = musicRecordModel;
						return x.musicId == mysekaiMusicRecordModel.SelectedId;
					});
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			return false;
		}

		private static global::Sekai.CategoryTabType ConvertCategoryTabType(MysekaiBGMSelectTabType tabType)
		{
			if ((uint)(tabType + -2) < 7u)
			{
				return (global::Sekai.CategoryTabType)(tabType + -1);
			}
			throw new global::System.ArgumentException($"未対応のMysekaiBGMSelectTabTypeです: {tabType}");
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBGMSelectListCellData> CreateListCellDataList(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> filteredMusicRecordModelList, MysekaiMusicRecordModel selectedMusicRecordModel, bool isPlaying, global::System.Action<int> onSelected)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBGMSelectListCellData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBGMSelectListCellData>();
			foreach (MysekaiMusicRecordModel filteredMusicRecordModel in filteredMusicRecordModelList)
			{
				MysekaiBGMSelectListCellData mysekaiBGMSelectListCellData = CreateListCellData(filteredMusicRecordModel, selectedMusicRecordModel, isPlaying, onSelected);
				if (mysekaiBGMSelectListCellData != null)
				{
					list.Add(mysekaiBGMSelectListCellData);
				}
			}
			return list;
		}

		private static MysekaiBGMSelectListCellData CreateListCellData(MysekaiMusicRecordModel musicRecordModel, MysekaiMusicRecordModel selectedMusicRecordModel, bool isPlaying, global::System.Action<int> onSelected)
		{
			return new MysekaiBGMSelectListCellData(CreateListCellCommonData(musicRecordModel, selectedMusicRecordModel, isPlaying, musicRecordModel.SelectedId != selectedMusicRecordModel.SelectedId, onSelected));
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBGMSelectGridCellDataGroup> CreateGridCellDataList(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> filteredMusicRecordModelList, MysekaiMusicRecordModel selectedMusicRecordModel, bool isPlaying, int gridSize, global::System.Action<int> onSelected)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBGMSelectGridCellDataGroup> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBGMSelectGridCellDataGroup>();
			foreach (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> item in filteredMusicRecordModelList.ToList().Chunk(gridSize))
			{
				MysekaiBGMSelectGridCellDataGroup mysekaiBGMSelectGridCellDataGroup = CreateGridCellData(item, selectedMusicRecordModel, isPlaying, onSelected);
				if (mysekaiBGMSelectGridCellDataGroup != null)
				{
					list.Add(mysekaiBGMSelectGridCellDataGroup);
				}
			}
			return list;
		}

		private static MysekaiBGMSelectGridCellDataGroup CreateGridCellData(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> musicRecordModelList, MysekaiMusicRecordModel selectedMusicRecordModel, bool isPlaying, global::System.Action<int> onSelected)
		{
			return new MysekaiBGMSelectGridCellDataGroup(musicRecordModelList.Select((MysekaiMusicRecordModel x) => new MysekaiBGMSelectGridCellData(CreateListCellCommonData(x, selectedMusicRecordModel, isPlaying, shouldShowJacket: true, onSelected))).ToArray());
		}

		private static MysekaiBGMSelectListCellCommonData CreateListCellCommonData(MysekaiMusicRecordModel musicRecordModel, MysekaiMusicRecordModel selectedMusicRecordModel, bool isPlaying, bool shouldShowJacket, global::System.Action<int> onSelected)
		{
			int selectedId = musicRecordModel.SelectedId;
			int selectedId2 = selectedMusicRecordModel.SelectedId;
			return new MysekaiBGMSelectListCellCommonData(selectedId, musicRecordModel.MusicTitle, musicRecordModel.MusicTrackType, musicRecordModel.JacketResourceInfo.Item1, musicRecordModel.JacketResourceInfo.Item2, selectedId == selectedId2 && isPlaying, selectedId == selectedId2, shouldShowJacket, onSelected);
		}

		public static MysekaiBGMPlayerViewDataModel CreateBGMPlayerViewDataModel(MysekaiMusicRecordModel musicRecordModel, bool isSettingMusic, global::System.Action onSwitchPlayStatus, global::System.Action onChangeVocal)
		{
			if (musicRecordModel != null)
			{
				global::Sekai.MusicInfoContent.ViewData musicInfoContentViewData = new global::Sekai.MusicInfoContent.ViewData(musicArtistName: musicRecordModel.MusicArtistName, musicVocalName: musicRecordModel.MusicVocalName, musicTitle: musicRecordModel.MusicTitle);
				global::Sekai.MysekaiMusicTrackType musicTrackType = musicRecordModel.MusicTrackType;
				string item = musicRecordModel.JacketResourceInfo.Item1;
				string item2 = musicRecordModel.JacketResourceInfo.Item2;
				global::Sekai.MasterMusicAllModel masterMusicAll = musicRecordModel.MasterMusicAll;
				bool existsMultipleMusicVocals = musicRecordModel.ExistsMultipleMusicVocals;
				int musicCollaborationId;
				global::Sekai.MasterMusicAllModel masterMusicAll2;
				if (masterMusicAll != null)
				{
					musicCollaborationId = masterMusicAll.Music.MusicCollaborationId;
					masterMusicAll2 = musicRecordModel.MasterMusicAll;
				}
				else
				{
					musicCollaborationId = 0;
					masterMusicAll2 = null;
				}
				return new MysekaiBGMPlayerViewDataModel(musicTrackType, item, item2, musicInfoContentViewData, isSettingMusic, onSwitchPlayStatus, existsMultipleMusicVocals, onChangeVocal, musicCollaborationId, masterMusicAll2);
			}
			return null;
		}

		public static MysekaiBGMSelectChangeVocalListCellData[] CreateBGMSelectChangeVocalListCellDataList(int musicId, int selectedVocalId, global::System.Action<int> onSelected)
		{
			global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
			if (masterMusicAll == null)
			{
				return null;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBGMSelectChangeVocalListCellData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBGMSelectChangeVocalListCellData>();
			global::Sekai.MasterMusicAllModel masterMusicAllModel = new global::Sekai.MasterMusicAllModel(masterMusicAll);
			global::Sekai.UserMusic userMusic = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics.FirstOrDefault((global::Sekai.UserMusic x) => x.musicId == musicId);
			global::Sekai.MasterSpecialSeason currentSpecialSeason = global::Sekai.SpecialSeasonUtility.GetCurrentSpecialSeason();
			int num2;
			bool flag;
			if (currentSpecialSeason != null)
			{
				int id = currentSpecialSeason.id;
				int? num = null;
				num = id;
				bool hasValue = num.HasValue;
				num2 = num.GetValueOrDefault();
				flag = hasValue;
			}
			else
			{
				flag = false;
				num2 = 0;
			}
			foreach (global::Sekai.MasterMusicVocalModel mv in masterMusicAllModel.MusicVocals.OrderBy((global::Sekai.MasterMusicVocalModel x) => x.Seq))
			{
				global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserMusicVocal> userMusicVocals = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicVocals(musicId);
				global::Sekai.MasterMusicVocalModel masterMusicVocalModel = mv;
				if (masterMusicVocalModel.MusicVocalType == global::Sekai.MusicVocalType.streaming_live)
				{
					if (userMusicVocals == null || userMusicVocals.All((global::Sekai.UserMusicVocal v) =>
					{
						global::Sekai.MasterMusicVocalModel masterMusicVocalModel2 = mv;
						return v.musicVocalId != masterMusicVocalModel2.Id;
					}))
					{
						continue;
					}
					masterMusicVocalModel = mv;
				}
				// ReSekai: the April Fools versions are listed all year (the game: only in their season, where they still come first).
				if (masterMusicVocalModel.SpecialSeasonId >= 1 && flag && mv.SpecialSeasonId == num2)
				{
					list.Insert(0, CreateBGMSelectChangeVocalListCellData(userMusic, mv, selectedVocalId, onSelected));
				}
				else
				{
					list.Add(CreateBGMSelectChangeVocalListCellData(userMusic, mv, selectedVocalId, onSelected));
				}
			}
			return list.ToArray();
		}

		private static MysekaiBGMSelectChangeVocalListCellData CreateBGMSelectChangeVocalListCellData(global::Sekai.UserMusic userMusic, global::Sekai.MasterMusicVocalModel vocalModel, int selectedVocalId, global::System.Action<int> onSelected)
		{
			return new MysekaiBGMSelectChangeVocalListCellData(isReleased: userMusic != null && (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicVocals(userMusic.musicId)?.Any((global::Sekai.UserMusicVocal x) =>
			{
				global::Sekai.MasterMusicVocal masterMusicVocal = vocalModel.MasterMusicVocal;
				return x.musicVocalId == masterMusicVocal.id;
			}) ?? false), caption: vocalModel.Caption, vocalText: global::Sekai.MusicUtility.GetVocalOrHyphenText(vocalModel), isSelected: vocalModel.Id == selectedVocalId, releaseConditionId: vocalModel.ReleaseConditionId, onSelected: () =>
			{
				onSelected?.Invoke(vocalModel.Id);
			});
		}

		public static MysekaiBGMSelectTabListCellData[] CreateBGMSelectTabListCellDataList(MysekaiBGMSelectTabType selectedTabType, global::System.Action<global::Sekai.Mysekai.MysekaiBGMSelectTabType> onSelected)
		{
			global::System.Array values = global::System.Enum.GetValues(typeof(MysekaiBGMSelectTabType));
			global::System.Func<global::Sekai.Mysekai.MysekaiBGMSelectTabType, global::Sekai.Mysekai.MysekaiBGMSelectTabListCellData> selector = (MysekaiBGMSelectTabType x) => CreateBGMSelectTabListCellData(x, selectedTabType, onSelected);
			MysekaiBGMSelectTabType[] array;
			if (values != null)
			{
				array = values as MysekaiBGMSelectTabType[];
				if (array == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				array = null;
			}
			return array.Select(selector).ToArray();
		}

		private static MysekaiBGMSelectTabListCellData CreateBGMSelectTabListCellData(MysekaiBGMSelectTabType tabType, MysekaiBGMSelectTabType selectedTabType, global::System.Action<global::Sekai.Mysekai.MysekaiBGMSelectTabType> onSelected)
		{
			MysekaiBGMSelectTabType tabType2 = tabType;
			string text = string.Empty;
			string iconSpriteName;
			if ((uint)tabType <= 8u)
			{
				switch (tabType)
				{
				case MysekaiBGMSelectTabType.OTHER:
				{
					string text2 = global::Sekai.WordingManager.Get("WORD_MUSIC_CATEGORY_OTHER");
					iconSpriteName = text;
					text = text2;
					break;
				}
				case MysekaiBGMSelectTabType.SCHOOL_REFUSAL:
					iconSpriteName = "icon_unit_" + global::Sekai.UnitUtility.GetImageRuleName(global::Sekai.UnitType.school_refusal) + "_wh";
					break;
				case MysekaiBGMSelectTabType.THEME_PARK:
					iconSpriteName = "icon_unit_" + global::Sekai.UnitUtility.GetImageRuleName(global::Sekai.UnitType.theme_park) + "_wh";
					break;
				case MysekaiBGMSelectTabType.STREET:
					iconSpriteName = "icon_unit_" + global::Sekai.UnitUtility.GetImageRuleName(global::Sekai.UnitType.street) + "_wh";
					break;
				case MysekaiBGMSelectTabType.IDOL:
					iconSpriteName = "icon_unit_" + global::Sekai.UnitUtility.GetImageRuleName(global::Sekai.UnitType.idol) + "_wh";
					break;
				case MysekaiBGMSelectTabType.LIGHT_MUSIC_CLUB:
					iconSpriteName = "icon_unit_" + global::Sekai.UnitUtility.GetImageRuleName(global::Sekai.UnitType.light_sound) + "_wh";
					break;
				case MysekaiBGMSelectTabType.VOCALOID:
					iconSpriteName = "icon_unit_" + global::Sekai.UnitUtility.GetImageRuleName(global::Sekai.UnitType.piapro) + "_wh";
					break;
				case MysekaiBGMSelectTabType.SOUNDTRACK:
				{
					string text2 = global::Sekai.WordingManager.Get("WORD_BGM");
					iconSpriteName = text;
					text = text2;
					break;
				}
				default:
				{
					string text2 = global::Sekai.WordingManager.Get("WORD_MUSIC_CATEGORY_ALL");
					iconSpriteName = text;
					text = text2;
					break;
				}
				}
			}
			else
			{
				iconSpriteName = text;
			}
			return new MysekaiBGMSelectTabListCellData(tabType2 == selectedTabType, () =>
			{
				onSelected?.Invoke(tabType2);
			}, text, iconSpriteName);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ExecuteMysekaiMusicPlaySetApiIfNeeded(int mysekaiSiteId, int musicPlayFixtureId, int musicPlayFixtureColorId, MysekaiMusicRecordModel musicRecordModel)
		{
			int selectedId = musicRecordModel.SelectedId;
			global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting musicPlayFixtureSetting = GetMusicPlayFixtureSetting(mysekaiSiteId);
			if (musicPlayFixtureSetting != null)
			{
				int? num = musicPlayFixtureSetting.mysekaiMusicRecordId;
				if (num.HasValue && selectedId == num.GetValueOrDefault())
				{
					if (musicRecordModel.IsSoundTrack)
					{
						return;
					}
					bool hasValue = musicRecordModel.MusicVocalId.HasValue;
					int valueOrDefault = musicRecordModel.MusicVocalId.GetValueOrDefault();
					global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting musicPlayFixtureSetting2 = GetMusicPlayFixtureSetting(mysekaiSiteId);
					int num3;
					bool flag;
					if (musicPlayFixtureSetting2 != null)
					{
						int? num2 = musicPlayFixtureSetting2.musicVocalId;
						bool hasValue2 = num2.HasValue;
						num3 = num2.GetValueOrDefault();
						flag = hasValue2;
					}
					else
					{
						flag = false;
						num3 = 0;
					}
					if (hasValue == flag && valueOrDefault == num3)
					{
						return;
					}
				}
			}
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiMusicPlaySetService().Execute(mysekaiSiteId, musicPlayFixtureId, musicPlayFixtureColorId, musicRecordModel);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendChangeRoomBGM();
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					return;
				}
				throw ex;
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ExecuteMysekaiMusicPlayEjectApiIfNeeded(int mysekaiSiteId, int musicPlayFixtureId, int musicPlayFixtureColorId)
		{
			if (GetMusicPlayFixtureSetting(mysekaiSiteId) == null)
			{
				return;
			}
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiMusicPlayEjectService().Execute(mysekaiSiteId, musicPlayFixtureId, musicPlayFixtureColorId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendChangeRoomBGM();
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					return;
				}
				throw ex;
			}
		}
	}
}
