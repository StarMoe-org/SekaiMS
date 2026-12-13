using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class SecretShopListView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		public enum SecretShopTabType
		{
			Material,
			Tool,
			Blueprint
		}

		private const string TAB_MATERIAL_WORD_KEY = "WORD_SECRET_SHOP_TAB_MATERIAL";

		private const string TAB_TOOL_WORD_KEY = "WORD_SECRET_SHOP_TAB_TOOL";

		private const string TAB_BLUEPRINT_WORD_KEY = "WORD_SECRET_SHOP_TAB_BLUEPRINT";

		private const string LIMITED_TYPE_TEXTURE_NAME = "label_secretshop_limited";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsTabList _tabList;

		[global::UnityEngine.SerializeField]
		private SecretShopContentListView _materialContentListView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _materialInfoTypeIcon;

		[global::UnityEngine.SerializeField]
		private SecretShopContentListView _toolContentListView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _toolInfoTypeIcon;

		[global::UnityEngine.SerializeField]
		private SecretShopContentListView _blueprintContentListView;

		private SecretShopTabType _selectedTab;

		private readonly global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.SecretShopListView.SecretShopTabType> _builtTabs = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.SecretShopListView.SecretShopTabType>();

		private SecretShopListViewModel _listViewModel;

		public void Setup()
		{
			_materialContentListView.Setup();
			_toolContentListView.Setup();
			_blueprintContentListView.Setup();
			global::UnityEngine.Texture2D texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "label_secretshop_limited");
			_materialInfoTypeIcon.texture = texture;
			_toolInfoTypeIcon.texture = texture;
		}

		public void Refresh(SecretShopListViewModel listViewModel)
		{
			_listViewModel = listViewModel;
			ClearAllListContents();
			SetupTabList();
			ShowSelectedTab();
		}

		private void SetupTabList()
		{
			SecretShopListTabCellViewData[] array = new SecretShopListTabCellViewData[3]
			{
				new SecretShopListTabCellViewData(SecretShopTabType.Material, global::Sekai.WordingManager.Get("WORD_SECRET_SHOP_TAB_MATERIAL")),
				new SecretShopListTabCellViewData(SecretShopTabType.Tool, global::Sekai.WordingManager.Get("WORD_SECRET_SHOP_TAB_TOOL")),
				new SecretShopListTabCellViewData(SecretShopTabType.Blueprint, global::Sekai.WordingManager.Get("WORD_SECRET_SHOP_TAB_BLUEPRINT"))
			};
			SecretShopTabType selectedTab = _selectedTab;
			int num = array.Length;
			_tabList.Initialize(array, array[(int)selectedTab]);
			_tabList.OnSelectCell = OnSelectTab;
		}

		private void OnSelectTab(global::Sekai.UIPartsTabListCellBase.ViewData viewData)
		{
			_selectedTab = (viewData as SecretShopListTabCellViewData).TabType;
			ShowSelectedTab();
		}

		private void ShowSelectedTab()
		{
			SetActiveContentListView(_materialContentListView, _selectedTab == SecretShopTabType.Material);
			SetActiveContentListView(_toolContentListView, _selectedTab == SecretShopTabType.Tool);
			SetActiveContentListView(_blueprintContentListView, _selectedTab == SecretShopTabType.Blueprint);
			BuildTabIfNeeded(_selectedTab);
		}

		private void SetActiveContentListView(SecretShopContentListView contentListView, bool isActive)
		{
			if (isActive)
			{
				contentListView.Show();
			}
			else
			{
				contentListView.Hide();
			}
		}

		private void BuildTabIfNeeded(SecretShopTabType tabType)
		{
			if (!_builtTabs.Contains(tabType))
			{
				bool flag = _builtTabs.Add(tabType);
				SecretShopContentListView secretShopContentListView;
				global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SecretShopListItemViewModel> listItemViewModels;
				switch (tabType)
				{
				default:
					return;
				case SecretShopTabType.Material:
				{
					SecretShopListViewModel listViewModel3 = _listViewModel;
					secretShopContentListView = _materialContentListView;
					listItemViewModels = listViewModel3.MaterialListItemViewModels;
					break;
				}
				case SecretShopTabType.Tool:
				{
					SecretShopListViewModel listViewModel2 = _listViewModel;
					secretShopContentListView = _toolContentListView;
					listItemViewModels = listViewModel2.ToolListItemViewModels;
					break;
				}
				case SecretShopTabType.Blueprint:
				{
					SecretShopListViewModel listViewModel = _listViewModel;
					secretShopContentListView = _blueprintContentListView;
					listItemViewModels = listViewModel.ListItemViewModels;
					break;
				}
				}
				secretShopContentListView.BuildListContent(listItemViewModels);
			}
		}

		private void ClearAllListContents()
		{
			_materialContentListView.Clear();
			_toolContentListView.Clear();
			_blueprintContentListView.Clear();
			_builtTabs.Clear();
		}

		public void Show()
		{
			_canvasGroup.alpha = 1f;
			_canvasGroup.blocksRaycasts = true;
			_canvasGroup.interactable = true;
		}

		public void Hide()
		{
			_canvasGroup.alpha = 0f;
			_canvasGroup.blocksRaycasts = false;
			_canvasGroup.interactable = false;
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowFadeAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			await _canvasGroup.DOFade(1f, 0.2f).ToAwaiter().ToUniTask(cancellationToken)
				.SuppressCancellationThrow();
			Show();
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideFadeAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			await _canvasGroup.DOFade(0f, 0.2f).ToAwaiter().ToUniTask(cancellationToken)
				.SuppressCancellationThrow();
			Hide();
		}

		public void Dispose()
		{
			_materialContentListView.Dispose();
			_toolContentListView.Dispose();
			_blueprintContentListView.Dispose();
			_materialInfoTypeIcon.texture = null;
			_toolInfoTypeIcon.texture = null;
			_builtTabs.Clear();
		}
	}
}
