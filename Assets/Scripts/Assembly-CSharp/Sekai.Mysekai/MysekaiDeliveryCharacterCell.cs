using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiDeliveryCharacterCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public int MaterialId { get; set; }

			public int Quantity { get; set; }

			public bool Selected { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _cellButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedImage;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UITextureLoader _textureLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _materialCount;

		internal ViewData _viewData;

		public int MaterialId => _viewData.MaterialId;

		public void Setup(ViewData viewData, int cellIndex, global::System.Action<int> onClick)
		{
			_viewData = viewData;
			_cellButton.RemoveAllAndAddListener(() =>
			{
				onClick?.Invoke(cellIndex);
			});
			_textureLoader.Load(global::Sekai.AssetBundleNames.GetMaterialThumbnailName(), $"material{viewData.MaterialId}");
			SetMaterialCount(viewData.Quantity);
		}

		public void Dispose()
		{
			_cellButton.RemoveAllListeners();
			_textureLoader.Unload();
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}

		public void SetEnabled(bool isEnabled)
		{
			_cellButton.enabled = isEnabled;
		}

		public void SetSelected(bool isSelected)
		{
			_selectedImage.gameObject.SetActive(isSelected);
		}

		public void SetMaterialCount(int quantity)
		{
			_viewData.Quantity = quantity;
			_materialCount.text = global::Sekai.WordingManager.GetFormat("WORD_MULTIPLY_FORMAT", quantity);
			global::Sekai.UI.CustomTextMesh materialCount = _materialCount;
			if (quantity > 0)
			{
				materialCount.color = global::Sekai.ColorUtility.FONT_COLOR_BLACK;
			}
			else
			{
				materialCount.color = global::Sekai.ColorUtility.FONT_COLOR_PINK2;
			}
		}
	}
}
