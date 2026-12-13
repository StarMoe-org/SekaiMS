using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.ContentList;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureInventoryContentList : global::Sekai.Mysekai.ContentList.ContentListBase, global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>
	{
		public enum ViewType
		{
			Default,
			Placeable,
			InPlaced
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsFilterButton _searchButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsHashTagFilteredBalloon _hashTagFilteredBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ContentList.ContentListSortDropDown _sortDropdown;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UIPartsLeftTabListController _tabListController;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh _nothingText;

		private ViewType _viewType;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> tabCellDataList;

		protected global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList;

		protected UIPartsFixtureThumbnail.FixtureThumbnailData[] cellDatas;

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellEvent;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureInventoryFixtureSelectData> _backupSelectingFixtureAndScrollDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureInventoryFixtureSelectData>();

		private global::Sekai.Mysekai.ContentList.ContentTabViewData selectTabCellData;

		private readonly int TabNoneId;

		private MysekaiFixtureFilteredData _fixtureFilteredData;

		private global::System.Action<bool, int, bool> _canRecycleAction;

		private global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> _onSelectGenreTab;

		private global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData _currentTabData;

		private int _selectIndex;

		public ViewType PutViewType => _viewType;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> CellDataList => cellDataList;

		public global::UnityEngine.Vector2 ScrollPos => listView.ScrollRect.content.anchoredPosition;

		public override void Initialize()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureInventoryFixtureSelectData> backupSelectingFixtureAndScrollDataList = _backupSelectingFixtureAndScrollDataList;
			int count = backupSelectingFixtureAndScrollDataList.Count;
			backupSelectingFixtureAndScrollDataList.Clear();
			base.Initialize();
			_sortDropdown.Initialize(contentListType, UpdateCellDataList, new global::Sekai.Mysekai.ContentList.SortType[5]
			{
				global::Sekai.Mysekai.ContentList.SortType.Get,
				global::Sekai.Mysekai.ContentList.SortType.Sequence,
				global::Sekai.Mysekai.ContentList.SortType.Count,
				global::Sekai.Mysekai.ContentList.SortType.AlphabeticalOrder,
				global::Sekai.Mysekai.ContentList.SortType.LayoutCost
			});
			InitListTab();
			UpdateView();
		}

		public override void UpdateView()
		{
			base.UpdateView();
			UpdateCells();
			MysekaiFixtureFilteredData fixtureFilteredData = _fixtureFilteredData;
			_searchButton.Filter = fixtureFilteredData.IsFiltered;
			SetupTagFilteredBalloon();
		}

		private void UpdateCells()
		{
			InitListView();
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
		}

		public void SetupTagFilteredBalloon()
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

		public void SetViewType(ViewType viewType)
		{
			_viewType = viewType;
		}

		public override void SetOnSearch(global::System.Action onSearch)
		{
			_searchButton.SetCallback(onSearch);
		}

		public override void SetOnSortDropDown(global::System.Action sortDropDown)
		{
			_sortDropdown.SetDropDownAction(sortDropDown);
		}

		public override void SetOnSortOrder(global::System.Action action)
		{
			_sortDropdown.SetSortOrderAction(action);
		}

		public void SetCanRecycleAction(global::System.Action<bool, int, bool> canRecycleAction)
		{
			_canRecycleAction = canRecycleAction;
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
			base.listView.ScrollRect.OnBeginDragEvent = () =>
			{
				_tabListController.HideSubTabList();
			};
			ResetListViewContentPosition();
		}

		private void CreateCellDataList()
		{
			cellDatas = UserCustomFixtureCardArrayToFixtureThumbnailData(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases).Concat(UserFixtureArrayToFixtureThumbnailData(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures)).ToArray();
		}

		private void UpdateFixtureFilteredData()
		{
			_fixtureFilteredData = MysekaiFixtureFilteredData.LoadFromStorage(MysekaiFixtureFilteredData.SearchTargetType.Inventory);
		}

		private void InitListTab()
		{
			tabCellDataList = GenerateTabCellDataList(contentListType);
			selectTabCellData = tabCellDataList.First();
			_tabListController.OnSelectCell = OnSelectMainGenre;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list = tabCellDataList;
			_tabListController.Initialize(list.ToArray(), selectTabCellData);
			_tabListController.SetDisplayingSubTab(isActive: false);
		}

		private UIPartsFixtureThumbnail.FixtureThumbnailData[] UserFixtureArrayToFixtureThumbnailData(global::Sekai.ApiData.UserMysekaiFixture[] fixtureList)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>();
			if (fixtureList.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					if ((uint)num >= (uint)fixtureList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.ApiData.UserMysekaiFixture fixture = fixtureList[(nint)num];
					UIPartsFixtureThumbnail.FixtureThumbnailData item;
					int mysekaiFixtureId;
					int textureId;
					int num2;
					bool showsInPlacedLabel;
					if (fixture.quantity >= 1 && global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixture.mysekaiFixtureId) != null)
					{
						ViewType viewType = _viewType;
						if (viewType != ViewType.InPlaced)
						{
							if (viewType != ViewType.Placeable)
							{
								if (viewType == ViewType.Default)
								{
									item = new UIPartsFixtureThumbnail.FixtureThumbnailData(fixture);
									list.Add(item);
								}
							}
							else if (MysekaiFixtureUtility.IsAppearance(fixture.mysekaiFixtureId))
							{
								if (!global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiSiteHousingLayouts.Any((global::Sekai.ApiData.UserMysekaiSiteHousingLayout layout) => layout.mysekaiFixtureSurfaceAppearances.Any((global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData appearance) =>
								{
									global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture7 = fixture;
									return appearance.mysekaiFixtureId == userMysekaiFixture7.mysekaiFixtureId && appearance.textureId == userMysekaiFixture7.textureId;
								})))
								{
									global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = fixture;
									mysekaiFixtureId = userMysekaiFixture.mysekaiFixtureId;
									textureId = userMysekaiFixture.textureId;
									num2 = userMysekaiFixture.quantity;
									showsInPlacedLabel = false;
									goto IL_0464;
								}
							}
							else
							{
								FixtureSiteLayoutedManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance;
								global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture2 = fixture;
								num2 = instance.GetFixturePlaceableCount(userMysekaiFixture2.mysekaiFixtureId, userMysekaiFixture2.textureId);
								if (num2 >= 1)
								{
									global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture3 = fixture;
									mysekaiFixtureId = userMysekaiFixture3.mysekaiFixtureId;
									textureId = userMysekaiFixture3.textureId;
									showsInPlacedLabel = false;
									goto IL_0464;
								}
							}
						}
						else if (MysekaiFixtureUtility.IsAppearance(fixture.mysekaiFixtureId))
						{
							if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiSiteHousingLayouts.Any((global::Sekai.ApiData.UserMysekaiSiteHousingLayout layout) => layout.mysekaiFixtureSurfaceAppearances.Any((global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData appearance) =>
							{
								global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture7 = fixture;
								return appearance.mysekaiFixtureId == userMysekaiFixture7.mysekaiFixtureId && appearance.textureId == userMysekaiFixture7.textureId;
							})))
							{
								global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture4 = fixture;
								mysekaiFixtureId = userMysekaiFixture4.mysekaiFixtureId;
								textureId = userMysekaiFixture4.textureId;
								num2 = userMysekaiFixture4.quantity;
								showsInPlacedLabel = true;
								goto IL_0464;
							}
						}
						else
						{
							FixtureSiteLayoutedManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance;
							global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture5 = fixture;
							num2 = instance2.GetFixturePlacedCount(userMysekaiFixture5.mysekaiFixtureId, userMysekaiFixture5.textureId);
							if (num2 >= 1)
							{
								global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture6 = fixture;
								mysekaiFixtureId = userMysekaiFixture6.mysekaiFixtureId;
								textureId = userMysekaiFixture6.textureId;
								showsInPlacedLabel = true;
								goto IL_0464;
							}
						}
					}
					IL_049b:
					if (num + 1L >= fixtureList.Length)
					{
						break;
					}
					num++;
					continue;
					IL_0464:
					item = new UIPartsFixtureThumbnail.FixtureThumbnailData(mysekaiFixtureId, textureId, num2, showsInPlacedLabel);
					list.Add(item);
					goto IL_049b;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		private UIPartsFixtureThumbnail.FixtureThumbnailData[] UserCustomFixtureCardArrayToFixtureThumbnailData(global::Sekai.ApiData.UserMysekaiCanvas[] fixtureList)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>();
			int num = fixtureList.Length;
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
					ViewType viewType = _viewType;
					global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas = fixtureList[(nint)num2];
					int num4;
					int mysekaiFixtureId;
					int cardId;
					bool isSpecialTraining;
					bool showsInPlacedLabel;
					if (viewType != ViewType.InPlaced)
					{
						if (viewType != ViewType.Placeable)
						{
							if (viewType == ViewType.Default)
							{
								list.Add(new UIPartsFixtureThumbnail.FixtureThumbnailData(userMysekaiCanvas));
							}
						}
						else
						{
							num4 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetCanvasPlaceableCount(userMysekaiCanvas.mysekaiFixtureId, userMysekaiCanvas.cardId, userMysekaiCanvas.isSpecialTraining);
							if (num4 >= 1)
							{
								mysekaiFixtureId = userMysekaiCanvas.mysekaiFixtureId;
								cardId = userMysekaiCanvas.cardId;
								isSpecialTraining = userMysekaiCanvas.isSpecialTraining;
								showsInPlacedLabel = false;
								goto IL_0230;
							}
						}
					}
					else
					{
						num4 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetCanvasPlacedCount(userMysekaiCanvas.mysekaiFixtureId, userMysekaiCanvas.cardId, userMysekaiCanvas.isSpecialTraining);
						if (num4 >= 1)
						{
							mysekaiFixtureId = userMysekaiCanvas.mysekaiFixtureId;
							cardId = userMysekaiCanvas.cardId;
							isSpecialTraining = userMysekaiCanvas.isSpecialTraining;
							showsInPlacedLabel = true;
							goto IL_0230;
						}
					}
					IL_0265:
					int num5 = fixtureList.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
					continue;
					IL_0230:
					list.Add(new UIPartsFixtureThumbnail.FixtureThumbnailData(mysekaiFixtureId, cardId, isSpecialTraining, num4, showsInPlacedLabel));
					goto IL_0265;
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

		protected override void UpdateCellDataList(global::Sekai.Mysekai.ContentList.SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			_fixtureFilteredData = MysekaiFixtureFilteredData.LoadFromStorage(MysekaiFixtureFilteredData.SearchTargetType.Inventory);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = cellDataList;
			if (list == null)
			{
				cellDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>();
				list = cellDataList;
			}
			int count = list.Count;
			list.Clear();
			UIPartsFixtureThumbnail.FixtureThumbnailData[] array = cellDatas;
			if (array != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> collection = SortCellDataList(GetFilteredCellDataList(array), sortType, sortOrder);
				cellDataList.AddRange(collection);
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list2 = cellDataList;
			listView.CreateViewItem(list2.Count);
			SetNothingMessage();
		}

		public void SetOnSelectGenreTab(global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> onSelect)
		{
			_onSelectGenreTab = onSelect;
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> GetFilteredCellDataList(UIPartsFixtureThumbnail.FixtureThumbnailData[] cellDatas)
		{
			return cellDatas.Where(CheckCategoryFilter).ToList();
		}

		private bool CheckCategoryFilter(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
		{
			if (MysekaiFixtureUtility.IsFiltered(thumbnailData.MasterFixture, _fixtureFilteredData))
			{
				if (!IsFilteredByContentListType(thumbnailData))
				{
					return false;
				}
				global::Sekai.Mysekai.ContentList.ContentTabViewData contentTabViewData = selectTabCellData;
				bool isSub = contentTabViewData.IsSub;
				global::System.Collections.Generic.List<int> list = contentTabViewData.ids;
				int mysekaiFixtureMainGenreId;
				if (isSub)
				{
					bool flag = list.Any((int v) => v < 2);
					global::Sekai.Mysekai.ContentList.ContentTabViewData contentTabViewData2 = selectTabCellData;
					if (!flag)
					{
						return contentTabViewData2.ids.Any((int v) => thumbnailData.MysekaiFixtureSubGenreId == v);
					}
					UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = thumbnailData;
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

		private bool IsFilteredByContentListType(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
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
				case global::Sekai.Mysekai.ContentList.ContentListType.Wall:
				{
					global::Sekai.MysekaiSettableLayoutType settableLayoutType2 = masterFixture.SettableLayoutType;
					return ((int)(settableLayoutType2 & global::Sekai.MysekaiSettableLayoutType.road) | (int)((uint)settableLayoutType2 >> 3 << 3)) == 0;
				}
				case global::Sekai.Mysekai.ContentList.ContentListType.OutDoor:
				case global::Sekai.Mysekai.ContentList.ContentListType.Floor:
				{
					if (MysekaiFixtureUtility.IsGateFixture(masterFixture.id))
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
			return tabCellDataList.Where((global::Sekai.Mysekai.ContentList.ContentTabViewData data) => data.ids.Any((int id) => id != 1)).Any((global::Sekai.Mysekai.ContentList.ContentTabViewData data) => data.ids.Any((int v) => fixtureCategoryId == v));
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> SortCellDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> sortList, global::Sekai.Mysekai.ContentList.SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			if ((uint)sortType <= 6u)
			{
				global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> source;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list;
				switch (sortType)
				{
				case global::Sekai.Mysekai.ContentList.SortType.LayoutCost:
					source = sortList.OrderBy(GetSortTypeLayoutCostOrderValue);
					goto IL_01c6;
				case global::Sekai.Mysekai.ContentList.SortType.AlphabeticalOrder:
					source = sortList.OrderBy((UIPartsFixtureThumbnail.FixtureThumbnailData sort) => sort.MasterFixture.pronunciation);
					goto IL_01c6;
				case global::Sekai.Mysekai.ContentList.SortType.Count:
					source = sortList.OrderBy(GetSortTypeCountOrderValue);
					goto IL_01c6;
				case global::Sekai.Mysekai.ContentList.SortType.Get:
					source = sortList.OrderBy(GetSortTypeGetOrderValue);
					goto IL_01c6;
				default:
					source = sortList.OrderBy((UIPartsFixtureThumbnail.FixtureThumbnailData sort) => sort.MasterFixture.seq);
					goto IL_01c6;
				case global::Sekai.Mysekai.ContentList.SortType.RarityOrder:
					break;
					IL_01c6:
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

		private long GetSortTypeGetOrderValue(UIPartsFixtureThumbnail.FixtureThumbnailData sort)
		{
			if (selectTabCellData != null)
			{
				global::Sekai.MysekaiFixtureType fixtureType = sort.MasterFixture.FixtureType;
				global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				if (fixtureType == global::Sekai.MysekaiFixtureType.canvas)
				{
					global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas = instance.UserMysekaiCanvases.FirstOrDefault((global::Sekai.ApiData.UserMysekaiCanvas v) =>
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture = sort.MasterFixture;
						return v.mysekaiFixtureId == masterFixture.id;
					});
					if (userMysekaiCanvas != null)
					{
						return userMysekaiCanvas.lastObtainedAt;
					}
				}
				else
				{
					global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture v) =>
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture = sort.MasterFixture;
						return v.mysekaiFixtureId == masterFixture.id;
					});
					if (userMysekaiFixture != null)
					{
						return userMysekaiFixture.lastObtainedAt;
					}
				}
				return long.MaxValue;
			}
			return 2147483647L;
		}

		private int GetSortTypeCountOrderValue(UIPartsFixtureThumbnail.FixtureThumbnailData sort)
		{
			if (selectTabCellData != null)
			{
				global::Sekai.MysekaiFixtureType fixtureType = sort.MasterFixture.FixtureType;
				global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				if (fixtureType == global::Sekai.MysekaiFixtureType.canvas)
				{
					return instance.UserMysekaiCanvases.FirstOrDefault((global::Sekai.ApiData.UserMysekaiCanvas v) =>
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture = sort.MasterFixture;
						return v.mysekaiFixtureId == masterFixture.id;
					})?.quantity ?? int.MaxValue;
				}
				return instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture v) =>
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = sort.MasterFixture;
					return v.mysekaiFixtureId == masterFixture.id;
				})?.quantity ?? int.MaxValue;
			}
			return int.MaxValue;
		}

		private int GetSortTypeLayoutCostOrderValue(UIPartsFixtureThumbnail.FixtureThumbnailData sort)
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
			global::Sekai.UI.FixtureSelectCell item2 = item as global::Sekai.UI.FixtureSelectCell;
			global::Sekai.UI.FixtureSelectCell fixtureSelectCell = cell;
			fixtureSelectCell.Setup(listIndex, cellDataList[fixtureSelectCell.CurrentIndex], () =>
			{
				OnCellClick(cell);
			});
			global::Sekai.UI.FixtureSelectCell fixtureSelectCell2 = cell;
			fixtureSelectCell2.SetSelected(fixtureSelectCell2.Index == _selectIndex);
			base.OnCreateCell(item2, listIndex);
		}

		private void OnCellClick(global::Sekai.UI.FixtureSelectCell cell)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = cellDataList;
			int count = list.Count;
			if (count != 0)
			{
				int currentIndex = cell.CurrentIndex;
				if (count > currentIndex)
				{
					OnClickCell(list[currentIndex], cell.CurrentIndex);
				}
				else
				{
					OnClickCell(null, 0);
				}
			}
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

		public override void OnClickCell(object obj, int index)
		{
			base.OnClickCell(obj, index);
			_tabListController.HideSubTabList();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = cellDataList;
			if (list.Count > index && list[index] != null)
			{
				global::System.Action<bool, int, bool> canRecycleAction = _canRecycleAction;
				_selectIndex = index;
				if (canRecycleAction != null)
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = cellDataList[index].MasterFixture;
					global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list2 = cellDataList;
					bool isDisassembled = masterFixture.isDisassembled;
					UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = list2[index];
					canRecycleAction(arg1: isDisassembled, arg2: fixtureThumbnailData.quantity, arg3: _viewType == ViewType.InPlaced);
				}
			}
		}

		private void OnSelectMainGenre(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData data)
		{
			if (_currentTabData == null)
			{
				_currentTabData = data;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = cellDataList;
			if (list == null)
			{
				return;
			}
			if (_currentTabData != null && list.Count >= 1)
			{
				FixtureInventoryFixtureSelectData fixtureInventoryFixtureSelectData = _backupSelectingFixtureAndScrollDataList.FirstOrDefault((FixtureInventoryFixtureSelectData fixtureInventoryFixtureSelectData3) =>
				{
					FixtureInventoryContentList fixtureInventoryContentList = this;
					return fixtureInventoryFixtureSelectData3.Data == fixtureInventoryContentList._currentTabData;
				});
				global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureInventoryFixtureSelectData> backupSelectingFixtureAndScrollDataList = _backupSelectingFixtureAndScrollDataList;
				if (fixtureInventoryFixtureSelectData != null)
				{
					bool flag = backupSelectingFixtureAndScrollDataList.Remove(fixtureInventoryFixtureSelectData);
					global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list2 = cellDataList;
					_backupSelectingFixtureAndScrollDataList.Add(new FixtureInventoryFixtureSelectData(_currentTabData, list2[_selectIndex], scrollPosition: base.listView.ScrollRect.content.anchoredPosition, index: _selectIndex));
				}
				else
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list3 = cellDataList;
					backupSelectingFixtureAndScrollDataList.Add(new FixtureInventoryFixtureSelectData(_currentTabData, list3[_selectIndex], scrollPosition: base.listView.ScrollRect.content.anchoredPosition, index: _selectIndex));
				}
			}
			ResetListViewContentPosition();
			_selectIndex = 0;
			global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = data;
			if (viewData != null)
			{
				if (!(viewData is global::Sekai.Mysekai.ContentList.ContentTabViewData))
				{
					throw new global::System.InvalidCastException();
				}
				selectTabCellData = viewData as global::Sekai.Mysekai.ContentList.ContentTabViewData;
			}
			else
			{
				selectTabCellData = null;
			}
			global::Sekai.Mysekai.ContentList.ContentTabViewData contentTabViewData = viewData as global::Sekai.Mysekai.ContentList.ContentTabViewData;
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list4 = cellDataList;
			base.listView.CreateViewItem(list4.Count);
			_currentTabData = data;
			FixtureInventoryFixtureSelectData fixtureInventoryFixtureSelectData2 = _backupSelectingFixtureAndScrollDataList.FirstOrDefault((FixtureInventoryFixtureSelectData fixtureInventoryFixtureSelectData3) => fixtureInventoryFixtureSelectData3.Data == data);
			if (fixtureInventoryFixtureSelectData2 != null)
			{
				float x = fixtureInventoryFixtureSelectData2.ScrollPosition.x;
				if (x == 0f)
				{
					if (fixtureInventoryFixtureSelectData2.ScrollPosition.y != 0f)
					{
						global::Sekai.UI.ListView listView = base.listView;
						float y = fixtureInventoryFixtureSelectData2.ScrollPosition.y;
						listView.SetContentPosition(new global::UnityEngine.Vector2
						{
							x = x,
							y = y
						});
					}
				}
				else
				{
					global::Sekai.UI.ListView listView = base.listView;
					float y = fixtureInventoryFixtureSelectData2.ScrollPosition.y;
					listView.SetContentPosition(new global::UnityEngine.Vector2
					{
						x = x,
						y = y
					});
				}
				SetSelectedObjectAndIndex(fixtureInventoryFixtureSelectData2.Obj, fixtureInventoryFixtureSelectData2.Index);
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list5 = cellDataList;
				if (list5.Count >= 1)
				{
					SetSelectedObjectAndIndex(list5.First(), 0);
				}
			}
			global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> onSelectGenreTab = _onSelectGenreTab;
			if (onSelectGenreTab != null)
			{
				onSelectGenreTab(arg1: _currentTabData, arg2: data);
			}
		}

		public void HideSubTabList()
		{
			_tabListController.HideSubTabList();
		}

		public override void Dispose()
		{
			base.Dispose();
		}

		public void SelectFixtureFirstItem()
		{
			global::Sekai.UI.ListView listView = base.listView;
			_selectIndex = 0;
			listView.SetContentFirstIndex(0, snapSkip: true);
		}

		public FixtureInventoryFixtureSelectData GetSelected(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData next)
		{
			return _backupSelectingFixtureAndScrollDataList.FirstOrDefault((FixtureInventoryFixtureSelectData x) => x.Data == next);
		}

		public void UpdateSelectIndex(int selectedIndex)
		{
			_selectIndex = selectedIndex;
		}
	}
}
