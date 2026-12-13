using System;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.FancyScrollView.ColorSelector;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBlueprintPreview : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _previewObject;

		[global::UnityEngine.SerializeField]
		private MysekaiBlueprint3DPreview _blueprint3DPreview;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _colorSelectorObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FancyScrollView.ColorSelector.ColorSelector _colorSelector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private SystemFixtureIcon _systemFixtureIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _infoButton;

		private global::Sekai.ApiData.MasterMysekaiBlueprint _selectedBlueprint;

		private FixtureController fixtureController;

		private int selectedColorIndex;

		private FixtureColorData[] fixtureColors;

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint)
		{
			_selectedBlueprint = masterMysekaiBlueprint;
			_colorSelectorObject.SetActive(value: false);
			_systemFixtureIcon.SetActive(value: false);
			await _blueprint3DPreview.SetupAsync(masterMysekaiBlueprint, 1);
			_previewObject.SetActive(value: true);
			switch (masterMysekaiBlueprint.MysekaiCraftType)
			{
			case global::Sekai.MysekaiCraftType.mysekai_tool:
				SetTool();
				break;
			case global::Sekai.MysekaiCraftType.mysekai_fixture:
			case global::Sekai.MysekaiCraftType.mysekai_canvas:
				SetFixture();
				break;
			}
		}

		public void SetupEmpty()
		{
			_previewObject.SetActive(value: false);
			_colorSelectorObject.SetActive(value: false);
		}

		private void SetFixture()
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_selectedBlueprint.craftTargetId);
			_systemFixtureIcon.Setup(masterFixture).Forget();
			if (_infoButton != null)
			{
				_infoButton.SetActive(isActive: true);
				_infoButton.RemoveAllAndAddListener(OnClickInfoButton);
			}
			_nameText.text = masterFixture.name;
			fixtureController = _blueprint3DPreview.FixtureController;
			ChangeColor();
		}

		private void ChangeColor()
		{
			FixtureController fixtureController = this.fixtureController;
			global::UnityEngine.GameObject colorSelectorObject;
			bool active;
			if (fixtureController != null)
			{
				if (!fixtureController.HasColors())
				{
					colorSelectorObject = _colorSelectorObject;
					active = false;
				}
				else
				{
					GenerateCells();
					colorSelectorObject = _colorSelectorObject;
					active = true;
				}
			}
			else
			{
				colorSelectorObject = _colorSelectorObject;
				active = false;
			}
			colorSelectorObject.SetActive(active);
		}

		private void ColorSelectorSetup()
		{
			GenerateCells();
		}

		private void GenerateCells()
		{
			fixtureColors = fixtureController.GetColors();
			int num = fixtureColors.Length;
			if (global::Sekai.FancyScrollView.ColorSelector.ColorSelector.VIEW_CELL_COUNT > num && fixtureColors.Length >= 2)
			{
				FixtureColorData[] array = fixtureColors;
				int num2 = array.Length;
				int vIEW_CELL_COUNT = global::Sekai.FancyScrollView.ColorSelector.ColorSelector.VIEW_CELL_COUNT;
				int num3 = vIEW_CELL_COUNT + -1;
				int num4 = num2;
				int num5 = num3;
				fixtureColors = array.Concat(global::System.Linq.Enumerable.Repeat(array, num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				}).SelectMany((FixtureColorData[] x) => x)).ToArray();
			}
			_colorSelector.UpdateData(fixtureColors);
			_colorSelector.SetOnSelectionChanged(SelectCell);
			_colorSelector.SelectCell(0);
		}

		private void SelectCell(int index)
		{
			if (selectedColorIndex != index)
			{
				FixtureColorData[] array = fixtureColors;
				selectedColorIndex = index;
				FixtureColorData fixtureColorData = array[index];
				fixtureController.SetColorId(fixtureColorData.ColorTextureId);
			}
		}

		private void SetTool()
		{
			global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(_selectedBlueprint.craftTargetId);
			if (_infoButton != null)
			{
				_infoButton.SetActive(isActive: false);
			}
			_colorSelectorObject.SetActive(value: false);
			_systemFixtureIcon.SetActive(value: false);
			_nameText.text = mysekaiTool.name;
		}

		private void OnClickInfoButton()
		{
			switch (_selectedBlueprint.MysekaiCraftType)
			{
			default:
				throw new global::System.ArgumentOutOfRangeException();
			case global::Sekai.MysekaiCraftType.mysekai_tool:
				OpenToolDescriptionDialog(_selectedBlueprint);
				break;
			case global::Sekai.MysekaiCraftType.mysekai_fixture:
			case global::Sekai.MysekaiCraftType.mysekai_canvas:
				OpenFixtureDescriptionDialog(_selectedBlueprint);
				break;
			}
		}

		private void OpenFixtureDescriptionDialog(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(blueprint.craftTargetId);
			FixtureDescriptionDialog fixtureDescriptionDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<FixtureDescriptionDialog>(global::Sekai.DialogType.FixtureDescriptionDialog, null);
			FixtureController fixtureController = this.fixtureController;
			int textureId;
			if (fixtureController != null)
			{
				FixtureColorData[] array = fixtureColors;
				if (array == null)
				{
					textureId = 0;
				}
				else
				{
					int num = selectedColorIndex;
					if (num < array.Length)
					{
						textureId = array[num].ColorTextureId;
						fixtureDescriptionDialog = ((fixtureController != null) ? fixtureDescriptionDialog : null);
					}
					else
					{
						FixtureDescriptionDialog obj = ((fixtureController != null) ? fixtureDescriptionDialog : null);
						textureId = 0;
						fixtureDescriptionDialog = obj;
					}
				}
			}
			else
			{
				textureId = 0;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(blueprint.craftTargetId);
			fixtureDescriptionDialog.Setup(masterFixtureBonus: (mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId == null) ? null : new global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel(mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId), fixtureId: masterFixture.id, textureId: textureId).Forget();
		}

		private void OpenToolDescriptionDialog(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint)
		{
			global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(blueprint.craftTargetId);
			if (mysekaiTool != null)
			{
				int quantity = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools.FirstOrDefault((global::Sekai.ApiData.UserMysekaiTool v) =>
				{
					global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = blueprint;
					return v.mysekaiToolId == masterMysekaiBlueprint.craftTargetId;
				})?.quantity ?? 0;
				global::Sekai.UserResource userResource = new global::Sekai.UserResource();
				userResource.resourceType = global::Sekai.Constants.ResourceType.mysekai_tool.ToString();
				int id = mysekaiTool.id;
				userResource.quantity = quantity;
				userResource.resourceId = id;
				string description = mysekaiTool.description;
				global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.ItemDetailDialog>(global::Sekai.DialogType.ItemDetailDialog, null).Setup(userResource, description);
			}
		}

		public void ResetRotation()
		{
			_blueprint3DPreview.ResetRotation();
		}

		public string GetNameText()
		{
			return _nameText.text;
		}

		public global::UnityEngine.Texture GetPreviewTexture()
		{
			return _blueprint3DPreview.GetPreviewTexture();
		}

		public int? GetSelectedMysekaiColorId()
		{
			int? result;
			if (_selectedBlueprint.MysekaiCraftType != global::Sekai.MysekaiCraftType.mysekai_tool)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_selectedBlueprint.craftTargetId);
				if (masterFixture == null)
				{
					result = null;
				}
				else
				{
					int value;
					if (!masterFixture.AnotherColors.IsNullOrEmpty())
					{
						if (fixtureColors.IsNullOrEmpty())
						{
							value = 1;
						}
						else
						{
							FixtureColorData[] array = fixtureColors;
							int num = selectedColorIndex;
							value = ((num >= array.Length) ? 1 : array[num].ColorTextureId);
						}
					}
					else
					{
						value = 1;
					}
					result = null;
					result = value;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		public void Dispose()
		{
			_blueprint3DPreview.Dispose();
		}
	}
}
