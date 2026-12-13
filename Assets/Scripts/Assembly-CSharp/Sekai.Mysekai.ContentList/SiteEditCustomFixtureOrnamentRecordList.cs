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
	public sealed class SiteEditCustomFixtureOrnamentRecordList : SiteEditContentListViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsFilterButton _filterButton;

		private readonly ContentListType _contentListType = ContentListType.RecordJacket;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> _cellDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel>();

		private global::System.Action<global::Sekai.Mysekai.MysekaiMusicRecordModel, int> _onSelectCell;

		private global::Sekai.UnitType _currentFilteredUnitType = global::Sekai.UnitType.any;

		public void Initialize(global::System.Action<global::Sekai.Mysekai.MysekaiMusicRecordModel, int> onSelectCell)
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
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> collection = SortCellDataList(GetFilteredCellDataList(CreateCellDataList()), sortType, sortOrder);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			cellDataList.Clear();
			if (count > 0)
			{
				cellDataList = _cellDataList;
			}
			cellDataList.AddRange(collection);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> cellDataList2 = _cellDataList;
			_listView.CreateViewItem(cellDataList2.Count);
			ResetListViewContentPosition();
			SetNothingMessage();
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> CreateCellDataList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel>();
			global::Sekai.ApiData.UserMysekaiMusicRecord[] userMysekaiMusicRecords = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMusicRecords;
			int num = userMysekaiMusicRecords.Length;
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
					global::Sekai.ApiData.UserMysekaiMusicRecord userMysekaiMusicRecord;
					global::Sekai.Mysekai.MysekaiMusicRecordModel mysekaiMusicRecordModel;
					try
					{
						userMysekaiMusicRecord = userMysekaiMusicRecords[(nint)num2];
						mysekaiMusicRecordModel = new global::Sekai.Mysekai.MysekaiMusicRecordModel(userMysekaiMusicRecord.mysekaiMusicRecordId);
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
						goto IL_0255;
					}
					if (!mysekaiMusicRecordModel.IsSoundTrack)
					{
						mysekaiMusicRecordModel.SetupMusicVocalInfo(global::Sekai.MusicUtility.GetMasterMusicVocal(mysekaiMusicRecordModel.MasterMusicAll, mysekaiMusicRecordModel.DefaultMusicType).Id);
						list.Add(mysekaiMusicRecordModel);
						global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel>();
						foreach (global::Sekai.MasterMusicVocalModel musicVocal in mysekaiMusicRecordModel.MasterMusicAll.MusicVocals)
						{
							global::Sekai.Mysekai.MysekaiMusicRecordModel mysekaiMusicRecordModel2 = new global::Sekai.Mysekai.MysekaiMusicRecordModel(userMysekaiMusicRecord.mysekaiMusicRecordId);
							mysekaiMusicRecordModel2.SetupMusicVocalInfo(musicVocal.Id);
							if (mysekaiMusicRecordModel2.IsMusicAssetVariant)
							{
								list2.Add(mysekaiMusicRecordModel2);
							}
						}
						list.AddRange(list2);
					}
					IL_0255:
					int num4 = userMysekaiMusicRecords.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			return list;
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> GetFilteredCellDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> cellDataList)
		{
			if (cellDataList.IsNullOrEmpty())
			{
				return (global::Sekai.Mysekai.MysekaiMusicRecordModel[])global::System.Linq.Enumerable.Empty<global::Sekai.Mysekai.MysekaiMusicRecordModel>();
			}
			return cellDataList.Where(IsValidFilter);
		}

		private bool IsValidFilter(global::Sekai.Mysekai.MysekaiMusicRecordModel recordModel)
		{
			if (recordModel.IsSoundTrack)
			{
				return false;
			}
			global::Sekai.MusicTag musicTagByUnitType = global::Sekai.MusicUtility.GetMusicTagByUnitType(_currentFilteredUnitType);
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicTags(musicTagByUnitType).Any((global::Sekai.MasterMusicTag x) =>
			{
				global::Sekai.Mysekai.MysekaiMusicRecordModel mysekaiMusicRecordModel = recordModel;
				return x.musicId == mysekaiMusicRecordModel.MusicId;
			});
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> SortCellDataList(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> sortList, SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> orderedEnumerable;
			global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.MysekaiMusicRecordModel> source;
			if (sortType != SortType.AlphabeticalOrder)
			{
				if (sortType != SortType.Get)
				{
					if (sortType == SortType.Default)
					{
						orderedEnumerable = sortList.OrderBy(GetSortTypeDefaultOrderValue);
						if (sortOrder == global::Sekai.SortOrderBy.Asc)
						{
							return orderedEnumerable;
						}
						return orderedEnumerable.Reverse();
					}
					throw new global::System.ArgumentOutOfRangeException();
				}
				source = sortList.OrderBy(GetSortTypeGetOrderValue);
			}
			else
			{
				source = sortList.OrderBy(GetSortTypeAlphabeticalOrderOrderValue);
			}
			orderedEnumerable = source.ThenBy(GetSortTypeDefaultOrderValue);
			if (sortOrder != global::Sekai.SortOrderBy.Asc)
			{
				return orderedEnumerable.Reverse();
			}
			return orderedEnumerable;
		}

		private int GetSortTypeDefaultOrderValue(global::Sekai.Mysekai.MysekaiMusicRecordModel recordModel)
		{
			return recordModel.Seq;
		}

		private long GetSortTypeGetOrderValue(global::Sekai.Mysekai.MysekaiMusicRecordModel recordModel)
		{
			return recordModel?.ObtainedAt ?? 0L;
		}

		private string GetSortTypeAlphabeticalOrderOrderValue(global::Sekai.Mysekai.MysekaiMusicRecordModel recordModel)
		{
			string text = recordModel?.Pronunciation;
			return (text != null) ? text : "";
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
		}

		public override void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			if (item is null || !(item is UIPartsItemThumbnailListViewItem))
			{
				return;
			}
			UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = item as UIPartsItemThumbnailListViewItem;
			if ((uint)listIndex >> 31 << 31 == 0 && uIPartsItemThumbnailListViewItem is not null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> cellDataList = _cellDataList;
				if (cellDataList.Count > listIndex)
				{
					SetupCell(uIPartsItemThumbnailListViewItem, cellDataList[listIndex]);
					uIPartsItemThumbnailListViewItem.SetClickSe("se_mysekai_ui_select");
					base.OnCreateCell(null, listIndex);
				}
			}
		}

		private void SetupCell(UIPartsItemThumbnailListViewItem cell, global::Sekai.Mysekai.MysekaiMusicRecordModel recordModel)
		{
			cell.Setup(recordModel, (global::Sekai.UserResource _) =>
			{
				UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = cell;
				OnSelectRecord(recordModel, uIPartsItemThumbnailListViewItem.CurrentIndex);
			});
		}

		protected override bool HasCellDataList()
		{
			return !_cellDataList.IsNullOrEmpty();
		}

		private void OnSelectRecord(global::Sekai.Mysekai.MysekaiMusicRecordModel recordModel, int index)
		{
			_onSelectCell?.Invoke(recordModel, index);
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
			SetOnCreateCell(null);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMusicRecordModel> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			cellDataList.Clear();
			_onSelectCell = null;
		}
	}
}
