using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Mysekai.Event;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class SiteEnvironmentContentList : ContentListBase
	{
		[global::UnityEngine.SerializeField]
		private ContentListSortDropDown _sortDropdown;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UIPartsLeftTabListController _tabListController;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh _nothingText;

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellEvent;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> _tabCellDataList;

		protected global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData> _cellDataList;

		private global::UnityEngine.Vector2 backupScrollPosition = global::UnityEngine.Vector2.zero;

		private ContentTabViewData _selectTabCellData;

		private int _selectIndex;

		private global::System.Func<bool> _onTrySelectTab;

		public override void Initialize()
		{
			base.Initialize();
			ContentListSortDropDown sortDropdown = _sortDropdown;
			ContentListType contentListType = base.contentListType;
			global::System.Action<global::Sekai.Mysekai.ContentList.SortType, global::Sekai.SortOrderBy> onChangeSortData = UpdateCellDataList;
			SortType[] array = new SortType[2];
			int num = array.Length;
			array[0] = SortType.Get;
			array[1] = SortType.Sequence;
			sortDropdown.Initialize(contentListType, onChangeSortData, array);
			_sortDropdown.SetDecideSe("se_mysekai_ui_select");
			UpdateView();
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

		public void SetOnTryShowSelector(global::System.Func<bool> onTrySelectTab)
		{
			_onTrySelectTab = onTrySelectTab;
		}

		public override void UpdateView()
		{
			base.UpdateView();
			InitListView();
			_tabCellDataList = GenerateTabCellDataList(contentListType);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> tabCellDataList = _tabCellDataList;
			if (tabCellDataList != null && tabCellDataList.Count >= 1)
			{
				_selectTabCellData = tabCellDataList.First();
				UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
				InitListTab();
			}
		}

		private void InitListView()
		{
			_cellDataList = CreateSiteEnvironmentThumbnailDataList();
			base.listView.OnInstantiate = null;
			global::System.Action<global::Sekai.UI.ListViewItem, int> action = OnCreateCellEvent;
			global::Sekai.UI.ListView listView = base.listView;
			if (action == null)
			{
				action = OnCreateCell;
			}
			listView.OnCreateCell = action;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData> cellDataList = _cellDataList;
			base.listView.CreateViewItem(cellDataList.Count);
			base.listView.ScrollRect.OnBeginDragEvent = () =>
			{
				_tabListController.HideSubTabList();
			};
			ResetListViewContentPosition();
			float x = backupScrollPosition.x;
			if (x == 0f && backupScrollPosition.y == 0f)
			{
				base.listView.SetContentFirstIndex(_selectIndex);
				return;
			}
			global::Sekai.UI.ListView listView2 = base.listView;
			float y = backupScrollPosition.y;
			listView2.SetContentPosition(new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			});
			backupScrollPosition = global::UnityEngine.Vector2.zero;
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData> CreateSiteEnvironmentThumbnailDataList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData>();
			list.Add(new global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData(null, null, isDefault: true));
			if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
			{
				return list;
			}
			global::Sekai.ApiData.UserMysekaiPhenomena[] userMysekaiPhenomenas = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhenomenas;
			if (userMysekaiPhenomenas.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiPhenomena userMysekaiPhenomena = userMysekaiPhenomenas[(nint)num];
					list.Add(new global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(userMysekaiPhenomena.mysekaiPhenomenaId), userMysekaiPhenomena));
					if (num2 + 1 >= userMysekaiPhenomenas.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			return list.OrderBy((global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData x) => x.Seq).ToList();
		}

		private void InitListTab()
		{
			_tabListController.OnSelectCell = OnSelectCellTabList;
			_tabListController.OnSelectedCell = OnSelectTab;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> tabCellDataList = _tabCellDataList;
			_tabListController.Initialize(tabCellDataList.ToArray(), _selectTabCellData);
			_tabListController.SetDisplayingSubTab(isActive: false);
		}

		private void OnSelectTab()
		{
			global::System.Func<bool> onTrySelectTab = _onTrySelectTab;
			if (onTrySelectTab != null && onTrySelectTab())
			{
				_tabListController.SetExpansionOpenDelay();
			}
		}

		public override void UpdateCellDataList()
		{
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
		}

		protected override void UpdateCellDataList(SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData> cellDataList = _cellDataList;
			listView.CreateViewItem(cellDataList.Count);
			ResetListViewContentPosition();
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData> GetFilteredCellDataList(global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData[] cellDatas)
		{
			return cellDatas.ToList();
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData> SortCellDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData> sortList, SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData> source;
			if ((uint)sortType >= 2u)
			{
				if (sortType != SortType.Get)
				{
					throw new global::System.ArgumentOutOfRangeException();
				}
				source = sortList.OrderBy((global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData sort) =>
				{
					global::Sekai.ApiData.UserMysekaiPhenomena userData = sort.UserData;
					long? num;
					if (userData != null)
					{
						long obtainedAt = userData.obtainedAt;
						num = null;
						num = obtainedAt;
					}
					else
					{
						num = null;
					}
					return num;
				});
			}
			else
			{
				source = sortList.OrderBy((global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData sort) => sort.Seq);
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData> list = source.ToList();
			if (sortOrder != global::Sekai.SortOrderBy.Asc)
			{
				return global::System.Linq.Enumerable.Reverse(list).ToList();
			}
			return list;
		}

		protected new virtual void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			global::Sekai.UI.SiteEnvironmentSelectCell cell;
			if (item is not null)
			{
				if (!(item is global::Sekai.UI.SiteEnvironmentSelectCell))
				{
					throw new global::System.InvalidCastException();
				}
				cell = item as global::Sekai.UI.SiteEnvironmentSelectCell;
			}
			else
			{
				cell = null;
			}
			global::Sekai.UI.SiteEnvironmentSelectCell item2 = item as global::Sekai.UI.SiteEnvironmentSelectCell;
			global::Sekai.UI.SiteEnvironmentSelectCell siteEnvironmentSelectCell = cell;
			global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData thumbnailData = _cellDataList[siteEnvironmentSelectCell.CurrentIndex];
			global::Sekai.UI.SiteEnvironmentSelectCell siteEnvironmentSelectCell2 = cell;
			siteEnvironmentSelectCell2.Setup(_cellDataList[siteEnvironmentSelectCell2.CurrentIndex], () =>
			{
				global::Sekai.UI.SiteEnvironmentSelectCell siteEnvironmentSelectCell3 = cell;
				OnClickCell(siteEnvironmentSelectCell3, siteEnvironmentSelectCell3.CurrentIndex);
			});
			base.OnCreateCell(item2, listIndex);
		}

		private void SetSelectedCell()
		{
			listView.GetFirstItem();
		}

		private void ResetListViewContentPosition()
		{
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		private void ResetBackupScrollPosition()
		{
			backupScrollPosition = global::UnityEngine.Vector2.zero;
		}

		public override void OnClickCell(object obj, int index)
		{
			base.OnClickCell(obj, index);
			_tabListController.HideSubTabList();
			int? phenomenaId;
			if (_cellDataList[index].IsDefault)
			{
				phenomenaId = null;
			}
			else
			{
				int id = _cellDataList[index].MasterData.id;
				phenomenaId = null;
				phenomenaId = id;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.ChangeSiteEnvironment, new global::Sekai.Mysekai.Event.ChangeSiteEnvironmentEventData(phenomenaId));
			if (obj != null)
			{
				bool flag = obj is global::Sekai.UI.SiteEnvironmentSelectCell;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				global::Sekai.UI.SiteEnvironmentSelectCell siteEnvironmentSelectCell = obj as global::Sekai.UI.SiteEnvironmentSelectCell;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			SelectData(obj as global::Sekai.UI.SiteEnvironmentSelectCell, index);
		}

		private void SelectData(global::Sekai.UI.SiteEnvironmentSelectCell cell, int nextIndex)
		{
			_selectIndex = nextIndex;
			listView.OnExcuteAllCell((global::Sekai.UI.ListViewItem item, int index) =>
			{
				((global::Sekai.UI.SiteEnvironmentSelectCell)item).SetSelected(isSelected: false);
			});
			cell.SetSelected(isSelected: true);
		}

		private void OnSelectCellTabList(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData data)
		{
			ResetListViewContentPosition();
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			global::System.Func<bool> onTrySelectTab = _onTrySelectTab;
			backupScrollPosition = zero;
			if (onTrySelectTab != null && onTrySelectTab())
			{
				_tabListController.SetExpansionOpenDelay();
			}
			if (data != null)
			{
				if (!(data is ContentTabViewData))
				{
					throw new global::System.InvalidCastException();
				}
				_selectTabCellData = data as ContentTabViewData;
			}
			else
			{
				_selectTabCellData = null;
			}
			ContentTabViewData contentTabViewData = data as ContentTabViewData;
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData> cellDataList = _cellDataList;
			listView.CreateViewItem(cellDataList.Count);
		}

		public void HideSubTabList()
		{
			_tabListController.HideSubTabList();
		}

		public override void ResetContentPositionOnUnScrollable()
		{
			base.ResetContentPositionOnUnScrollable();
			if (!GetScrollable())
			{
				ResetListViewContentPosition();
			}
		}

		public bool GetScrollable()
		{
			return listView.ScrollRect.Scrollable;
		}
	}
}
