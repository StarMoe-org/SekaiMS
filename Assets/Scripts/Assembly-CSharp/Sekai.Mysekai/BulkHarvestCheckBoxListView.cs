using System.Collections.Generic;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class BulkHarvestCheckBoxListView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private BulkHarvestTargetSettingCheckBox _allCheckBox;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _groupViewRoot;

		[global::UnityEngine.SerializeField]
		private BulkHarvestGroupCheckBoxView _groupViewBase;

		public int SiteId { get; private set; } = -1;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestGroupCheckBoxView> _groupViews = new global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestGroupCheckBoxView>();

		public void Setup(BulkHarvestTargetSettingViewModel viewModel, int siteId)
		{
			if (_groupViewBase == null || _groupViewRoot == null)
			{
				return;
			}
			BulkHarvestGroupCheckBoxView groupViewBase = _groupViewBase;
			SiteId = siteId;
			groupViewBase.SetVisible(isVisible: false);
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup> targetGroups = viewModel.GetTargetGroups(siteId);
			foreach (global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup item in targetGroups)
			{
				BulkHarvestGroupCheckBoxView bulkHarvestGroupCheckBoxView = global::UnityEngine.Object.Instantiate(_groupViewBase, _groupViewRoot);
				if (!bulkHarvestGroupCheckBoxView.Setup(viewModel, siteId, item))
				{
					SiteId = -1;
				}
				bulkHarvestGroupCheckBoxView.SetVisible(isVisible: true);
				bulkHarvestGroupCheckBoxView.OnCheckValueChanged = SyncAllCheckBox;
				_groupViews.Add(bulkHarvestGroupCheckBoxView);
			}
			SetupAllCheckBox(targetGroups.Count > 0);
		}

		public global::System.Collections.Generic.List<int> GetCheckedTargetIds()
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (BulkHarvestGroupCheckBoxView groupView in _groupViews)
			{
				groupView.CollectCheckedTargetIds(list);
			}
			return list;
		}

		public void SetVisible(bool isVisible)
		{
			gameObject.SetActive(isVisible);
		}

		private void SetupAllCheckBox(bool isVisible)
		{
			if (!(_allCheckBox == null))
			{
				_allCheckBox.SetVisible(isVisible);
				if (isVisible)
				{
					_allCheckBox.SetupAsSelectAll();
					_allCheckBox.OnCheckValueChanged = OnClickAllCheckBox;
					_allCheckBox.CheckDefaultValue = IsAllChecked();
				}
			}
		}

		private void OnClickAllCheckBox(bool isChecked)
		{
			foreach (BulkHarvestGroupCheckBoxView groupView in _groupViews)
			{
				groupView.SetAllCheck(isChecked);
			}
		}

		private void SyncAllCheckBox()
		{
			if (!(_allCheckBox == null))
			{
				_allCheckBox.CheckDefaultValue = IsAllChecked();
			}
		}

		private bool IsAllChecked()
		{
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestGroupCheckBoxView>.Enumerator enumerator = _groupViews.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						num = 5;
						break;
					}
					if (enumerator.Current.IsAllChecked)
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return num != 4;
		}
	}
}
