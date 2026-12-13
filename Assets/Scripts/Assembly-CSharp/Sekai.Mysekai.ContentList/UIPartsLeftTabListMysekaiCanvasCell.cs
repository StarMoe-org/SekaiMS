using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai.ContentList
{
	public class UIPartsLeftTabListMysekaiCanvasCell : global::Sekai.UI.UIPartsLeftTabListCellBase
	{
		private const string MYSEKAI_CANVAS_ALL_ICON_NAME = "txt_category_all";

		private const int MYSEKAI_CANVAS_ALL_ID = 1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _icon;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UITextureLoader _textureLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _deselectedBack;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedBack;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _btn;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _childTabArrow;

		private bool _isAllIcon;

		private global::System.Action<global::Sekai.AssetManager.BundleElement> _onLoadSuccessEvent;

		protected override void SetSelected(bool isSelect)
		{
			_deselectedBack.SetActive(!isSelect);
			_selectedBack.SetActive(isSelect);
			_childTabArrow.transform.localRotation = global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
			{
				z = ((!isSelect) ? ((float)3.141592653589793) : 0f)
			} * 57.29578f);
			if (_isAllIcon)
			{
				global::Sekai.UI.CustomRawImage icon = _icon;
				float a;
				float b2;
				float g2;
				float r2;
				if (isSelect)
				{
					global::UnityEngine.Color color = global::Sekai.PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_dbl);
					float r = color.r;
					float g = color.g;
					float b = color.b;
					a = color.a;
					b2 = b;
					g2 = g;
					r2 = r;
				}
				else
				{
					r2 = 1f;
					g2 = 1f;
					b2 = 1f;
					a = 1f;
				}
				icon.color = new global::UnityEngine.Color
				{
					r = r2,
					g = g2,
					b = b2,
					a = a
				};
			}
		}

		protected override void SetView()
		{
			_btn.RemoveAllAndAddListener(() =>
			{
				SetSelected(isSelect: false);
			});
			global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = base.viewData;
			if (viewData != null && viewData is ContentTabViewData)
			{
				Refresh(viewData as ContentTabViewData);
			}
		}

		private void Refresh(ContentTabViewData data)
		{
			_icon.gameObject.SetActive(value: false);
			string assetbundleName = data.assetbundleName;
			bool flag = (_isAllIcon = data.ids.Any((int id) => id == 1));
			string mysekaiCategoryIconName = global::Sekai.AssetBundleNames.GetMysekaiCategoryIconName((!flag) ? assetbundleName : "txt_category_all");
			_textureLoader.Load(mysekaiCategoryIconName, (!flag) ? assetbundleName : "txt_category_all", (global::Sekai.AssetManager.BundleElement _) =>
			{
				_icon.gameObject.SetActive(value: true);
				_icon.SetNativeSize();
			});
			SetSelected(data.IsSelected);
			_childTabArrow.SetActive(data.HasSubData);
			global::UnityEngine.Transform transform = _childTabArrow.transform;
			bool isSelected = data.IsSelected;
			transform.localRotation = global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
			{
				z = (isSelected ? 0f : ((float)3.141592653589793))
			} * 57.29578f);
		}
	}
}
