using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public sealed class SiteEditCustomFixtureOrnamentPenlightList : SiteEditContentListViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsFilterButton _filterButton;

		private readonly ContentListType _contentListType = ContentListType.Penlight;

		private readonly global::System.Collections.Generic.List<global::Sekai.UserResource> _cellDataList = new global::System.Collections.Generic.List<global::Sekai.UserResource>();

		private global::System.Action<global::Sekai.UserResource, int> _onSelectCell;

		private global::Sekai.UnitType _currentFilteredUnitType = global::Sekai.UnitType.any;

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
			global::Sekai.ApiData.MasterPenlightUnit mysekaiPenlightUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPenlightUnit(target.resourceId);
			if (mysekaiPenlightUnit == null)
			{
				return false;
			}
			global::Sekai.UnitType currentFilteredUnitType = _currentFilteredUnitType;
			if (currentFilteredUnitType == global::Sekai.UnitType.any)
			{
				return true;
			}
			return currentFilteredUnitType == mysekaiPenlightUnit.UnitType;
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> SortCellDataList(global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> sortList, SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			global::System.Linq.IOrderedEnumerable<global::Sekai.UserResource> orderedEnumerable;
			if (sortType != SortType.AlphabeticalOrder)
			{
				if (sortType != SortType.Default)
				{
					throw new global::System.ArgumentOutOfRangeException();
				}
				orderedEnumerable = sortList.OrderBy(GetSortTypeDefaultOrderValue);
				if (sortOrder == global::Sekai.SortOrderBy.Asc)
				{
					return orderedEnumerable;
				}
			}
			else
			{
				orderedEnumerable = sortList.OrderBy(GetSortTypeAlphabeticalOrderOrderValue).ThenBy(GetSortTypeDefaultOrderValue);
				if (sortOrder == global::Sekai.SortOrderBy.Asc)
				{
					return orderedEnumerable;
				}
			}
			return orderedEnumerable.Reverse();
		}

		private int GetSortTypeDefaultOrderValue(global::Sekai.UserResource sort)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(sort.resourceId)?.seq ?? int.MaxValue;
		}

		private string GetSortTypeAlphabeticalOrderOrderValue(global::Sekai.UserResource sort)
		{
			string text = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(sort.resourceId)?.pronunciation;
			return (text != null) ? text : "";
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
		}

		private new void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = (UIPartsItemThumbnailListViewItem)item;
			SetupCell(listIndex, uIPartsItemThumbnailListViewItem, _cellDataList[uIPartsItemThumbnailListViewItem.CurrentIndex]);
			uIPartsItemThumbnailListViewItem.SetClickSe("se_mysekai_ui_select");
			base.OnCreateCell(null, listIndex);
		}

		private void SetupCell(int index, UIPartsItemThumbnailListViewItem cell, global::Sekai.UserResource userResource)
		{
			cell.Setup(index, userResource, (global::Sekai.UserResource _) =>
			{
				UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = cell;
				if (uIPartsItemThumbnailListViewItem is null)
				{
					throw new global::System.NullReferenceException();
				}
				_onSelectCell?.Invoke(userResource, uIPartsItemThumbnailListViewItem.CurrentIndex);
			});
		}

		private void OnSelectPenlight(global::Sekai.UserResource userResource, int index)
		{
			_onSelectCell?.Invoke(userResource, index);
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
	}
}
