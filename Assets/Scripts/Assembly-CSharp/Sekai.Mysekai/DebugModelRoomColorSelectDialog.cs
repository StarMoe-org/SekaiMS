using System;
using System.Collections.Generic;
using Sekai.FancyScrollView.ColorSelector;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DebugModelRoomColorSelectDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FancyScrollView.ColorSelector.ColorSelector _colorSelector;

		private int _selectedColorIndex;

		private global::System.Action<int> _onClickOK;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureColorData> _colorDatas = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureColorData>();

		public void Setup(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureColorData> colorDatas, global::System.Action<int> onClickOK)
		{
			_onClickOK = onClickOK;
			_colorDatas = colorDatas;
			_colorSelector.UpdateData(colorDatas);
			_colorSelector.SetOnSelectionChanged(SelectCell);
			_colorSelector.SelectCell(0);
		}

		private void SelectCell(int index)
		{
			if (_selectedColorIndex != index)
			{
				_selectedColorIndex = index;
			}
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			_onClickOK?.Invoke(_colorDatas[_selectedColorIndex].ColorTextureId);
		}

		protected override void OnCloseExternal()
		{
			_onClickOK = null;
			Close();
		}
	}
}
