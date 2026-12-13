using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class ContentListSortDropDown : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UIPartsSortOrder _sortOrderButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown _sortDropdown;

		private string _decideSe = "SE_DECIDE1";

		private ContentSortFilterConfig contentSortFilterConfig;

		private ContentListType contentListType;

		private global::System.Action<global::Sekai.Mysekai.ContentList.SortType, global::Sekai.SortOrderBy> onChangeSortData;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.ContentList.SortType> _indexToSortTypeMap;

		public SortType SortType => contentSortFilterConfig.Config.SortType;

		public global::Sekai.SortOrderBy SortOrderBy => contentSortFilterConfig.Config.SortOrder;

		private global::System.Action _sortDropDownAction { get; set; }

		private global::System.Action _sortOrderAction { get; set; }

		private static global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ContentList.SortType, string> SortWordDictionary
		{
			get
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ContentList.SortType, string> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ContentList.SortType, string>();
				dictionary.Add(SortType.Default, global::Sekai.WordingManager.Get("WORD_DEFAULT"));
				dictionary.Add(SortType.Sequence, global::Sekai.WordingManager.Get("WORD_CATEGORY_ORDER"));
				dictionary.Add(SortType.Get, global::Sekai.WordingManager.Get("WORD_GET_ORDER"));
				dictionary.Add(SortType.Count, global::Sekai.WordingManager.Get("WORD_POSSESSION_COUNT_ORDER"));
				dictionary.Add(SortType.AlphabeticalOrder, global::Sekai.WordingManager.Get("WORD_ALPHABETICAL_ORDER"));
				dictionary.Add(SortType.LayoutCost, global::Sekai.WordingManager.Get("WORD_MYSEKAI_LAYOUT_COST_ORDER"));
				return dictionary;
			}
		}

		public void Initialize(ContentListType contentListType, global::System.Action<global::Sekai.Mysekai.ContentList.SortType, global::Sekai.SortOrderBy> onChangeSortData, SortType[] specifySortTypes = null)
		{
			this.contentListType = contentListType;
			this.onChangeSortData = onChangeSortData;
			contentSortFilterConfig = new ContentSortFilterConfig();
			contentSortFilterConfig.Load(contentListType);
			ContentSortFilterConfig.MysekaiInventorySortFilterConfig config = contentSortFilterConfig.Config;
			_sortOrderButton.Setup(config.SortOrder, (global::Sekai.SortOrderBy _) =>
			{
				OnClickSortOrderBy();
			});
			UpdateSortOrderByDisplay();
			SetSortDropDown(specifySortTypes);
		}

		public void SetSortOrderAction(global::System.Action action)
		{
			_sortOrderAction = action;
		}

		public void SetDropDownAction(global::System.Action action)
		{
			_sortDropDownAction = action;
		}

		public void SetDecideSe(string name)
		{
			_decideSe = name;
		}

		private void SetSortDropDown(SortType[] specifySortTypes = null)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			_indexToSortTypeMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.ContentList.SortType>();
			global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ContentList.SortType, string> sortWordDictionary = SortWordDictionary;
			bool flag7;
			bool flag3;
			bool flag4;
			if (specifySortTypes == null)
			{
				ContentListType contentListType = this.contentListType;
				if ((uint)(contentListType + -10) > 5u)
				{
					goto IL_024a;
				}
				bool flag6;
				bool flag8;
				switch (contentListType + -10)
				{
				case ContentListType.Floor:
					break;
				case ContentListType.Fence:
					goto IL_0115;
				case ContentListType.Road:
				case ContentListType.Preset:
					flag6 = sortWordDictionary.Remove(SortType.Sequence);
					flag7 = sortWordDictionary.Remove(SortType.Get);
					flag3 = sortWordDictionary.Remove(SortType.Count);
					flag4 = sortWordDictionary.Remove(SortType.LayoutCost);
					goto IL_02bd;
				default:
					flag8 = sortWordDictionary.Remove(SortType.Sequence);
					flag3 = sortWordDictionary.Remove(SortType.Get);
					flag4 = sortWordDictionary.Remove(SortType.LayoutCost);
					goto IL_02bd;
				case ContentListType.Wall:
					goto IL_024a;
				}
				sortWordDictionary.Add(SortType.RarityOrder, global::Sekai.WordingManager.Get("WORD_RARITY"));
				bool flag = sortWordDictionary.Remove(SortType.Get);
				bool flag2 = sortWordDictionary.Remove(SortType.Count);
				flag3 = sortWordDictionary.Remove(SortType.AlphabeticalOrder);
				flag4 = sortWordDictionary.Remove(SortType.LayoutCost);
				goto IL_02bd;
			}
			global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
			if (specifySortTypes.Contains(SortType.RarityOrder))
			{
				bool flag5 = sortWordDictionary.TryAdd(SortType.RarityOrder, global::Sekai.WordingManager.Get("WORD_RARITY"));
			}
			int num = specifySortTypes.Length;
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
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.ContentList.SortType> indexToSortTypeMap = _indexToSortTypeMap;
					if (indexToSortTypeMap == null)
					{
						throw new global::System.NullReferenceException();
					}
					SortType sortType = specifySortTypes[(nint)num2];
					indexToSortTypeMap.Add(list2.Count, sortType);
					list2.Add(sortWordDictionary[sortType]);
					int num4 = specifySortTypes.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			goto IL_056c;
			IL_0115:
			flag7 = sortWordDictionary.Remove(SortType.Sequence);
			flag3 = sortWordDictionary.Remove(SortType.Count);
			flag4 = sortWordDictionary.Remove(SortType.LayoutCost);
			IL_02bd:
			list2 = sortWordDictionary.Select((global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.ContentList.SortType, string> x) => x.Value).ToList();
			global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.ContentList.SortType, string>.KeyCollection.Enumerator enumerator = sortWordDictionary.Keys.GetEnumerator();
			int num5 = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					SortType current = enumerator.Current;
					_indexToSortTypeMap.Add(num5, current);
					num5++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			goto IL_056c;
			IL_024a:
			global::System.Collections.Generic.List<string> list3 = sortWordDictionary.Select((global::System.Collections.Generic.KeyValuePair<global::Sekai.Mysekai.ContentList.SortType, string> x) => x.Value).ToList();
			goto IL_02bd;
			IL_056c:
			_sortDropdown.ClearOptions();
			_sortDropdown.AddOptions(list2);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.ContentList.SortType> indexToSortTypeMap2 = _indexToSortTypeMap;
			_sortDropdown.SetValueWithoutNotify(indexToSortTypeMap2.ToList().FindIndex((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.Mysekai.ContentList.SortType> x) => contentSortFilterConfig.Config.SortType == x.Value));
			_sortDropdown.onValueChanged.RemoveAllListeners();
			_sortDropdown.onValueChanged.AddListener(OnSortDropDownValueChanged);
		}

		private void OnSortDropDownValueChanged(int index)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(_decideSe);
			this.contentSortFilterConfig.Load(contentListType);
			ContentSortFilterConfig contentSortFilterConfig = this.contentSortFilterConfig;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.ContentList.SortType> indexToSortTypeMap = _indexToSortTypeMap;
			contentSortFilterConfig.Config.SortType = indexToSortTypeMap[index];
			this.contentSortFilterConfig.Save(contentListType);
			OnChangeSortData();
			_sortDropDownAction?.Invoke();
		}

		private void UpdateSortOrderByDisplay()
		{
			ContentSortFilterConfig.MysekaiInventorySortFilterConfig config = contentSortFilterConfig.Config;
			_sortOrderButton.Setup(config.SortOrder, (global::Sekai.SortOrderBy _) =>
			{
				OnClickSortOrderBy();
			});
		}

		private void OnClickSortOrderBy()
		{
			this.contentSortFilterConfig.Load(contentListType);
			ContentSortFilterConfig contentSortFilterConfig = this.contentSortFilterConfig;
			ContentSortFilterConfig.MysekaiInventorySortFilterConfig config = contentSortFilterConfig.Config;
			switch (config.SortOrder)
			{
			case global::Sekai.SortOrderBy.Desc:
				config.SortOrder = global::Sekai.SortOrderBy.Asc;
				contentSortFilterConfig.Save(contentListType);
				break;
			case global::Sekai.SortOrderBy.Asc:
				config.SortOrder = global::Sekai.SortOrderBy.Desc;
				contentSortFilterConfig.Save(contentListType);
				break;
			}
			UpdateSortOrderByDisplay();
			OnChangeSortData();
			_sortOrderAction?.Invoke();
		}

		private void OnChangeSortData()
		{
			global::System.Action<global::Sekai.Mysekai.ContentList.SortType, global::Sekai.SortOrderBy> action = onChangeSortData;
			if (action != null)
			{
				ContentSortFilterConfig.MysekaiInventorySortFilterConfig config = contentSortFilterConfig.Config;
				action(arg1: config.SortType, arg2: config.SortOrder);
			}
		}

		private void OnDestroy()
		{
			_sortDropDownAction = null;
			_sortOrderAction = null;
		}

		public void Dispose()
		{
			_sortDropDownAction = null;
			_sortOrderAction = null;
		}
	}
}
