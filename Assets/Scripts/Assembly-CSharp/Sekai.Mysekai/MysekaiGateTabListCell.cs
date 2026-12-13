using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai
{
	public class MysekaiGateTabListCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public bool IsSelected;

			public global::System.Action<global::Sekai.Mysekai.MysekaiGateViewType> OnSelect;

			public MysekaiGateViewType ViewType { get; }

			public string Name { get; }

			public ViewData(MysekaiGateViewType viewType, string name)
			{
				Name = name;
				ViewType = viewType;
			}

			public void InvokeOnSelect()
			{
				OnSelect?.Invoke(ViewType);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _offImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _onImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect _nameTextTapEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _iconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect _iconImageTapEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] _iconSprites;

		public void Setup(ViewData viewData)
		{
			_offImage.SetActive(!viewData.IsSelected);
			_onImage.SetActive(viewData.IsSelected);
			_nameText.SetText(viewData.Name);
			global::UnityEngine.Color color = global::Sekai.PaletteUtility.GetColor(viewData.IsSelected ? global::uPalette.Generated.ColorEntry.base_gn : global::uPalette.Generated.ColorEntry.base_wh);
			_nameText.color = color;
			global::UnityEngine.Sprite[] iconSprites = _iconSprites;
			MysekaiGateViewType viewType = viewData.ViewType;
			int num = iconSprites.Length;
			_iconImage.sprite = iconSprites[(int)viewType];
			bool isSelected = viewData.IsSelected;
			_iconImage.color = global::Sekai.PaletteUtility.GetColor((global::uPalette.Generated.ColorEntry)((((!isSelected) ? 1 : 0) & 1) << 1));
			SetupTapEffect(viewData.IsSelected);
			_button.RemoveAllAndAddListener(viewData.InvokeOnSelect);
		}

		private void SetupTapEffect(bool isSelected)
		{
			global::UnityEngine.Color color = global::Sekai.PaletteUtility.GetColor(isSelected ? global::uPalette.Generated.ColorEntry.base_gn : global::uPalette.Generated.ColorEntry.base_wh);
			global::UnityEngine.Color color2 = global::Sekai.PaletteUtility.GetColor((!isSelected) ? global::uPalette.Generated.ColorEntry.base_gn : global::uPalette.Generated.ColorEntry.base_wh);
			_nameTextTapEffect.SetDefaultColor(color);
			_nameTextTapEffect.SetEffectColor(color2);
			global::UnityEngine.Color color3 = global::Sekai.PaletteUtility.GetColor((!isSelected) ? global::uPalette.Generated.ColorEntry.base_wh : global::uPalette.Generated.ColorEntry.base_dbl);
			_iconImageTapEffect.SetDefaultColor(color3);
			_iconImageTapEffect.SetEffectColor(global::Sekai.PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.tap_gn_1));
		}
	}
}
