using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class FixtureContentList : ContentListBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsFilterButton _searchButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsHashTagFilteredBalloon _hashTagFilteredBalloon;

		[global::UnityEngine.SerializeField]
		private ContentListSortDropDown _sortDropdown;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UIPartsLeftTabListController _tabListController;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh _nothingText;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> tabCellDataList;

		protected readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>();

		protected global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData[] cellDatas;

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellEvent;

		public global::System.Action<global::Sekai.Mysekai.FixtureContentListGenreData> OnSelectGenreAction;

		private global::UnityEngine.Vector2 backupScrollPosition = global::UnityEngine.Vector2.zero;

		private ContentTabViewData selectTabCellData;

		private readonly int TabNoneId;

		private global::Sekai.Mysekai.MysekaiFixtureFilteredData _fixtureFilteredData;

		private global::System.Func<bool> _onTryShowSelector;

		public int SelectTabId => selectTabCellData?.ids.FirstOrDefault() ?? TabNoneId;

		public override void Initialize()
		{
			base.Initialize();
			_sortDropdown.Initialize(contentListType, UpdateCellDataList, new SortType[5]
			{
				SortType.Get,
				SortType.Sequence,
				SortType.Count,
				SortType.AlphabeticalOrder,
				SortType.LayoutCost
			});
			tabCellDataList = GenerateTabCellDataList(contentListType);
			InitListTab();
			UpdateView();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.UpdateFixtureCount, OnCellNotFound);
		}

		private void OnCellNotFound(global::Sekai.Mysekai.MysekaiEventDataBase dataBase)
		{
			if (dataBase == null || !(dataBase is global::Sekai.Mysekai.UpdateFixtureEventData) || !(dataBase is global::Sekai.Mysekai.UpdateFixtureEventData { FixtureId: var fixtureId, TextureId: var textureId } updateFixtureEventData))
			{
				return;
			}
			int fixtureId2 = fixtureId;
			int textureId2 = textureId;
			int? cardId = updateFixtureEventData.CardId;
			bool? isSpecialTraining = updateFixtureEventData.IsSpecialTraining;
			if (cellDataList.FirstOrDefault((global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData) =>
			{
				if (thumbnailData.MasterFixture.id == fixtureId2)
				{
					if (thumbnailData.TextureId != textureId2)
					{
						return false;
					}
					bool hasValue = ((int?)thumbnailData.cardId).HasValue;
					int valueOrDefault = ((int?)thumbnailData.cardId).GetValueOrDefault();
					bool hasValue2 = ((int?)cardId).HasValue;
					if (valueOrDefault != ((int?)cardId).GetValueOrDefault())
					{
						return false;
					}
					if (!(!hasValue ^ hasValue2))
					{
						return false;
					}
					bool? isSpecialTraining2 = thumbnailData.isSpecialTraining;
					bool? flag = isSpecialTraining;
					return (byte)(sbyte)((byte)(sbyte)((byte)(sbyte)((byte)((((uint)((isSpecialTraining2.HasValue ? 1 : 0) | (int)(((isSpecialTraining2 == true) ? 1u : 0u) << 8)) > 255u) ? 1 : 0) & 1) ^ (byte)((((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) ? 1 : 0) & 1)) | (byte)(sbyte)((byte)((isSpecialTraining2.HasValue ? 1 : 0) & 1) ^ (byte)((flag.HasValue ? 1 : 0) & 1))) ^ (byte)1) != 0;
				}
				return false;
			}) != null)
			{
				return;
			}
			global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture mysekaiFixture) => mysekaiFixture.mysekaiFixtureId == fixtureId2 && mysekaiFixture.textureId == textureId2);
			if (userMysekaiFixture == null)
			{
				return;
			}
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = TryConvertUserFixturesToThumbnailData(userMysekaiFixture);
			if (fixtureThumbnailData != null && IsValidFilter(fixtureThumbnailData) && fixtureThumbnailData.quantity >= 1)
			{
				cellDataList.Add(fixtureThumbnailData);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> collection = SortCellDataList(cellDataList, _sortDropdown.SortType, _sortDropdown.SortOrderBy);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = cellDataList;
				int count = list.Count;
				list.Clear();
				if (count > 0)
				{
					list = cellDataList;
				}
				list.AddRange(collection);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list2 = cellDataList;
				listView.CreateViewItem(list2.Count, isSnap: false);
			}
		}

		private static global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData TryConvertUserFixturesToThumbnailData(global::Sekai.ApiData.UserMysekaiFixture fixture)
		{
			if (fixture != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixture.mysekaiFixtureId);
				if (masterFixture == null)
				{
					return null;
				}
				int fixturePlaceableCount = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(fixture.mysekaiFixtureId, fixture.textureId);
				if ((uint)fixturePlaceableCount >> 31 << 31 == 0)
				{
					return new global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData(isMission: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsMissionPutFixture(masterFixture, global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId()), fixtureId: fixture.mysekaiFixtureId, textureId: fixture.textureId, quantity: fixturePlaceableCount);
				}
				return null;
			}
			return null;
		}

		private bool IsValidFilter(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
		{
			if (thumbnailData != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = thumbnailData.MasterFixture;
				if (masterFixture == null)
				{
					return false;
				}
				if (thumbnailData.quantity <= 0)
				{
					if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsHomeFixture(masterFixture))
					{
						return false;
					}
					int fixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture().FixtureId;
					masterFixture = thumbnailData.MasterFixture;
					if (fixtureId != masterFixture.id)
					{
						return false;
					}
				}
				if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsFiltered(masterFixture, _fixtureFilteredData))
				{
					return false;
				}
				if (!IsFilteredByContentListType(thumbnailData))
				{
					return false;
				}
				return IsFilteredByGenreSelection(thumbnailData);
			}
			return false;
		}

		private bool IsFilteredByGenreSelection(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
		{
			return selectTabCellData.ids.Any((int id) => thumbnailData.MysekaiFixtureMainGenreId == id);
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

		public void SetOnTryShowSelector(global::System.Func<bool> onTryShowSelector)
		{
			_onTryShowSelector = onTryShowSelector;
		}

		public override void UpdateView()
		{
			InitListView();
			SetupMissionInfoForSideTab();
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
			_fixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.SiteEdit);
			global::Sekai.Mysekai.MysekaiFixtureFilteredData fixtureFilteredData = _fixtureFilteredData;
			_searchButton.Filter = fixtureFilteredData.IsFiltered;
			SetupTagFilteredBalloon();
		}

		private void SetupMissionInfoForSideTab()
		{
			if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial && !global::Sekai.Mysekai.MysekaiMenuUIContent.TutorialEnableMission)
			{
				return;
			}
			int currentSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId();
			global::Sekai.MysekaiSettableLayoutType settableLayoutType = global::Sekai.Mysekai.MysekaiMissionUtility.ConvertContentTypeToSettableType(contentListType);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData>.Enumerator enumerator = tabCellDataList.GetEnumerator();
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

		private void SetupTagFilteredBalloon()
		{
			if (!global::CP.GameObjectUtility.IsNull(_hashTagFilteredBalloon))
			{
				bool isFilteredTag = _fixtureFilteredData.IsFilteredTag;
				global::Sekai.UI.UIPartsHashTagFilteredBalloon hashTagFilteredBalloon = _hashTagFilteredBalloon;
				if (isFilteredTag)
				{
					hashTagFilteredBalloon.Setup(_fixtureFilteredData.TagIds);
					_hashTagFilteredBalloon.PlayAsync().Forget();
				}
				else
				{
					hashTagFilteredBalloon.Hide();
				}
			}
		}

		public override void SetOnSearch(global::System.Action onSearch)
		{
			_searchButton.SetCallback(onSearch);
		}

		private void InitListView()
		{
			CreateCellDataList();
			base.listView.OnInstantiate = OnInstantiate;
			global::System.Action<global::Sekai.UI.ListViewItem, int> action = OnCreateCellEvent;
			global::Sekai.UI.ListView listView = base.listView;
			if (action == null)
			{
				action = OnCreateCell;
			}
			listView.OnCreateCell = action;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = cellDataList;
			base.listView.CreateViewItem(list.Count);
			base.listView.ScrollRect.OnBeginDragEvent = () =>
			{
				_tabListController.HideSubTabList();
			};
			ResetListViewContentPosition();
			float x = backupScrollPosition.x;
			if (x != 0f || backupScrollPosition.y != 0f)
			{
				global::Sekai.UI.ListView listView2 = base.listView;
				float y = backupScrollPosition.y;
				listView2.SetContentPosition(new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				});
				backupScrollPosition = global::UnityEngine.Vector2.zero;
			}
		}

		private void CreateCellDataList()
		{
			global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData[] first = this.UserCustomFixtureCardArrayToFixtureThumbnailData(instance.UserMysekaiCanvases).ToArray();
			global::Sekai.UserDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			cellDatas = first.Concat(this.UserFixtureArrayToFixtureThumbnailData(instance2.UserMysekaiFixtures)).ToArray();
		}

		private void UpdateFixtureFilteredData()
		{
			_fixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.Craft);
		}

		private void InitListTab()
		{
			_tabListController.OnSelectCell = OnSelectGenre;
			_tabListController.OnSelectedCell = OnSelectTab;
			selectTabCellData = tabCellDataList.First();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list = tabCellDataList;
			_tabListController.Initialize(list.ToArray(), selectTabCellData);
			_tabListController.SetDisplayingSubTab(isActive: false);
		}

		private void OnSelectTab()
		{
			global::System.Func<bool> onTryShowSelector = _onTryShowSelector;
			if (onTryShowSelector != null && onTryShowSelector())
			{
				_tabListController.SetExpansionOpenDelay();
			}
		}

		private global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData[] UserFixtureArrayToFixtureThumbnailData(global::Sekai.ApiData.UserMysekaiFixture[] fixtureList)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>();
			if (fixtureList.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = fixtureList[(nint)num];
					int fixturePlaceableCount = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(userMysekaiFixture.mysekaiFixtureId, userMysekaiFixture.textureId);
					if (fixturePlaceableCount >= 1)
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userMysekaiFixture.mysekaiFixtureId);
						if (masterFixture != null)
						{
							list.Add(new global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData(isMission: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsMissionPutFixture(masterFixture, global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId()), fixtureId: userMysekaiFixture.mysekaiFixtureId, textureId: userMysekaiFixture.textureId, quantity: fixturePlaceableCount));
						}
					}
					if (num2 + 1 >= fixtureList.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		private global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData[] UserCustomFixtureCardArrayToFixtureThumbnailData(global::Sekai.ApiData.UserMysekaiCanvas[] fixtureList)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>();
			if (fixtureList.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas = fixtureList[(nint)num];
					int num3 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetCanvasPlaceableCount(userMysekaiCanvas.mysekaiFixtureId, userMysekaiCanvas.cardId, userMysekaiCanvas.isSpecialTraining);
					if (num3 >= 1)
					{
						list.Add(new global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData(userMysekaiCanvas.mysekaiFixtureId, userMysekaiCanvas.cardId, userMysekaiCanvas.isSpecialTraining, num3));
					}
					if (num2 + 1 >= fixtureList.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		public override void UpdateCellDataList()
		{
			CreateCellDataList();
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
		}

		protected override void UpdateCellDataList(SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			_fixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.Craft);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> collection = SortCellDataList(GetFilteredCellDataList(cellDatas), sortType, sortOrder);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = cellDataList;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = cellDataList;
			}
			list.AddRange(collection);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list2 = cellDataList;
			listView.CreateViewItem(list2.Count);
			ResetListViewContentPosition();
			SetNothingMessage();
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> GetFilteredCellDataList(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData[] cellDatas)
		{
			return cellDatas.Where(CheckCategoryFilter).ToList();
		}

		private bool CheckCategoryFilter(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
		{
			_fixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.SiteEdit);
			if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsFiltered(thumbnailData.MasterFixture, _fixtureFilteredData))
			{
				if (!IsFilteredByContentListType(thumbnailData))
				{
					return false;
				}
				ContentTabViewData contentTabViewData = selectTabCellData;
				bool isSub = contentTabViewData.IsSub;
				global::System.Collections.Generic.List<int> list = contentTabViewData.ids;
				int mysekaiFixtureMainGenreId;
				if (isSub)
				{
					bool flag = list.Any((int v) => v < 2);
					ContentTabViewData contentTabViewData2 = selectTabCellData;
					if (!flag)
					{
						return contentTabViewData2.ids.Any((int v) => thumbnailData.MysekaiFixtureSubGenreId == v);
					}
					global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = thumbnailData;
					list = contentTabViewData2.parentIds;
					mysekaiFixtureMainGenreId = fixtureThumbnailData.MysekaiFixtureMainGenreId;
				}
				else
				{
					mysekaiFixtureMainGenreId = thumbnailData.MysekaiFixtureMainGenreId;
				}
				return CheckParentCategoryFilter(list, mysekaiFixtureMainGenreId);
			}
			return false;
		}

		private bool IsFilteredByContentListType(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
		{
			if (thumbnailData != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = thumbnailData.MasterFixture;
				if (masterFixture == null)
				{
					return false;
				}
				switch (contentListType)
				{
				default:
					return true;
				case ContentListType.Wall:
				{
					global::Sekai.MysekaiSettableLayoutType settableLayoutType2 = masterFixture.SettableLayoutType;
					return ((int)(settableLayoutType2 & global::Sekai.MysekaiSettableLayoutType.road) | (int)((uint)settableLayoutType2 >> 3 << 3)) == 0;
				}
				case ContentListType.OutDoor:
				case ContentListType.Floor:
				{
					if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsGateFixture(masterFixture.id))
					{
						return false;
					}
					global::Sekai.MysekaiSettableLayoutType settableLayoutType = thumbnailData.MasterFixture.SettableLayoutType;
					return ((int)(settableLayoutType & global::Sekai.MysekaiSettableLayoutType.road) | (int)((uint)settableLayoutType >> 3 << 3)) == 1;
				}
				}
			}
			return false;
		}

		private bool CheckParentCategoryFilter(global::System.Collections.Generic.List<int> selectCellIds, int id)
		{
			return selectCellIds.Any((int v) => (v == 1) ? CheckAllCategoryFilter(id) : (id == v));
		}

		private bool CheckAllCategoryFilter(int fixtureCategoryId)
		{
			return tabCellDataList.Where((ContentTabViewData data) => data.ids.Any((int id) => id != 1 && id != 11)).Any((ContentTabViewData data) => data.ids.Any((int v) => fixtureCategoryId == v));
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> SortCellDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> sortList, SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			if ((uint)sortType <= 6u)
			{
				global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> source;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list;
				switch (sortType)
				{
				case SortType.LayoutCost:
					source = sortList.OrderBy(GetSortTypeLayoutCostOrderValue);
					goto IL_01b4;
				case SortType.AlphabeticalOrder:
					source = sortList.OrderBy((global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData sort) => sort.MasterFixture?.pronunciation);
					goto IL_01b4;
				case SortType.Count:
					source = sortList.OrderBy(GetSortTypeCountOrderValue);
					goto IL_01b4;
				case SortType.Get:
					source = sortList.OrderBy(GetSortTypeGetOrderValue);
					goto IL_01b4;
				default:
					source = sortList.OrderBy((global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData sort) =>
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture = sort.MasterFixture;
						int? num;
						if (masterFixture != null)
						{
							int id = masterFixture.id;
							num = null;
							num = id;
						}
						else
						{
							num = null;
						}
						return num;
					});
					goto IL_01b4;
				case SortType.RarityOrder:
					break;
					IL_01b4:
					list = source.ToList();
					if (sortOrder != global::Sekai.SortOrderBy.Asc)
					{
						return global::System.Linq.Enumerable.Reverse(list).ToList();
					}
					return list;
				}
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private long GetSortTypeGetOrderValue(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData sort)
		{
			if (selectTabCellData != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = sort.MasterFixture;
				global::Sekai.UserDataManager instance;
				if (masterFixture != null)
				{
					global::Sekai.MysekaiFixtureType fixtureType = masterFixture.FixtureType;
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
					if (fixtureType == global::Sekai.MysekaiFixtureType.canvas)
					{
						global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas = instance.UserMysekaiCanvases.FirstOrDefault((global::Sekai.ApiData.UserMysekaiCanvas v) =>
						{
							global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = sort.MasterFixture;
							int mysekaiFixtureId = v.mysekaiFixtureId;
							bool flag;
							int num;
							if (masterFixture2 == null)
							{
								flag = false;
								num = 0;
							}
							else
							{
								int id = masterFixture2.id;
								int? num2 = null;
								num2 = id;
								bool hasValue = num2.HasValue;
								num = num2.GetValueOrDefault();
								flag = hasValue;
							}
							return flag && mysekaiFixtureId == num;
						});
						if (userMysekaiCanvas == null)
						{
							return long.MaxValue;
						}
						return userMysekaiCanvas.lastObtainedAt;
					}
				}
				else
				{
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				}
				global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture v) =>
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = sort.MasterFixture;
					int mysekaiFixtureId = v.mysekaiFixtureId;
					bool flag;
					int num;
					if (masterFixture2 == null)
					{
						flag = false;
						num = 0;
					}
					else
					{
						int id = masterFixture2.id;
						int? num2 = null;
						num2 = id;
						bool hasValue = num2.HasValue;
						num = num2.GetValueOrDefault();
						flag = hasValue;
					}
					return flag && mysekaiFixtureId == num;
				});
				if (userMysekaiFixture == null)
				{
					return long.MaxValue;
				}
				return userMysekaiFixture.lastObtainedAt;
			}
			return 2147483647L;
		}

		private int GetSortTypeCountOrderValue(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData sort)
		{
			if (selectTabCellData != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = sort.MasterFixture;
				global::Sekai.UserDataManager instance;
				if (masterFixture != null)
				{
					global::Sekai.MysekaiFixtureType fixtureType = masterFixture.FixtureType;
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
					if (fixtureType == global::Sekai.MysekaiFixtureType.canvas)
					{
						return instance.UserMysekaiCanvases.FirstOrDefault((global::Sekai.ApiData.UserMysekaiCanvas v) =>
						{
							global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = sort.MasterFixture;
							int mysekaiFixtureId = v.mysekaiFixtureId;
							bool flag;
							int num;
							if (masterFixture2 == null)
							{
								flag = false;
								num = 0;
							}
							else
							{
								int id = masterFixture2.id;
								int? num2 = null;
								num2 = id;
								bool hasValue = num2.HasValue;
								num = num2.GetValueOrDefault();
								flag = hasValue;
							}
							return flag && mysekaiFixtureId == num;
						})?.quantity ?? int.MaxValue;
					}
				}
				else
				{
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				}
				return instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture v) =>
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = sort.MasterFixture;
					int mysekaiFixtureId = v.mysekaiFixtureId;
					bool flag;
					int num;
					if (masterFixture2 == null)
					{
						flag = false;
						num = 0;
					}
					else
					{
						int id = masterFixture2.id;
						int? num2 = null;
						num2 = id;
						bool hasValue = num2.HasValue;
						num = num2.GetValueOrDefault();
						flag = hasValue;
					}
					return flag && mysekaiFixtureId == num;
				})?.quantity ?? int.MaxValue;
			}
			return int.MaxValue;
		}

		private int GetSortTypeLayoutCostOrderValue(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData sort)
		{
			if (selectTabCellData != null)
			{
				return sort.MasterFixture?.firstPutCost ?? 0;
			}
			return int.MaxValue;
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
		}

		protected new virtual void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			global::Sekai.UI.FixtureSelectCell cell;
			if (item is not null)
			{
				if (!(item is global::Sekai.UI.FixtureSelectCell))
				{
					throw new global::System.InvalidCastException();
				}
				cell = item as global::Sekai.UI.FixtureSelectCell;
			}
			else
			{
				cell = null;
			}
			global::Sekai.UI.FixtureSelectCell fixtureSelectCell = item as global::Sekai.UI.FixtureSelectCell;
			global::Sekai.UI.FixtureSelectCell fixtureSelectCell2 = cell;
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData data = cellDataList[fixtureSelectCell2.CurrentIndex];
			global::Sekai.UI.FixtureSelectCell fixtureSelectCell3 = cell;
			fixtureSelectCell3.Setup(listIndex, cellDataList[fixtureSelectCell3.CurrentIndex], () =>
			{
				global::Sekai.UI.FixtureSelectCell fixtureSelectCell5 = cell;
				OnClickCell(data, fixtureSelectCell5.CurrentIndex);
			});
			global::Sekai.UI.FixtureSelectCell fixtureSelectCell4 = cell;
			global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase> func = (global::Sekai.Mysekai.MysekaiEventDataBase dataBase) =>
			{
				UpdateCellDataEvent(cell, listIndex, dataBase);
			};
			global::Sekai.Mysekai.MysekaiEventAction mysekaiEventAction = default;
			fixtureSelectCell4.RemoveAllAndSetupEventDispatcher(new global::Sekai.Mysekai.MysekaiEventAction(global::Sekai.Mysekai.MysekaiEventType.UpdateFixtureCount, func));
			base.OnCreateCell(null, listIndex);
		}

		private void UpdateCellDataEvent(global::Sekai.UI.FixtureSelectCell cell, int index, global::Sekai.Mysekai.MysekaiEventDataBase dataBase)
		{
			global::Sekai.Mysekai.UpdateFixtureEventData eventData;
			if (dataBase != null)
			{
				eventData = dataBase as global::Sekai.Mysekai.UpdateFixtureEventData;
				if (dataBase is global::Sekai.Mysekai.UpdateFixtureEventData)
				{
					global::Sekai.Mysekai.UpdateFixtureEventData updateFixtureEventData = dataBase as global::Sekai.Mysekai.UpdateFixtureEventData;
				}
			}
			else
			{
				eventData = null;
			}
			if (eventData == null)
			{
				return;
			}
			if ((global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != global::Sekai.Mysekai.GameStateType.Edit || !global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixture(eventData.FixtureId)) && cellDataList.IsNullOrEmpty() && !cellDataList.Any((global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData cellData) =>
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = cellData.MasterFixture;
				global::Sekai.Mysekai.UpdateFixtureEventData updateFixtureEventData4 = eventData;
				return masterFixture2.id == updateFixtureEventData4.FixtureId && cellData.TextureId == updateFixtureEventData4.TextureId;
			}))
			{
				global::Sekai.Mysekai.FixtureSiteLayoutedManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance;
				global::Sekai.Mysekai.UpdateFixtureEventData updateFixtureEventData2 = eventData;
				int fixturePlaceableCount = instance.GetFixturePlaceableCount(updateFixtureEventData2.FixtureId, updateFixtureEventData2.TextureId);
				if (fixturePlaceableCount >= 1)
				{
					AddListCell(cell, index, eventData, fixturePlaceableCount);
					return;
				}
			}
			int num = index;
			if ((uint)num >> 31 << 31 != 0)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = cellDataList;
			if (num >= list.Count)
			{
				return;
			}
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = list[num];
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = fixtureThumbnailData.MasterFixture;
			global::Sekai.Mysekai.UpdateFixtureEventData updateFixtureEventData3 = eventData;
			if (masterFixture.id == updateFixtureEventData3.FixtureId && fixtureThumbnailData.TextureId == updateFixtureEventData3.TextureId && CheckCategoryFilter(fixtureThumbnailData))
			{
				global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData = RefreshCellData(fixtureThumbnailData);
				global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData2 = thumbnailData;
				if (fixtureThumbnailData2 != null && fixtureThumbnailData2.quantity > 0)
				{
					cellDataList[index] = fixtureThumbnailData2;
					cell.Setup(index, thumbnailData, () =>
					{
						OnClickCell(obj: thumbnailData, index: index);
					});
					return;
				}
				cellDataList.RemoveAt(index);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list2 = cellDataList;
				listView.CreateViewItem(list2.Count, isSnap: false);
				SetNothingMessage();
			}
		}

		private void AddListCell(global::Sekai.UI.FixtureSelectCell cell, int index, global::Sekai.Mysekai.UpdateFixtureEventData eventData, int placeableCount)
		{
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData = RefreshCellData(new global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData(eventData.FixtureId, eventData.TextureId, placeableCount));
			UpdateCellDataList();
			cell.Setup(index, thumbnailData, () =>
			{
				OnClickCell(obj: thumbnailData, index: index);
			});
			if (cellDataList.Count <= 0)
			{
				_nothingText.Show();
			}
		}

		private global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData RefreshCellData(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData cellData)
		{
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = cellData;
			if (fixtureThumbnailData != null)
			{
				if (fixtureThumbnailData.MasterFixture == null)
				{
					return null;
				}
				global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture v) =>
				{
					global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData2 = cellData;
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = fixtureThumbnailData2.MasterFixture;
					return v.mysekaiFixtureId == masterFixture.id && v.textureId == fixtureThumbnailData2.TextureId;
				});
				if (userMysekaiFixture == null)
				{
					return null;
				}
				if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixture(userMysekaiFixture.mysekaiFixtureId))
				{
					return null;
				}
				int fixturePlaceableCount = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(userMysekaiFixture.mysekaiFixtureId, userMysekaiFixture.textureId);
				if ((uint)fixturePlaceableCount >> 31 << 31 == 0)
				{
					return new global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData(isMission: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsMissionPutFixture(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userMysekaiFixture.mysekaiFixtureId), global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId()), fixtureId: userMysekaiFixture.mysekaiFixtureId, textureId: userMysekaiFixture.textureId, quantity: fixturePlaceableCount);
				}
				return null;
			}
			return null;
		}

		private void ResetListViewContentPosition()
		{
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		private bool HasCellDataList()
		{
			return cellDataList.Count < 1;
		}

		private void SetNothingMessage()
		{
			bool active = HasCellDataList();
			_nothingText.gameObject.SetActive(active);
			_nothingText.enabled = active;
		}

		private void ResetBackupScrollPosition()
		{
			backupScrollPosition = global::UnityEngine.Vector2.zero;
		}

		public override void OnClickCell(object obj, int index)
		{
			base.OnClickCell(obj, index);
			_tabListController.HideSubTabList();
		}

		private void OnSelectGenre(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData data)
		{
			ResetListViewContentPosition();
			backupScrollPosition = global::UnityEngine.Vector2.zero;
			if (data != null)
			{
				if (!(data is ContentTabViewData))
				{
					throw new global::System.InvalidCastException();
				}
				selectTabCellData = data as ContentTabViewData;
			}
			else
			{
				selectTabCellData = null;
			}
			ContentTabViewData contentTabViewData = data as ContentTabViewData;
			UpdateCellDataList();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = cellDataList;
			listView.CreateViewItem(list.Count);
			global::System.Func<bool> onTryShowSelector = _onTryShowSelector;
			if (onTryShowSelector != null && onTryShowSelector())
			{
				_tabListController.SetExpansionOpenDelay();
			}
			ContentTabViewData contentTabViewData2 = selectTabCellData;
			global::Sekai.Mysekai.FixtureContentListGenreData obj = new global::Sekai.Mysekai.FixtureContentListGenreData(contentTabViewData2.parentIds, contentTabViewData2.ids);
			OnSelectGenreAction?.Invoke(obj);
		}

		public void HideSubTabList()
		{
			_tabListController.HideSubTabList();
		}

		public override void ResetContentPositionOnUnScrollable()
		{
			if (!GetScrollable())
			{
				ResetListViewContentPosition();
			}
		}

		public bool GetScrollable()
		{
			return listView.ScrollRect.Scrollable;
		}

		public override void Dispose()
		{
			SetOnCreateCell(null);
			OnSelectGenreAction = null;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.UpdateFixtureCount, OnCellNotFound);
		}
	}
}
