using System;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFixtureItemSelectTab : global::Sekai.UI.UIPartsLeftTabListCellBase
	{
		public sealed class ConvertFixtureItemSelectTabViewData : global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData
		{
			public readonly string TabName;

			public readonly string IconAssetBundleFileName;

			public readonly int Seq;

			public ConvertFixtureItemSelectTabViewData(global::Sekai.ApiData.MasterMysekaiConvertItemTab masterMysekaiConvertItemTab)
				: base(masterMysekaiConvertItemTab.id)
			{
				TabName = masterMysekaiConvertItemTab.name;
				IconAssetBundleFileName = masterMysekaiConvertItemTab.assetbundleName;
				Seq = masterMysekaiConvertItemTab.seq;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _iconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _unselectedBaseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedBaseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect _iconTapEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect _nameTextTapEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.MultiButtonTapEffect _tapEffects;

		protected override void SetView()
		{
			Refresh();
		}

		private void Refresh()
		{
			RefreshBaseImage();
			RefreshIcon();
			RefreshName();
			RefreshTapEffect();
		}

		private void RefreshBaseImage()
		{
			global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = base.viewData;
			_unselectedBaseImage.enabled = !viewData.IsSelected;
			global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData2 = base.viewData;
			_selectedBaseImage.enabled = viewData2.IsSelected;
		}

		private void RefreshIcon()
		{
			try
			{
				global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = base.viewData;
				if (!(viewData is ConvertFixtureItemSelectTabViewData))
				{
					throw new global::System.NullReferenceException();
				}
				string iconAssetBundleFileName = ((ConvertFixtureItemSelectTabViewData)viewData).IconAssetBundleFileName;
				string mysekaiCategoryIconName = global::Sekai.AssetBundleNames.GetMysekaiCategoryIconName(iconAssetBundleFileName);
				_iconLoader.Load(mysekaiCategoryIconName, iconAssetBundleFileName);
				global::Sekai.UI.UITextureLoader iconLoader = _iconLoader;
				global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData2 = base.viewData;
				global::UnityEngine.UI.Graphic targetGraphic = iconLoader.TargetGraphic;
				float r;
				float g;
				float b;
				float a;
				if (viewData2.IsSelected)
				{
					r = global::Sekai.ColorUtility.COLOR_BASE_DBL.r;
					g = global::Sekai.ColorUtility.COLOR_BASE_DBL.g;
					b = global::Sekai.ColorUtility.COLOR_BASE_DBL.b;
					a = global::Sekai.ColorUtility.COLOR_BASE_DBL.a;
				}
				else
				{
					r = global::Sekai.ColorUtility.COLOR_BASE_WH.r;
					g = global::Sekai.ColorUtility.COLOR_BASE_WH.g;
					b = global::Sekai.ColorUtility.COLOR_BASE_WH.b;
					a = global::Sekai.ColorUtility.COLOR_BASE_WH.a;
				}
				targetGraphic.color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
				_iconLoader.TargetGraphic.enabled = true;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				_iconLoader.TargetGraphic.enabled = false;
			}
		}

		private void RefreshName()
		{
			try
			{
				global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = base.viewData;
				if (!(viewData is ConvertFixtureItemSelectTabViewData))
				{
					throw new global::System.NullReferenceException();
				}
				global::Sekai.UI.CustomTextMesh nameText = _nameText;
				if (nameText is null)
				{
					throw new global::System.NullReferenceException();
				}
				nameText.SetText(((ConvertFixtureItemSelectTabViewData)viewData).TabName);
				global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData2 = base.viewData;
				global::Sekai.UI.CustomTextMesh nameText2 = _nameText;
				float r;
				float g;
				float b;
				float a;
				if (viewData2.IsSelected)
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
				nameText2.color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
				_nameText.SetActive(value: true);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				_nameText.SetActive(value: false);
			}
		}

		private void RefreshTapEffect()
		{
			if (!global::CP.GameObjectUtility.IsNull(_tapEffects))
			{
				_tapEffects.ResetInteraction();
			}
			if (!global::CP.GameObjectUtility.IsNull(_iconTapEffect))
			{
				global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = base.viewData;
				global::Sekai.UI.GraphicButtonTapEffect iconTapEffect = _iconTapEffect;
				bool isSelected = viewData.IsSelected;
				global::UnityEngine.Color cOLOR_BASE_WH = global::Sekai.ColorUtility.COLOR_BASE_WH;
				global::UnityEngine.Color cOLOR_BASE_DBL = global::Sekai.ColorUtility.COLOR_BASE_DBL;
				iconTapEffect.SetDefaultColor(isSelected ? cOLOR_BASE_DBL : cOLOR_BASE_WH);
				_iconTapEffect.SetEffectColor(global::Sekai.ColorUtility.COLOR_BASE_GN);
			}
			if (!global::CP.GameObjectUtility.IsNull(_nameTextTapEffect))
			{
				global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData2 = base.viewData;
				global::Sekai.UI.GraphicButtonTapEffect nameTextTapEffect = _nameTextTapEffect;
				bool isSelected2 = viewData2.IsSelected;
				global::UnityEngine.Color cOLOR_BASE_WH2 = global::Sekai.ColorUtility.COLOR_BASE_WH;
				global::UnityEngine.Color cOLOR_BASE_GN = global::Sekai.ColorUtility.COLOR_BASE_GN;
				nameTextTapEffect.SetDefaultColor(isSelected2 ? cOLOR_BASE_GN : cOLOR_BASE_WH2);
				global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData3 = base.viewData;
				global::Sekai.UI.GraphicButtonTapEffect nameTextTapEffect2 = _nameTextTapEffect;
				bool isSelected3 = viewData3.IsSelected;
				global::UnityEngine.Color cOLOR_TAP_GN_ = global::Sekai.ColorUtility.COLOR_TAP_GN_1;
				global::UnityEngine.Color cOLOR_TAP_GN_2 = global::Sekai.ColorUtility.COLOR_TAP_GN_2;
				nameTextTapEffect2.SetEffectColor(isSelected3 ? cOLOR_TAP_GN_2 : cOLOR_TAP_GN_);
			}
		}
	}
}
