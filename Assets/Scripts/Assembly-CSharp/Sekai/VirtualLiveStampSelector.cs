using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class VirtualLiveStampSelector : VirtualLiveSelectorBase
	{
		private const int VIEW_CELL_COUNT = 6;

		[global::UnityEngine.SerializeField]
		private UIPartsTextSelector _selector;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell> _selectorCellList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh emptyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton closeButton;

		[global::UnityEngine.SerializeField]
		private SubWindowAnimationBase _subWindowAnimation;

		[global::UnityEngine.SerializeField]
		private UIPartsFilterButton _filterButton;

		[global::UnityEngine.SerializeField]
		private StampSettingSortDropdown sortDropdown;

		[global::UnityEngine.SerializeField]
		private UIPartsSortOrder sortOrderButton;

		protected global::System.Collections.Generic.List<global::Sekai.StampCell.ViewData> cellDataList;

		public global::System.Action<int> OnClickStamp;

		protected internal StampUtility.StampViewPage _currentPage;

		protected StampUtility.StampSortMode _currentSortMode;

		protected SortOrderBy _currentSortOrder;

		protected int[] _filteringCharacterIds;

		protected bool _isOtherChecked;

		protected int _viewCellCount = 6;

		private global::System.Collections.Generic.List<global::Sekai.UserStamp> userStampHistoryList;

		private UsageHistoryData usageHistory;

		private readonly StampListDataService _stampListDataService = new StampListDataService();

		private CharacterFilterDialog _filterDialog;

		private MasterStampModel[] _stampModels;

		protected virtual string MsgEmptyStampFavorite => "MSG_EMPTY_STAMP_FAVORITE";

		private bool _isFiltering
		{
			get
			{
				if (_filteringCharacterIds.Length == 26)
				{
					return !_isOtherChecked;
				}
				return true;
			}
		}

		public override void Setup()
		{
			if (_subWindowAnimation != null)
			{
				_subWindowAnimation.InitializeAnimation();
			}
			LoadStampViewSetting();
			_stampModels = (from stamp in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetStamps()
				select new MasterStampModel(stamp.stampId)).ToArray();
			SetupButtons();
			base.Setup();
			RefreshList();
			ButtonViewUpdate();
			UpdateEmptyText();
		}

		private void LoadStampViewSetting()
		{
			StampViewLocalSetting stampViewLocalSetting = StampViewLocalSetting.LoadFromStorage();
			StampLocalSetting virtualLiveStampSetting = stampViewLocalSetting.VirtualLiveStampSetting;
			_currentPage = virtualLiveStampSetting.ViewPage;
			_filteringCharacterIds = virtualLiveStampSetting.FilteringCharacterIds;
			StampLocalSetting virtualLiveStampSetting2 = stampViewLocalSetting.VirtualLiveStampSetting;
			_isOtherChecked = virtualLiveStampSetting2.IsOtherChecked;
			StampUtility.StampSortMode sortMode = virtualLiveStampSetting2.SortMode;
			SortOrderBy sortOrder = virtualLiveStampSetting2.SortOrder;
			_currentSortMode = sortMode;
			_currentSortOrder = sortOrder;
			usageHistory = UsageHistoryData.LoadFromStorage();
			userStampHistoryList = usageHistory.StampHistories.ToList();
		}

		private void SetupButtons()
		{
			if (_filterButton != null)
			{
				int num = _filteringCharacterIds.Length;
				_filterButton.Setup(num != 26 || !_isOtherChecked, OnClickFilterButton);
			}
			if (sortDropdown != null)
			{
				sortDropdown.Setup(_currentSortMode, ToggleSortBy);
			}
			if (sortOrderButton != null)
			{
				sortOrderButton.Setup(_currentSortOrder, SortAllStamps);
			}
			_selector.OnSelectCell = OnTabSelectIndexChanged;
			UIPartsTextSelector selector = _selector;
			StampUtility.StampViewPage currentPage = _currentPage;
			selector.Setup(defaultNumber: (int)(currentPage + 1), viewCellCount: _viewCellCount, cellList: _selectorCellList);
			StampListDataService stampListDataService = _stampListDataService;
			global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell> list = new global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell>();
			list.Add(_selectorCellList[2]);
			list.Add(_selectorCellList[3]);
			list.Add(_selectorCellList[4]);
			stampListDataService.SetupFavoriteStampTabsName(list);
			if (closeButton != null)
			{
				closeButton.RemoveAllAndAddListener(Close);
			}
		}

		public override void Open()
		{
			base.Open();
			_selector.UpdateSelector((int)(_currentPage + 1));
			if (_subWindowAnimation != null)
			{
				_subWindowAnimation.OpenAnimation().Forget();
			}
		}

		public override void Close()
		{
			base.Close();
			if (_subWindowAnimation != null)
			{
				global::System.Threading.CancellationToken cancellationTokenOnDestroy = _subWindowAnimation.GetCancellationTokenOnDestroy();
				_subWindowAnimation.CloseAnimation(cancellationTokenOnDestroy).Forget();
			}
		}

		protected virtual void OnTabSelectIndexChanged(int pageNo)
		{
			_currentPage = (((uint)(pageNo + -2) < 5u) ? ((StampUtility.StampViewPage)(pageNo + -1)) : StampUtility.StampViewPage.Character);
			ButtonViewUpdate();
			RefreshList();
			UpdateEmptyText();
		}

		protected virtual void ButtonViewUpdate()
		{
			switch (_currentPage)
			{
			case StampUtility.StampViewPage.Character:
				_filterButton.Show();
				break;
			default:
				_filterButton.Hide();
				sortOrderButton.Hide();
				sortDropdown.Hide();
				return;
			case StampUtility.StampViewPage.Text:
				_filterButton.Hide();
				break;
			}
			sortOrderButton.Show();
			sortDropdown.Show();
		}

		protected StampUtility.StampViewPage GetStampViewPage(int index)
		{
			return ((uint)(index + -1) < 5u) ? ((StampUtility.StampViewPage)index) : StampUtility.StampViewPage.Character;
		}

		private void OnClickOrder(SortOrderBy order)
		{
			_currentSortOrder = order;
			RefreshList();
		}

		protected void UpdateEmptyText()
		{
			StampUtility.StampViewPage currentPage = _currentPage;
			global::Sekai.UI.CustomTextMesh customTextMesh = emptyText;
			if ((uint)(currentPage + -2) >= 3u)
			{
				global::UnityEngine.GameObject gameObject = customTextMesh.gameObject;
				if (currentPage == StampUtility.StampViewPage.History)
				{
					gameObject.SetActive(userStampHistoryList.Count < 1);
					emptyText.text = WordingManager.Get("MSG_EMPTY_STAMP_HISTORY");
				}
				else
				{
					gameObject.SetActive(cellDataList.Count < 1);
					emptyText.text = WordingManager.Get("MSG_EMPTY_STAMP_DEFAULT");
				}
			}
			else
			{
				customTextMesh.gameObject.SetActive(cellDataList.Count < 1);
				emptyText.text = WordingManager.Get(MsgEmptyStampFavorite);
			}
		}

		private void UpdateSortList(StampUtility.StampSortMode value)
		{
			_currentSortMode = value;
			RefreshList();
		}

		protected override void CreateCellList()
		{
			try
			{
				cellDataList = new global::System.Collections.Generic.List<global::Sekai.StampCell.ViewData>();
				StampUtility.StampViewPage currentPage = _currentPage;
				foreach (UserStamp item in ((uint)currentPage > 5u) ? new global::System.Collections.Generic.List<global::Sekai.UserStamp>() : (currentPage switch
				{
					StampUtility.StampViewPage.History => (global::System.Collections.Generic.IEnumerable<global::Sekai.UserStamp>)userStampHistoryList, 
					StampUtility.StampViewPage.Favorite3 => _stampListDataService.CollectValidUserFavoriteStamps(2), 
					StampUtility.StampViewPage.Favorite2 => _stampListDataService.CollectValidUserFavoriteStamps(1), 
					StampUtility.StampViewPage.Favorite1 => _stampListDataService.CollectValidUserFavoriteStamps(0), 
					StampUtility.StampViewPage.Text => _stampListDataService.CollectUserTextStamps(_stampModels, _currentSortMode, _currentSortOrder, needsCheerfulLiveStamp: false), 
					_ => _stampListDataService.CollectUserCharacterStamps(_stampModels, _filteringCharacterIds, _isOtherChecked, _currentSortMode, _currentSortOrder), 
				}))
				{
					MasterStampModel stampModel = ((item == null) ? null : new MasterStampModel(item.stampId));
					StampCell.ViewData viewData = new StampCell.ViewData();
					viewData.UserStamp = item;
					viewData.StampModel = stampModel;
					cellDataList.Add(viewData);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected override int GetCellNum()
		{
			return cellDataList.Count;
		}

		protected override void OnSetupCell(global::Sekai.UI.ListViewItem item, int index)
		{
			(item as VirtualLiveStampCell).Setup(cellDataList[index]);
		}

		protected override void OnInstantiateCell(global::Sekai.UI.ListViewItem item)
		{
			(item as VirtualLiveStampCell).OnClick = (StampCell stampCell) =>
			{
				OnClickCell(stampCell);
				Close();
			};
		}

		protected void OnClickCell(StampCell cell)
		{
			userStampHistoryList = StampUtility.AddUserStampHistory(userStampHistoryList, cell.Data.StampModel.Id);
			global::CP.SystemUtility.SafeCallback(OnClickStamp, cell.Data.StampModel.Id);
			usageHistory = UsageHistoryData.LoadFromStorage();
			usageHistory.StampHistories = userStampHistoryList;
			UsageHistoryData.SaveToStorage(usageHistory);
			if (_currentPage.Equals(StampUtility.StampViewPage.History))
			{
				RefreshList();
			}
		}

		public void Finish()
		{
			SaveStampViewSetting();
			usageHistory = UsageHistoryData.LoadFromStorage();
			usageHistory.StampHistories = userStampHistoryList;
			UsageHistoryData.SaveToStorage(usageHistory);
		}

		protected virtual void SaveStampViewSetting()
		{
			StampViewLocalSetting stampViewLocalSetting = StampViewLocalSetting.LoadFromStorage();
			stampViewLocalSetting.VirtualLiveStampSetting.Set(_currentPage, _filteringCharacterIds, _isOtherChecked, _currentSortMode, _currentSortOrder);
			StampViewLocalSetting.SaveToStorage(stampViewLocalSetting);
		}

		private void OnClickFilterButton()
		{
			_filterDialog = ScreenManager.Instance.Show2ButtonDialog<CharacterFilterDialog>(DialogType.CharacterFilterDialog, OnCloseFilterDialog, null);
			_filterDialog.Setup(isOtherChecked: _isOtherChecked, enableCharacterIds: _filteringCharacterIds);
		}

		private void OnCloseFilterDialog()
		{
			if ((bool)_filterDialog)
			{
				_filteringCharacterIds = _filterDialog.GetCheckedIds();
				_isOtherChecked = _filterDialog.GetOtherChecked();
				RefreshList();
				UpdateEmptyText();
				int num = _filteringCharacterIds.Length;
				_filterButton.Filter = num != 26 || !_isOtherChecked;
			}
		}

		private void ToggleSortBy(StampUtility.StampSortMode sortKey)
		{
			UIPartsSortOrder uIPartsSortOrder = sortOrderButton;
			_currentSortMode = sortKey;
			SortAllStamps(uIPartsSortOrder.SortOrderBy);
		}

		private void SortAllStamps(SortOrderBy currentOrderType)
		{
			StampListDataService stampListDataService = _stampListDataService;
			_currentSortOrder = currentOrderType;
			cellDataList = stampListDataService.SortAllStamps(cellDataList, _currentSortMode, currentOrderType);
			global::System.Collections.Generic.List<global::Sekai.StampCell.ViewData> list = cellDataList;
			listView.CreateViewItem(list.Count);
		}
	}
}
