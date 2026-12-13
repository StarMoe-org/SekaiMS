using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.CustomProfile;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public sealed class SiteEditCustomFixtureOrnamentCollectionList : SiteEditContentListViewBase
	{
		public enum ViewType
		{
			All,
			CAN_BADGE,
			ACRYLIC_STAND,
			OTHER
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsFilterButton _filterButton;

		private readonly ContentListType _contentListType = ContentListType.Collection;

		private readonly global::System.Collections.Generic.List<global::Sekai.UserResource> _cellDataList = new global::System.Collections.Generic.List<global::Sekai.UserResource>();

		private global::System.Action<global::Sekai.UserResource, int> _onSelectCell;

		private global::Sekai.UnitType _currentFilteredUnitType = global::Sekai.UnitType.any;

		private ViewType _currentViewType;

		public void Initialize(global::System.Action<global::Sekai.UserResource, int> onSelectCell)
		{
			_onSelectCell = onSelectCell;
			_sortDropdown.Initialize(_contentListType, UpdateCellDataList);
			_filterButton.Initialize(ShowFilterDialog);
			InitializeListView();
		}

		public override void UpdateView()
		{
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
			RefreshFilterButton();
		}

		public void SetViewType(ViewType viewType)
		{
			_currentViewType = viewType;
		}

		protected override void InitializeListView()
		{
			_listView.OnInstantiate = OnInstantiate;
			_listView.OnCreateCell = OnCreateCell;
			base.InitializeListView();
		}

		private void UpdateCellDataList(SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> collection = SortCellDataList(GetFilteredCellDataList(global::Sekai.UserResourceFactory.GetUserResources(_contentListType)), sortType, sortOrder);
			global::System.Collections.Generic.List<global::Sekai.UserResource> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			cellDataList.Clear();
			if (count > 0)
			{
				cellDataList = _cellDataList;
			}
			cellDataList.AddRange(collection);
			global::System.Collections.Generic.List<global::Sekai.UserResource> cellDataList2 = _cellDataList;
			_listView.CreateViewItem(cellDataList2.Count);
			ResetListViewContentPosition();
			SetNothingMessage();
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> GetFilteredCellDataList(global::System.Collections.Generic.List<global::Sekai.UserResource> cellDataList)
		{
			if (cellDataList.IsNullOrEmpty())
			{
				return (global::Sekai.UserResource[])global::System.Linq.Enumerable.Empty<global::Sekai.UserResource>();
			}
			return cellDataList.Where(IsValidFilter);
		}

		private bool IsValidFilter(global::Sekai.UserResource target)
		{
			global::Sekai.CustomProfile.MasterResource masterResource = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable[global::Sekai.CustomProfile.ResourceType.collection].FirstOrDefault((global::Sekai.CustomProfile.MasterResource item) =>
			{
				global::Sekai.UserResource userResource = target;
				return item.id == userResource.resourceId;
			});
			if (masterResource == null)
			{
				return false;
			}
			if (masterResource.customProfileResourceCollectionType != null && global::System.Enum.IsDefined(typeof(global::Sekai.CustomProfileResourceCollectionType), masterResource.customProfileResourceCollectionType) && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.IsPlaceableCustomProfileCollectionResource(target.resourceId))
			{
				global::Sekai.CustomProfileResourceCollectionType customProfileResourceCollectionType = masterResource.CustomProfileResourceCollectionType;
				ViewType currentViewType = _currentViewType;
				if ((uint)currentViewType <= 3u)
				{
					switch (currentViewType)
					{
					case ViewType.OTHER:
						if (((int)(customProfileResourceCollectionType & global::Sekai.CustomProfileResourceCollectionType.keyholder) | (int)((uint)customProfileResourceCollectionType >> 2 << 2)) != 0)
						{
							goto default;
						}
						break;
					case ViewType.ACRYLIC_STAND:
						if (customProfileResourceCollectionType == global::Sekai.CustomProfileResourceCollectionType.acrylic_stand)
						{
							goto default;
						}
						break;
					case ViewType.CAN_BADGE:
						if (customProfileResourceCollectionType != global::Sekai.CustomProfileResourceCollectionType.can_badge)
						{
							break;
						}
						goto default;
					default:
					{
						if (_currentFilteredUnitType == global::Sekai.UnitType.any)
						{
							return true;
						}
						global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit customProfileCollectionResourceUnitByResourceId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCustomProfileCollectionResourceUnitByResourceId(target.resourceId);
						global::Sekai.UnitType currentFilteredUnitType = _currentFilteredUnitType;
						global::Sekai.UnitType unitType3;
						bool flag;
						if (customProfileCollectionResourceUnitByResourceId != null)
						{
							global::Sekai.UnitType unitType = customProfileCollectionResourceUnitByResourceId.UnitType;
							global::Sekai.UnitType? unitType2 = null;
							unitType2 = unitType;
							bool hasValue = unitType2.HasValue;
							unitType3 = unitType2.GetValueOrDefault();
							flag = hasValue;
						}
						else
						{
							flag = false;
							unitType3 = global::Sekai.UnitType.none;
						}
						return flag && currentFilteredUnitType == unitType3;
					}
					}
				}
			}
			return false;
		}

		private bool IsFilteredByViewType(global::Sekai.CustomProfileResourceCollectionType collectionType)
		{
			ViewType currentViewType = _currentViewType;
			bool flag;
			if ((uint)currentViewType <= 3u)
			{
				switch (currentViewType)
				{
				case ViewType.OTHER:
					return ((int)(collectionType & global::Sekai.CustomProfileResourceCollectionType.keyholder) | (int)((uint)collectionType >> 2 << 2)) != 0;
				case ViewType.ACRYLIC_STAND:
					flag = collectionType != global::Sekai.CustomProfileResourceCollectionType.acrylic_stand;
					goto IL_00d0;
				case ViewType.CAN_BADGE:
					flag = collectionType != global::Sekai.CustomProfileResourceCollectionType.can_badge;
					goto IL_00d0;
				default:
					{
						return true;
					}
					IL_00d0:
					return !flag;
				}
			}
			return false;
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> SortCellDataList(global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> sortList, SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			if ((uint)sortType <= 4u)
			{
				global::System.Linq.IOrderedEnumerable<global::Sekai.UserResource> source;
				global::System.Linq.IOrderedEnumerable<global::Sekai.UserResource> orderedEnumerable;
				switch (sortType)
				{
				case SortType.AlphabeticalOrder:
					source = sortList.OrderBy(GetSortTypeAlphabeticalOrderOrderValue);
					goto IL_00e0;
				case SortType.Count:
					source = sortList.OrderBy(GetSortTypeCountOrderValue);
					goto IL_00e0;
				case SortType.Get:
					source = sortList.OrderBy(GetSortTypeGetOrderValue);
					goto IL_00e0;
				default:
					orderedEnumerable = sortList.OrderBy(GetSortTypeDefaultOrderValue);
					if (sortOrder == global::Sekai.SortOrderBy.Asc)
					{
						goto IL_015d;
					}
					goto IL_0163;
				case SortType.Sequence:
					break;
					IL_00e0:
					orderedEnumerable = source.ThenBy(GetSortTypeDefaultOrderValue);
					if (sortOrder != global::Sekai.SortOrderBy.Asc)
					{
						goto IL_0163;
					}
					goto IL_015d;
					IL_0163:
					return orderedEnumerable.Reverse();
					IL_015d:
					return orderedEnumerable;
				}
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private int GetSortTypeDefaultOrderValue(global::Sekai.UserResource sort)
		{
			return global::Sekai.CustomProfile.CustomProfileUtility.GetAllCollectionMasterData().FirstOrDefault((global::Sekai.CustomProfile.MasterResource x) =>
			{
				global::Sekai.UserResource userResource = sort;
				return x.id == userResource.resourceId;
			})?.seq ?? int.MaxValue;
		}

		private long GetSortTypeGetOrderValue(global::Sekai.UserResource sort)
		{
			return long.MaxValue;
		}

		private int GetSortTypeCountOrderValue(global::Sekai.UserResource sort)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserCustomProfileResource(sort.resourceId, global::Sekai.CustomProfile.ResourceType.collection)?.quantity ?? int.MaxValue;
		}

		private string GetSortTypeAlphabeticalOrderOrderValue(global::Sekai.UserResource sort)
		{
			string text = (from keyValuePair in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable
				where keyValuePair.Key == global::Sekai.CustomProfile.ResourceType.collection
				select ImprovedLinq.FirstOrDefault(keyValuePair.Value, (global::Sekai.CustomProfile.MasterResource resource) =>
				{
					global::Sekai.UserResource userResource = sort;
					return resource.id == userResource.resourceId;
				})).FirstOrDefault()?.pronunciation;
			return (text != null) ? text : "";
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
		}

		private new void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			UIPartsItemThumbnailListViewItem cell;
			if (item is not null)
			{
				if (!(item is UIPartsItemThumbnailListViewItem))
				{
					throw new global::System.InvalidCastException();
				}
				cell = item as UIPartsItemThumbnailListViewItem;
			}
			else
			{
				cell = null;
			}
			UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = item as UIPartsItemThumbnailListViewItem;
			if (!_cellDataList.IsNullOrEmpty())
			{
				global::System.Collections.Generic.List<global::Sekai.UserResource> cellDataList = _cellDataList;
				int count = cellDataList.Count;
				int num = listIndex;
				if (count > num)
				{
					SetupCell(listIndex, cell, cellDataList[num]);
					cell.SetClickSe("se_mysekai_ui_select");
					UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem2 = cell;
					global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase> func = (global::Sekai.Mysekai.MysekaiEventDataBase dataBase) =>
					{
						UpdateCellDataEvent(cell, listIndex, dataBase);
					};
					global::Sekai.Mysekai.MysekaiEventAction mysekaiEventAction = default;
					uIPartsItemThumbnailListViewItem2.RemoveAllAndSetupEventDispatcher(new global::Sekai.Mysekai.MysekaiEventAction(global::Sekai.Mysekai.MysekaiEventType.UpdateCustomProfileCollectionResourceSiteLayoutedCount, func));
					base.OnCreateCell(null, listIndex);
				}
			}
		}

		private void SetupCell(int index, UIPartsItemThumbnailListViewItem cell, global::Sekai.UserResource userResource)
		{
			global::Sekai.UserResource placeableUserResource = new global::Sekai.UserResource(userResource.resourceId, userResource.ResourceType, userResource.resourceLevel, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetCustomProfileCollectionResourcePlaceableCount(userResource.resourceId));
			cell.SetupCustomProfileCollectionResource(index, placeableUserResource, (global::Sekai.UserResource _) =>
			{
				UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = cell;
				if (uIPartsItemThumbnailListViewItem is null)
				{
					throw new global::System.NullReferenceException();
				}
				_onSelectCell?.Invoke(placeableUserResource, uIPartsItemThumbnailListViewItem.CurrentIndex);
			});
		}

		private void OnSelectCollection(global::Sekai.UserResource userResource, int index)
		{
			_onSelectCell?.Invoke(userResource, index);
		}

		private void UpdateCellDataEvent(UIPartsItemThumbnailListViewItem cell, int index, global::Sekai.Mysekai.MysekaiEventDataBase dataBase)
		{
			if (dataBase == null || !(dataBase is global::Sekai.Mysekai.UpdateCustomProfileCollectionResourceSiteLayoutedCountEventData updateCustomProfileCollectionResourceSiteLayoutedCountEventData) || _cellDataList.IsNullOrEmpty())
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UserResource> cellDataList = _cellDataList;
			if (cellDataList.Count <= index)
			{
				return;
			}
			global::Sekai.UserResource userResource = cellDataList[index];
			if (userResource.resourceId == updateCustomProfileCollectionResourceSiteLayoutedCountEventData.CustomProfileResourceId)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.IsPlaceableCustomProfileCollectionResource(updateCustomProfileCollectionResourceSiteLayoutedCountEventData.CustomProfileResourceId))
				{
					SetupCell(index, cell, userResource);
					return;
				}
				_cellDataList.RemoveAt(index);
				global::System.Collections.Generic.List<global::Sekai.UserResource> cellDataList2 = _cellDataList;
				_listView.CreateViewItem(cellDataList2.Count, isSnap: false);
			}
		}

		protected override bool HasCellDataList()
		{
			return !_cellDataList.IsNullOrEmpty();
		}

		private bool IsFiltered()
		{
			return _currentFilteredUnitType != global::Sekai.UnitType.any;
		}

		private void ShowFilterDialog()
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.UnitFilterDialog>(global::Sekai.DialogType.UnitFilterDialog, null, null).Setup(_currentFilteredUnitType, OnFiltered);
		}

		private void OnFiltered(global::Sekai.UnitType unitType)
		{
			global::Sekai.UIPartsFilterButton filterButton = _filterButton;
			_currentFilteredUnitType = unitType;
			filterButton.Filter = unitType != global::Sekai.UnitType.any;
			UpdateView();
		}

		private void RefreshFilterButton()
		{
			_filterButton.Filter = _currentFilteredUnitType != global::Sekai.UnitType.any;
		}

		public override void Dispose()
		{
			_onSelectCell = null;
			SetOnCreateCell(null);
			global::System.Collections.Generic.List<global::Sekai.UserResource> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			cellDataList.Clear();
		}

		public void SetOnSearch(global::System.Action onSearch)
		{
			_filterButton.SetCallback(onSearch);
		}
	}
}
