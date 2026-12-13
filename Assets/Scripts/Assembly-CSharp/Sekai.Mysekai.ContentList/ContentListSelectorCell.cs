using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai.ContentList
{
	public sealed class ContentListSelectorCell : global::Sekai.UIPartsSelectorCell
	{
		public class ContentListSelectorCellViewData : global::Sekai.UIPartsSelectorCell.ViewData
		{
			internal global::Sekai.Mysekai.ContentListSelectorCellSettingData _settingData;

			public global::UnityEngine.Sprite Sprite => _settingData.Sprite;

			public global::UnityEngine.Sprite DisableSprite => _settingData.DisableSprite;

			public global::UnityEngine.Color SelectColor => _settingData.SelectColor;

			public global::UnityEngine.Color UnselectColor => _settingData.UnselectColor;

			public ContentListSelectorCellViewData(int index, global::Sekai.Mysekai.ContentListSelectorCellSettingData settingData)
				: base(index)
			{
				_settingData = settingData;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color disabledTextColor;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color enableTextColor;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _iconImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _missionIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ContentSizeFitter _contentSizeFitter;

		private global::UnityEngine.Vector2? _missionIconDefaultAnchoredPosition;

		public override void SetSelected(bool isSelected)
		{
			base.SetSelected(isSelected);
			global::Sekai.UIPartsSelectorCell.ViewData viewData = _viewData;
			global::Sekai.UI.CustomImage iconImage;
			bool active;
			if (viewData != null)
			{
				if (!(viewData is ContentListSelectorCellViewData))
				{
					iconImage = _iconImage;
					active = false;
				}
				else
				{
					ContentListSelectorCellViewData contentListSelectorCellViewData = viewData as ContentListSelectorCellViewData;
					global::Sekai.UI.CustomImage iconImage2 = _iconImage;
					global::Sekai.Mysekai.ContentListSelectorCellSettingData settingData = contentListSelectorCellViewData._settingData;
					iconImage2.sprite = ((!isSelected) ? settingData.DisableSprite : settingData.Sprite);
					global::Sekai.UI.CustomImage iconImage3 = _iconImage;
					global::Sekai.Mysekai.ContentListSelectorCellSettingData settingData2 = contentListSelectorCellViewData._settingData;
					float a;
					float b;
					float g;
					float r;
					if (isSelected)
					{
						a = settingData2.SelectColor.a;
						b = settingData2.SelectColor.b;
						g = settingData2.SelectColor.g;
						r = settingData2.SelectColor.r;
					}
					else
					{
						a = settingData2.UnselectColor.a;
						b = settingData2.UnselectColor.b;
						g = settingData2.UnselectColor.g;
						r = settingData2.UnselectColor.r;
					}
					iconImage3.color = new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					};
					iconImage = _iconImage;
					active = iconImage.sprite != null;
				}
			}
			else
			{
				iconImage = _iconImage;
				active = false;
			}
			iconImage.SetActive(active);
		}

		public void SetMission(bool isMission)
		{
			_missionIcon.gameObject.SetActive(isMission);
		}

		public void SetHorizontalFitUnconstrained()
		{
			if (!(_contentSizeFitter == null))
			{
				_contentSizeFitter.horizontalFit = global::UnityEngine.UI.ContentSizeFitter.FitMode.Unconstrained;
			}
		}

		public void SetMissionIconScale(float scale)
		{
			if (!(_missionIcon == null))
			{
				_missionIcon.transform.localScale = new global::UnityEngine.Vector3
				{
					x = scale,
					y = scale,
					z = 1f
				};
			}
		}

		public void SetMissionIconPositionOffset(global::UnityEngine.Vector2 offset)
		{
			if (_missionIcon == null)
			{
				return;
			}
			global::UnityEngine.Transform transform = _missionIcon.transform;
			if (transform is not null && transform is global::UnityEngine.RectTransform rectTransform)
			{
				if (!((global::UnityEngine.Vector2?)_missionIconDefaultAnchoredPosition).HasValue)
				{
					global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
					global::UnityEngine.Vector2? vector = null;
					_missionIconDefaultAnchoredPosition = anchoredPosition;
				}
				global::UnityEngine.Vector2 value = _missionIconDefaultAnchoredPosition.Value;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = offset.x + value.x,
					y = offset.y + value.y
				};
			}
		}

		protected override global::UnityEngine.Color GetTextColor(bool isSelected)
		{
			float r;
			float g;
			float b;
			float a;
			if (isSelected)
			{
				r = enableTextColor.r;
				g = enableTextColor.g;
				b = enableTextColor.b;
				a = enableTextColor.a;
			}
			else
			{
				r = disabledTextColor.r;
				g = disabledTextColor.g;
				b = disabledTextColor.b;
				a = disabledTextColor.a;
			}
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}
	}
}
