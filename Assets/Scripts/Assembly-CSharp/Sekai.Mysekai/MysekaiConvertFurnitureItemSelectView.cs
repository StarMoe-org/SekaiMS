using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureItemSelectView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _fadeCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsLeftTabList _tabList;

		[global::UnityEngine.SerializeField]
		private MysekaiConvertFurnitureItemSelectListView _itemSelectListView;

		[global::UnityEngine.SerializeField]
		private MysekaiConvertFurnitureItemSelectDetailView _itemSelectDetailView;

		private MysekaiConvertFixtureItemSelectTab.ConvertFixtureItemSelectTabViewData[] _tabListCellDataList;

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.IMysekaiConvertItemModel> _convertItemModelList;

		private int _selectedTabId;

		private IMysekaiConvertItemModel _selectedConvertItemModel;

		private global::System.Action<int, global::Sekai.Mysekai.IMysekaiConvertItemModel> _onConvertStart;

		private int _convertSlotId;

		public void Setup(int convertSlotId, global::System.Action<int, global::Sekai.Mysekai.IMysekaiConvertItemModel> onConvertStart)
		{
			_convertSlotId = convertSlotId;
			_onConvertStart = onConvertStart;
			_tabListCellDataList = MysekaiConvertUtility.CreateItemSelectTabListCellDataList();
			if (_tabListCellDataList.IsNullOrEmpty())
			{
				Hide();
				return;
			}
			int id = _tabListCellDataList.First().Id;
			global::Sekai.UI.UIPartsLeftTabList tabList = _tabList;
			MysekaiConvertFixtureItemSelectTab.ConvertFixtureItemSelectTabViewData[] tabListCellDataList = _tabListCellDataList;
			_selectedTabId = id;
			tabList.Initialize(tabListCellDataList.OfType<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData>().ToArray(), _selectedTabId);
			_tabList.OnSelectCell = OnSelectTab;
			_convertItemModelList = MysekaiConvertUtility.CreateMysekaiConvertItemModels();
		}

		private void OnSelectTab(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData)
		{
			_selectedTabId = viewData.Id;
			Refresh();
		}

		public void Refresh()
		{
			IMysekaiConvertItemModel[] convertItemModels = GetValidConvertItemModels().ToArray();
			RefreshSelectedConvertItemModel(convertItemModels);
			RefreshListView(convertItemModels);
			RefreshItemDetailView();
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.IMysekaiConvertItemModel> GetValidConvertItemModels()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.IMysekaiConvertItemModel> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.IMysekaiConvertItemModel>();
			foreach (IMysekaiConvertItemModel convertItemModel in _convertItemModelList)
			{
				if (convertItemModel.IsDisplayable() && convertItemModel.IsMatch(_selectedTabId))
				{
					list.Add(convertItemModel);
				}
			}
			return list.OrderBy((IMysekaiConvertItemModel x) => x);
		}

		private void RefreshSelectedConvertItemModel(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.IMysekaiConvertItemModel> convertItemModels)
		{
			_selectedConvertItemModel = convertItemModels.FirstOrDefault();
		}

		private void RefreshListView(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.IMysekaiConvertItemModel> convertItemModels, bool resetContentPosition = true)
		{
			MysekaiConvertFurnitureItemSelectListCellData[] cellDataList = MysekaiConvertUtility.CreateItemSelectListCellDataList(convertItemModels, _selectedConvertItemModel, OnSelectedConvertItem);
			_itemSelectListView.Setup(cellDataList, resetContentPosition);
		}

		private void RefreshItemDetailView()
		{
			MysekaiConvertFurnitureItemSelectDetailViewModel viewModel = MysekaiConvertUtility.CreateItemSelectDetailViewModel(_convertSlotId, _selectedConvertItemModel, OnStartConvert);
			_itemSelectDetailView.Setup(viewModel);
		}

		private void OnSelectedConvertItem(IMysekaiConvertItemModel convertItemModel)
		{
			_selectedConvertItemModel = convertItemModel;
			RefreshListView(GetValidConvertItemModels(), resetContentPosition: false);
			RefreshItemDetailView();
		}

		private void OnStartConvert()
		{
			IMysekaiConvertItemModel selectedConvertItemModel = _selectedConvertItemModel;
			if (selectedConvertItemModel != null)
			{
				_onConvertStart?.Invoke(_convertSlotId, selectedConvertItemModel);
			}
		}

		public void Show()
		{
			_fadeCanvasGroup.alpha = 1f;
			_fadeCanvasGroup.interactable = true;
			_fadeCanvasGroup.blocksRaycasts = true;
		}

		public void Hide()
		{
			_fadeCanvasGroup.alpha = 0f;
			_fadeCanvasGroup.interactable = false;
			_fadeCanvasGroup.blocksRaycasts = false;
		}

		public void Dispose()
		{
			_onConvertStart = null;
			if (_itemSelectDetailView is null)
			{
				throw new global::System.NullReferenceException();
			}
		}
	}
}
