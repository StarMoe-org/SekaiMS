using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertRandomBlueprintSelectCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _fadeCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _fixtureGroupNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _fixtureCountInGroupText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedImage;

		private MysekaiConvertRandomBlueprintSelectCellData _cellData;

		public void Setup(MysekaiConvertRandomBlueprintSelectCellData cellData)
		{
			_cellData = cellData;
			int choiceId = cellData.ChoiceId;
			_thumbnailLoader.Load("mysekai/ui/mysekai_convert_furniture", $"blueprint_randombox_{choiceId}");
			_fixtureGroupNameText.SetText(cellData.FixtureGroupName);
			_fixtureCountInGroupText.SetText("TODO");
			SetupSelected();
			_selectedButton.RemoveAllAndAddListener(OnSelected);
		}

		public void Refresh()
		{
			SetupSelected();
		}

		private void SetupSelected()
		{
			MysekaiConvertRandomBlueprintSelectCellData cellData = _cellData;
			_selectedImage.SetActive(cellData.IsSelected);
		}

		private void OnSelected()
		{
			_cellData.InvokeOnSelected();
		}
	}
}
