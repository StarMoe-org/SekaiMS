using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Sekai.Mysekai.ContentList
{
	public abstract class ContentListBase : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("ContentListViewType")]
		public ContentListType contentListType;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.ListView listView;

		public global::System.Action<global::Sekai.Mysekai.ContentList.ContentListBase, object, int> OnClickListViewCellAction;

		private global::System.Action<int> _onCreateCellCallback;

		public global::Sekai.UI.ListView ListView => listView;

		public object SelectedObject { get; private set; }

		public int SelectedIndex { get; private set; }

		public virtual void Initialize()
		{
			global::UnityEngine.Transform transform = base.transform;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
			gameObject.SetActive(value: false);
		}

		public virtual void UpdateView()
		{
		}

		public virtual void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public virtual void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void SetOnCreateCell(global::System.Action<int> onCreateCellCallback)
		{
			_onCreateCellCallback = onCreateCellCallback;
		}

		protected virtual void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			_onCreateCellCallback?.Invoke(listIndex);
		}

		public virtual void OnClickCell(object obj, int index)
		{
			SelectedObject = obj;
			global::System.Action<global::Sekai.Mysekai.ContentList.ContentListBase, object, int> onClickListViewCellAction = OnClickListViewCellAction;
			SelectedIndex = index;
			onClickListViewCellAction?.Invoke(this, obj, index);
		}

		public void SetSelectedObjectAndIndex(object obj, int index)
		{
			SelectedObject = obj;
			SelectedIndex = index;
		}

		protected global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> GenerateTabCellDataList(ContentListType contentListType)
		{
			if ((uint)contentListType <= 22u)
			{
				switch (contentListType)
				{
				case ContentListType.Honor:
					return GenerateFixtureTabCellDataList(ContentListType.Honor);
				case ContentListType.Tool:
					return GenerateToolTabCellDataList();
				case ContentListType.Item:
					return GenerateItemTabCellDataList();
				case ContentListType.Material:
					return GenerateMaterialTabCellDataList();
				default:
					return GenerateFixtureTabCellDataList(contentListType);
				case ContentListType.Preset:
				case ContentListType.AvatarFullSet:
				case ContentListType.AvatarCostume:
				case ContentListType.AvatarAccessory:
					break;
				}
			}
			return null;
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> GenerateToolTabCellDataList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData>();
			global::Sekai.ApiData.MasterMysekaiToolTab[] mysekaiToolTabs = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiToolTabs();
			if (mysekaiToolTabs.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiToolTab masterMysekaiToolTab = mysekaiToolTabs[(nint)num];
					global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					list2.Add((int)masterMysekaiToolTab.MysekaiToolType);
					list.Add(new ContentTabViewData(list2, masterMysekaiToolTab.name, masterMysekaiToolTab.assetbundleName, null));
					if (num2 + 1 >= mysekaiToolTabs.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> GenerateItemTabCellDataList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData>();
			global::Sekai.ApiData.MasterMysekaiItemTab[] mysekaiItemTabs = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItemTabs();
			if (mysekaiItemTabs.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiItemTab masterMysekaiItemTab = mysekaiItemTabs[(nint)num];
					global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
					global::Sekai.MysekaiItemType[] mysekaiItemTypes = masterMysekaiItemTab.MysekaiItemTypes;
					long num3 = 0L;
					while (true)
					{
						int num4 = mysekaiItemTypes.Length;
						if (num3 >= num4)
						{
							break;
						}
						if ((uint)num3 >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (list2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						list2.Add((int)mysekaiItemTypes[(nint)num3]);
						mysekaiItemTypes = masterMysekaiItemTab.MysekaiItemTypes;
						num3++;
					}
					list.Add(new ContentTabViewData(list2, masterMysekaiItemTab.name, masterMysekaiItemTab.assetbundleName, null));
					if (num2 + 1 >= mysekaiItemTabs.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> GenerateMaterialTabCellDataList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData>();
			global::Sekai.ApiData.MasterMysekaiMaterialTab[] mysekaiMaterialTabs = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiMaterialTabs();
			if (mysekaiMaterialTabs.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiMaterialTab masterMysekaiMaterialTab = mysekaiMaterialTabs[(nint)num];
					global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					list2.Add((int)masterMysekaiMaterialTab.MysekaiMaterialType);
					list.Add(new ContentTabViewData(list2, masterMysekaiMaterialTab.name, masterMysekaiMaterialTab.assetbundleName, null));
					if (num2 + 1 >= mysekaiMaterialTabs.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> GenerateFixtureTabCellDataList(ContentListType contentListType)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData>();
			global::Sekai.ApiData.MasterMysekaiFixtureTabView[] array = (from v in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTabViews()
				orderby v.seq
				select v).ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					if ((uint)num >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.ApiData.MasterMysekaiFixtureTabView fixtureTabParent = array[(nint)num];
					if (!list.Any((ContentTabViewData v) => v.ids.Any((int num2) => fixtureTabParent.mysekaiFixtureMainGenreId == num2)) && global::Sekai.Mysekai.MysekaiUtility.MatchContentListTypeFixtureTabViewType(fixtureTabParent.mysekaiFixtureTabViewType, contentListType))
					{
						global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list2 = GenerateFixtureSubTabCellDataList(array, fixtureTabParent, contentListType);
						global::Sekai.ApiData.MasterMysekaiFixtureMainGenre mysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(fixtureTabParent.mysekaiFixtureMainGenreId);
						string assetbundleName = mysekaiFixtureMainGenre.assetbundleName;
						string text = mysekaiFixtureMainGenre.name;
						int id = mysekaiFixtureMainGenre.id;
						list.Add(new ContentTabViewData(id, text, assetbundleName, id, list2.ToArray()));
					}
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> GenerateFixtureSubTabCellDataList(global::Sekai.ApiData.MasterMysekaiFixtureTabView[] fixtureTabViews, global::Sekai.ApiData.MasterMysekaiFixtureTabView fixtureTabParent, ContentListType contentListType)
		{
			global::Sekai.ApiData.MasterMysekaiFixtureMainGenre mysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(fixtureTabParent.mysekaiFixtureMainGenreId);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData>();
			if (fixtureTabViews.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiFixtureTabView masterMysekaiFixtureTabView = fixtureTabViews[(nint)num];
					if (fixtureTabParent.mysekaiFixtureMainGenreId == masterMysekaiFixtureTabView.mysekaiFixtureMainGenreId && global::Sekai.Mysekai.MysekaiUtility.MatchContentListTypeFixtureTabViewType(masterMysekaiFixtureTabView.mysekaiFixtureTabViewType, contentListType) && masterMysekaiFixtureTabView.HasSubGenre)
					{
						global::Sekai.ApiData.MasterMysekaiFixtureSubGenre mysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(masterMysekaiFixtureTabView.mysekaiFixtureSubGenreId);
						if (mysekaiFixtureSubGenre != null)
						{
							list.Add(new ContentTabViewData(assetbundleName: mysekaiFixtureSubGenre.assetbundleName, name: mysekaiFixtureSubGenre.name, id: mysekaiFixtureSubGenre.id, parentId: mysekaiFixtureMainGenre.id, subTabData: null, isSub: true));
						}
					}
					if (num2 + 1 >= fixtureTabViews.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return list;
		}

		public abstract void UpdateCellDataList();

		protected abstract void UpdateCellDataList(SortType sortType, global::Sekai.SortOrderBy sortOrder);

		public virtual void OnExcuteAllCell(global::System.Action<global::Sekai.UI.ListViewItem, int> onExcuteAllCell, bool isSetFirstIndex = true)
		{
			listView.OnExcuteAllCell(onExcuteAllCell, isSetFirstIndex);
		}

		public virtual void OnExcutePickCell(int index, global::System.Action<global::Sekai.UI.ListViewItem, int> onExcutePickCell)
		{
			listView.OnExcutePickCell(index, onExcutePickCell);
		}

		public virtual float GetCellWidth()
		{
			return listView.ListViewItemPrefab.SizeX;
		}

		public virtual float GetHorizontalSpacing()
		{
			return listView.HorizontalSpacing;
		}

		public virtual void ReCreateViewItem(int columCount)
		{
			global::Sekai.UI.ListView listView = this.listView;
			if (listView.ColumnCount != columCount)
			{
				int dataNum = listView.DataNum;
				listView.ColumnCount = columCount;
				listView.CreateViewItem(dataNum);
			}
		}

		public virtual void SetOnSearch(global::System.Action onSearch)
		{
		}

		public virtual void SetOnSortOrder(global::System.Action sortOrder)
		{
		}

		public virtual void SetOnSortDropDown(global::System.Action sortDropDown)
		{
		}

		public virtual void ResetContentPositionOnUnScrollable()
		{
		}

		public virtual void Dispose()
		{
			_onCreateCellCallback = null;
		}
	}
}
