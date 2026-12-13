using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class CraftContentList : ContentListBase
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

		protected global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> cellDataList;

		protected global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> cellDatas;

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellEvent;

		private global::UnityEngine.Vector2 backupScrollPosition = global::UnityEngine.Vector2.zero;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> tabCellDataList;

		private ContentTabViewData selectTabCellData;

		private global::Sekai.Mysekai.MysekaiFixtureFilteredData _fixtureFilteredData;

		private int _selectIndex;

		private global::System.Action _onSelectGenreTab;

		public override void Initialize()
		{
			base.Initialize();
			_fixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage((contentListType == ContentListType.LimitedCraft) ? global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.LimitedCraft : global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.Craft);
			global::Sekai.Mysekai.MysekaiFixtureFilteredData fixtureFilteredData = _fixtureFilteredData;
			_searchButton.Setup(fixtureFilteredData.IsFiltered);
			_sortDropdown.Initialize(contentListType, UpdateCellDataList, GetSortType(contentListType));
			UpdateView();
		}

		private SortType[] GetSortType(ContentListType listType)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.SortType> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.SortType>();
			list.Add(SortType.Get);
			list.Add(SortType.Sequence);
			list.Add(SortType.Count);
			list.Add(SortType.AlphabeticalOrder);
			if ((uint)(listType + -20) <= 2u)
			{
				list.Add(SortType.LayoutCost);
			}
			return list.ToArray();
		}

		public override void SetOnSearch(global::System.Action onSearch)
		{
			_searchButton.SetCallback(onSearch);
		}

		public override void UpdateView()
		{
			InitListView();
			tabCellDataList = GenerateTabCellDataList(contentListType);
			SetupMissionInfoForSideTab();
			selectTabCellData = tabCellDataList.First();
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
			InitListTab();
			global::Sekai.Mysekai.MysekaiFixtureFilteredData fixtureFilteredData = _fixtureFilteredData;
			_searchButton.Filter = fixtureFilteredData.IsFiltered;
			SetupTagFilteredBalloon();
		}

		public void SetOnSelectGenreTab(global::System.Action onSelect)
		{
			_onSelectGenreTab = onSelect;
		}

		private void SetupMissionInfoForSideTab()
		{
			if (contentListType != ContentListType.Craft)
			{
				return;
			}
			foreach (ContentTabViewData tabCellData in tabCellDataList)
			{
				global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				global::System.Collections.Generic.List<int> ids = tabCellData.ids;
				tabCellData.isMission = instance.MysekaiMissionRequireData.IsMissionCraftMainGenre(ids[0]);
				if (!tabCellData.HasSubData)
				{
					continue;
				}
				global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData[] subTabListViewData = tabCellData.SubTabListViewData;
				if (subTabListViewData.Length < 1)
				{
					continue;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = subTabListViewData[(nint)num];
					if (viewData != null)
					{
						bool flag = viewData is ContentTabViewData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						ContentTabViewData contentTabViewData = viewData as ContentTabViewData;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					ContentTabViewData contentTabViewData2 = viewData as ContentTabViewData;
					global::Sekai.UserDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
					global::System.Collections.Generic.List<int> ids2 = tabCellData.ids;
					contentTabViewData2.isMission = instance2.MysekaiMissionRequireData.IsMissionCraftSubGenre(ids2[0], contentTabViewData2.ids[0]);
					if (num2 + 1 >= subTabListViewData.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
		}

		public void RefreshSideTab()
		{
			SetupMissionInfoForSideTab();
			_tabListController.RefreshAllItem();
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

		private void InitListView()
		{
			ContentListType contentListType = base.contentListType;
			cellDatas = ((!global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial) ? global::Sekai.UserResourceFactory.GetUserBlueprintCellDataList(contentListType) : global::Sekai.UserResourceFactory.GetTutorialUserBlueprintCellDataList(contentListType));
			if (cellDataList == null)
			{
				cellDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData>();
			}
			base.listView.OnInstantiate = OnInstantiate;
			global::System.Action<global::Sekai.UI.ListViewItem, int> action = OnCreateCellEvent;
			global::Sekai.UI.ListView listView = base.listView;
			if (action == null)
			{
				action = OnCreateCell;
			}
			listView.OnCreateCell = action;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> list = cellDataList;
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

		private void InitListTab()
		{
			_tabListController.OnSelectCell = OnSelectCellTabList;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list = tabCellDataList;
			_tabListController.Initialize(list.ToArray(), selectTabCellData);
			_tabListController.SetDisplayingSubTab(isActive: false);
		}

		public override void UpdateCellDataList()
		{
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
		}

		public int GetCellDataIndex(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term)
		{
			return cellDataList.FindIndex((CraftCellData cellData) => cellData.Blueprint == blueprint && cellData.Term == term);
		}

		protected override void UpdateCellDataList(SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			_fixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage((contentListType == ContentListType.LimitedCraft) ? global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.LimitedCraft : global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.Craft);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> filteredCellDataList = GetFilteredCellDataList(cellDatas);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> collection = ((!global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial) ? SortCellDataList(filteredCellDataList, sortType, sortOrder) : SortCellDataListForTutorial(filteredCellDataList, sortType, sortOrder));
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> list = cellDataList;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = cellDataList;
			}
			list.AddRange(collection);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> list2 = cellDataList;
			listView.CreateViewItem(list2.Count);
			ResetListViewContentPosition();
			SetNothingMessage();
		}

		private global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType GetSearchTargetType()
		{
			return (contentListType == ContentListType.LimitedCraft) ? global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.LimitedCraft : global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.Craft;
		}

		public static global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType GetSearchTargetType(ContentListType contentListType)
		{
			return (contentListType == ContentListType.LimitedCraft) ? global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.LimitedCraft : global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.Craft;
		}

		private void UpdateFixtureFilteredData()
		{
			_fixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage((contentListType == ContentListType.LimitedCraft) ? global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.LimitedCraft : global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.Craft);
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> GetFilteredCellDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> cellDatas)
		{
			if (cellDatas.IsNullOrEmpty())
			{
				return new global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData>();
			}
			return cellDatas.Where((CraftCellData cellData) => CheckFilter(cellData.Blueprint)).ToList();
		}

		private bool CheckFilter(global::Sekai.ApiData.MasterMysekaiBlueprint sort)
		{
			if (selectTabCellData != null)
			{
				switch (sort.MysekaiCraftType)
				{
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case global::Sekai.MysekaiCraftType.mysekai_tool:
					return CheckFilterTool(sort);
				case global::Sekai.MysekaiCraftType.mysekai_fixture:
				case global::Sekai.MysekaiCraftType.mysekai_canvas:
					return CheckFilterFixture(sort);
				}
			}
			return true;
		}

		private bool CheckFilterTool(global::Sekai.ApiData.MasterMysekaiBlueprint sort)
		{
			global::Sekai.ApiData.MasterMysekaiTool master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(sort.craftTargetId);
			global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = master;
			if (masterMysekaiTool != null)
			{
				if (selectTabCellData.ids.Any((int id) => id == -1))
				{
					return masterMysekaiTool != null;
				}
				return selectTabCellData.ids.Any((int id) => master.MysekaiToolType == (global::Sekai.MysekaiToolType)id);
			}
			return masterMysekaiTool != null;
		}

		private bool CheckFilterItem(global::Sekai.ApiData.MasterMysekaiBlueprint sort)
		{
			global::Sekai.ApiData.MasterMysekaiItem master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(sort.craftTargetId);
			if (master != null)
			{
				if (selectTabCellData.ids.Any((int v) => v == -1))
				{
					return true;
				}
				return selectTabCellData.ids.Any((int v) => master.MysekaiItemType == (global::Sekai.MysekaiItemType)v);
			}
			return false;
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> SortCellDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> sortList, SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			if ((uint)sortType <= 6u)
			{
				global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.ContentList.CraftCellData> source;
				global::System.Func<global::Sekai.Mysekai.ContentList.CraftCellData, int> keySelector;
				switch (sortType)
				{
				case SortType.LayoutCost:
					source = ThenByTermOrder(from cellData in sortList
						orderby GetSortTypeLayoutCostOrderValue(cellData.Blueprint), GetSortTypeDefaultOrderValue(cellData.Blueprint)
						select cellData);
					goto IL_01f2;
				case SortType.AlphabeticalOrder:
					source = ThenByTermOrder(from cellData in sortList
						orderby GetSortTypeAlphabeticalOrderOrderValue(cellData.Blueprint), GetSortTypeDefaultOrderValue(cellData.Blueprint)
						select cellData);
					goto IL_01f2;
				case SortType.Count:
					source = ThenByTermOrder(from cellData in sortList
						orderby GetSortTypeCountOrderValue(cellData.Blueprint), GetSortTypeDefaultOrderValue(cellData.Blueprint)
						select cellData);
					goto IL_01f2;
				case SortType.Get:
					source = SortCellDataListSortTypeGet(sortList);
					goto IL_01f2;
				default:
					source = ThenByTermOrder(sortList.OrderBy((CraftCellData cellData) => GetSortTypeDefaultOrderValue(cellData.Blueprint)));
					goto IL_01f2;
				case SortType.RarityOrder:
					break;
					IL_01f2:
					if (sortOrder != global::Sekai.SortOrderBy.Asc)
					{
						source = source.Reverse();
						keySelector = (CraftCellData cellData) => IsCanCraftOrderValue(cellData);
					}
					else
					{
						keySelector = (CraftCellData cellData) => IsCanCraftOrderValue(cellData);
					}
					return source.OrderBy(keySelector).ToList();
				}
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private static global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.ContentList.CraftCellData> ThenByTermOrder(global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.ContentList.CraftCellData> list)
		{
			return list.ThenBy((CraftCellData cellData) =>
			{
				global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = cellData.Term;
				long? numLocal2;
				if (term != null)
				{
					long startAt = term.startAt;
					long? num = null;
					numLocal2 = startAt;
				}
				else
				{
					numLocal2 = null;
				}
				return numLocal2;
			}).ThenBy((CraftCellData cellData) =>
			{
				global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = cellData.Term;
				int? numLocal4;
				if (term != null)
				{
					int id = term.id;
					int? numLocal3 = null;
					numLocal4 = id;
				}
				else
				{
					numLocal4 = null;
				}
				return numLocal4;
			});
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.ContentList.CraftCellData> SortCellDataListSortTypeGet(global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> sortList)
		{
			return ThenByTermOrder(global::System.Linq.Enumerable.OrderBy(comparer: new CraftContentListGetSortComparer(), source: sortList, keySelector: (CraftCellData cellData) => cellData.Blueprint));
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> SortCellDataListForTutorial(global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> sortList, SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			if ((uint)sortType <= 6u)
			{
				global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.ContentList.CraftCellData> orderedEnumerable;
				switch (sortType)
				{
				case SortType.LayoutCost:
					orderedEnumerable = from cellData in sortList
						orderby GetSortTypeLayoutCostOrderValue(cellData.Blueprint), GetSortTypeDefaultOrderValue(cellData.Blueprint)
						select cellData;
					goto IL_01ba;
				case SortType.AlphabeticalOrder:
					orderedEnumerable = from cellData in sortList
						orderby GetSortTypeAlphabeticalOrderOrderValue(cellData.Blueprint), GetSortTypeDefaultOrderValue(cellData.Blueprint)
						select cellData;
					goto IL_01ba;
				case SortType.Count:
					orderedEnumerable = from cellData in sortList
						orderby GetSortTypeCountOrderValue(cellData.Blueprint), GetSortTypeDefaultOrderValue(cellData.Blueprint)
						select cellData;
					goto IL_01ba;
				case SortType.Get:
					orderedEnumerable = from cellData in sortList
						orderby GetSortTypeGetOrderValue(cellData.Blueprint), GetSortTypeDefaultOrderValue(cellData.Blueprint)
						select cellData;
					goto IL_01ba;
				default:
					orderedEnumerable = sortList.OrderBy((CraftCellData cellData) => GetSortTypeDefaultOrderValue(cellData.Blueprint));
					goto IL_01ba;
				case SortType.RarityOrder:
					break;
					IL_01ba:
					return (from cellData in (sortOrder != global::Sekai.SortOrderBy.Asc) ? orderedEnumerable.Reverse() : orderedEnumerable
						orderby IsCanCraftOrderValue(cellData), IsMissionTarget(cellData.Blueprint)
						select cellData).ToList();
				}
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private int IsCanCraftOrderValue(CraftCellData cellData)
		{
			return ((!MysekaiUserDataUtility.IsCanCraftAnyColor(cellData.Blueprint, cellData.Term)) ? 1 : 0) & 1;
		}

		private int GetSortTypeDefaultOrderValue(global::Sekai.ApiData.MasterMysekaiBlueprint sort)
		{
			if (selectTabCellData != null)
			{
				switch (sort.MysekaiCraftType)
				{
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case global::Sekai.MysekaiCraftType.mysekai_tool:
					return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(sort.craftTargetId)?.seq ?? int.MaxValue;
				case global::Sekai.MysekaiCraftType.mysekai_fixture:
				case global::Sekai.MysekaiCraftType.mysekai_canvas:
					return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(sort.craftTargetId)?.id ?? int.MaxValue;
				}
			}
			return int.MaxValue;
		}

		private long GetSortTypeGetOrderValue(global::Sekai.ApiData.MasterMysekaiBlueprint sort)
		{
			if (selectTabCellData != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiBlueprints.FirstOrDefault((global::Sekai.ApiData.UserMysekaiBlueprint v) =>
				{
					global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = sort;
					return v.mysekaiBlueprintId == masterMysekaiBlueprint.id;
				})?.obtainedAt ?? long.MaxValue;
			}
			return long.MaxValue;
		}

		private int GetSortTypeCountOrderValue(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint)
		{
			if (selectTabCellData != null)
			{
				ContentListType contentListType = base.contentListType;
				if ((uint)contentListType <= 22u)
				{
					switch (contentListType)
					{
					default:
						return int.MaxValue;
					case ContentListType.OutDoor:
						return int.MaxValue;
					case ContentListType.Floor:
						return int.MaxValue;
					case ContentListType.Wall:
						return int.MaxValue;
					case ContentListType.Preset:
						return int.MaxValue;
					case ContentListType.Fixture:
						return int.MaxValue;
					case ContentListType.Collection:
						return int.MaxValue;
					case ContentListType.Penlight:
						return int.MaxValue;
					case ContentListType.RecordJacket:
						return int.MaxValue;
					case ContentListType.Member:
						return int.MaxValue;
					case ContentListType.Photo:
						return int.MaxValue;
					case ContentListType.Honor:
						return int.MaxValue;
					case ContentListType.AvatarFullSet:
						return int.MaxValue;
					case ContentListType.AvatarCostume:
						return int.MaxValue;
					case ContentListType.AvatarAccessory:
						return int.MaxValue;
					case ContentListType.Craft:
					case ContentListType.LimitedCraft:
					case ContentListType.BirthdayAnniversaryCraft:
					{
						global::Sekai.MysekaiCraftType mysekaiCraftType = blueprint.MysekaiCraftType;
						global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
						if (mysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_canvas)
						{
							return instance.UserMysekaiCanvases.Where((global::Sekai.ApiData.UserMysekaiCanvas v) =>
							{
								global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = blueprint;
								return v.mysekaiFixtureId == masterMysekaiBlueprint.craftTargetId;
							}).Sum((global::Sekai.ApiData.UserMysekaiCanvas v) => v.quantity);
						}
						return instance.UserMysekaiFixtures.Where((global::Sekai.ApiData.UserMysekaiFixture v) =>
						{
							global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = blueprint;
							return v.mysekaiFixtureId == masterMysekaiBlueprint.craftTargetId;
						}).Sum((global::Sekai.ApiData.UserMysekaiFixture v) => v.quantity);
					}
					case ContentListType.Tool:
					{
						global::Sekai.ApiData.UserMysekaiTool userMysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools.FirstOrDefault((global::Sekai.ApiData.UserMysekaiTool v) =>
						{
							global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = blueprint;
							return v.mysekaiToolId == masterMysekaiBlueprint.craftTargetId;
						});
						if (userMysekaiTool == null)
						{
							goto IL_047b;
						}
						return userMysekaiTool.quantity;
					}
					case ContentListType.Item:
					{
						global::Sekai.ApiData.UserMysekaiItem userMysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiItems.FirstOrDefault((global::Sekai.ApiData.UserMysekaiItem v) =>
						{
							global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = blueprint;
							return v.mysekaiItemId == masterMysekaiBlueprint.craftTargetId;
						});
						if (userMysekaiItem == null)
						{
							goto IL_047b;
						}
						return userMysekaiItem.quantity;
					}
					case ContentListType.Material:
					{
						global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMaterial v) =>
						{
							global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = blueprint;
							return v.mysekaiMaterialId == masterMysekaiBlueprint.craftTargetId;
						});
						if (userMysekaiMaterial == null)
						{
							goto IL_047b;
						}
						return userMysekaiMaterial.quantity;
					}
					case ContentListType.Road:
					case ContentListType.Fence:
					case ContentListType.SiteEnvironment:
						break;
						IL_047b:
						return int.MinValue;
					}
				}
				throw new global::System.ArgumentOutOfRangeException();
			}
			return int.MaxValue;
		}

		private string GetSortTypeAlphabeticalOrderOrderValue(global::Sekai.ApiData.MasterMysekaiBlueprint sort)
		{
			string text;
			if (selectTabCellData != null)
			{
				ContentListType contentListType = base.contentListType;
				if ((uint)contentListType <= 9u)
				{
					global::Sekai.ApiData.MasterMysekaiItem mysekaiItem;
					global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial;
					switch (contentListType)
					{
					case ContentListType.Tool:
						break;
					case ContentListType.Item:
						mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(sort.craftTargetId);
						if (mysekaiItem == null)
						{
							text = null;
							return (text != null) ? text : "";
						}
						text = mysekaiItem.pronunciation;
						return (text != null) ? text : "";
					case ContentListType.Material:
						masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(sort.craftTargetId);
						if (masterMysekaiMaterial != null)
						{
							text = masterMysekaiMaterial.pronunciation;
							return (text != null) ? text : "";
						}
						text = null;
						return (text != null) ? text : "";
					default:
						goto IL_02ba;
					case ContentListType.Road:
					case ContentListType.Fence:
					case ContentListType.Preset:
						return "";
					}
					global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(sort.craftTargetId);
					if (mysekaiTool == null)
					{
						text = null;
						return (text != null) ? text : "";
					}
					text = mysekaiTool.pronunciation;
					return (text != null) ? text : "";
				}
				if ((uint)(contentListType + -20) <= 2u)
				{
					goto IL_02ba;
				}
			}
			return "";
			IL_02ba:
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(sort.craftTargetId);
			if (masterFixture == null)
			{
				text = null;
				return (text != null) ? text : "";
			}
			text = masterFixture.pronunciation;
			return (text != null) ? text : "";
		}

		private int GetSortTypeLayoutCostOrderValue(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint)
		{
			if (selectTabCellData != null)
			{
				ContentListType contentListType = base.contentListType;
				if ((uint)contentListType <= 6u)
				{
					if ((((1 << (int)contentListType) & 1) | (int)((((uint)(1 << (int)contentListType) >> 3) & 3) << 3) | (int)((((uint)(1 << (int)contentListType) >> 6) & 1) << 6)) == 0)
					{
						return int.MaxValue;
					}
				}
				else if ((uint)(contentListType + -20) > 2u)
				{
					return int.MaxValue;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(blueprint.craftTargetId)?.firstPutCost ?? 0;
			}
			return int.MaxValue;
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
		}

		protected override void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			CraftThumbnailViewItem cell;
			if (item is not null)
			{
				if (!(item is CraftThumbnailViewItem))
				{
					throw new global::System.InvalidCastException();
				}
				cell = item as CraftThumbnailViewItem;
			}
			else
			{
				cell = null;
			}
			CraftThumbnailViewItem craftThumbnailViewItem = item as CraftThumbnailViewItem;
			CraftThumbnailViewItem craftThumbnailViewItem2 = cell;
			CraftCellData craftCellData = cellDataList[craftThumbnailViewItem2.CurrentIndex];
			global::Sekai.ApiData.MasterMysekaiBlueprint blueprint = craftCellData.Blueprint;
			global::Sekai.MysekaiCraftType mysekaiCraftType = blueprint.MysekaiCraftType;
			if ((uint)mysekaiCraftType < 3u)
			{
				(int, bool) craftViewData = GetCraftViewData(blueprint);
				global::Sekai.UserResource userResource = new global::Sekai.UserResource(blueprint.craftTargetId, mysekaiCraftType switch
				{
					global::Sekai.MysekaiCraftType.mysekai_fixture => global::Sekai.Constants.ResourceType.mysekai_fixture, 
					global::Sekai.MysekaiCraftType.mysekai_tool => global::Sekai.Constants.ResourceType.mysekai_tool, 
					_ => global::Sekai.Constants.ResourceType.card, 
				}, 0, craftViewData.Item1);
				bool flag = MysekaiUserDataUtility.IsCanCraftAnyColor(blueprint, craftCellData.Term);
				bool isMission = IsMissionTarget(blueprint);
				cell.Setup(userResource, (global::Sekai.UserResource _) =>
				{
					CraftThumbnailViewItem craftThumbnailViewItem4 = cell;
					CraftContentList craftContentList = this;
					craftContentList.OnClickCell(craftContentList.GetSelectedCellData(craftThumbnailViewItem4.CurrentIndex), cell.CurrentIndex);
				}, !flag, isMission);
				CraftThumbnailViewItem craftThumbnailViewItem3 = cell;
				craftThumbnailViewItem3?.SetSelected(craftThumbnailViewItem3.CurrentIndex == _selectIndex);
				base.OnCreateCell(null, listIndex);
				return;
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private bool IsMissionTarget(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsMissionCraftFixture(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(blueprint.craftTargetId));
		}

		public void SelectFirstItem()
		{
			global::Sekai.UI.ListView listView = base.listView;
			_selectIndex = 0;
			listView.SetContentFirstIndex(0, snapSkip: true);
			global::Sekai.UI.ListViewItem firstItem = base.listView.GetFirstItem();
			if (!(firstItem == null))
			{
				((CraftThumbnailViewItem)firstItem).OnClick?.Invoke();
			}
		}

		internal void SyncSelectIndexWithoutNotify(int index)
		{
			_selectIndex = index;
		}

		public override void OnClickCell(object obj, int index)
		{
			base.OnClickCell(obj, index);
			global::Sekai.UI.UIPartsLeftTabListController tabListController = _tabListController;
			_selectIndex = index;
			tabListController.HideSubTabList();
		}

		private (int hasCount, bool showBadge) GetCraftViewData(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint)
		{
			int item;
			bool item2;
			switch (blueprint.MysekaiCraftType)
			{
			case global::Sekai.MysekaiCraftType.mysekai_fixture:
			{
				global::System.Collections.Generic.IEnumerable<int> enumerable2 = from fixture in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures.Where((global::Sekai.ApiData.UserMysekaiFixture v) =>
					{
						global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = blueprint;
						return v.mysekaiFixtureId == masterMysekaiBlueprint.craftTargetId;
					})
					select fixture.quantity;
				item = enumerable2.Sum();
				item2 = enumerable2.IsNullOrEmpty();
				break;
			}
			default:
				throw new global::System.ArgumentOutOfRangeException();
			case global::Sekai.MysekaiCraftType.mysekai_tool:
			{
				global::Sekai.ApiData.UserMysekaiTool userMysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools.FirstOrDefault((global::Sekai.ApiData.UserMysekaiTool v) =>
				{
					global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = blueprint;
					return v.mysekaiToolId == masterMysekaiBlueprint.craftTargetId;
				});
				if (userMysekaiTool != null)
				{
					item = userMysekaiTool.quantity;
					item2 = false;
				}
				else
				{
					item = 0;
					item2 = true;
				}
				break;
			}
			case global::Sekai.MysekaiCraftType.mysekai_canvas:
			{
				global::System.Collections.Generic.IEnumerable<int> enumerable = from fixture in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases.Where((global::Sekai.ApiData.UserMysekaiCanvas v) =>
					{
						global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = blueprint;
						return v.mysekaiFixtureId == masterMysekaiBlueprint.craftTargetId;
					})
					select fixture.quantity;
				item = enumerable.Sum();
				item2 = enumerable.IsNullOrEmpty();
				break;
			}
			}
			(int, bool) tuple = default;
			return (hasCount: item, showBadge: item2);
		}

		private object GetSelectedCellData(int listIndex)
		{
			bool flag = cellDataList.IsNullOrEmpty();
			if ((uint)listIndex >> 31 << 31 == 0)
			{
				if (flag)
				{
					return null;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.CraftCellData> list = cellDataList;
				if (list.Count <= listIndex)
				{
					return null;
				}
				return list[listIndex];
			}
			return null;
		}

		private void ResetListViewContentPosition()
		{
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		private bool HasCellDataList()
		{
			return cellDataList.Count > 0;
		}

		private void SetNothingMessage()
		{
			bool flag = HasCellDataList();
			_nothingText.gameObject.SetActive(!flag);
			_nothingText.enabled = !flag;
		}

		private void ResetBackupScrollPosition()
		{
			backupScrollPosition = global::UnityEngine.Vector2.zero;
		}

		protected virtual void OnSelectCellTabList(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData data)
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
			ContentListSortDropDown sortDropdown = _sortDropdown;
			_selectIndex = 0;
			UpdateCellDataList(sortDropdown.SortType, _sortDropdown.SortOrderBy);
			if (HasCellDataList())
			{
				OnClickListViewCellAction?.Invoke(this, GetSelectedCellData(0), 0);
				if (!selectTabCellData.ids.Any((int v) => v < 2) && cellDataList.Any((CraftCellData cellData) =>
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(cellData.Blueprint.craftTargetId);
					return masterFixture == null || masterFixture.mysekaiFixtureGameCharacterGroupPerformanceBonusId != 0;
				}))
				{
					
				}
			}
			_onSelectGenreTab?.Invoke();
		}

		private bool CheckFilterFixture(global::Sekai.ApiData.MasterMysekaiBlueprint sort)
		{
			if (selectTabCellData != null)
			{
				bool applySearchFilter;
				switch (contentListType)
				{
				case ContentListType.Tool:
				case ContentListType.Craft:
					return CheckFilterCraftFixture(sort);
				case ContentListType.BirthdayAnniversaryCraft:
					applySearchFilter = false;
					break;
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case ContentListType.LimitedCraft:
					applySearchFilter = true;
					break;
				}
				return CheckFilterLimitedCraftFixture(sort, applySearchFilter);
			}
			return false;
		}

		private bool CheckFilterCraftFixture(global::Sekai.ApiData.MasterMysekaiBlueprint sort)
		{
			if (!IsLimitedCraftFixture(sort))
			{
				global::Sekai.ApiData.MasterMysekaiFixture master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(sort.craftTargetId);
				if (master != null)
				{
					_fixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage((contentListType == ContentListType.LimitedCraft) ? global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.LimitedCraft : global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.Craft);
					if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsFiltered(master, _fixtureFilteredData))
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
							return contentTabViewData2.ids.Any((int v) => master.mysekaiFixtureSubGenreId == v);
						}
						global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture = master;
						list = contentTabViewData2.parentIds;
						mysekaiFixtureMainGenreId = masterMysekaiFixture.mysekaiFixtureMainGenreId;
					}
					else
					{
						mysekaiFixtureMainGenreId = master.mysekaiFixtureMainGenreId;
					}
					return CheckParentCategoryFilter(list, mysekaiFixtureMainGenreId);
				}
				global::CP.LogUtility.LogError($"MasterMysekaiBlueprintId:{sort.id}から参照されるMasterFixtureId:{sort.craftTargetId}が存在しません");
			}
			return false;
		}

		private bool CheckFilterLimitedCraftFixture(global::Sekai.ApiData.MasterMysekaiBlueprint sort, bool applySearchFilter)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(sort.craftTargetId);
			if (masterFixture != null)
			{
				if (applySearchFilter)
				{
					_fixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage((contentListType == ContentListType.LimitedCraft) ? global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.LimitedCraft : global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.Craft);
					if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsFiltered(masterFixture, _fixtureFilteredData))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			global::CP.LogUtility.LogError($"MasterMysekaiBlueprintId:{sort.id}から参照されるMasterFixtureId:{sort.craftTargetId}が存在しません");
			return false;
		}

		private bool IsLimitedCraftFixture(global::Sekai.ApiData.MasterMysekaiBlueprint master)
		{
			if (master.MysekaiCraftType != global::Sekai.MysekaiCraftType.mysekai_fixture)
			{
				return false;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayPartyMysekaiFixtureByFixtureId(master.craftTargetId) != null;
		}

		private bool CheckParentCategoryFilter(global::System.Collections.Generic.List<int> selectCellIds, int id)
		{
			return selectCellIds.Any((int v) => v == 1 || id == v);
		}

		public void UpdateCells()
		{
			if (!cellDataList.IsNullOrEmpty())
			{
				OnExcuteAllCell(UpdateCell);
			}
		}

		private void UpdateCell(global::Sekai.UI.ListViewItem item, int index)
		{
			CraftThumbnailViewItem craftThumbnailViewItem = (CraftThumbnailViewItem)item;
			CraftCellData craftCellData = cellDataList[craftThumbnailViewItem.CurrentIndex];
			global::Sekai.ApiData.MasterMysekaiBlueprint blueprint = craftCellData.Blueprint;
			bool flag = MysekaiUserDataUtility.IsCanCraftAnyColor(blueprint, craftCellData.Term);
			craftThumbnailViewItem.UpdateView(isMission: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsMissionCraftFixture(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(blueprint.craftTargetId)), count: GetCraftViewData(blueprint).hasCount, isSetDisableCover: !flag);
		}

		public override void Dispose()
		{
			SetOnCreateCell(null);
			_onSelectGenreTab = null;
		}

		public void SetFixtureFilterToggleActive(bool active)
		{
			_searchButton.gameObject.SetActive(active);
		}
	}
}
