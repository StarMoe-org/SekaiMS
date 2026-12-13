using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SecretShopListTabCell : global::Sekai.UIPartsTabListCellBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _baseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedBaseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _iconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _text;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.MultiButtonTapEffect _tapEffects;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect _iconTapEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect _nameTextTapEffect;

		public override void Setup(global::Sekai.UIPartsTabListCellBase.ViewData data, global::System.Action<global::Sekai.UIPartsTabListCellBase.ViewData> onSelect)
		{
			base.Setup(data, onSelect);
			SecretShopListTabCellViewData secretShopListTabCellViewData = data as SecretShopListTabCellViewData;
			_text.text = secretShopListTabCellViewData.Text;
			string fileName = "icon_secretshop_tab_" + secretShopListTabCellViewData.TabType.ToString().ToLowerInvariant();
			string mysekaiCategoryIconName = global::Sekai.AssetBundleNames.GetMysekaiCategoryIconName(fileName);
			_iconLoader.Load(mysekaiCategoryIconName, fileName, (global::Sekai.AssetManager.BundleElement _) =>
			{
				_iconLoader.gameObject.SetActive(value: true);
			});
		}

		public override void ChangeSelectDisplay()
		{
			RefreshTapEffect(isSelect: true);
			_baseImage.gameObject.SetActive(value: false);
			_selectedBaseImage.gameObject.SetActive(value: true);
		}

		public override void ChangeNotSelectedDisplay()
		{
			RefreshTapEffect(isSelect: false);
			_baseImage.gameObject.SetActive(value: true);
			_selectedBaseImage.gameObject.SetActive(value: false);
		}

		private void RefreshTapEffect(bool isSelect)
		{
			_tapEffects.ResetInteraction();
			global::Sekai.UI.GraphicButtonTapEffect iconTapEffect = _iconTapEffect;
			global::UnityEngine.Color cOLOR_BASE_DBL = global::Sekai.ColorUtility.COLOR_BASE_DBL;
			global::UnityEngine.Color cOLOR_BASE_WH = global::Sekai.ColorUtility.COLOR_BASE_WH;
			iconTapEffect.SetDefaultColor((!isSelect) ? cOLOR_BASE_WH : cOLOR_BASE_DBL);
			_iconTapEffect.SetEffectColor(global::Sekai.ColorUtility.COLOR_BASE_GN);
			global::Sekai.UI.GraphicButtonTapEffect nameTextTapEffect = _nameTextTapEffect;
			global::UnityEngine.Color cOLOR_BASE_GN = global::Sekai.ColorUtility.COLOR_BASE_GN;
			global::UnityEngine.Color cOLOR_BASE_WH2 = global::Sekai.ColorUtility.COLOR_BASE_WH;
			nameTextTapEffect.SetDefaultColor((!isSelect) ? cOLOR_BASE_WH2 : cOLOR_BASE_GN);
			global::Sekai.UI.GraphicButtonTapEffect nameTextTapEffect2 = _nameTextTapEffect;
			global::UnityEngine.Color cOLOR_TAP_GN_ = global::Sekai.ColorUtility.COLOR_TAP_GN_2;
			global::UnityEngine.Color cOLOR_TAP_GN_2 = global::Sekai.ColorUtility.COLOR_TAP_GN_1;
			nameTextTapEffect2.SetEffectColor((!isSelect) ? cOLOR_TAP_GN_2 : cOLOR_TAP_GN_);
		}

		private void OnDestroy()
		{
			_iconLoader?.Unload();
		}
	}
}
