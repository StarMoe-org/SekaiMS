using CP.Extensions;
using FancyScrollView;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectTabListCell : global::FancyScrollView.FancyScrollRectCell<global::Sekai.Mysekai.MysekaiBGMSelectTabListCellData>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _titleText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _iconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		private MysekaiBGMSelectTabListCellData _cellData;

		private global::UnityEngine.UI.Graphic ContentGraphic
		{
			get
			{
				if (_cellData.TitleText.IsNullOrEmpty())
				{
					if (_cellData.IconSpriteName.IsNullOrEmpty())
					{
						return null;
					}
					return _iconImage;
				}
				return _titleText;
			}
		}

		public override void UpdateContent(MysekaiBGMSelectTabListCellData cellData)
		{
			_cellData = cellData;
			SetupTitleText();
			SetupIconImage();
			global::UnityEngine.UI.Graphic contentGraphic = ContentGraphic;
			bool isSelected = cellData.IsSelected;
			global::UnityEngine.Color fONT_COLOR_WHITE = global::Sekai.ColorUtility.FONT_COLOR_WHITE;
			global::UnityEngine.Color cOLOR_BASE_GN = global::Sekai.ColorUtility.COLOR_BASE_GN;
			contentGraphic.color = (isSelected ? cOLOR_BASE_GN : fONT_COLOR_WHITE);
			_selectedButton.RemoveAllAndAddListener(cellData.OnSelected);
		}

		private void SetupTitleText()
		{
			bool flag = _cellData.TitleText.IsNullOrEmpty();
			global::Sekai.UI.CustomTextMesh titleText = _titleText;
			bool active;
			if (flag)
			{
				active = false;
			}
			else
			{
				titleText.SetText(_cellData.TitleText);
				titleText = _titleText;
				active = true;
			}
			titleText.SetActive(active);
		}

		private void SetupIconImage()
		{
			bool flag = _cellData.IconSpriteName.IsNullOrEmpty();
			global::Sekai.UI.CustomImage iconImage = _iconImage;
			bool active;
			if (flag)
			{
				active = false;
			}
			else
			{
				iconImage.SpriteName = _cellData.IconSpriteName;
				iconImage = _iconImage;
				active = true;
			}
			iconImage.SetActive(active);
		}
	}
}
