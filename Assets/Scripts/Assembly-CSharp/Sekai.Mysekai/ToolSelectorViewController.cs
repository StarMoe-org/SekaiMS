using System;
using System.Collections.Generic;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ToolSelectorViewController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _bgCoverButton;

		[global::UnityEngine.SerializeField]
		private ToolScrollView _toolScrollView;

		[global::UnityEngine.SerializeField]
		private ToolNameView _toolNameView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _prevToolButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _nextToolButton;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> _currentViewToolList;

		private int _currentSelectedIndex;

		public global::System.Action OnClickCoverAction { get; set; }

		public global::System.Action<global::Sekai.Mysekai.ToolDataModel> OnClickToolIcon { get; set; }

		public bool IsOpenToolSelector { get; private set; }

		public ToolDataModel GetCurrentTool()
		{
			return _currentViewToolList[_currentSelectedIndex];
		}

		public void SetUp()
		{
			_toolNameView.HideAnimation();
			_bgCoverButton.RemoveAllAndAddListener(() =>
			{
				OnClickCoverAction?.Invoke();
			});
			gameObject.SetActive(value: false);
			_toolScrollView.SetSelectionChanged((int index) =>
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> currentViewToolList = _currentViewToolList;
				_currentSelectedIndex = index;
				ToolDataModel toolDataModel = currentViewToolList[index];
				_toolNameView.UpdateToolName(toolDataModel.MasterMysekaiTool);
			});
			_toolScrollView._onClickToolIcon = (int index) =>
			{
				global::System.Action<global::Sekai.Mysekai.ToolDataModel> action = OnClickToolIcon;
				_currentSelectedIndex = index;
				action?.Invoke(_currentViewToolList[index]);
				ToolDataModel toolDataModel = _currentViewToolList[_currentSelectedIndex];
				_toolNameView.UpdateToolName(toolDataModel.MasterMysekaiTool, isHide: true);
			};
			_prevToolButton.RemoveAllAndAddListener(PrevTool);
			_nextToolButton.RemoveAllAndAddListener(NextTool);
		}

		public void UpdateToolName(global::Sekai.ApiData.MasterMysekaiTool masterTool, bool isFadeHide)
		{
			_toolNameView.UpdateToolName(masterTool, isFadeHide);
		}

		public void Show(global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> items, int selectToolIndex)
		{
			_currentViewToolList = items;
			_toolScrollView.UpdateData(items);
			_toolScrollView.SelectCellInternal(selectToolIndex, 0f);
			gameObject.SetActive(value: true);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> currentViewToolList = _currentViewToolList;
			IsOpenToolSelector = true;
			ToolDataModel toolDataModel = currentViewToolList[selectToolIndex];
			_toolNameView.ShowAnimation();
			_toolNameView.UpdateToolName(toolDataModel.MasterMysekaiTool);
		}

		private void PrevTool()
		{
			ToolScrollView toolScrollView = _toolScrollView;
			int currentSelectedIndex = _currentSelectedIndex;
			toolScrollView.TryScrollTo((currentSelectedIndex + -1) & ~((int)((uint)(currentSelectedIndex + -1) >> 31 << 31) >> 31), 0.35f);
		}

		private void NextTool()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ToolDataModel> currentViewToolList = _currentViewToolList;
			ToolScrollView toolScrollView = _toolScrollView;
			int count = currentViewToolList.Count;
			int currentSelectedIndex = _currentSelectedIndex;
			toolScrollView.TryScrollTo((count + -1 >= currentSelectedIndex + 1) ? (currentSelectedIndex + 1) : (count + -1), 0.35f);
		}

		public void Hide()
		{
			IsOpenToolSelector = false;
			gameObject.SetActive(value: false);
		}

		public void Dispose()
		{
			ToolScrollView toolScrollView = _toolScrollView;
			toolScrollView.SetSelectionChanged(null);
			toolScrollView._onClickToolIcon = null;
			OnClickCoverAction = null;
			OnClickToolIcon = null;
		}
	}
}
