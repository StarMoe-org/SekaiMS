using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class BulkHarvestTargetSettingDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsDialogTabGroup _siteTabGroup;

		[global::UnityEngine.SerializeField]
		private BulkHarvestCheckBoxListView _checkBoxListViewPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _checkBoxListViewParent;

		private BulkHarvestTargetSettingViewModel _viewModel;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestCheckBoxListView> _checkBoxListViews = new global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestCheckBoxListView>();

		public static void Show(int initialSiteId = -1)
		{
			if (!MysekaiTutorialManager.IsTutorial)
			{
				BulkHarvestTargetSettingDialog bulkHarvestTargetSettingDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<BulkHarvestTargetSettingDialog>(global::Sekai.DialogType.BulkHarvestTargetSettingDialog, "BODY_BULK_HARVEST_SETTING_DIALOG", "WORD_DECIDE", "WORD_CANCEL", null, null);
				if (!(bulkHarvestTargetSettingDialog == null))
				{
					bulkHarvestTargetSettingDialog.Setup(initialSiteId);
				}
			}
		}

		public void Setup(int initialSiteId = -1)
		{
			_viewModel = new BulkHarvestTargetSettingViewModel();
			SetupCheckBoxListViews();
			SetupSiteTabs(initialSiteId);
		}

		protected override void OnClickOK()
		{
			SaveCheckedTargetIds();
			base.OnClickOK();
		}

		private void SaveCheckedTargetIds()
		{
			if (_viewModel == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> dictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>();
			foreach (BulkHarvestCheckBoxListView checkBoxListView in _checkBoxListViews)
			{
				int siteId = checkBoxListView.SiteId;
				if (siteId != -1)
				{
					dictionary[siteId] = checkBoxListView.GetCheckedTargetIds();
				}
			}
			foreach (int item in _viewModel.SaveCheckedTargetIds(dictionary))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeBulkHarvestTargetSetting, new ChangeBulkHarvestTargetSettingEventData(item));
			}
		}

		private void SetupSiteTabs(int initialSiteId)
		{
			if (_siteTabGroup == null)
			{
				return;
			}
			global::Sekai.UI.CustomIndexToggleGroup toggleGroup = _siteTabGroup.ToggleGroup;
			BulkHarvestTargetSettingViewModel viewModel = _viewModel;
			global::System.Collections.Generic.List<global::Sekai.UI.CustomToggle> indexToggles = toggleGroup.IndexToggles;
			if (indexToggles == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab>)viewModel.SiteTabs;
			int count = ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab>)list).Count;
			if (indexToggles.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					if (num < ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab>)list).Count)
					{
						toggleGroup.EnableToggle(num);
						indexToggles[num].SetCaptionText(((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab>)list)[num].MasterMysekaiSite.name);
					}
					else
					{
						toggleGroup.DisableToggle(num);
					}
					if (num + 1 >= indexToggles.Count)
					{
						break;
					}
					num++;
				}
			}
			toggleGroup.OnSelectedIndexChanged = OnSiteTabChanged;
			int num2 = _viewModel.ResolveInitialTabIndex(initialSiteId);
			int count2 = indexToggles.Count;
			if (((num2 < count2) ? ((uint)num2 >> 31) : 0) << 31 == 0 && ((num2 < count2) ? num2 : 0) < count2)
			{
				toggleGroup.SelectedIndex = ((num2 < count2) ? num2 : 0);
				ShowSelectedTab((num2 < count2) ? num2 : 0);
			}
			_siteTabGroup.Setup();
		}

		private void SetupCheckBoxListViews()
		{
			if (!(_checkBoxListViewPrefab == null) && !(_checkBoxListViewParent == null))
			{
				_checkBoxListViewPrefab.SetVisible(isVisible: false);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab>)_viewModel.SiteTabs;
				for (int num = 0; num < ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab>)list).Count; num++)
				{
					BulkHarvestCheckBoxListView bulkHarvestCheckBoxListView = UnityEngine.Object.Instantiate(_checkBoxListViewPrefab, _checkBoxListViewParent);
					bulkHarvestCheckBoxListView.Setup(_viewModel, ((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab>)list)[num].MasterMysekaiSite.id);
					_checkBoxListViews.Add(bulkHarvestCheckBoxListView);
				}
			}
		}

		private void OnSiteTabChanged(int tabIndex)
		{
			ShowSelectedTab(tabIndex);
		}

		private void ShowSelectedTab(int selectedIndex)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestCheckBoxListView> checkBoxListViews = _checkBoxListViews;
			for (int num = 0; num < checkBoxListViews.Count; num++)
			{
				checkBoxListViews[num].SetVisible(selectedIndex == num);
				checkBoxListViews = _checkBoxListViews;
			}
		}
	}
}
