using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.CustomProfile;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public sealed class SiteEditCustomFixtureOrnamentHonorList : SiteEditContentListViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsFilterButton _filterButton;

		private readonly global::System.Collections.Generic.List<global::Sekai.UserResource> _cellDataList = new global::System.Collections.Generic.List<global::Sekai.UserResource>();

		private global::System.Action<global::Sekai.Mysekai.MysekaiCustomFixtureOrnamentHonorData, int> _onSelectCell;

		private global::Sekai.Constants.HonorGroupFilterType _currentHonorGroupFilterType;

		private global::System.Collections.Generic.List<global::Sekai.HonorUtility.HonorGroupData> _honorGroupDataList;

		public void Initialize(global::System.Action<global::Sekai.Mysekai.MysekaiCustomFixtureOrnamentHonorData, int> onSelectCell)
		{
			_onSelectCell = onSelectCell;
			_sortDropdown.Initialize(ContentListType.Honor, UpdateCellDataList);
			_filterButton.Initialize(ShowFilterDialog);
			InitializeListView();
			_honorGroupDataList = CreateHonorGroupData();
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
			global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> collection = SortCellDataList(GetFilteredCellDataList(global::Sekai.UserResourceFactory.GetUserResources(ContentListType.Honor)), sortType, sortOrder);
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

		private global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> GetFilteredCellDataList(global::System.Collections.Generic.List<global::Sekai.UserResource> cellDatas)
		{
			if (cellDatas.IsNullOrEmpty())
			{
				return (global::Sekai.UserResource[])global::System.Linq.Enumerable.Empty<global::Sekai.UserResource>();
			}
			return cellDatas.Where(IsValidFilter);
		}

		private bool IsValidFilter(global::Sekai.UserResource target)
		{
			global::Sekai.Constants.HonorGroupFilterType currentHonorGroupFilterType = _currentHonorGroupFilterType;
			if ((uint)currentHonorGroupFilterType <= 4u)
			{
				switch (currentHonorGroupFilterType)
				{
				case global::Sekai.Constants.HonorGroupFilterType.Bonds:
					return target.ResourceType == Sekai.Constants.ResourceType.bonds_honor;
				case global::Sekai.Constants.HonorGroupFilterType.Character:
				case global::Sekai.Constants.HonorGroupFilterType.Achievement:
				case global::Sekai.Constants.HonorGroupFilterType.Event:
					return IsValidHonor(target);
				default:
					return true;
				}
			}
			return false;
		}

		private bool IsBondsHonor(global::Sekai.UserResource target)
		{
			return target.ResourceType == Sekai.Constants.ResourceType.bonds_honor;
		}

		private bool IsValidHonor(global::Sekai.UserResource target)
		{
			global::Sekai.MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(target.resourceId);
			if (masterHonor != null)
			{
				global::Sekai.MasterHonorGroup masterHonorGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(masterHonor.groupId);
				if (masterHonorGroup == null)
				{
					return false;
				}
				return IsHonorTypeMatch(masterHonorGroup.honorType);
			}
			return false;
		}

		private bool IsHonorTypeMatch(string honorType)
		{
			string text;
			switch (_currentHonorGroupFilterType)
			{
			case global::Sekai.Constants.HonorGroupFilterType.Character:
				text = "character";
				break;
			default:
				return false;
			case global::Sekai.Constants.HonorGroupFilterType.Achievement:
				text = "achievement";
				break;
			case global::Sekai.Constants.HonorGroupFilterType.Event:
				if (honorType == "event")
				{
					return true;
				}
				text = "rank_match";
				break;
			}
			return honorType == text;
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
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(sort.resourceId)?.seq ?? int.MaxValue;
		}

		private string GetSortTypeAlphabeticalOrderOrderValue(global::Sekai.UserResource sort)
		{
			Sekai.Constants.ResourceType resourceType = sort.ResourceType;
			global::Sekai.MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			int resourceId = sort.resourceId;
			string text;
			if (resourceType == Sekai.Constants.ResourceType.bonds_honor)
			{
				global::Sekai.MasterBondsHonor masterBondsHonor = instance.GetMasterBondsHonor(resourceId);
				if (masterBondsHonor == null)
				{
					text = null;
					return (text != null) ? text : "";
				}
				text = masterBondsHonor.pronunciation;
			}
			else
			{
				global::Sekai.MasterHonor masterHonor = instance.GetMasterHonor(resourceId);
				global::Sekai.MasterHonorGroup masterHonorGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(masterHonor.groupId);
				if (masterHonorGroup == null)
				{
					text = null;
					return (text != null) ? text : "";
				}
				text = masterHonorGroup.pronunciation;
			}
			return (text != null) ? text : "";
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
		}

		private new void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			if (_cellDataList.IsNullOrEmpty())
			{
				return;
			}
			UIPartsHonorThumbnailListViewItem cell;
			if (item is not null)
			{
				if (!(item is UIPartsHonorThumbnailListViewItem))
				{
					throw new global::System.InvalidCastException();
				}
				cell = item as UIPartsHonorThumbnailListViewItem;
			}
			else
			{
				cell = null;
			}
			UIPartsHonorThumbnailListViewItem uIPartsHonorThumbnailListViewItem = item as UIPartsHonorThumbnailListViewItem;
			UIPartsHonorThumbnailListViewItem uIPartsHonorThumbnailListViewItem2 = cell;
			uIPartsHonorThumbnailListViewItem2.Setup(_cellDataList[uIPartsHonorThumbnailListViewItem2.CurrentIndex], (global::Sekai.UserResource _) =>
			{
				SiteEditCustomFixtureOrnamentHonorList siteEditCustomFixtureOrnamentHonorList = this;
				UIPartsHonorThumbnailListViewItem uIPartsHonorThumbnailListViewItem3 = cell;
				siteEditCustomFixtureOrnamentHonorList.SelectContent(siteEditCustomFixtureOrnamentHonorList._cellDataList[uIPartsHonorThumbnailListViewItem3.CurrentIndex], cell.CurrentIndex);
			});
			base.OnCreateCell(null, listIndex);
		}

		protected override bool HasCellDataList()
		{
			return !_cellDataList.IsNullOrEmpty();
		}

		private void SelectContent(global::Sekai.UserResource honorResource, int index)
		{
			switch (honorResource.ResourceType)
			{
			case Sekai.Constants.ResourceType.honor:
			{
				int groupId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(honorResource.resourceId).groupId;
				switch (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(groupId).honorType)
				{
				default:
				{
					global::Sekai.HonorUtility.HonorGroupData honorGroupData = _honorGroupDataList.FirstOrDefault((global::Sekai.HonorUtility.HonorGroupData x) => x.MainViewData.HonorGroup.id == groupId);
					if (global::Sekai.HonorUtility.CanSelectHonorBackgroundAndWord(honorGroupData))
					{
						ShowHonorBackgroundAndWordSelectDialog(honorGroupData, index);
					}
					else
					{
						ShowHonorRaritySelectDialog(honorGroupData, index);
					}
					break;
				}
				case "achievement":
				case "event":
				case "rank_match":
					InvokeOnSelectCell(index, new global::Sekai.HonorUtility.ViewData(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(honorResource.resourceId)));
					break;
				}
				break;
			}
			case Sekai.Constants.ResourceType.bonds_honor:
				OpenBondsHonorRarityAndSizeSelectDialog(honorResource.resourceId, index);
				break;
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.HonorUtility.HonorGroupData> CreateHonorGroupData()
		{
			global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> list = (from x in global::Sekai.CustomProfile.CustomProfileUtility.GetSelectableUserHonor()
				orderby x.MasterData.seq, x.GetHonorRarity()
				select x).ToList();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.HonorUtility.HonorGroupData> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.HonorUtility.HonorGroupData>(list.Count);
			foreach (global::Sekai.HonorUtility.ViewData item in list)
			{
				if (!dictionary.ContainsKey(item.MasterData.groupId))
				{
					dictionary.Add(item.MasterData.groupId, new global::Sekai.HonorUtility.HonorGroupData());
				}
				dictionary[item.MasterData.groupId].AddHonor(item);
			}
			return dictionary.Values.ToList();
		}

		private void ShowHonorRaritySelectDialog(global::Sekai.HonorUtility.HonorGroupData honorGroupData, int index)
		{
			global::Sekai.HonorRaritySelectDialog honorRaritySelectDialog = null;
			honorRaritySelectDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.HonorRaritySelectDialog>(global::Sekai.DialogType.HonorRaritySelectDialog, () =>
			{
				global::Sekai.HonorSettingCell selectCell = honorRaritySelectDialog.SelectCell;
				InvokeOnSelectCell(index, selectCell.Data);
			}, null);
			honorRaritySelectDialog.Setup(honorGroupData);
		}

		private void ShowHonorBackgroundAndWordSelectDialog(global::Sekai.HonorUtility.HonorGroupData honorGroupData, int index)
		{
			global::Sekai.HonorBackgroundAndWordSelectDialog honorBackgroundAndWordSelectDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.HonorBackgroundAndWordSelectDialog>(global::Sekai.DialogType.HonorBackgroundAndWordSelectDialog, null, null);
			global::Sekai.UserProfileHonor userProfileHonor = global::Sekai.HonorUtility.FindEquippedProfileHonor(honorGroupData.MainViewData.MasterData.groupId);
			global::Sekai.MasterHonor selectedHonor;
			global::Sekai.ApiData.MasterHonorBackground selectedBackground;
			global::Sekai.ApiData.MasterHonorWord selectedWord;
			if (userProfileHonor != null)
			{
				selectedHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(userProfileHonor.honorId);
				selectedBackground = ((!((int?)userProfileHonor.honorBackgroundId).HasValue) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorBackground(userProfileHonor.honorBackgroundId.Value));
				selectedWord = ((!((int?)userProfileHonor.honorWordId).HasValue) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorWord(userProfileHonor.honorWordId.Value));
			}
			else
			{
				selectedHonor = null;
				selectedBackground = null;
				selectedWord = null;
			}
			honorBackgroundAndWordSelectDialog.Setup(honorGroupData, useSizeSelector: false, global::Sekai.HonorSlot.main, selectedHonor, selectedBackground, selectedWord);
			honorBackgroundAndWordSelectDialog.OnSelected = (global::Sekai.HonorUtility.HonorCustomizeSelect honorCustomizeSelect) =>
			{
				global::Sekai.HonorUtility.ViewData viewData = honorGroupData.Honors.FirstOrDefault((global::Sekai.HonorUtility.ViewData honorViewData) =>
				{
					global::Sekai.MasterHonor masterData = honorViewData.MasterData;
					return masterData != null && masterData.id == honorCustomizeSelect.honorId;
				});
				if (viewData != null)
				{
					int honorBackgroundId = honorCustomizeSelect.honorBackgroundId;
					int honorWordId = honorCustomizeSelect.honorWordId;
					viewData.HonorBackgroundId = honorBackgroundId;
					viewData.HonorWordId = honorWordId;
					InvokeOnSelectCell(index, viewData);
				}
			};
		}

		private void OpenBondsHonorRarityAndSizeSelectDialog(int resourceId, int index)
		{
			global::Sekai.BondsUtility.OpenBondsHonorRarityAndSizeSelectDialog(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(resourceId).bondsGroupId, useSizeSelector: false, (global::Sekai.BondsUtility.BondsHonorStruct x) =>
			{
				SiteEditCustomFixtureOrnamentHonorList siteEditCustomFixtureOrnamentHonorList = this;
				int index2 = index;
				if (siteEditCustomFixtureOrnamentHonorList is null)
				{
					throw new global::System.NullReferenceException();
				}
				siteEditCustomFixtureOrnamentHonorList.InvokeOnSelectCell(index2, x);
			});
		}

		private void InvokeOnSelectCell(int index, global::Sekai.HonorUtility.ViewData data)
		{
			_onSelectCell?.Invoke(new global::Sekai.Mysekai.MysekaiCustomFixtureOrnamentHonorData(data), index);
		}

		private void InvokeOnSelectCell(int index, global::Sekai.BondsUtility.BondsHonorStruct data)
		{
			_onSelectCell?.Invoke(new global::Sekai.Mysekai.MysekaiCustomFixtureOrnamentHonorData(data), index);
		}

		private bool IsFiltered()
		{
			return _currentHonorGroupFilterType != global::Sekai.Constants.HonorGroupFilterType.All;
		}

		private void ShowFilterDialog()
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.HonorGroupFilterDialog>(global::Sekai.DialogType.HonorGroupFilterDialog, null, null).Setup(_currentHonorGroupFilterType, OnFiltered);
		}

		private void OnFiltered(global::Sekai.Constants.HonorGroupFilterType filterType)
		{
			global::Sekai.UIPartsFilterButton filterButton = _filterButton;
			_currentHonorGroupFilterType = filterType;
			filterButton.Filter = filterType != global::Sekai.Constants.HonorGroupFilterType.All;
			UpdateView();
		}

		private void RefreshFilterButton()
		{
			_filterButton.Filter = _currentHonorGroupFilterType != global::Sekai.Constants.HonorGroupFilterType.All;
		}

		public override void Dispose()
		{
			SetOnCreateCell(null);
			global::System.Collections.Generic.List<global::Sekai.UserResource> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			cellDataList.Clear();
			_onSelectCell = null;
		}
	}
}
