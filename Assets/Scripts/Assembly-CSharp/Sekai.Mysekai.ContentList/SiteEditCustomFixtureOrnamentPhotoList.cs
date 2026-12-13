using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;

namespace Sekai.Mysekai.ContentList
{
	public sealed class SiteEditCustomFixtureOrnamentPhotoList : SiteEditContentListViewBase
	{
		private readonly ContentListType _contentListType = ContentListType.Photo;

		private readonly global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto> _cellDataList = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto>();

		private global::System.Action<global::Sekai.ApiData.UserMysekaiPhoto, int> _onSelectCell;

		public void Initialize(global::System.Action<global::Sekai.ApiData.UserMysekaiPhoto, int> onSelectCell)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.UpdateCustomPhotoSiteLayoutedCount, UpdateCellDataEvent);
			_onSelectCell = onSelectCell;
			_sortDropdown.Initialize(_contentListType, UpdateCellDataList);
			InitializeListView();
		}

		public override void UpdateView()
		{
			SortType sortType = _sortDropdown.SortType;
			UpdateCellDataList(SortType.Default, _sortDropdown.SortOrderBy);
		}

		protected override void InitializeListView()
		{
			_listView.OnInstantiate = OnInstantiate;
			_listView.OnCreateCell = OnCreateCell;
			base.InitializeListView();
		}

		private void UpdateCellDataList(SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			global::Sekai.ApiData.UserMysekaiPhoto[] array = SortCellDataList(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhotos.Where((global::Sekai.ApiData.UserMysekaiPhoto x) => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.IsPlaceableCustomPhoto(x.seq)).ToArray(), sortOrder);
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			cellDataList.Clear();
			if (count > 0)
			{
				cellDataList = _cellDataList;
			}
			cellDataList.AddRange(array);
			_listView.CreateViewItem(array.Length);
			ResetListViewContentPosition();
			SetNothingMessage();
		}

		private global::Sekai.ApiData.UserMysekaiPhoto[] SortCellDataList(global::Sekai.ApiData.UserMysekaiPhoto[] sortList, global::Sekai.SortOrderBy sortOrder)
		{
			global::System.Func<global::Sekai.ApiData.UserMysekaiPhoto, long> keySelector = GetSortTypeGetOrderValue;
			return ((sortOrder == global::Sekai.SortOrderBy.Asc) ? sortList.OrderBy(keySelector) : sortList.OrderByDescending(keySelector)).ToArray();
		}

		private long GetSortTypeGetOrderValue(global::Sekai.ApiData.UserMysekaiPhoto sort)
		{
			return sort.obtainedAt;
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
		}

		public override void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			if (item is null || !(item is UIPartsPhotoThumbnailListViewItem))
			{
				return;
			}
			UIPartsPhotoThumbnailListViewItem uIPartsPhotoThumbnailListViewItem = item as UIPartsPhotoThumbnailListViewItem;
			if ((uint)listIndex >> 31 << 31 == 0 && uIPartsPhotoThumbnailListViewItem is not null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto> cellDataList = _cellDataList;
				if (cellDataList.Count > listIndex)
				{
					SetupCell(uIPartsPhotoThumbnailListViewItem, cellDataList[listIndex]);
					base.OnCreateCell(null, listIndex);
				}
			}
		}

		private void SetupCell(UIPartsPhotoThumbnailListViewItem cell, global::Sekai.ApiData.UserMysekaiPhoto userMysekaiPhoto)
		{
			cell.SetupPhoto(userMysekaiPhoto, (global::Sekai.UIPartsPhotoThumbnail.ViewData _) =>
			{
				UIPartsPhotoThumbnailListViewItem uIPartsPhotoThumbnailListViewItem = cell;
				if (uIPartsPhotoThumbnailListViewItem is null)
				{
					throw new global::System.NullReferenceException();
				}
				_onSelectCell?.Invoke(userMysekaiPhoto, uIPartsPhotoThumbnailListViewItem.CurrentIndex);
			});
		}

		private void OnSelectPhoto(global::Sekai.ApiData.UserMysekaiPhoto userMysekaiPhoto, int index)
		{
			_onSelectCell?.Invoke(userMysekaiPhoto, index);
		}

		private void UpdateCellDataEvent(global::Sekai.Mysekai.MysekaiEventDataBase dataBase)
		{
			if (dataBase != null && dataBase is global::Sekai.Mysekai.UpdateCustomPhotoSiteLayoutedCountEventData)
			{
				UpdateViewIfNeeded(dataBase as global::Sekai.Mysekai.UpdateCustomPhotoSiteLayoutedCountEventData);
			}
		}

		private void UpdateViewIfNeeded(global::Sekai.Mysekai.UpdateCustomPhotoSiteLayoutedCountEventData eventData)
		{
			bool flag;
			using (global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto>.Enumerator enumerator = _cellDataList.GetEnumerator())
			{
				do
				{
					flag = enumerator.MoveNext();
				}
				while (flag && enumerator.Current.seq != eventData.PhotoSeq);
			}
			if (flag != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.IsPlaceableCustomPhoto(eventData.PhotoSeq))
			{
				UpdateView();
			}
		}

		protected override bool HasCellDataList()
		{
			return !_cellDataList.IsNullOrEmpty();
		}

		public override void Dispose()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.UpdateCustomPhotoSiteLayoutedCount, UpdateCellDataEvent);
			SetOnCreateCell(null);
			_onSelectCell = null;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiPhoto> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			cellDataList.Clear();
		}
	}
}
