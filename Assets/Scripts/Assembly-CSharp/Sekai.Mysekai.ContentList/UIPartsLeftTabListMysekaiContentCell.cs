using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai.ContentList
{
	public class UIPartsLeftTabListMysekaiContentCell : global::Sekai.UI.UIPartsLeftTabListCellBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _icon;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UITextureLoader textureLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage deselectedBack;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage selectedBack;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton __resekai_button_91361;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] subTabArrowObjects;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _lockedObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon _lockedBalloon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _missionIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect _iconTapEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect _nameTextTapEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.MultiButtonTapEffect _tapEffects;

		private global::System.Action<global::Sekai.AssetManager.BundleElement> onLoadSuccessEvent;

		protected override void SetSelected(bool isSelect)
		{
			global::UnityEngine.Color color = global::Sekai.PaletteUtility.GetColor((!isSelect) ? global::uPalette.Generated.ColorEntry.base_wh : global::uPalette.Generated.ColorEntry.base_dbl);
			_icon.color = color;
			global::UnityEngine.Color color2 = global::Sekai.PaletteUtility.GetColor(isSelect ? global::uPalette.Generated.ColorEntry.base_gn : global::uPalette.Generated.ColorEntry.base_wh);
			nameText.color = color2;
			deselectedBack.SetActive(!isSelect);
			selectedBack.SetActive(isSelect);
			RefreshTapEffect(isSelect);
		}

		private void RefreshTapEffect(bool isSelect)
		{
			if (!global::CP.GameObjectUtility.IsNull(_tapEffects))
			{
				_tapEffects.ResetInteraction();
			}
			if (!global::CP.GameObjectUtility.IsNull(_iconTapEffect))
			{
				global::Sekai.UI.GraphicButtonTapEffect iconTapEffect = _iconTapEffect;
				global::UnityEngine.Color cOLOR_BASE_DBL = global::Sekai.ColorUtility.COLOR_BASE_DBL;
				global::UnityEngine.Color cOLOR_BASE_WH = global::Sekai.ColorUtility.COLOR_BASE_WH;
				iconTapEffect.SetDefaultColor((!isSelect) ? cOLOR_BASE_WH : cOLOR_BASE_DBL);
				_iconTapEffect.SetEffectColor(global::Sekai.ColorUtility.COLOR_BASE_GN);
			}
			if (!global::CP.GameObjectUtility.IsNull(_nameTextTapEffect))
			{
				global::Sekai.UI.GraphicButtonTapEffect nameTextTapEffect = _nameTextTapEffect;
				global::UnityEngine.Color cOLOR_BASE_GN = global::Sekai.ColorUtility.COLOR_BASE_GN;
				global::UnityEngine.Color cOLOR_BASE_WH2 = global::Sekai.ColorUtility.COLOR_BASE_WH;
				nameTextTapEffect.SetDefaultColor((!isSelect) ? cOLOR_BASE_WH2 : cOLOR_BASE_GN);
				global::Sekai.UI.GraphicButtonTapEffect nameTextTapEffect2 = _nameTextTapEffect;
				global::UnityEngine.Color cOLOR_TAP_GN_ = global::Sekai.ColorUtility.COLOR_TAP_GN_2;
				global::UnityEngine.Color cOLOR_TAP_GN_2 = global::Sekai.ColorUtility.COLOR_TAP_GN_1;
				nameTextTapEffect2.SetEffectColor((!isSelect) ? cOLOR_TAP_GN_2 : cOLOR_TAP_GN_);
			}
		}

		protected override void SetView()
		{
			__resekai_button_91361.RemoveAllAndAddListener(() =>
			{
				SetSelected(isSelect: false);
			});
			_lockedBalloon.Initialize();
			global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = base.viewData;
			if (viewData != null && viewData is ContentTabViewData)
			{
				ContentTabViewData data = viewData as ContentTabViewData;
				SetSubTabObject();
				Refresh(data);
			}
		}

		public void Refresh(ContentTabViewData data)
		{
			_icon.gameObject.SetActive(value: false);
			string mysekaiCategoryIconName = global::Sekai.AssetBundleNames.GetMysekaiCategoryIconName(data.assetbundleName);
			textureLoader.Load(mysekaiCategoryIconName, data.assetbundleName, (global::Sekai.AssetManager.BundleElement _) =>
			{
				_icon.gameObject.SetActive(value: true);
			});
			SetSelected(data.IsSelected);
			RefreshNameText(data);
			_missionIcon.SetActive(data.isMission);
			global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = base.viewData;
			_lockedObject.SetActive(viewData.IsLocked);
		}

		protected override void SetSubTabObject()
		{
			bool hasSubData = base.viewData.HasSubData;
			global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = base.viewData;
			SetSubTabObject(hasSubData, viewData.IsSelected, viewData.IsDisplayingSubTab);
		}

		private void SetSubTabObject(bool hasSubData, bool isSelected, bool isDisplayingSubTab)
		{
			global::UnityEngine.GameObject[] array = subTabArrowObjects;
			if (hasSubData)
			{
				global::UnityEngine.GameObject gameObject = array[0];
				if (gameObject is null)
				{
					throw new global::System.NullReferenceException();
				}
				gameObject.SetActive(!isSelected || !isDisplayingSubTab);
				subTabArrowObjects[1].SetActive(isSelected && isDisplayingSubTab);
			}
			else
			{
				if (array.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].SetActive(value: false);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
		}

		private void RefreshNameText(ContentTabViewData data)
		{
			nameText.SetText(data.name);
			nameText.color = GetNameTextColor();
		}

		private global::UnityEngine.Color GetNameTextColor()
		{
			global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = base.viewData;
			float r;
			float g;
			float b;
			float a;
			if (viewData.IsLocked)
			{
				r = global::Sekai.ColorUtility.COLOR_BASE_DBL.r;
				g = global::Sekai.ColorUtility.COLOR_BASE_DBL.g;
				b = global::Sekai.ColorUtility.COLOR_BASE_DBL.b;
				a = global::Sekai.ColorUtility.COLOR_BASE_DBL.a;
			}
			else if (viewData.IsSelected)
			{
				r = global::Sekai.ColorUtility.COLOR_BASE_GN.r;
				g = global::Sekai.ColorUtility.COLOR_BASE_GN.g;
				b = global::Sekai.ColorUtility.COLOR_BASE_GN.b;
				a = global::Sekai.ColorUtility.COLOR_BASE_GN.a;
			}
			else
			{
				r = global::Sekai.ColorUtility.COLOR_BASE_WH.r;
				g = global::Sekai.ColorUtility.COLOR_BASE_WH.g;
				b = global::Sekai.ColorUtility.COLOR_BASE_WH.b;
				a = global::Sekai.ColorUtility.COLOR_BASE_WH.a;
			}
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}

		protected override void OnClick()
		{
			if (viewData.IsLocked)
			{
				ShowsLockedBalloon();
			}
			else
			{
				base.OnClick();
			}
		}

		private void ShowsLockedBalloon()
		{
			if (!(_lockedBalloon == null))
			{
				global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = base.viewData;
				bool isLocked = viewData.IsLocked;
				global::Sekai.UI.UIPartsCommonBalloon lockedBalloon = _lockedBalloon;
				if (isLocked)
				{
					lockedBalloon.Setup(viewData.LockBalloonText);
				}
				else
				{
					lockedBalloon.Hide();
				}
			}
		}
	}
}
