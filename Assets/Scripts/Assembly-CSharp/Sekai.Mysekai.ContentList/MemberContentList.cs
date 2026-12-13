using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using CP.Extensions;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.UI.Interface;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class MemberContentList : ContentListBase
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.UserCard, bool> _003C_003E9__23_0;

			public static global::System.Func<global::Sekai.UserCard, global::Sekai.UserCard> _003C_003E9__23_1;

			public static global::System.Func<global::Sekai.UserCard, global::Sekai.CardList.CellData> _003C_003E9__23_2;

			public static global::System.Func<global::Sekai.CardList.CellData, global::Sekai.CardThumbnailViewDataBase> _003C_003E9__26_0;

			public static global::System.Func<int, bool> _003C_003E9__26_1;

			public static global::System.Func<int, bool> _003C_003E9__31_0;

			public static global::System.Func<global::Sekai.CardList.CellData, bool> _003C_003E9__32_0;

			public static global::System.Func<global::Sekai.CardList.CellData, bool> _003C_003E9__32_1;

			internal bool _003CCreateCellData_003Eb__23_0(global::Sekai.UserCard card)
			{
				if (card.DoneSpecialTraining)
				{
					global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(card.cardId);
					if (masterCard == null)
					{
						return false;
					}
					return !masterCard.IsOnlyAfterTraining;
				}
				return false;
			}

			internal global::Sekai.UserCard _003CCreateCellData_003Eb__23_1(global::Sekai.UserCard card)
			{
				global::Sekai.UserCard userCard = new global::Sekai.UserCard(card);
				userCard.defaultImage = ((!(userCard.defaultImage == "special_training")) ? "special_training" : "original");
				return userCard;
			}

			internal global::Sekai.CardList.CellData _003CCreateCellData_003Eb__23_2(global::Sekai.UserCard card)
			{
				return new global::Sekai.CardList.CellData(card);
			}

			internal global::Sekai.CardThumbnailViewDataBase _003CUpdateCellDataList_003Eb__26_0(global::Sekai.CardList.CellData d)
			{
				return d.ViewData;
			}

			internal bool _003CUpdateCellDataList_003Eb__26_1(int v)
			{
				return v == 10;
			}

			internal bool _003CCheckFilter_003Eb__31_0(int id)
			{
				return id == 1;
			}

			internal bool _003CSortCellDataList_003Eb__32_0(global::Sekai.CardList.CellData x)
			{
				return MysekaiCanvasUtility.IsEnoughMaterial(x.MasterCharacter.id);
			}

			internal bool _003CSortCellDataList_003Eb__32_1(global::Sekai.CardList.CellData x)
			{
				return MysekaiCanvasUtility.IsEnoughMaterial(x.MasterCharacter.id);
			}
		}

		private const int SUB_GENRE_CANVAS = 10;

		[global::UnityEngine.SerializeField]
		private ContentListSortDropDown _sortDropdown;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UIPartsLeftTabListController _tabListController;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UIPartsFilterButton _filterButton;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh _nothingText;

		protected global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> cellDataList;

		protected global::Sekai.CardList.CellData[] cellDatas;

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellEvent;

		private global::UnityEngine.Vector2 backupScrollPosition = global::UnityEngine.Vector2.zero;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> tabCellDataList;

		private ContentTabViewData selectTabCellData;

		private global::System.Action<bool> _onCanvasTabSelected;

		protected global::Sekai.UI.Interface.ICanvasMemberListFilterSort filterDialog;

		private global::Sekai.CardList.FilterUnit _filterUnit;

		private global::Sekai.CardListFilterDialog.ViewData _filterDialogViewData;

		private global::System.Action<global::Sekai.UI.CardListFilterSortSettingData> _onFilterOkEvent;

		private int[] _unCheckedCharacterIds;

		private global::Sekai.CardRarityFilterType[] _unCheckedFilterRarityTypes;

		private global::Sekai.Mysekai.CanvasMemberListFilterDialog.FilterCanvasFinishType _filterCanvasFinishType;

		public override void Initialize()
		{
			base.Initialize();
			_sortDropdown.Initialize(contentListType, UpdateCellDataList, new SortType[2]
			{
				SortType.Default,
				SortType.RarityOrder
			});
			UpdateView();
		}

		public override void UpdateView()
		{
			InitListView();
			tabCellDataList = GenerateTabCellDataList(contentListType);
			selectTabCellData = tabCellDataList.First();
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
			InitListTab();
		}

		public void SetOnCanvasTabSelected(global::System.Action<bool> onCanvasTabSelected)
		{
			_onCanvasTabSelected = onCanvasTabSelected;
		}

		private void InitListView()
		{
			CreateCellData();
			if (cellDataList == null)
			{
				cellDataList = new global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase>();
			}
			base.listView.OnInstantiate = OnInstantiate;
			global::System.Action<global::Sekai.UI.ListViewItem, int> action = OnCreateCellEvent;
			global::Sekai.UI.ListView listView = base.listView;
			if (action == null)
			{
				action = OnCreateCell;
			}
			listView.OnCreateCell = action;
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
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

		private void CreateCellData()
		{
			global::System.Collections.Generic.List<global::Sekai.UserCard> list = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards.ToList();
			list.AddRange(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CardList.userCards.Where((global::Sekai.UserCard card) =>
			{
				if (card.DoneSpecialTraining)
				{
					global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(card.cardId);
					if (masterCard == null)
					{
						return false;
					}
					return !masterCard.IsOnlyAfterTraining;
				}
				return false;
			}).Select((global::Sekai.UserCard card) =>
			{
				global::Sekai.UserCard userCard = new global::Sekai.UserCard(card);
				userCard.defaultImage = ((!(userCard.defaultImage == "special_training")) ? "special_training" : "original");
				return userCard;
			}).ToList());
			cellDatas = list.Select((global::Sekai.UserCard card) => new global::Sekai.CardList.CellData(card)).ToArray();
		}

		private void InitListTab()
		{
			_tabListController.OnSelectCell = OnSelectCellTabList;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list = tabCellDataList;
			_tabListController.Initialize(list.ToArray(), selectTabCellData);
			_tabListController.SetDisplayingSubTab(isActive: false);
			global::Sekai.UIPartsFilterButton filterButton = _filterButton;
			filterButton.Setup(filterButton.Filter, OnClickFilter);
		}

		public override void UpdateCellDataList()
		{
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
		}

		protected override void UpdateCellDataList(SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			global::System.Collections.Generic.List<global::Sekai.CardList.CellData> source = SortCellDataList(GetFilteredCellDataList(cellDatas), sortType, sortOrder);
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = cellDataList;
			}
			list.AddRange(source.Select((global::Sekai.CardList.CellData d) => d.ViewData));
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list2 = cellDataList;
			listView.CreateViewItem(list2.Count);
			ResetListViewContentPosition();
			SetNothingMessage();
			bool flag = selectTabCellData.ids.Any((int v) => v == 10);
			global::System.Action<bool> onCanvasTabSelected = _onCanvasTabSelected;
			if (flag)
			{
				onCanvasTabSelected?.Invoke(obj: true);
			}
			else
			{
				onCanvasTabSelected?.Invoke(obj: false);
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.CardList.CellData> GetFilteredCellDataList(global::Sekai.CardList.CellData[] cellDatas)
		{
			return cellDatas.Where((global::Sekai.CardList.CellData d) => IsMatchFilter(d)).ToList();
		}

		private bool IsMatchFilter(global::Sekai.CardList.CellData d)
		{
			if (IsMatchFilterUnitType(d))
			{
				if (!_unCheckedCharacterIds.IsNullOrEmpty() && _unCheckedCharacterIds.Contains(d.MasterCharacter.id))
				{
					return false;
				}
				if (!IsMatchCanvasFinshType(d))
				{
					return false;
				}
				if (_unCheckedFilterRarityTypes.IsNullOrEmpty())
				{
					return true;
				}
				return !_unCheckedFilterRarityTypes.Contains(d.RarityFilterType);
			}
			return false;
		}

		private bool IsMatchFilterUnitType(global::Sekai.CardList.CellData data)
		{
			if (_filterUnit != global::Sekai.CardList.FilterUnit.All)
			{
				global::Sekai.CardListFilterDialog.ViewData filterDialogViewData;
				if (_filterDialogViewData.IsFixedUnitType)
				{
					byte unit = data.Unit;
					filterDialogViewData = _filterDialogViewData;
					if (filterDialogViewData.FixedUnitType == (global::Sekai.CardList.FilterUnit)unit)
					{
						return true;
					}
				}
				else
				{
					filterDialogViewData = _filterDialogViewData;
				}
				if (!filterDialogViewData.IsFixedUnitType)
				{
					byte unit2 = data.Unit;
					if (_filterUnit == (global::Sekai.CardList.FilterUnit)unit2)
					{
						return true;
					}
				}
				global::Sekai.CardListFilterDialog.ViewData filterDialogViewData2;
				if (_filterDialogViewData.IsFixedUnitType)
				{
					byte subUnit = data.SubUnit;
					filterDialogViewData2 = _filterDialogViewData;
					if (filterDialogViewData2.FixedUnitType == (global::Sekai.CardList.FilterUnit)subUnit)
					{
						return true;
					}
				}
				else
				{
					filterDialogViewData2 = _filterDialogViewData;
				}
				if (!filterDialogViewData2.IsFixedUnitType)
				{
					byte subUnit2 = data.SubUnit;
					if (_filterUnit != (global::Sekai.CardList.FilterUnit)subUnit2)
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		private bool IsMatchCanvasFinshType(global::Sekai.CardList.CellData data)
		{
			global::Sekai.Mysekai.CanvasMemberListFilterDialog.FilterCanvasFinishType filterCanvasFinishType = _filterCanvasFinishType;
			switch (filterCanvasFinishType)
			{
			case global::Sekai.Mysekai.CanvasMemberListFilterDialog.FilterCanvasFinishType.CanvasFinish:
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases?.Any((global::Sekai.ApiData.UserMysekaiCanvas x) =>
				{
					global::Sekai.CardThumbnailViewDataBase viewData = data.ViewData;
					return x.cardId == viewData.CardId && x.isSpecialTraining != viewData.IsIllustNormal;
				}) ?? false;
			default:
				global::CP.LogUtility.LogError($"未定義の_filterCanvasFinishType: {filterCanvasFinishType}");
				return false;
			case global::Sekai.Mysekai.CanvasMemberListFilterDialog.FilterCanvasFinishType.CanvasNoFinish:
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases?.All((global::Sekai.ApiData.UserMysekaiCanvas x) =>
				{
					global::Sekai.CardThumbnailViewDataBase viewData = data.ViewData;
					return x.cardId != viewData.CardId || x.isSpecialTraining == viewData.IsIllustNormal;
				}) ?? true;
			case global::Sekai.Mysekai.CanvasMemberListFilterDialog.FilterCanvasFinishType.All:
				return true;
			}
		}

		private bool CheckFilter(global::Sekai.CardList.CellData sort)
		{
			ContentTabViewData contentTabViewData = selectTabCellData;
			if (contentTabViewData != null)
			{
				if (contentTabViewData.ids.Any((int id) => id == 1))
				{
					return true;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetUnitProfileTabs().FirstOrDefault((global::Sekai.MasterUnitProfile x) =>
				{
					ContentTabViewData contentTabViewData2 = selectTabCellData;
					return x.unitName == contentTabViewData2.name;
				}).unit.TryGetEnum<global::Sekai.UnitType>() == sort.MasterCharacter.UnitType;
			}
			return true;
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.CardList.CellData> SortCellDataList(global::System.Collections.Generic.List<global::Sekai.CardList.CellData> sortList, SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			global::System.Collections.Generic.List<global::Sekai.CardList.CellData> list = (sortType switch
			{
				SortType.Default => (global::System.Collections.Generic.IEnumerable<global::Sekai.CardList.CellData>)sortList.OrderBy(GetSortTypeDefaultOrderValue), 
				SortType.RarityOrder => sortList.OrderBy(GetSortTypeRarityOrderValue).ThenBy(GetSortTypeDefaultOrderValue), 
				_ => throw new global::System.ArgumentOutOfRangeException(), 
			}).ToList();
			global::System.Collections.Generic.IEnumerable<global::Sekai.CardList.CellData> source;
			global::System.Func<global::Sekai.CardList.CellData, bool> func;
			if (sortOrder != global::Sekai.SortOrderBy.Asc)
			{
				source = global::System.Linq.Enumerable.Reverse(list);
				func = (global::Sekai.CardList.CellData x) => MysekaiCanvasUtility.IsEnoughMaterial(x.MasterCharacter.id);
			}
			else
			{
				func = (global::Sekai.CardList.CellData x) => MysekaiCanvasUtility.IsEnoughMaterial(x.MasterCharacter.id);
				source = list;
			}
			return source.OrderByDescending(func).ToList();
		}

		private int GetSortTypeDefaultOrderValue(global::Sekai.CardList.CellData cellData)
		{
			if (selectTabCellData != null)
			{
				if (contentListType == ContentListType.Member)
				{
					return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cellData.ViewData.CardId)?.seq ?? int.MaxValue;
				}
				throw new global::System.ArgumentOutOfRangeException();
			}
			return int.MaxValue;
		}

		private long GetSortTypeGetOrderValue(global::Sekai.CardList.CellData cellData)
		{
			if (selectTabCellData != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cellData.ViewData.CardId).releaseAt;
			}
			return long.MaxValue;
		}

		private int GetSortTypeCountOrderValue(global::Sekai.CardList.CellData cellData)
		{
			if (selectTabCellData != null)
			{
				if (contentListType == ContentListType.Member)
				{
					return int.MaxValue;
				}
				throw new global::System.ArgumentOutOfRangeException();
			}
			return int.MaxValue;
		}

		private long GetSortTypeRarityOrderValue(global::Sekai.CardList.CellData cellData)
		{
			if (selectTabCellData != null)
			{
				global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cellData.ViewData.CardId);
				global::Sekai.MasterCardRarity masterCardRarity = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardRarity(masterCard.RarityType);
				if (masterCardRarity != null)
				{
					return masterCardRarity.seq;
				}
				object[] array = new object[1];
				string cardRarityType = masterCard.cardRarityType;
				if (cardRarityType != null)
				{
					array[0] = cardRarityType;
					global::CP.LogUtility.LogError("MasterCardRarityがない. rarity.{0}", array);
					return 0L;
				}
				array[0] = cardRarityType;
				global::CP.LogUtility.LogError("MasterCardRarityがない. rarity.{0}", array);
				return 0L;
			}
			return long.MaxValue;
		}

		private void OnClickFilter()
		{
			global::Sekai.Mysekai.CanvasMemberListFilterDialog canvasMemberListFilterDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Mysekai.CanvasMemberListFilterDialog>(global::Sekai.DialogType.CanvasMemberListFilterDialog, OnFilterOK, null);
			int[] array = _unCheckedCharacterIds;
			global::Sekai.CardList.FilterUnit filterUnit = _filterUnit;
			if (array == null)
			{
				array = global::System.Array.Empty<int>();
			}
			global::Sekai.CardRarityFilterType[] array2 = _unCheckedFilterRarityTypes;
			if (array2 == null)
			{
				array2 = global::System.Array.Empty<global::Sekai.CardRarityFilterType>();
			}
			canvasMemberListFilterDialog.Setup(filterUnit, global::Sekai.CardList.SortKey.Get, array, array2, _filterCanvasFinishType);
			filterDialog = canvasMemberListFilterDialog;
		}

		private void OnFilterOK()
		{
			global::Sekai.CardList.FilterUnit filterUnit = filterDialog.SettingResult.FilterUnit;
			global::Sekai.UI.Interface.ICanvasMemberListFilterSort canvasMemberListFilterSort = filterDialog;
			_filterUnit = filterUnit;
			_unCheckedCharacterIds = canvasMemberListFilterSort.SettingResult.UnCheckedCharacterIds;
			_unCheckedFilterRarityTypes = filterDialog.SettingResult.UnCheckedFilterRarityTypes;
			_filterCanvasFinishType = filterDialog.CanvasFinishType;
			UpdateFilterView();
			UpdateCellDataList();
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
			listView.CreateViewItem(list.Count);
			ResetListViewContentPosition();
			global::CP.SystemUtility.SafeCallback(_onFilterOkEvent, filterDialog.SettingResult);
		}

		private bool IsFiltered()
		{
			if (filterDialog.SettingResult.UnCheckedCharacterIds.Length == 0)
			{
				if (filterDialog.CanvasFinishType != global::Sekai.Mysekai.CanvasMemberListFilterDialog.FilterCanvasFinishType.All)
				{
					return true;
				}
				return filterDialog.SettingResult.UnCheckedFilterRarityTypes.Length != 0;
			}
			return true;
		}

		private void UpdateFilterView()
		{
			_filterButton.Filter = IsFiltered();
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
		}

		protected override void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			global::Sekai.UI.CardListCell cell;
			if (item is not null)
			{
				if (!(item is global::Sekai.UI.CardListCell))
				{
					throw new global::System.InvalidCastException();
				}
				cell = item as global::Sekai.UI.CardListCell;
			}
			else
			{
				cell = null;
			}
			global::Sekai.UI.CardListCell cardListCell = item as global::Sekai.UI.CardListCell;
			global::Sekai.UI.CardListCell cardListCell2 = cell;
			cardListCell2.Setup(cellDataList[cardListCell2.CurrentIndex], (global::Sekai.CardThumbnailViewDataBase _) =>
			{
				MemberContentList memberContentList = this;
				global::Sekai.UI.CardListCell cardListCell5 = cell;
				memberContentList.OnClickCell(memberContentList.cellDataList[cardListCell5.CurrentIndex], cell.CurrentIndex);
			}, null);
			global::Sekai.UI.CardListCell cardListCell3 = cell;
			cardListCell3.SetActiveCanvasBonusIcon(cellDataList[cardListCell3.CurrentIndex].IsCreatedCanvas);
			cell.SetEnableLongPress(isEnable: false);
			global::Sekai.UI.CardListCell cardListCell4 = cell;
			cardListCell4.SetCover(MysekaiCanvasUtility.IsEnoughMaterial(cellDataList[cardListCell4.CurrentIndex].MasterCard.characterId));
			cell.CardThumbnail.CardInfoView.SetActiveRarity(active: false);
			cell.CardThumbnail.CardInfoView.SetActiveParamText(active: false);
			cell.CardThumbnail.CardInfoView.SetActiveAttribute(active: false);
			cell.CardThumbnail.CardInfoView.SetActiveMasterLv(active: false);
			base.OnCreateCell(null, listIndex);
		}

		private object GetSelectedCellData(int listIndex)
		{
			if (cellDataList.IsNullOrEmpty())
			{
				return null;
			}
			return cellDataList[listIndex];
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

		private void CreateTab()
		{
			if (selectTabCellData == null)
			{
				tabCellDataList = GenerateTabCellDataList(contentListType);
			}
			bool flag = tabCellDataList.IsNullOrEmpty();
			global::UnityEngine.GameObject gameObject = _tabListController.gameObject;
			if (flag)
			{
				gameObject.SetActive(value: false);
			}
			else
			{
				gameObject.SetActive(value: true);
				selectTabCellData = tabCellDataList[0];
				_tabListController.OnSelectCell = OnSelectCellTabList;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list = tabCellDataList;
				_tabListController.Initialize(list.ToArray(), selectTabCellData);
				_tabListController.SetDisplayingSubTab(isActive: false);
			}
			OnSelectCellTabList(selectTabCellData);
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
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
			listView.CreateViewItem(list.Count);
		}

		private bool CheckParentCategoryFilter(global::System.Collections.Generic.List<int> selectCellIds, int id)
		{
			return selectCellIds.Any((int v) => v == 1 || id == v);
		}
	}
}
