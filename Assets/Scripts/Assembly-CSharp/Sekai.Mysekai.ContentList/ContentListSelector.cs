using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai.ContentList
{
	public class ContentListSelector : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_tabGroup")]
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UIPartsTabGroup _upperTabGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _tabCellRoot;

		[global::UnityEngine.SerializeField]
		private ContentListSelectorCell _tabCellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _contentListBaseRoot;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.Mysekai.ContentListSettingData[] _listSettingDataList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ContentListSelectorCellSettingData[] _cellSettingDataList;

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ContentList.ContentListType, global::Sekai.Mysekai.ContentList.ContentListBase> _contentListViewDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ContentList.ContentListType, global::Sekai.Mysekai.ContentList.ContentListBase>();

		protected ContentListBase[] _listViews;

		protected ContentListSelectorCell[] _cells;

		protected ContentListType[] _tabGroupTypes;

		private bool _initialized;

		private global::System.Action _onSelectEmpty;

		public global::System.Action<int> OnSelectContentType { get; set; }

		public ContentListBase SelectList
		{
			get
			{
				ContentListBase[] listViews = _listViews;
				if (listViews != null)
				{
					global::Sekai.UI.UIPartsTabGroup upperTabGroup = _upperTabGroup;
					return listViews[(nint)((upperTabGroup is not null) ? upperTabGroup.CurrentSelectedIndex : 0L)];
				}
				return null;
			}
		}

		public ContentListType SelectTagGroupType
		{
			get
			{
				global::Sekai.UI.UIPartsTabGroup upperTabGroup = _upperTabGroup;
				return _tabGroupTypes[(nint)((upperTabGroup is not null) ? upperTabGroup.CurrentSelectedIndex : 0L)];
			}
		}

		public ContentListType[] TabGroupTypes => _tabGroupTypes;

		protected T GetContentList<T>(ContentListType type) where T : ContentListBase
		{
			return _listViews.OfType<T>().FirstOrDefault((T contentListType) => contentListType.contentListType == type);
		}

		public virtual void Setup(ContentListType[] tabGroupTypes, global::System.Action<global::Sekai.Mysekai.ContentList.ContentListBase, object, int> selectContent, bool isCalcColumnCount = true, global::System.Action onSelectNull = null, global::System.Action onSelectGenreTab = null)
		{
			_tabGroupTypes = tabGroupTypes;
			_onSelectEmpty = onSelectNull;
			Initialize(tabGroupTypes);
			ContentListBase[] listViews = _listViews;
			if (listViews.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					listViews[(nint)num].OnClickListViewCellAction = selectContent;
					if (num2 + 1 >= listViews.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (isCalcColumnCount)
			{
				SelectList.ListView.ColumnCount = CalcColumnCount();
			}
		}

		public virtual void SetOnSearch(global::System.Action onSearch)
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
				listViews[(nint)num].SetOnSearch(onSearch);
				if (num2 + 1 >= listViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		protected void Initialize(ContentListType[] tabGroupTypes)
		{
			if (_initialized)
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
					listViews[(nint)num].UpdateView();
					if (num2 + 1 >= listViews.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return;
			}
			_tabGroupTypes = tabGroupTypes;
			_initialized = true;
			global::Sekai.UIPartsSelectorCell.ViewData[] array = new global::Sekai.UIPartsSelectorCell.ViewData[tabGroupTypes.Length];
			_cells = new ContentListSelectorCell[tabGroupTypes.Length];
			_listViews = new ContentListBase[tabGroupTypes.Length];
			if (array.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					if ((uint)num3 >= (uint)tabGroupTypes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					ContentListType contentListType = tabGroupTypes[(nint)num3];
					if (_tabCellPrefab != null)
					{
						_cells[(nint)num3] = UnityEngine.Object.Instantiate(_tabCellPrefab, _tabCellRoot);
						_cells[(nint)num3].NumberText.SetWordingKey(global::Sekai.Mysekai.MysekaiUtility.GetContentListTabWordingKey(contentListType));
						_cells[(nint)num3].SetMission(isMission: false);
					}
					ContentListSelectorCell.ContentListSelectorCellViewData contentListSelectorCellViewData = new ContentListSelectorCell.ContentListSelectorCellViewData(num4, _cellSettingDataList.FirstOrDefault((global::Sekai.Mysekai.ContentListSelectorCellSettingData data) => data.ListType == contentListType));
					if (contentListSelectorCellViewData is global::Sekai.UIPartsSelectorCell.ViewData)
					{
						array[(nint)num3] = contentListSelectorCellViewData;
						if (_contentListViewDictionary.TryGetValue(contentListType, out var value))
						{
							ContentListBase[] listViews2 = _listViews;
							if (listViews2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (value is not null)
							{
								object obj = value;
								if (((!listViews2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							listViews2[(nint)num3] = value;
						}
						else
						{
							global::Sekai.Mysekai.ContentListSettingData contentListSettingData = _listSettingDataList.First((global::Sekai.Mysekai.ContentListSettingData data) => data.ListType == contentListType);
							ContentListBase[] listViews3 = _listViews;
							ContentListBase contentListBase = UnityEngine.Object.Instantiate(contentListSettingData.ContentListBasePrefab, _contentListBaseRoot);
							if (listViews3 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (contentListBase is not null)
							{
								object obj2 = contentListBase;
								if (((!listViews3.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							listViews3[(nint)num3] = contentListBase;
							ContentListBase[] listViews4 = _listViews;
							if ((uint)num3 >= (uint)listViews4.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ContentList.ContentListType, global::Sekai.Mysekai.ContentList.ContentListBase> contentListViewDictionary = _contentListViewDictionary;
							if (contentListViewDictionary == null)
							{
								throw new global::System.NullReferenceException();
							}
							ContentListBase value2 = listViews4[(nint)num3];
							contentListViewDictionary[contentListType] = value2;
						}
						InitializeContentList(_listViews[(nint)num3]);
						if (num3 + 1L >= array.Length)
						{
							break;
						}
						num3++;
						num4++;
						continue;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			if (_upperTabGroup != null)
			{
				_upperTabGroup.OnSelectCell = OnSelectorCell;
				_upperTabGroup.Setup(array, _cells);
			}
			ContentListBase[] listViews5 = _listViews;
			global::Sekai.UI.UIPartsTabGroup upperTabGroup = _upperTabGroup;
			int num5 = listViews5.Length;
			if ((upperTabGroup?.CurrentSelectedIndex ?? 0) >= num5 && upperTabGroup != null)
			{
				_upperTabGroup.SetSelectedIndexWithoutCallback(0);
			}
			global::Sekai.UI.UIPartsTabGroup upperTabGroup2 = _upperTabGroup;
			_listViews[(nint)((upperTabGroup2 is not null) ? upperTabGroup2.CurrentSelectedIndex : 0L)].Show();
		}

		protected void SetTabCellHorizontalFitUnconstrained()
		{
			ContentListSelectorCell[] cells = _cells;
			if (cells == null || cells.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				ContentListSelectorCell contentListSelectorCell = cells[(nint)num];
				if (!(contentListSelectorCell == null))
				{
					contentListSelectorCell.SetHorizontalFitUnconstrained();
				}
				if (num + 1L >= cells.Length)
				{
					break;
				}
				num++;
			}
		}

		private void InitializeContentList(ContentListBase contentList)
		{
			PreInitializeContentList(contentList);
			contentList.Initialize();
		}

		protected virtual void PreInitializeContentList(ContentListBase contentList)
		{
		}

		public void UpdateListViewAll()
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
				listViews[(nint)num].UpdateView();
				if (num2 + 1 >= listViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void UpdateCellDataListAll()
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
				listViews[(nint)num].UpdateCellDataList();
				if (num2 + 1 >= listViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void ExcutePickCell(int index, global::System.Action<global::Sekai.UI.ListViewItem, int> onExcutePickCell)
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
				listViews[(nint)num].OnExcutePickCell(index, onExcutePickCell);
				if (num2 + 1 >= listViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetTabClickSe(string seName)
		{
			if (_upperTabGroup != null)
			{
				_upperTabGroup.SetClickSe(seName);
			}
		}

		protected virtual void OnSelectorCell(int index)
		{
			ContentListBase[] listViews = _listViews;
			int num = 0;
			long num2 = 0L;
			while (num < listViews.Length)
			{
				ContentListBase contentListBase = listViews[(nint)num2];
				if (index == num)
				{
					contentListBase.Show();
					listViews = _listViews;
					num++;
					num2++;
				}
				else
				{
					contentListBase.Hide();
					listViews = _listViews;
					num++;
					num2++;
				}
			}
			OnSelectContentType?.Invoke(index);
			ContentListBase selectList = SelectList;
			if (selectList is not null && selectList is CraftContentList && selectList is CraftContentList craftContentList)
			{
				craftContentList.SetFixtureFilterToggleActive((uint)SelectList.contentListType >> 1 << 1 == 20);
				craftContentList.UpdateCells();
			}
		}

		protected int CalcColumnCount()
		{
			global::UnityEngine.Rect rect = (SelectList.ListView.transform as global::UnityEngine.RectTransform).rect;
			int left = SelectList.ListView.Padding.left;
			int right = SelectList.ListView.Padding.right;
			float cellWidth = SelectList.GetCellWidth();
			float horizontalSpacing = SelectList.GetHorizontalSpacing();
			if (cellWidth + (float)(right + left) <= rect.width)
			{
				float num = cellWidth + (float)(right + left);
				int num2 = 0;
				while (cellWidth + (horizontalSpacing + num) <= rect.width)
				{
					num = cellWidth + (horizontalSpacing + num);
					num2++;
				}
				return num2 + 1;
			}
			return 0;
		}

		public void Dispose()
		{
			ContentListBase[] listViews = _listViews;
			_initialized = false;
			if (listViews.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					ContentListBase contentListBase = listViews[(nint)num];
					contentListBase.Dispose();
					contentListBase.Hide();
					if (num2 + 1 >= listViews.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_tabCellRoot?.DestroyAllChildren();
		}
	}
}
