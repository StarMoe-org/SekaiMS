using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertRandomRecordSelectCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _fadeCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UnitLogoLoader _unitLogoLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _recordCategoryNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _recordCountInCategoryText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedImage;

		private MysekaiConvertRandomRecordSelectCellData _cellData;

		public void Setup(MysekaiConvertRandomRecordSelectCellData cellData)
		{
			_cellData = cellData;
			int categoryId = cellData.CategoryId;
			_thumbnailLoader.Load("mysekai/ui/mysekai_convert_furniture", $"record_randombox_{categoryId}");
			global::Sekai.UnitType unitType = cellData.UnitType;
			if (unitType != global::Sekai.UnitType.any && unitType != global::Sekai.UnitType.none)
			{
				_unitLogoLoader.Load(unitType);
				_unitLogoLoader.Show();
				_recordCategoryNameText.Hide();
			}
			else
			{
				_recordCategoryNameText.SetText(cellData.CategoryName);
				_recordCategoryNameText.Show();
				_unitLogoLoader.Hide();
			}
			_recordCountInCategoryText.SetText("TODO");
			SetupSelected();
			_selectedButton.RemoveAllAndAddListener(OnSelected);
		}

		public void Refresh()
		{
			SetupSelected();
		}

		private void SetupSelected()
		{
			MysekaiConvertRandomRecordSelectCellData cellData = _cellData;
			_selectedImage.SetActive(cellData.IsSelected);
		}

		private void OnSelected()
		{
			_cellData.InvokeOnSelected();
		}
	}
}
