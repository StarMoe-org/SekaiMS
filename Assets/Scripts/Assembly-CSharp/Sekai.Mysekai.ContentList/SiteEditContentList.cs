using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public sealed class SiteEditContentList : ContentListBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsLeftTabListController _tabListController;

		[global::UnityEngine.SerializeField]
		private SiteEditFixtureContentListView _fixtureContentListView;

		[global::UnityEngine.SerializeField]
		private SiteEditCustomFixtureOrnamentCollectionList _collectionContentList;

		[global::UnityEngine.SerializeField]
		private SiteEditCustomFixtureOrnamentPenlightList _penlightContentList;

		[global::UnityEngine.SerializeField]
		private SiteEditCustomFixtureOrnamentHonorList _honorContentList;

		[global::UnityEngine.SerializeField]
		private SiteEditCustomFixtureOrnamentRecordList _recordContentListView;

		[global::UnityEngine.SerializeField]
		private SiteEditCustomFixtureOrnamentPhotoList _photoContentListView;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> _tabCellDataList;

		private ContentTabViewData _selectedTabCellData;

		private SiteEditContentListViewBase _selectedContentListView;

		private global::System.Func<bool> _onSelectTab;

		public SiteEditContentListViewBase SelectedContentListView => _selectedContentListView;

		public override void Initialize()
		{
			base.Initialize();
			_fixtureContentListView.Initialize(contentListType, OnSelectFixture);
			_collectionContentList.Initialize(OnSelectCustomFixtureOrnament);
			_penlightContentList.Initialize(OnSelectCustomFixtureOrnament);
			_honorContentList.Initialize(OnSelectCustomFixtureOrnament);
			_recordContentListView.Initialize(OnSelectCustomFixtureOrnament);
			_photoContentListView.Initialize(OnSelectCustomFixtureOrnament);
			InitializeTab();
			UpdateView();
		}

		private void OnEnable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.UpdateFixtureCount, OnUpdateFixtureCount);
		}

		private void OnDisable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.UpdateFixtureCount, OnUpdateFixtureCount);
		}

		public override void Hide()
		{
			base.Hide();
			_tabListController.gameObject.SetActive(value: false);
		}

		public override void Show()
		{
			base.Show();
			_tabListController.gameObject.SetActive(value: true);
		}

		public void ChangeTabParent(global::UnityEngine.Transform transform, bool isActive)
		{
			_tabListController.gameObject.SetActive(isActive);
			_tabListController.transform.SetParent(transform);
		}

		public void SetOnTryShowSelector(global::System.Func<bool> onSelectTab)
		{
			_onSelectTab = onSelectTab;
		}

		private void InitializeTab()
		{
			_tabCellDataList = GenerateTabCellDataList(contentListType);
			SetupMissionInfoForSideTab();
			SetupGenreTabLocked();
			_selectedTabCellData = _tabCellDataList.FirstOrDefault();
			_tabListController.OnSelectCell = OnSelectGenre;
			_tabListController.OnSelectedCell = OnSelectTab;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> tabCellDataList = _tabCellDataList;
			_tabListController.Initialize(tabCellDataList.OfType<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData>().ToArray(), _selectedTabCellData);
			_tabListController.SetDisplayingSubTab(isActive: false);
		}

		public override void SetOnSearch(global::System.Action onSearch)
		{
			_fixtureContentListView.SetOnSearch(onSearch);
		}

		private void SetupGenreTabLocked()
		{
			foreach (ContentTabViewData tabCellData in _tabCellDataList)
			{
				if (tabCellData.SubTabListViewData.IsNullOrEmpty())
				{
					continue;
				}
				global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData[] subTabListViewData = tabCellData.SubTabListViewData;
				if (subTabListViewData.Length < 1)
				{
					continue;
				}
				long num = 0L;
				while (true)
				{
					SetupSubGenreTabLocked(subTabListViewData[(nint)num]);
					if (num + 1L >= subTabListViewData.Length)
					{
						break;
					}
					num++;
				}
			}
		}

		private void SetupSubGenreTabLocked(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData subTabCellData)
		{
			global::Sekai.ApiData.MasterMysekaiFixtureSubGenre mysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(subTabCellData.Id);
			if (mysekaiFixtureSubGenre == null)
			{
				return;
			}
			string key;
			switch (mysekaiFixtureSubGenre.SubGenreType)
			{
			default:
				return;
			case global::Sekai.MysekaiFixtureSubGenreType.mysekai_music_record:
				if (base.contentListType == ContentListType.Wall)
				{
					return;
				}
				subTabCellData.IsLocked = true;
				subTabCellData.ShowsLockBalloon = true;
				key = "MSG_VALID_SET_UP_IN_WALL";
				break;
			case global::Sekai.MysekaiFixtureSubGenreType.mysekai_photo:
			{
				ContentListType contentListType = base.contentListType;
				if (contentListType == ContentListType.OutDoor || contentListType == ContentListType.Floor)
				{
					return;
				}
				subTabCellData.IsLocked = true;
				subTabCellData.ShowsLockBalloon = true;
				key = "MSG_VALID_SET_UP_IN_FLOOR";
				break;
			}
			}
			subTabCellData.LockBalloonText = global::Sekai.WordingManager.Get(key);
		}

		public override void UpdateView()
		{
			SetupMissionInfoForSideTab();
			HideContentListAll();
			ContentTabViewData selectedTabCellData = _selectedTabCellData;
			SiteEditContentListViewBase selectedContentListView;
			if (selectedTabCellData.IsSub)
			{
				global::Sekai.ApiData.MasterMysekaiFixtureSubGenre mysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(_selectedTabCellData.Id);
				if (mysekaiFixtureSubGenre != null)
				{
					global::Sekai.MysekaiFixtureSubGenreType subGenreType = mysekaiFixtureSubGenre.SubGenreType;
					global::Sekai.MysekaiFixtureSubGenreType? mysekaiFixtureSubGenreType = null;
					mysekaiFixtureSubGenreType = subGenreType;
					if (!mysekaiFixtureSubGenreType.HasValue)
					{
						_fixtureContentListView.SetTabCellData(_selectedTabCellData);
					}
					else
					{
						if ((uint)(mysekaiFixtureSubGenreType.GetValueOrDefault() + -1) <= 6u)
						{
							switch (mysekaiFixtureSubGenreType.GetValueOrDefault() + -1)
							{
							case global::Sekai.MysekaiFixtureSubGenreType.honor:
								selectedContentListView = _recordContentListView;
								break;
							case global::Sekai.MysekaiFixtureSubGenreType.penlight:
								selectedContentListView = _honorContentList;
								break;
							case global::Sekai.MysekaiFixtureSubGenreType.mysekai_photo:
								selectedContentListView = _penlightContentList;
								break;
							case global::Sekai.MysekaiFixtureSubGenreType.custom_profile_resource_collection_other:
								selectedContentListView = _photoContentListView;
								break;
							case global::Sekai.MysekaiFixtureSubGenreType.custom_profile_resource_collection_acrylic_stand:
							{
								SiteEditCustomFixtureOrnamentCollectionList collectionContentList = _collectionContentList;
								collectionContentList.SetViewType(SiteEditCustomFixtureOrnamentCollectionList.ViewType.OTHER);
								selectedContentListView = collectionContentList;
								break;
							}
							case global::Sekai.MysekaiFixtureSubGenreType.custom_profile_resource_collection_can_badge:
							{
								SiteEditCustomFixtureOrnamentCollectionList collectionContentList = _collectionContentList;
								collectionContentList.SetViewType(SiteEditCustomFixtureOrnamentCollectionList.ViewType.ACRYLIC_STAND);
								selectedContentListView = collectionContentList;
								break;
							}
							default:
							{
								SiteEditCustomFixtureOrnamentCollectionList collectionContentList = _collectionContentList;
								collectionContentList.SetViewType(SiteEditCustomFixtureOrnamentCollectionList.ViewType.CAN_BADGE);
								selectedContentListView = collectionContentList;
								break;
							}
							}
							goto IL_0332;
						}
						_fixtureContentListView.SetTabCellData(_selectedTabCellData);
					}
				}
				else
				{
					_fixtureContentListView.SetTabCellData(_selectedTabCellData);
				}
				selectedContentListView = _fixtureContentListView;
			}
			else
			{
				_fixtureContentListView.SetTabCellData(selectedTabCellData);
				selectedContentListView = _fixtureContentListView;
			}
			IL_0332:
			_selectedContentListView = selectedContentListView;
			_selectedContentListView.Show();
			SiteEditContentListViewBase selectedContentListView2 = _selectedContentListView;
			int num = CalcColumnCount();
			global::Sekai.UI.ListView listView = selectedContentListView2.ListView;
			if (listView.ColumnCount != num)
			{
				listView.ColumnCount = num;
			}
			_selectedContentListView.UpdateView();
		}

		private int CalcColumnCount()
		{
			global::UnityEngine.Rect rect = ((global::UnityEngine.RectTransform)_selectedContentListView.ListView.transform).rect;
			int left = _selectedContentListView.ListView.Padding.left;
			int right = _selectedContentListView.ListView.Padding.right;
			float cellWidth = _selectedContentListView.GetCellWidth();
			global::Sekai.UI.ListView listView = _selectedContentListView.ListView;
			if (listView is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (!(cellWidth + (float)(right + left) <= rect.width))
			{
				return 0;
			}
			float horizontalSpacing = listView.HorizontalSpacing;
			float num = cellWidth + (float)(right + left);
			int num2 = 0;
			while (cellWidth + (horizontalSpacing + num) <= rect.width)
			{
				num = cellWidth + (horizontalSpacing + num);
				num2++;
			}
			return num2 + 1;
		}

		private void SetupMissionInfoForSideTab()
		{
			if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial && !global::Sekai.Mysekai.MysekaiMenuUIContent.TutorialEnableMission)
			{
				return;
			}
			int currentSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId();
			global::Sekai.MysekaiSettableLayoutType settableLayoutType = global::Sekai.Mysekai.MysekaiMissionUtility.ConvertContentTypeToSettableType(contentListType);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData>.Enumerator enumerator = _tabCellDataList.GetEnumerator();
			ContentTabViewData contentTabViewData = null;
			int num = 0;
			ContentTabViewData contentTabViewData2;
			try
			{
				while (true)
				{
					contentTabViewData2 = contentTabViewData;
					if (!enumerator.MoveNext())
					{
						break;
					}
					ContentTabViewData current = enumerator.Current;
					contentTabViewData2 = contentTabViewData;
					global::System.Collections.Generic.List<int> ids = current.ids;
					contentTabViewData2 = contentTabViewData;
					contentTabViewData2 = contentTabViewData;
					int num2 = ids[0];
					contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
					global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
					contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
					global::System.Collections.Generic.List<int> ids2 = current.ids;
					contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
					global::Sekai.Mysekai.MysekaiMissionRequireData mysekaiMissionRequireData = instance.MysekaiMissionRequireData;
					contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
					int mainGenreId = ids2[0];
					contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
					contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
					if (current.isMission = mysekaiMissionRequireData.IsMissionPutMainGenre(mainGenreId))
					{
						global::System.Collections.Generic.List<int> ids3 = current.ids;
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						int mainGenreId2 = ids3[0];
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						if (current.isMission = global::Sekai.Mysekai.MysekaiMissionUtility.AvailableMissionPutFixtureByMainGenre(currentSiteId, mainGenreId2, settableLayoutType))
						{
							global::System.Collections.Generic.List<int> ids4 = current.ids;
							contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
							contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
							if (ids4[0] != 27)
							{
								global::System.Collections.Generic.List<int> ids5 = current.ids;
								contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
								contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
								num = ((ids5[0] != 5) ? (num + 1) : num);
							}
						}
					}
					contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
					if (!current.HasSubData)
					{
						contentTabViewData = ((num2 != 1) ? contentTabViewData : current);
						continue;
					}
					global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData[] subTabListViewData = current.SubTabListViewData;
					contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
					if (subTabListViewData.Length < 1)
					{
						contentTabViewData = ((num2 != 1) ? contentTabViewData : current);
						continue;
					}
					long num3 = 0L;
					while (true)
					{
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = subTabListViewData[(nint)num3];
						if (viewData != null)
						{
							bool flag3 = viewData is ContentTabViewData;
							contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
							if (!flag3)
							{
								throw new global::System.InvalidCastException();
							}
							ContentTabViewData contentTabViewData3 = viewData as ContentTabViewData;
							if (!current.isMission)
							{
								contentTabViewData3.isMission = false;
								goto IL_09ea;
							}
						}
						else
						{
							bool isMission = current.isMission;
							contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
							if (!isMission)
							{
								throw new global::System.NullReferenceException();
							}
						}
						ContentTabViewData contentTabViewData4 = viewData as ContentTabViewData;
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						global::Sekai.UserDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						global::System.Collections.Generic.List<int> ids6 = current.ids;
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						global::Sekai.Mysekai.MysekaiMissionRequireData mysekaiMissionRequireData2 = instance2.MysekaiMissionRequireData;
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						int mainGenreId3 = ids6[0];
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						global::System.Collections.Generic.List<int> ids7 = contentTabViewData4.ids;
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						int subGenreId = ids7[0];
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
						if (contentTabViewData4.isMission = mysekaiMissionRequireData2.IsMissionPutSubGenre(mainGenreId3, subGenreId))
						{
							global::System.Collections.Generic.List<int> ids8 = current.ids;
							contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
							contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
							int mainGenreId4 = ids8[0];
							global::System.Collections.Generic.List<int> ids9 = contentTabViewData4.ids;
							contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
							contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
							int subGenreId2 = ids9[0];
							contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
							if (contentTabViewData4.isMission = global::Sekai.Mysekai.MysekaiMissionUtility.AvailableMissionPutFixtureByMainSubGenre(currentSiteId, mainGenreId4, subGenreId2))
							{
								global::System.Collections.Generic.List<int> ids10 = contentTabViewData4.ids;
								contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
								contentTabViewData2 = ((num2 != 1) ? contentTabViewData : current);
								num -= ((ids10[0] == 30) ? 1 : 0) & 1;
							}
						}
						IL_09ea:
						if (num3 + 1L >= subTabListViewData.Length)
						{
							break;
						}
						num3++;
					}
					contentTabViewData = ((num2 != 1) ? contentTabViewData : current);
				}
				contentTabViewData2 = contentTabViewData;
			}
			finally
			{
				enumerator.Dispose();
			}
			if (contentTabViewData2 != null && num >= 1)
			{
				contentTabViewData2.isMission = true;
			}
		}

		private void OnUpdateFixtureCount(global::Sekai.Mysekai.MysekaiEventDataBase data)
		{
			SetupMissionInfoForSideTab();
			_tabListController.RefreshAllItem();
		}

		public override void UpdateCellDataList()
		{
			_selectedContentListView.UpdateView();
		}

		protected override void UpdateCellDataList(SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
		}

		private void ResetListViewContentPosition()
		{
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		private void OnSelectFixture(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData, int index)
		{
			int index2 = index;
			OnClickCell(thumbnailData, index);
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = thumbnailData.MasterFixture;
			if (masterFixture.FixtureType == global::Sekai.MysekaiFixtureType.surface_appearance)
			{
				_fixtureContentListView.ListView.OnExcuteAllCell((global::Sekai.UI.ListViewItem item, int i) =>
				{
					if (item is not null)
					{
						if (!(item is global::Sekai.UI.FixtureSelectCell))
						{
							throw new global::System.InvalidCastException();
						}
						(item as global::Sekai.UI.FixtureSelectCell).SetSelected(index2 == i);
					}
				});
				masterFixture = thumbnailData.MasterFixture;
			}
			if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsHomeFixture(masterFixture))
			{
				return;
			}
			_fixtureContentListView.ListView.OnExcuteAllCell((global::Sekai.UI.ListViewItem item, int i) =>
			{
				if (item is not null)
				{
					if (!(item is global::Sekai.UI.FixtureSelectCell))
					{
						throw new global::System.InvalidCastException();
					}
					(item as global::Sekai.UI.FixtureSelectCell).SetSelected(isSelected: false);
				}
			});
		}

		private void OnSelectCustomFixtureOrnament(object ornamentData, int index)
		{
			ContentListType contentListType = base.contentListType;
			global::Sekai.MysekaiSettableLayoutType settableLayoutType;
			switch (contentListType)
			{
			default:
				throw new global::System.ArgumentOutOfRangeException($"想定外のContentListTypeです.{contentListType}");
			case ContentListType.Wall:
				settableLayoutType = global::Sekai.MysekaiSettableLayoutType.wall;
				break;
			case ContentListType.OutDoor:
			case ContentListType.Floor:
				settableLayoutType = global::Sekai.MysekaiSettableLayoutType.floor;
				break;
			}
			OnClickCell(new global::Sekai.Mysekai.CustomFixtureOrnamentData(settableLayoutType, ornamentData), index);
		}

		private void OnSelectGenre(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData data)
		{
			ResetListViewContentPosition();
			if (data != null)
			{
				if (!(data is ContentTabViewData))
				{
					throw new global::System.InvalidCastException();
				}
				_selectedTabCellData = data as ContentTabViewData;
			}
			else
			{
				_selectedTabCellData = null;
			}
			ContentTabViewData contentTabViewData = data as ContentTabViewData;
			UpdateView();
			OnSelectTab();
		}

		private void OnSelectTab()
		{
			global::System.Func<bool> onSelectTab = _onSelectTab;
			if (onSelectTab != null && onSelectTab())
			{
				_tabListController.SetExpansionOpenDelay();
			}
		}

		private void HideContentListAll()
		{
			_fixtureContentListView.Hide();
			_collectionContentList.Hide();
			_penlightContentList.Hide();
			_honorContentList.Hide();
			_recordContentListView.Hide();
			_photoContentListView.Hide();
		}

		public override float GetCellWidth()
		{
			return _selectedContentListView.GetCellWidth();
		}

		public override float GetHorizontalSpacing()
		{
			return _selectedContentListView.ListView.HorizontalSpacing;
		}

		public override void ReCreateViewItem(int columCount)
		{
			_selectedContentListView.ReCreateViewItem(columCount);
		}

		public override void ResetContentPositionOnUnScrollable()
		{
			if (!_selectedContentListView.GetScrollable())
			{
				_selectedContentListView.ResetListViewContentPosition();
			}
		}

		public override void OnExcuteAllCell(global::System.Action<global::Sekai.UI.ListViewItem, int> onExcuteAllCell, bool isSetFirstIndex = true)
		{
			_selectedContentListView.ListView.OnExcuteAllCell(onExcuteAllCell, isSetFirstIndex);
		}

		public override void OnExcutePickCell(int index, global::System.Action<global::Sekai.UI.ListViewItem, int> onExcuteCell)
		{
			_selectedContentListView.ListView.OnExcutePickCell(index, onExcuteCell);
		}

		public new void SetOnCreateCell(global::System.Action<int> onCreateCell)
		{
			_selectedContentListView.SetOnCreateCell(onCreateCell);
		}

		public override void Dispose()
		{
			_fixtureContentListView.Dispose();
			_collectionContentList.Dispose();
			_penlightContentList.Dispose();
			_honorContentList.Dispose();
			_recordContentListView.Dispose();
			_photoContentListView.Dispose();
			base.SetOnCreateCell((global::System.Action<int>)null);
		}
	}
}
