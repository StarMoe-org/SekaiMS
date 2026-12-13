using System;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.FancyScrollView.ColorSelector;
using Sekai.Mysekai.ContentList;
using Sekai.Mysekai.Service;
using Sekai.Service;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class CraftPreview : global::UnityEngine.MonoBehaviour
	{
		private const int START_VALUE = 1;

		private const int MinValue = 1;

		private const int MaxValue = 999;

		private static readonly int[] VariationValue = new int[1] { 1 };

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _previewContent;

		[global::UnityEngine.SerializeField]
		private MaterialCostList _materialCostList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiBlueprint3DPreview _blueprint3DPreview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FancyScrollView.ColorSelector.ColorSelector _colorSelector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.SystemFixtureIcon _systemFixtureIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsNumericInputSelector _craftCountInputSelector;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _nameObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton _applyButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _cantCraftBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _screenButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _screenCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _quantityObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _quantityText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _sizeObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _sizeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiCharacterReactionCountView _reactionCountView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CraftFixtureBonusView _fixtureBonusView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _craftTermTextRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _craftTermText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _purchaseLimitTextRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _noLimitObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _remainCountObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _remainCountText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _layoutCostRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _layoutCostText;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.ApiData.MasterMysekaiBlueprint _selectedBlueprint;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.ApiData.MasterMysekaiBlueprintTerm _selectedTerm;

		private global::Sekai.Mysekai.ContentList.ContentListType _contentListType;

		private global::System.Action _onCrafted;

		private bool _isAnimationSkip;

		private int _selectedColorIndex;

		private global::Sekai.Mysekai.FixtureColorData[] _fixtureColors;

		private global::Sekai.ApiData.MasterMysekaiBlueprint _masterBlueprint;

		private bool _shouldHideColorSelector;

		private global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost _additionalMaterialCost;

		private bool IsEnoughMaterialToCraft => _materialCostList.IsEnoughMaterialToCraft;

		private int CraftCount
		{
			get
			{
				float value = _craftCountInputSelector.Value;
				int result;
				if (value == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num = value;
					result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public global::Sekai.ApiData.MasterMysekaiBlueprint Blueprint => _selectedBlueprint;

		public global::Sekai.ApiData.MasterMysekaiBlueprintTerm CurrentTerm => _selectedTerm;

		private bool IsTermContentListType => (uint)(_contentListType + -21) < 2u;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm blueprintTerm, global::System.Action onCrafted, global::Sekai.Mysekai.ContentList.ContentListType contentListType, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			_selectedBlueprint = masterMysekaiBlueprint;
			_selectedTerm = blueprintTerm;
			_onCrafted = onCrafted;
			_fixtureColors = null;
			_contentListType = contentListType;
			_screenButton.SetActive(isActive: false);
			_screenButton.RemoveAllAndAddListener(OnCraftingTapScreen);
			global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint = _selectedBlueprint;
			if (selectedBlueprint != null)
			{
				SetupMaterialCostList(selectedBlueprint);
				int? selectedMysekaiColorId = GetSelectedMysekaiColorId();
				switch (_selectedBlueprint.MysekaiCraftType)
				{
				case global::Sekai.MysekaiCraftType.mysekai_tool:
					SetTool(_selectedBlueprint);
					break;
				case global::Sekai.MysekaiCraftType.mysekai_fixture:
				case global::Sekai.MysekaiCraftType.mysekai_canvas:
					SetFixture((!selectedMysekaiColorId.HasValue) ? 1 : selectedMysekaiColorId.GetValueOrDefault());
					break;
				}
				_previewContent.SetActive(value: true);
				SetupCraftCountInputSelector();
				SetupCraftTermText();
				SetupPurchaseLimitText();
				_nameObject.SetActive(value: true);
				_blueprint3DPreview.CancelSetupAsync();
				await _blueprint3DPreview.SetupAsync(_selectedBlueprint, term: _selectedTerm, colorId: (!selectedMysekaiColorId.HasValue) ? 1 : selectedMysekaiColorId.GetValueOrDefault());
				_shouldHideColorSelector = GetShouldHideColorSelector();
				ChangeColor();
				SetupFixtureBonusView();
			}
			else
			{
				SetupEmpty();
			}
		}

		private bool GetShouldHideColorSelector()
		{
			if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
			{
				global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint = _selectedBlueprint;
				if (selectedBlueprint == null)
				{
					return false;
				}
				if (selectedBlueprint.MysekaiCraftType != global::Sekai.MysekaiCraftType.mysekai_fixture)
				{
					return false;
				}
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_selectedBlueprint.craftTargetId);
				if (masterFixture != null)
				{
					return (uint)(masterFixture.FixtureHandleType + -1) < 2u;
				}
				global::CP.LogUtility.LogError($"masterFixtureがnull craftTargetId: {_selectedBlueprint.craftTargetId}");
				return false;
			}
			return false;
		}

		private void SetupFixtureBonusView()
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint = _selectedBlueprint;
			if (selectedBlueprint == null || selectedBlueprint.craftTargetId == 0)
			{
				return;
			}
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_selectedBlueprint.craftTargetId);
			if (masterFixture != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixtureSubGenre mysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(masterFixture.mysekaiFixtureSubGenreId);
				global::Sekai.CraftFixtureBonusView fixtureBonusView = _fixtureBonusView;
				if (mysekaiFixtureSubGenre != null)
				{
					if (mysekaiFixtureSubGenre.SubGenreType != global::Sekai.MysekaiFixtureSubGenreType.doll)
					{
						fixtureBonusView.SetActive(enable: false);
						return;
					}
					fixtureBonusView.SetActive(enable: true);
					global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroupPerformanceBonus mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(_selectedBlueprint.craftTargetId);
					if (mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId != null)
					{
						global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterMysekaiFixtureGameCharacterGroupPerformanceBonusModel = new global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel(mysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId);
						if (masterMysekaiFixtureGameCharacterGroupPerformanceBonusModel == null)
						{
							_fixtureBonusView.SetupEmpty();
							return;
						}
						if (!masterMysekaiFixtureGameCharacterGroupPerformanceBonusModel.Exist)
						{
							_fixtureBonusView.SetupEmpty();
							return;
						}
						global::Sekai.GameCharacterIconConfiguration iconConfiguration = new global::Sekai.GameCharacterIconConfiguration(new global::Sekai.Character2DModel(masterMysekaiFixtureGameCharacterGroupPerformanceBonusModel.TargetCharacter2dId), global::Sekai.UIPartsCharacterIcon.Size.L, global::Sekai.AreaTimeType.Current);
						bool isCreated = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures?.Any((global::Sekai.ApiData.UserMysekaiFixture x) =>
						{
							global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint2 = _selectedBlueprint;
							return x.mysekaiFixtureId == selectedBlueprint2.craftTargetId;
						}) ?? false;
						_fixtureBonusView.Setup(iconConfiguration, masterMysekaiFixtureGameCharacterGroupPerformanceBonusModel.BonusRatePercentage, isCreated);
					}
					else
					{
						_fixtureBonusView.SetupEmpty();
					}
				}
				else
				{
					fixtureBonusView.SetActive(enable: false);
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"MasterMysekaiFixtureが見つかりません id: {_selectedBlueprint.craftTargetId}");
				_fixtureBonusView.SetActive(enable: false);
			}
		}

		private void SetSizeText()
		{
			global::UnityEngine.GameObject sizeObject;
			bool active;
			if (_selectedBlueprint.MysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_fixture || _selectedBlueprint.MysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_canvas)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_selectedBlueprint.craftTargetId);
				if (masterFixture == null)
				{
					sizeObject = _sizeObject;
					active = false;
				}
				else
				{
					_sizeText.text = global::Sekai.Mysekai.MysekaiFixtureUtility.GetGridSizeText(masterFixture);
					global::Sekai.UI.CustomTextMesh sizeText = _sizeText;
					sizeObject = _sizeObject;
					active = !sizeText.text.IsNullOrEmpty();
				}
			}
			else
			{
				sizeObject = _sizeObject;
				active = false;
			}
			sizeObject.SetActive(active);
		}

		private void SetQuantityText(int textureId)
		{
			switch (_selectedBlueprint.MysekaiCraftType)
			{
			case global::Sekai.MysekaiCraftType.mysekai_canvas:
				SetCanvasQuantityText(_selectedBlueprint);
				break;
			default:
				SetFixtureQuantityText(_selectedBlueprint, textureId);
				break;
			case global::Sekai.MysekaiCraftType.mysekai_tool:
				SetToolQuantityText(_selectedBlueprint);
				break;
			}
		}

		private void SetFixtureQuantityText(global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint, int textureId)
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture v) =>
			{
				global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = selectedBlueprint;
				return v.mysekaiFixtureId == masterMysekaiBlueprint.craftTargetId && v.textureId == textureId;
			})?.quantity ?? 0;
			_quantityText.text = num.ToString();
			_quantityObject.SetActive(value: true);
		}

		private void SetCanvasQuantityText(global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint)
		{
			string text = (from v in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases.Where((global::Sekai.ApiData.UserMysekaiCanvas v) =>
				{
					global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = selectedBlueprint;
					return v.mysekaiFixtureId == masterMysekaiBlueprint.craftTargetId;
				})
				select v.quantity).Sum().ToString();
			_quantityText.text = text;
			_quantityObject.SetActive(value: true);
		}

		private void SetToolQuantityText(global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint)
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools.FirstOrDefault((global::Sekai.ApiData.UserMysekaiTool v) =>
			{
				global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = selectedBlueprint;
				return v.mysekaiToolId == masterMysekaiBlueprint.craftTargetId;
			})?.quantity ?? 0;
			_quantityText.text = num.ToString();
			_quantityObject.SetActive(value: true);
		}

		private void SetLayoutCost()
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint = _selectedBlueprint;
			global::UnityEngine.GameObject layoutCostRoot;
			bool active;
			if (selectedBlueprint != null)
			{
				if (selectedBlueprint.MysekaiCraftType != global::Sekai.MysekaiCraftType.mysekai_fixture && _selectedBlueprint.MysekaiCraftType != global::Sekai.MysekaiCraftType.mysekai_canvas)
				{
					layoutCostRoot = _layoutCostRoot;
					active = false;
				}
				else
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_selectedBlueprint.craftTargetId);
					if (masterFixture == null)
					{
						layoutCostRoot = _layoutCostRoot;
						active = false;
					}
					else
					{
						string layoutCostText = global::Sekai.Mysekai.MysekaiFixtureUtility.GetLayoutCostText(masterFixture);
						if (string.IsNullOrEmpty(layoutCostText))
						{
							layoutCostRoot = _layoutCostRoot;
							active = false;
						}
						else
						{
							_layoutCostText.text = layoutCostText;
							layoutCostRoot = _layoutCostRoot;
							active = true;
						}
					}
				}
			}
			else
			{
				layoutCostRoot = _layoutCostRoot;
				active = false;
			}
			layoutCostRoot.SetActive(active);
		}

		public void SetupEmpty()
		{
			_previewContent.SetActive(value: false);
			_applyButton.CustomButton.enabled = false;
			_cantCraftBalloon.Enable = false;
			_quantityObject.SetActive(value: false);
			_sizeObject.SetActive(value: false);
			_reactionCountView.SetActive(flag: false);
			_craftTermTextRoot.SetActive(value: false);
			_fixtureBonusView.SetActive(enable: false);
			_screenButton.SetActive(isActive: false);
		}

		private void SetupCraftCountInputSelector()
		{
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintMysekaiMaterialCost(_selectedBlueprint.id).IsNullOrEmpty();
			global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint = _selectedBlueprint;
			if (flag)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "素材のマスタが存在しませんでした。 MysekaiBlueprintMysekaiMaterialCost blueprintId:" + selectedBlueprint.id);
				return;
			}
			int num = MysekaiUserDataUtility.GetCanCraftCount(selectedBlueprint);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.HasMysekaiBlueprintTerm(_selectedBlueprint.id))
			{
				global::Sekai.ApiData.MasterMysekaiBlueprintTerm selectedTerm = _selectedTerm;
				if (selectedTerm != null)
				{
					int canCraftCountByTerm = MysekaiUserDataUtility.GetCanCraftCountByTerm(_selectedBlueprint, selectedTerm);
					int termCraftRemaining = MysekaiUserDataUtility.GetTermCraftRemaining(selectedTerm);
					num = ((canCraftCountByTerm >= termCraftRemaining) ? termCraftRemaining : canCraftCountByTerm);
				}
			}
			_craftCountInputSelector.Setup(1, 1, (((num <= 1) ? 1 : num) >= 999) ? 999 : ((num <= 1) ? 1 : num), VariationValue, string.Empty, "F0", UpdateMaterialCostList);
		}

		private void SetupMaterialCostList(global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint)
		{
			global::Sekai.MysekaiCraftType craftType = selectedBlueprint.MysekaiCraftType switch
			{
				global::Sekai.MysekaiCraftType.mysekai_canvas => global::Sekai.MysekaiCraftType.mysekai_canvas, 
				global::Sekai.MysekaiCraftType.mysekai_tool => global::Sekai.MysekaiCraftType.mysekai_tool, 
				global::Sekai.MysekaiCraftType.mysekai_fixture => global::Sekai.MysekaiCraftType.mysekai_fixture, 
				_ => throw new global::System.Exception($"MysekaiCraftTypeが不正です. MysekaiCraftType:{selectedBlueprint.MysekaiCraftType}"), 
			};
			_additionalMaterialCost = null;
			int craftTargetId = selectedBlueprint.craftTargetId;
			_masterBlueprint = (from blueprint in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprints()
				where blueprint.MysekaiCraftType == craftType
				select blueprint).FirstOrDefault((global::Sekai.ApiData.MasterMysekaiBlueprint blueprint) => blueprint.craftTargetId == craftTargetId);
			if (_masterBlueprint != null)
			{
				float value = _craftCountInputSelector.Value;
				UpdateMaterialCostList(0);
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiBlueprintが見つからない. MysekaiCraftType:{craftType}, craftTargetId:{craftTargetId}");
			}
		}

		private void UpdateMaterialCostList(int value)
		{
			global::Sekai.UIPartsNumericInputSelector craftCountInputSelector = _craftCountInputSelector;
			MaterialCostList materialCostList = _materialCostList;
			global::Sekai.ApiData.MasterMysekaiBlueprint masterBlueprint = _masterBlueprint;
			float value2 = craftCountInputSelector.Value;
			global::Sekai.ApiData.MasterMysekaiBlueprintTerm selectedTerm = _selectedTerm;
			global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost additionalMaterialCost = _additionalMaterialCost;
			int craftCount;
			if (value2 == float.PositiveInfinity)
			{
				craftCount = int.MinValue;
			}
			else
			{
				float num = value2;
				craftCount = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			materialCostList.Setup(masterBlueprint, craftCount, useDummyMaterial: true, additionalMaterialCost, selectedTerm);
		}

		private void SetFixture(int textureId)
		{
			if (_selectedBlueprint != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_selectedBlueprint.craftTargetId);
				if (masterFixture != null)
				{
					_systemFixtureIcon.Setup(masterFixture).Forget();
					_nameText.text = masterFixture.name;
					ChangeColor();
					SetQuantityText(textureId);
					SetSizeText();
					SetLayoutCost();
					_reactionCountView.Setup(_selectedBlueprint, GetSelectedTextureId);
				}
			}
		}

		private void SetupCraftTermText()
		{
			_craftTermTextRoot.SetActive(value: false);
			if (_selectedBlueprint == null || !global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.HasMysekaiBlueprintTerm(_selectedBlueprint.id))
			{
				return;
			}
			global::Sekai.ApiData.MasterMysekaiBlueprintTerm selectedTerm = _selectedTerm;
			if (selectedTerm != null)
			{
				_craftTermTextRoot.SetActive(value: true);
				global::System.DateTime dateTime = global::Sekai.TimeUtility.TimestampToDateTime(selectedTerm.endAt);
				global::Sekai.UI.CustomTextMesh craftTermText = _craftTermText;
				object[] array = new object[5] { dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, null };
				object obj = dateTime.Minute;
				if (obj != null)
				{
					array[4] = obj;
					craftTermText.SetWordingText("MSG_DATE_LIMIT", array);
				}
				else
				{
					array[4] = obj;
					craftTermText.SetWordingText("MSG_DATE_LIMIT", array);
				}
			}
			else if ((uint)(_contentListType + -21) <= 1u)
			{
				global::CP.LogUtility.LogError($"MysekaiBlueprintTermが見つからない. blueprintId:{_selectedBlueprint.id}");
			}
		}

		private void SetupPurchaseLimitText()
		{
			_purchaseLimitTextRoot.SetActive(value: false);
			global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint = _selectedBlueprint;
			if (selectedBlueprint == null || _contentListType != global::Sekai.Mysekai.ContentList.ContentListType.LimitedCraft)
			{
				return;
			}
			global::Sekai.ApiData.MasterMysekaiBlueprintTerm selectedTerm = _selectedTerm;
			int? blueprintCraftRemaining = MysekaiUserDataUtility.GetBlueprintCraftRemaining(selectedBlueprint, selectedTerm);
			bool flag;
			int? num;
			if (selectedTerm != null)
			{
				if (selectedTerm.craftLimit < 1)
				{
					num = null;
					flag = false;
				}
				else
				{
					int termCraftRemaining = MysekaiUserDataUtility.GetTermCraftRemaining(selectedTerm);
					num = null;
					num = termCraftRemaining;
					flag = num.HasValue;
				}
			}
			else
			{
				num = null;
				flag = false;
			}
			if (blueprintCraftRemaining.HasValue | flag)
			{
				_purchaseLimitTextRoot.SetActive(value: true);
				_noLimitObject.SetActive(value: false);
				_remainCountObject.SetActive(value: true);
				_remainCountText.gameObject.SetActive(value: true);
				int num2 = ((!blueprintCraftRemaining.HasValue) ? int.MaxValue : blueprintCraftRemaining.Value);
				if (flag)
				{
					int value = num.Value;
					num2 = ((num2 >= value) ? value : num2);
				}
				global::Sekai.UI.CustomTextMesh remainCountText = _remainCountText;
				object[] array = new object[1];
				object obj = num2;
				if (obj != null)
				{
					array[0] = obj;
					remainCountText.SetWordingText("WORD_PIECES", array);
				}
				else
				{
					array[0] = obj;
					remainCountText.SetWordingText("WORD_PIECES", array);
				}
			}
			else if (selectedTerm != null)
			{
				_purchaseLimitTextRoot.SetActive(value: true);
				_noLimitObject.SetActive(value: true);
				_remainCountObject.SetActive(value: false);
				_remainCountText.gameObject.SetActive(value: false);
			}
		}

		private int? GetBlueprintCraftRemaining()
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint = _selectedBlueprint;
			if (selectedBlueprint != null)
			{
				return MysekaiUserDataUtility.GetBlueprintCraftRemaining(selectedBlueprint, _selectedTerm);
			}
			return null;
		}

		private int? GetSelectedTextureId()
		{
			int selectedColorIndex = _selectedColorIndex;
			int value;
			if ((uint)selectedColorIndex >> 31 << 31 == 0)
			{
				global::Sekai.Mysekai.FixtureColorData[] fixtureColors = _fixtureColors;
				value = ((selectedColorIndex >= fixtureColors.Length) ? 1 : fixtureColors[selectedColorIndex].ColorTextureId);
			}
			else
			{
				value = 1;
			}
			int? num = null;
			return value;
		}

		private void ChangeColor()
		{
			GenerateCells();
			global::Sekai.FancyScrollView.ColorSelector.ColorSelector colorSelector;
			bool active;
			if (_blueprint3DPreview.GetColorCount() >= 2)
			{
				if (_shouldHideColorSelector)
				{
					colorSelector = _colorSelector;
					active = false;
				}
				else
				{
					colorSelector = _colorSelector;
					active = true;
				}
			}
			else
			{
				colorSelector = _colorSelector;
				active = false;
			}
			colorSelector.SetActive(active);
		}

		private void ColorSelectorSetup()
		{
			GenerateCells();
		}

		private void GenerateCells()
		{
			_fixtureColors = _blueprint3DPreview.GetColors();
			int num = _fixtureColors.Length;
			if (global::Sekai.FancyScrollView.ColorSelector.ColorSelector.VIEW_CELL_COUNT > num && _fixtureColors.Length >= 2)
			{
				global::Sekai.Mysekai.FixtureColorData[] fixtureColors = _fixtureColors;
				int num2 = fixtureColors.Length;
				int vIEW_CELL_COUNT = global::Sekai.FancyScrollView.ColorSelector.ColorSelector.VIEW_CELL_COUNT;
				int num3 = vIEW_CELL_COUNT + -1;
				int num4 = num2;
				int num5 = num3;
				_fixtureColors = fixtureColors.Concat(global::System.Linq.Enumerable.Repeat(fixtureColors, num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				}).SelectMany((global::Sekai.Mysekai.FixtureColorData[] x) => x)).ToArray();
			}
			_colorSelector.UpdateData(_fixtureColors);
			_colorSelector.SetOnSelectionChanged(OnSelectCell);
			_colorSelector.SelectCellImmediate(0);
			SetupApplyButton();
			global::Sekai.Mysekai.FixtureColorData[] fixtureColors2 = _fixtureColors;
			if (fixtureColors2.Length != 0)
			{
				global::Sekai.Mysekai.FixtureColorData fixtureColorData = fixtureColors2[0];
				_blueprint3DPreview.SetColorId(fixtureColorData.ColorTextureId);
			}
		}

		private void OnSelectCell(int index)
		{
			if (_selectedColorIndex == index)
			{
				return;
			}
			global::Sekai.Mysekai.FixtureColorData[] fixtureColors = _fixtureColors;
			_selectedColorIndex = index;
			if (fixtureColors != null)
			{
				if (fixtureColors.Length <= index)
				{
					SetupApplyButton();
					SetupPurchaseLimitText();
					return;
				}
				global::Sekai.Mysekai.FixtureColorData fixtureColorData = fixtureColors[index];
				_blueprint3DPreview.SetColorId(fixtureColorData.ColorTextureId);
			}
			SetupApplyButton();
			SetupPurchaseLimitText();
		}

		private void SetTool(global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint)
		{
			global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(selectedBlueprint.craftTargetId);
			_colorSelector.SetActive(value: false);
			_systemFixtureIcon.SetActive(value: false);
			_nameText.text = mysekaiTool?.name;
			SetToolQuantityText(_selectedBlueprint);
			SetSizeText();
			SetLayoutCost();
			_reactionCountView.SetActive(flag: false);
		}

		private void ResetRotation()
		{
			_blueprint3DPreview.ResetRotation();
		}

		private string GetNameText()
		{
			return _nameText.text;
		}

		private global::UnityEngine.Texture GetPreviewTexture()
		{
			_blueprint3DPreview.ResetRotation();
			return _blueprint3DPreview.GetPreviewTexture();
		}

		private int? GetSelectedMysekaiColorId()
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
						if (_fixtureColors.IsNullOrEmpty())
						{
							value = 1;
						}
						else
						{
							global::Sekai.Mysekai.FixtureColorData[] fixtureColors = _fixtureColors;
							int selectedColorIndex = _selectedColorIndex;
							value = ((selectedColorIndex >= fixtureColors.Length) ? 1 : fixtureColors[selectedColorIndex].ColorTextureId);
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

		private void SetupApplyButton()
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint = _selectedBlueprint;
			int num = ((selectedBlueprint != null) ? (((selectedBlueprint.MysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_canvas) ? 1 : 0) & 1) : 0);
			_applyButton.SetText(global::Sekai.WordingManager.Get((num != 0) ? "WORD_GOTO_SELECT_MEMBER" : "WORD_PRODUCTION"));
			_applyButton.RemoveAllAndAddListener(OnClickApplyButton);
			global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint2 = _selectedBlueprint;
			if (selectedBlueprint2 == null)
			{
				return;
			}
			string cantCraftBalloon;
			if (MysekaiUserDataUtility.IsTutorialCreateCountLimit(selectedBlueprint2))
			{
				_applyButton.CustomButton.enabled = false;
				cantCraftBalloon = "WORD_TUTORIAL_THIS_FURNITURE_IS_CREATED";
			}
			else if (_selectedBlueprint.MysekaiCraftType != global::Sekai.MysekaiCraftType.mysekai_tool && MysekaiUserDataUtility.IsTotalFixtureCreateCountLimit())
			{
				_applyButton.CustomButton.enabled = false;
				cantCraftBalloon = "WORD_TOTAL_FURNITURE_IS_CREATED";
			}
			else
			{
				global::Sekai.ApiData.MasterMysekaiBlueprintTerm selectedTerm = _selectedTerm;
				int num2;
				if (selectedTerm != null)
				{
					if (selectedTerm.craftLimit < 1)
					{
						num2 = 1;
					}
					else
					{
						if (MysekaiUserDataUtility.IsTermCraftCountLimit(selectedTerm))
						{
							_applyButton.CustomButton.enabled = false;
							cantCraftBalloon = "MSG_CRAFT_REMAIN_COUNT_ZERO";
							goto IL_0696;
						}
						num2 = 0;
					}
				}
				else
				{
					num2 = 1;
				}
				if (_fixtureColors.IsNullOrEmpty())
				{
					if (num2 == 0 || !MysekaiUserDataUtility.IsCreateCountLimit(_selectedBlueprint, 1, _selectedTerm))
					{
						goto IL_0605;
					}
					_applyButton.CustomButton.enabled = false;
					cantCraftBalloon = ((!MysekaiUserDataUtility.IsAcrossColorCreateCountLimit(_selectedBlueprint, _selectedTerm)) ? "WORD_THIS_FURNITURE_IS_CREATED" : "MSG_CRAFT_REMAIN_COUNT_ZERO");
				}
				else
				{
					int colorTextureId = _fixtureColors[_selectedColorIndex].ColorTextureId;
					SetQuantityText(colorTextureId);
					if (num2 != 0 && MysekaiUserDataUtility.IsCreateCountLimit(_selectedBlueprint, colorTextureId, _selectedTerm))
					{
						if (MysekaiUserDataUtility.IsAcrossColorCreateCountLimit(_selectedBlueprint, _selectedTerm))
						{
							_applyButton.CustomButton.enabled = false;
							cantCraftBalloon = "MSG_CRAFT_REMAIN_COUNT_ZERO";
						}
						else if (_fixtureColors.Length != 1)
						{
							if (MysekaiUserDataUtility.IsAllColorCreated(_selectedBlueprint))
							{
								_applyButton.CustomButton.enabled = false;
								cantCraftBalloon = "WORD_THIS_FURNITURE_IS_CREATED";
							}
							else
							{
								_applyButton.CustomButton.enabled = false;
								cantCraftBalloon = "WORD_THIS_FURNITURE_IS_CREATED_COLOR";
							}
						}
						else
						{
							_applyButton.CustomButton.enabled = false;
							cantCraftBalloon = "WORD_THIS_FURNITURE_IS_CREATED";
						}
					}
					else
					{
						if (!MysekaiUserDataUtility.IsReachedPossessionLimitToCraft(_selectedBlueprint, colorTextureId, _selectedTerm))
						{
							goto IL_0605;
						}
						_applyButton.CustomButton.enabled = false;
						cantCraftBalloon = "MSG_CRAFT_REACHED_POSSESSION_LIMIT";
					}
				}
			}
			IL_0696:
			SetCantCraftBalloon(cantCraftBalloon);
			return;
			IL_0605:
			MaterialCostList materialCostList = _materialCostList;
			global::Sekai.UI.CustomButton customButton = _applyButton.CustomButton;
			if (materialCostList.IsEnoughMaterialToCraft)
			{
				customButton.enabled = true;
				_cantCraftBalloon.Enable = false;
				return;
			}
			customButton.enabled = false;
			cantCraftBalloon = "MSG_CRAFT_NOT_ENOUGH_MATERIAL";
			goto IL_0696;
		}

		private void SetCantCraftBalloon(string key)
		{
			_cantCraftBalloon.MessageText = global::Sekai.WordingManager.Get(key);
			_cantCraftBalloon.Enable = true;
		}

		private bool ShowTermLimitDialogIfNotCraftable()
		{
			if (_selectedBlueprint != null)
			{
				if ((uint)(_contentListType + -21) > 1u)
				{
					return false;
				}
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.HasMysekaiBlueprintTerm(_selectedBlueprint.id))
				{
					return false;
				}
				global::Sekai.ApiData.MasterMysekaiBlueprintTerm selectedTerm = _selectedTerm;
				if (selectedTerm != null && global::Sekai.TimeUtility.IsWithinCurrentTime(selectedTerm.startAt, selectedTerm.endAt))
				{
					return false;
				}
				global::Sekai.DialogUtility.ShowCommon1ButtonDialog("MSG_CRAFT_TERM_LIMIT_DIALOG_BODY", "WORD_OK", () =>
				{
					global::Sekai.ScreenManager.Instance.BackUIScreen();
				});
				return true;
			}
			return false;
		}

		private void OnClickApplyButton()
		{
			if (_selectedBlueprint != null && !ShowTermLimitDialogIfNotCraftable())
			{
				if (_selectedBlueprint.MysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_canvas)
				{
					OnClickMemberSelectButton();
				}
				else
				{
					OpenCraftConfirmDialog();
				}
			}
		}

		private void OnClickMemberSelectButton()
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint = _selectedBlueprint;
			if (selectedBlueprint != null)
			{
				global::Sekai.Mysekai.ScreenLayerMysekaiCanvas.BootArg bootArg = new global::Sekai.Mysekai.ScreenLayerMysekaiCanvas.BootArg(selectedBlueprint, CraftCount);
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiCanvas, bootArg);
			}
			else
			{
				global::CP.LogUtility.LogError("_selectedBlueprint is null");
			}
		}

		private void OnCraftingTapScreen()
		{
			_isAnimationSkip = true;
		}

		private void OpenCraftConfirmDialog()
		{
			global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, null, "WORD_OK", "WORD_CANCEL", () =>
			{
				SendCraftApiAsync().Forget();
			}, null);
			string text = _selectedBlueprint.MysekaiCraftType switch
			{
				global::Sekai.MysekaiCraftType.mysekai_fixture => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_selectedBlueprint.craftTargetId).name, 
				global::Sekai.MysekaiCraftType.mysekai_tool => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(_selectedBlueprint.craftTargetId).name, 
				_ => throw new global::System.NotImplementedException($"未対応の設計図タイプです。{_selectedBlueprint.MysekaiCraftType}"), 
			};
			bool flag = IsBirthdayCutScene(_selectedBlueprint, _selectedTerm);
			object[] array = new object[2] { text, null };
			int craftCount = CraftCount;
			string key;
			if (flag)
			{
				object obj = craftCount;
				if (obj != null)
				{
					array[1] = obj;
					key = "MSG_CREATE_FIXTURE_AND_DO_NOT_PARTY";
				}
				else
				{
					array[1] = obj;
					key = "MSG_CREATE_FIXTURE_AND_DO_NOT_PARTY";
				}
			}
			else
			{
				object obj2 = craftCount;
				if (obj2 != null)
				{
					array[1] = obj2;
					key = "WORD_CREATE_CONFIRM";
				}
				else
				{
					array[1] = obj2;
					key = "WORD_CREATE_CONFIRM";
				}
			}
			common2ButtonDialog.SetMessageBodyText(global::Sekai.WordingManager.GetFormat(key, array));
		}

		private bool IsBirthdayCutScene(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm blueprintTerm)
		{
			if (blueprint != null)
			{
				if (blueprintTerm == null)
				{
					return false;
				}
				if (blueprintTerm.MysekaiBlueprintTermTabType != global::Sekai.MysekaiBlueprintTermTabType.birthday_anniversary)
				{
					return false;
				}
				if (blueprint.MysekaiCraftType != global::Sekai.MysekaiCraftType.mysekai_fixture)
				{
					return false;
				}
				if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsBirthDayCutSceneFixture(blueprint.craftTargetId))
				{
					return false;
				}
				return !global::Sekai.Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(blueprint.craftTargetId);
			}
			return false;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SendCraftApiAsync()
		{
			bool isFirstCraft = MysekaiUserDataUtility.IsFirstCraft(_selectedBlueprint);
			_applyButton.CustomButton.enabled = false;
			int? mysekaiBlueprintTermId;
			if (_selectedBlueprint != null)
			{
				if (ShowTermLimitDialogIfNotCraftable())
				{
					return;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.HasMysekaiBlueprintTerm(_selectedBlueprint.id))
				{
					global::Sekai.ApiData.MasterMysekaiBlueprintTerm selectedTerm = _selectedTerm;
					if (selectedTerm != null)
					{
						mysekaiBlueprintTermId = selectedTerm.id;
						goto IL_01af;
					}
				}
				mysekaiBlueprintTermId = null;
			}
			else
			{
				global::CP.LogUtility.LogError("選択中のリソースが設計図ではありません。");
				return;
			}
			IL_01af:
			global::Sekai.HeaderUtility.HideBackUIScreen(isAnim: false);
			global::Sekai.Mysekai.MysekaiMissionUtility.SetNoticeWait(isWait: true);
			global::Sekai.ApiData.UserMysekaiGamedata userMysekaiGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata;
			if (userMysekaiGamedata == null)
			{
				throw new global::System.NullReferenceException();
			}
			try
			{
				int beforeMysekaiRankTotalExp = userMysekaiGamedata.totalExp;
				int id = _selectedBlueprint.id;
				int? textureId = GetSelectedMysekaiColorId();
				if (textureId.HasValue && textureId.GetValueOrDefault() <= 0)
				{
					global::CP.LogUtility.LogError($"カラーIDが不正です. colorId={textureId.Value}");
					textureId = 1;
				}
				global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint = _selectedBlueprint;
				int num = (((((selectedBlueprint != null) ? (((selectedBlueprint.MysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_fixture) ? 1 : 0) & 1) : 0) & (isFirstCraft ? 1 : 0)) != 0 && global::Sekai.Mysekai.MysekaiFixtureUtility.HasFixtureBonus(_selectedBlueprint.craftTargetId)) ? 1 : 0);
				global::Sekai.Mysekai.CraftFixtureBonusViewData fixtureBonusViewData = null;
				if (num != 0)
				{
					fixtureBonusViewData = new global::Sekai.Mysekai.CraftFixtureBonusViewData(_selectedBlueprint.craftTargetId);
				}
				await new global::Sekai.Mysekai.Service.MysekaiCraftService().Execute(quantity: CraftCount, onSuccess: () =>
				{
					OnCraftExecuted(beforeMysekaiRankTotalExp, isFirstCraft, fixtureBonusViewData).Forget();
				}, blueprintId: id, textureId: textureId, cardId: null, isSpecialTraining: null, mysekaiBlueprintTermId: mysekaiBlueprintTermId);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					global::Sekai.Mysekai.MysekaiMissionUtility.SetNoticeWait(isWait: false);
					global::Sekai.HeaderUtility.ShowBackUIScreen();
					_applyButton.CustomButton.enabled = true;
					return;
				}
				throw ex;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnCraftExecuted(int beforeMysekaiRankTotalExp, bool isFirstCraft, global::Sekai.Mysekai.CraftFixtureBonusViewData fixtureBonusViewData)
		{
			global::UnityEngine.CanvasGroup bgCg = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerBackground>(global::Sekai.MenuScreenType.Background).GetComponent<global::UnityEngine.CanvasGroup>();
			global::UnityEngine.CanvasGroup craftCg = _screenCanvasGroup;
			bgCg.DOFade(0f, 0.2f);
			craftCg.DOFade(0f, 0.2f);
			craftCg.blocksRaycasts = false;
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.20000000298023224));
			global::Sekai.Mysekai.FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			global::Sekai.Mysekai.CameraStateType currentState = fieldCamera.CurrentState;
			global::Sekai.Mysekai.FieldCamera fieldCamera2 = fieldCamera;
			global::Sekai.Mysekai.CameraStateType defaultState = currentState;
			fieldCamera2.ChangeState(global::Sekai.Mysekai.CameraStateType.ZoomPlayer);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(global::Sekai.Mysekai.PlayerActionState.Craft);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: false);
			global::Sekai.UI.CustomButton screenButton = _screenButton;
			_isAnimationSkip = false;
			screenButton.SetActive(isActive: true);
			uint seId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("se_craft");
			await global::Cysharp.Threading.Tasks.UniTask.WhenAny(global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.7999999523162842)), global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _isAnimationSkip));
			_screenButton.SetActive(isActive: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.FixtureEffectEvent, new global::Sekai.Mysekai.FixtureEffectEventData(global::Sekai.Mysekai.FixtureEffectEventData.FixtureEffectEventType.End));
			int afterMysekaiRankTotalExp = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.totalExp;
			global::Sekai.Mysekai.MysekaiMissionUtility.SetNoticeWait(isWait: false);
			if (_isAnimationSkip)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: true);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(global::Sekai.Mysekai.PlayerActionState.Idle);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.ClearAvatarItem();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(seId);
			await OpenCreateResponseDialogAsync(beforeMysekaiRankTotalExp, afterMysekaiRankTotalExp, isFirstCraft);
			if (fixtureBonusViewData != null && fixtureBonusViewData.Exist)
			{
				await ShowFixtureBonusDialog(fixtureBonusViewData);
			}
			await global::Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiRankDialogIfNeededAsync(beforeMysekaiRankTotalExp, afterMysekaiRankTotalExp);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(global::Sekai.Mysekai.PlayerActionState.Idle);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.ClearAvatarItem();
			bgCg.DOFade(1f, 0.15f);
			craftCg.DOFade(1f, 0.15f);
			craftCg.blocksRaycasts = true;
			fieldCamera.ChangeState(defaultState);
			global::Sekai.HeaderUtility.ShowBackUIScreen();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OpenCreateResponseDialogAsync(int beforeMysekaiRankTotalExp, int afterMysekaiRankTotalExp, bool isFirstCraft)
		{
			bool isFinished = false;
			string messageBody = (((uint)(_contentListType + -20) >= 3u) ? global::Sekai.WordingManager.Get("WORD_TOOL_CREATE_RESULT") : global::Sekai.WordingManager.Get("WORD_FIXTURE_CREATE_RESULT"));
			global::Sekai.Mysekai.CraftResultSubWindowDialog craftResultSubWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.Mysekai.CraftResultSubWindowDialog>(messageBody, () =>
			{
				isFinished = true;
			}, allowCloseExternal: true, global::Sekai.DialogType.CraftResultSubWindowDialog);
			if (craftResultSubWindowDialog != null)
			{
				craftResultSubWindowDialog.Setup(new global::Sekai.Mysekai.CraftResultSubWindowDialog.CraftResultData(_nameText.text, GetPreviewTexture(), beforeMysekaiRankTotalExp, afterMysekaiRankTotalExp, CraftCount, isFirstCraft), _blueprint3DPreview.PreviewScale);
			}
			else
			{
				isFinished = true;
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
			OnCloseCreateResponseDialog();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowFixtureBonusDialog(global::Sekai.Mysekai.CraftFixtureBonusViewData fixtureBonusViewData)
		{
			bool isFinished = false;
			string messageBody = global::Sekai.WordingManager.Get("MSG_FIXTURE_BONUS_UP_DIALOG");
			global::Sekai.FixtureBonusSubWindowDialog fixtureBonusSubWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.FixtureBonusSubWindowDialog>(messageBody, () =>
			{
				isFinished = true;
			}, allowCloseExternal: true, global::Sekai.DialogType.FixtureBonusSubWindowDialog);
			if (fixtureBonusSubWindowDialog != null)
			{
				float fixtureBonusRateSum = global::Sekai.CardUtility.GetFixtureBonusRateSum(fixtureBonusViewData.TargetGameCharacterId);
				fixtureBonusSubWindowDialog.Setup(new global::Sekai.GameCharacterIconConfiguration(new global::Sekai.Character2DModel(fixtureBonusViewData.TargetCharacter2dId), global::Sekai.UIPartsCharacterIcon.Size.L, global::Sekai.AreaTimeType.Current), fixtureBonusViewData.BeforeFixtureRate.ConvertStringWithTruncating(1), fixtureBonusRateSum.ToString("F1"));
			}
			else
			{
				isFinished = true;
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
		}

		private void OnCloseCreateResponseDialog()
		{
			Setup(_selectedBlueprint, _selectedTerm, _onCrafted, _contentListType).Forget();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.UpdateHarvestUser, new global::Sekai.Mysekai.UpdateHarvestUserEventData());
			_onCrafted?.Invoke();
		}

		public void Release()
		{
			_blueprint3DPreview.Dispose();
			_reactionCountView.Dispose();
		}

		private void SetActiveScreenButton(bool isActive)
		{
			_screenButton.SetActive(isActive);
		}

		public void Refresh()
		{
			Setup(_selectedBlueprint, _selectedTerm, _onCrafted, _contentListType).Forget();
		}
	}
}
