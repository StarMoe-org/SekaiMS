using System;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiRecordRandomBoxCategoryCell : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		public enum SizeType
		{
			Small,
			Large
		}

		private const float LAYOUT_ELEMENT_SMALL_SIZE = 72f;

		private const float LAYOUT_ELEMENT_LARGE_SIZE = 112f;

		private const float TEXT_SMALL_SIZE = 18f;

		private const float TEXT_LARGE_SIZE = 28f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _iconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _text;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement _layoutElement;

		public void Setup(global::Sekai.ApiData.MasterMysekaiMusicRecordCategory masterMysekaiMusicRecordCategory, SizeType sizeType)
		{
			global::Sekai.UI.CustomImage iconImage = _iconImage;
			if (masterMysekaiMusicRecordCategory.UnitType != global::Sekai.UnitType.none)
			{
				iconImage.enabled = true;
				string imageRuleName = global::Sekai.UnitUtility.GetImageRuleName(masterMysekaiMusicRecordCategory.UnitType);
				_iconImage.SpriteName = "icon_tab_unit_" + imageRuleName + "_off";
				_text.enabled = false;
			}
			else
			{
				iconImage.enabled = false;
				_text.enabled = true;
				_text.SetText(masterMysekaiMusicRecordCategory.name);
			}
			global::Sekai.UI.CustomTextMesh text;
			float fontSize;
			switch (sizeType)
			{
			default:
				return;
			case SizeType.Small:
				_layoutElement.preferredWidth = 72f;
				_layoutElement.preferredHeight = 72f;
				text = _text;
				fontSize = 18f;
				break;
			case SizeType.Large:
				_layoutElement.preferredWidth = 112f;
				_layoutElement.preferredHeight = 112f;
				text = _text;
				fontSize = 28f;
				break;
			}
			text.FontSize = fontSize;
		}

		public void Dispose()
		{
			_iconImage.sprite = null;
			_text.SetText(string.Empty);
		}
	}
}
