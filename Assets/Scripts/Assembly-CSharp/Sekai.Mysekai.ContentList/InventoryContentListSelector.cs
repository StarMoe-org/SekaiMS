using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class InventoryContentListSelector : ContentListSelector
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsToggle _fixtureFilterToggle;

		private global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> _tabAction;

		private global::Sekai.Mysekai.FixtureInventoryContentList.ViewType _fixtureContentListViewType = global::Sekai.Mysekai.FixtureInventoryContentList.ViewType.Placeable;

		private static readonly global::System.Collections.Generic.Dictionary<bool, global::Sekai.Mysekai.FixtureInventoryContentList.ViewType> _fixtureContentListViewTypeMap = new global::System.Collections.Generic.Dictionary<bool, global::Sekai.Mysekai.FixtureInventoryContentList.ViewType>
		{
			{
				false,
				global::Sekai.Mysekai.FixtureInventoryContentList.ViewType.Placeable
			},
			{
				true,
				global::Sekai.Mysekai.FixtureInventoryContentList.ViewType.InPlaced
			}
		};

		public global::System.Action<bool> OnFixtureFilterChange { get; set; }

		public global::System.Action<bool, bool> CanRecycleAction { get; set; }

		public override void Setup(ContentListType[] tabGroupTypes, global::System.Action<global::Sekai.Mysekai.ContentList.ContentListBase, object, int> selectContent, bool isCalcColumnCount = true, global::System.Action onSelectNull = null, global::System.Action onSelectGenreTab = null)
		{
			SetupFixtureFilterToggle();
			base.Setup(tabGroupTypes, selectContent, isCalcColumnCount, onSelectNull);
			SetTabCellHorizontalFitUnconstrained();
		}

		private void SetupFixtureFilterToggle()
		{
			_fixtureFilterToggle.OnToggleOff = () =>
			{
				OnFixtureFilterChanged(isOn: false);
			};
			_fixtureFilterToggle.OnToggleOn = () =>
			{
				OnFixtureFilterChanged(isOn: true);
			};
			global::System.Collections.Generic.KeyValuePair<bool, global::Sekai.Mysekai.FixtureInventoryContentList.ViewType> keyValuePair = _fixtureContentListViewTypeMap.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<bool, global::Sekai.Mysekai.FixtureInventoryContentList.ViewType> x) => _fixtureContentListViewType == x.Value);
			_fixtureFilterToggle.Setup((!keyValuePair.Key) ? global::Sekai.UIPartsToggleBase.State.Off : global::Sekai.UIPartsToggleBase.State.On);
		}

		private void OnFixtureFilterChanged(bool isOn)
		{
			_fixtureContentListViewType = _fixtureContentListViewTypeMap[isOn];
			UpdateView();
			OnFixtureFilterChange?.Invoke(isOn);
		}

		protected override void PreInitializeContentList(ContentListBase contentList)
		{
			global::Sekai.Mysekai.FixtureInventoryContentList fixtureContentList;
			if (contentList is not null)
			{
				fixtureContentList = contentList as global::Sekai.Mysekai.FixtureInventoryContentList;
				if (contentList is global::Sekai.Mysekai.FixtureInventoryContentList)
				{
					global::Sekai.Mysekai.FixtureInventoryContentList fixtureInventoryContentList = contentList as global::Sekai.Mysekai.FixtureInventoryContentList;
				}
			}
			else
			{
				fixtureContentList = null;
			}
			global::Sekai.Mysekai.FixtureInventoryContentList fixtureInventoryContentList2 = fixtureContentList;
			if (fixtureInventoryContentList2 is not null)
			{
				fixtureInventoryContentList2.SetViewType(_fixtureContentListViewType);
				fixtureInventoryContentList2.SetCanRecycleAction((bool canRecycle, int quantity, bool inPlaced) =>
				{
					CanRecycleAction?.Invoke(canRecycle, quantity > 0 && !inPlaced);
				});
				fixtureContentList.SetOnSelectGenreTab((global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData prev, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData next) =>
				{
					fixtureContentList.SetupTagFilteredBalloon();
					_tabAction?.Invoke(prev, next);
				});
			}
			if (contentList is not null && contentList is UserResourceContentList)
			{
				(contentList as UserResourceContentList).SetOnSelectGenreTab((global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData prev, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData next) =>
				{
					_tabAction?.Invoke(prev, next);
				});
			}
		}

		public void UpdateView()
		{
			ContentListBase selectList = SelectList;
			if (selectList is not null && selectList is global::Sekai.Mysekai.FixtureInventoryContentList)
			{
				global::Sekai.Mysekai.FixtureInventoryContentList fixtureInventoryContentList = selectList as global::Sekai.Mysekai.FixtureInventoryContentList;
				fixtureInventoryContentList.SetViewType(_fixtureContentListViewType);
				fixtureInventoryContentList.UpdateView();
				return;
			}
			ContentListBase selectList2 = SelectList;
			if (selectList2 is not null)
			{
				bool flag = selectList2 is UserResourceContentList;
				if (flag && flag)
				{
					(selectList2 as UserResourceContentList).UpdateView();
				}
			}
		}

		public object GetCellDataList()
		{
			ContentListBase selectList = SelectList;
			if (selectList is not null && selectList is global::Sekai.Mysekai.FixtureInventoryContentList)
			{
				return (global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)(selectList as global::Sekai.Mysekai.FixtureInventoryContentList).CellDataList;
			}
			ContentListBase selectList2 = SelectList;
			if (selectList2 is null)
			{
				return null;
			}
			if (selectList2 is UserResourceContentList)
			{
				return (global::System.Collections.Generic.List<global::Sekai.UserResource>)(selectList2 as UserResourceContentList).CellDataList;
			}
			return null;
		}

		public void SetFixtureFilterToggleActive(bool active)
		{
			_fixtureFilterToggle.gameObject.SetActive(active);
		}

		public void SelectFixtureFirstItem()
		{
			global::Sekai.Mysekai.FixtureInventoryContentList contentList = GetContentList<global::Sekai.Mysekai.FixtureInventoryContentList>(ContentListType.Fixture);
			if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)contentList.CellDataList).Count != 0)
			{
				contentList.SelectFixtureFirstItem();
				contentList.OnClickCell(((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)contentList.CellDataList)[0], 0);
			}
		}

		public void SelectUserResourceFirstItem(ContentListType contentListType)
		{
			UserResourceContentList contentList = GetContentList<UserResourceContentList>(contentListType);
			if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.UserResource>)(global::System.Collections.Generic.List<global::Sekai.UserResource>)contentList.CellDataList).Count != 0)
			{
				contentList.SelectUserResourceFirstItem();
				contentList.OnClickCell(((global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserResource>)(global::System.Collections.Generic.List<global::Sekai.UserResource>)contentList.CellDataList)[0], 0);
			}
		}

		public int GetContentDataCount()
		{
			if (SelectList is IContentList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> { CellDataList: var cellDataList })
			{
				return cellDataList.Count;
			}
			if (SelectList is IContentList<global::Sekai.UserResource> { CellDataList: var cellDataList2 })
			{
				return cellDataList2.Count;
			}
			global::CP.LogUtility.LogError("Contentの数を取得できませんでした");
			return 0;
		}

		public void SetSortOrderAction(global::System.Action action)
		{
			ContentListBase[] listViews = _listViews;
			if (listViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				listViews[(nint)num].SetOnSortOrder(action);
				if (num2 + 1 >= listViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetSortDropDownAction(global::System.Action action)
		{
			ContentListBase[] listViews = _listViews;
			if (listViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				listViews[(nint)num].SetOnSortDropDown(action);
				if (num2 + 1 >= listViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetTabAction(global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> onSelectTab)
		{
			_tabAction = onSelectTab;
		}

		private void OnDestroy()
		{
			base.Dispose();
			_tabAction = null;
		}

		public new void Dispose()
		{
			base.Dispose();
			_tabAction = null;
		}
	}
}
