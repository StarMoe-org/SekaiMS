using System;
using System.Collections.Generic;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class BulkHarvestGroupCheckBoxView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _groupNameText;

		[global::UnityEngine.SerializeField]
		private BulkHarvestTargetSettingCheckBox _allCheckBox;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _checkBoxRoot;

		[global::UnityEngine.SerializeField]
		private BulkHarvestTargetSettingCheckBox _checkBoxBase;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTargetSettingCheckBox> _targetCheckBoxes = new global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTargetSettingCheckBox>();

		public bool IsAllChecked
		{
			get
			{
				int num;
				using (global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTargetSettingCheckBox>.Enumerator enumerator = _targetCheckBoxes.GetEnumerator())
				{
					while (true)
					{
						if (!enumerator.MoveNext())
						{
							num = 5;
							break;
						}
						if (enumerator.Current.Check)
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

		public global::System.Action OnCheckValueChanged { get; set; }

		public bool Setup(BulkHarvestTargetSettingViewModel viewModel, int siteId, global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup targetGroup)
		{
			if (!(_checkBoxBase == null))
			{
				if (_checkBoxRoot == null)
				{
					return false;
				}
				_checkBoxBase.SetVisible(isVisible: false);
				if (_groupNameText != null)
				{
					_groupNameText.text = targetGroup.name;
				}
				_allCheckBox.SetupAsAll();
				_allCheckBox.OnCheckValueChanged = OnClickAllCheckBox;
				foreach (global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget target in viewModel.GetTargets(siteId, targetGroup.id))
				{
					BulkHarvestTargetSettingCheckBox bulkHarvestTargetSettingCheckBox = CreateCheckBox();
					bulkHarvestTargetSettingCheckBox.Setup(target);
					bulkHarvestTargetSettingCheckBox.CheckDefaultValue = viewModel.IsChecked(siteId, target.id);
					bulkHarvestTargetSettingCheckBox.OnCheckValueChanged = OnClickTargetCheckBox;
					_targetCheckBoxes.Add(bulkHarvestTargetSettingCheckBox);
				}
				_allCheckBox.CheckDefaultValue = IsAllChecked;
				return true;
			}
			return false;
		}

		public void SetAllCheck(bool isChecked)
		{
			if (_allCheckBox != null)
			{
				_allCheckBox.CheckDefaultValue = isChecked;
			}
			foreach (BulkHarvestTargetSettingCheckBox targetCheckBox in _targetCheckBoxes)
			{
				targetCheckBox.CheckDefaultValue = isChecked;
			}
		}

		public void CollectCheckedTargetIds(global::System.Collections.Generic.List<int> destination)
		{
			foreach (BulkHarvestTargetSettingCheckBox targetCheckBox in _targetCheckBoxes)
			{
				if (targetCheckBox.Check)
				{
					global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget mysekaiSiteBulkHarvestTarget = targetCheckBox.MysekaiSiteBulkHarvestTarget;
					if (mysekaiSiteBulkHarvestTarget != null)
					{
						destination.Add(mysekaiSiteBulkHarvestTarget.id);
					}
				}
			}
		}

		public void SetVisible(bool isVisible)
		{
			gameObject.SetActive(isVisible);
		}

		private BulkHarvestTargetSettingCheckBox CreateCheckBox()
		{
			BulkHarvestTargetSettingCheckBox bulkHarvestTargetSettingCheckBox = UnityEngine.Object.Instantiate(_checkBoxBase, _checkBoxRoot);
			bulkHarvestTargetSettingCheckBox.SetVisible(isVisible: true);
			return bulkHarvestTargetSettingCheckBox;
		}

		private void OnClickAllCheckBox(bool isChecked)
		{
			foreach (BulkHarvestTargetSettingCheckBox targetCheckBox in _targetCheckBoxes)
			{
				targetCheckBox.CheckDefaultValue = isChecked;
			}
			OnCheckValueChanged?.Invoke();
		}

		private void OnClickTargetCheckBox(bool isChecked)
		{
			_allCheckBox.CheckDefaultValue = IsAllChecked;
			OnCheckValueChanged?.Invoke();
		}
	}
}
