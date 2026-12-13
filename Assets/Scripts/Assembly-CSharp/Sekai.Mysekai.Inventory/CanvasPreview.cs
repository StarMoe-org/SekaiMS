using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.ContentList;
using Sekai.Mysekai.Service;
using Sekai.Service;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class CanvasPreview : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _previewObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiBlueprint3DPreview _object3DPreview;

		[global::UnityEngine.SerializeField]
		private MaterialCostList _materialCostList;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _nameObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _applyButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsNumberChanger _memberScore;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCardThumbnail _selectedMemberIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _screenButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _screenCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _noneSelectedObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _craftCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _finishBeforeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _finishAfterText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _canNotCraftBalloon;

		private object _selectedObj;

		private global::Sekai.Mysekai.FixtureController _fixtureController;

		private global::Sekai.Mysekai.ContentList.ContentListType _contentListType;

		private int _selectedColorIndex;

		private global::Sekai.Mysekai.FixtureColorData[] _fixtureColors;

		private global::System.Action _onCrafted;

		private bool _isSelectedCanvas;

		private int _canvasID;

		private global::Sekai.CardThumbnailViewDataBase _currCardData;

		private int _beforeTotalScore;

		private int _afterTotalScore;

		private bool _isMemberMaterialEnough;

		private bool _isAnimationSkip;

		private global::Sekai.ApiData.MasterMysekaiBlueprint _baseBlueprint;

		private global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost _additionalMaterialCost;

		private bool _isCreatedCanvas;

		public int _craftCount;

		private global::Sekai.Mysekai.Service.MysekaiCraftService _mysekaiCraftService;

		public void Initialize(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, int craftCount, global::System.Action onCrafted, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			_mysekaiCraftService = new global::Sekai.Mysekai.Service.MysekaiCraftService();
			_selectedObj = null;
			_currCardData = null;
			_baseBlueprint = blueprint;
			_onCrafted = onCrafted;
			int craftTargetId = blueprint.craftTargetId;
			_craftCount = craftCount;
			global::Sekai.UI.CustomTextMesh craftCountText = _craftCountText;
			_canvasID = craftTargetId;
			craftCountText.SetText(_craftCount.ToString());
			SetCanvas().Forget();
			_selectedMemberIcon.gameObject.SetActive(value: false);
			_screenButton.RemoveAllAndAddListener(OnDrawingTapScreen);
			_applyButton.RemoveAllAndAddListener(OnClickApplyButton);
			bool isEnoughMaterialToCraft = _materialCostList.IsEnoughMaterialToCraft;
			_applyButton.enabled = isEnoughMaterialToCraft && _isMemberMaterialEnough;
			_canNotCraftBalloon.Enable = false;
			OnCanvasTabSelected(_isSelectedCanvas);
			_screenButton.SetActive(isActive: false);
			InitCanvasBonus();
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateView(object obj, global::Sekai.Mysekai.ContentList.ContentListType contentListType)
		{
			_selectedObj = obj;
			object selectedObj = _selectedObj;
			if (selectedObj != null)
			{
				_currCardData = selectedObj as global::Sekai.CardThumbnailViewDataBase;
				if (selectedObj is global::Sekai.CardThumbnailViewDataBase)
				{
				}
			}
			else
			{
				_currCardData = null;
			}
			_contentListType = contentListType;
			await SetCanvas();
			bool isEnoughMaterialToCraft = _materialCostList.IsEnoughMaterialToCraft;
			_applyButton.enabled = (isEnoughMaterialToCraft ? _isMemberMaterialEnough : isEnoughMaterialToCraft);
			bool isEnoughMaterialToCraft2 = _materialCostList.IsEnoughMaterialToCraft;
			_canNotCraftBalloon.Enable = !isEnoughMaterialToCraft2 || ((_isMemberMaterialEnough ? 1 : 0) ^ 1) != 0;
			OnCanvasTabSelected(_isSelectedCanvas);
		}

		public void OnCanvasTabSelected(bool isSelected)
		{
			global::Sekai.UI.CustomButton applyButton = _applyButton;
			_isSelectedCanvas = isSelected;
			applyButton.SetActive(!isSelected);
		}

		public void ShowNoneObj()
		{
			_noneSelectedObj.SetActive(value: true);
		}

		public void Release()
		{
			_object3DPreview.Dispose();
		}

		private void SetActiveScreenButton(bool isActive)
		{
			_screenButton.SetActive(isActive);
		}

		private void InitCanvasBonus()
		{
			string text = global::Sekai.WordingManager.Get("WORD_THREE_HYPHEN");
			_memberScore.gameObject.SetActive(value: true);
			_memberScore.SetText(text, text);
			_finishBeforeText.gameObject.SetActive(value: false);
			_finishAfterText.gameObject.SetActive(value: false);
		}

		private void OnCountChanged()
		{
			SetupMaterialCostList(_canvasID);
		}

		private void OnClickApplyButton()
		{
			bool isFirstCraft = MysekaiUserDataUtility.IsFirstCraft(_baseBlueprint);
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Mysekai.MysekaiCanvasFixtureEditModeDialog>(global::Sekai.DialogType.MysekaiCanvasFurnitureEditModeDialog, () =>
			{
				SendCraftApi(isFirstCraft).Forget();
			}, () =>
			{
			}).Setup(_currCardData, _craftCount);
		}

		private void OnDrawingTapScreen()
		{
			_isAnimationSkip = true;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SendCraftApi(bool isFirstCraft)
		{
			global::Sekai.HeaderUtility.HideBackUIScreen();
			global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprints().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiBlueprint x) =>
			{
				CanvasPreview canvasPreview = this;
				return x.craftTargetId == canvasPreview._canvasID;
			});
			int? num;
			int num2;
			bool flag;
			if (_contentListType != global::Sekai.Mysekai.ContentList.ContentListType.Member)
			{
				num = null;
				num2 = 0;
				flag = false;
			}
			else if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_canvasID).AnotherColors.Count >= 1)
			{
				int? num3 = _fixtureColors[_selectedColorIndex].ColorTextureId;
				bool hasValue = num3.HasValue;
				int valueOrDefault = num3.GetValueOrDefault();
				num = num3;
				num2 = valueOrDefault;
				flag = hasValue;
			}
			else
			{
				int? num4 = 1;
				bool hasValue2 = num4.HasValue;
				int valueOrDefault2 = num4.GetValueOrDefault();
				num = num4;
				num2 = valueOrDefault2;
				flag = hasValue2;
			}
			int beforeMysekaiRankTotalExp = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.totalExp;
			int? textureId = default;
			int num5;
			if (!flag)
			{
				textureId = num;
				num5 = 0;
			}
			else if (!flag)
			{
				textureId = num;
				num5 = 0;
			}
			else if (num2 > 0)
			{
				textureId = num;
				num5 = 0;
			}
			else
			{
				num5 = 1;
			}
			try
			{
				global::Cysharp.Threading.Tasks.UniTask uniTask = default;
				switch (num5)
				{
				case 1:
					global::CP.LogUtility.LogError($"カラーIDが不正です. textureId={num}");
					textureId = 1;
					goto default;
				default:
					uniTask = _mysekaiCraftService.Execute(masterMysekaiBlueprint.id, _craftCount, textureId, _currCardData.CardId, !_currCardData.IsIllustNormal, null, () =>
					{
						OnCraftExecuted(beforeMysekaiRankTotalExp, isFirstCraft).Forget();
					});
					break;
				case 2:
					break;
				}
				await uniTask;
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::Sekai.HeaderUtility.ShowBackUIScreen();
					global::CP.LogUtility.LogException(ex);
					return;
				}
				throw ex;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnCraftExecuted(int beforeMysekaiRankTotalExp, bool isFirstCraft)
		{
			_applyButton.interactable = false;
			global::UnityEngine.CanvasGroup bgCg = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerBackground>(global::Sekai.MenuScreenType.Background).GetComponent<global::UnityEngine.CanvasGroup>();
			global::UnityEngine.CanvasGroup canvasCg = _screenCanvasGroup;
			bgCg.DOFade(0f, 0.2f);
			canvasCg.DOFade(0f, 0.2f);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.30000001192092896));
			global::Sekai.Mysekai.FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			global::Sekai.Mysekai.CameraStateType currentState = fieldCamera.CurrentState;
			global::Sekai.Mysekai.FieldCamera fieldCamera2 = fieldCamera;
			global::Sekai.Mysekai.CameraStateType defaultState = currentState;
			fieldCamera2.ChangeState(global::Sekai.Mysekai.CameraStateType.ZoomPlayer);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(global::Sekai.Mysekai.PlayerActionState.Draw);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: false);
			global::Sekai.UI.CustomButton screenButton = _screenButton;
			_isAnimationSkip = false;
			screenButton.SetActive(isActive: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_canvas");
			await global::Cysharp.Threading.Tasks.UniTask.WhenAny(global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.5)), global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _isAnimationSkip));
			_screenButton.SetActive(isActive: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(global::Sekai.Mysekai.PlayerActionState.Idle);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.ClearAvatarItem();
			await OpenCreateResponseDialog(beforeMysekaiRankTotalExp, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.totalExp, isFirstCraft);
			await OnCloseCreateResponseDialog();
			bgCg.DOFade(1f, 0.15f);
			canvasCg.DOFade(1f, 0.15f);
			fieldCamera.ChangeState(defaultState);
			OnFinishedCardTotalPowerBonusDialog();
			global::Sekai.HeaderUtility.ShowBackUIScreen();
			_applyButton.interactable = true;
		}

		private async global::Cysharp.Threading.Tasks.UniTask OpenCreateResponseDialog(int beforeMysekaiRankTotalExp, int afterMysekaiRankTotalExp, bool isFirstCraft)
		{
			bool isFinished = false;
			global::Sekai.Mysekai.CraftResultSubWindowDialog craftResultSubWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.Mysekai.CraftResultSubWindowDialog>(global::Sekai.WordingManager.Get("WORD_FIXTURE_CREATE_RESULT"), () =>
			{
				isFinished = true;
			}, allowCloseExternal: true, global::Sekai.DialogType.CraftResultSubWindowDialog);
			if (craftResultSubWindowDialog != null)
			{
				_object3DPreview.ResetRotation();
				craftResultSubWindowDialog.Setup(new global::Sekai.Mysekai.CraftResultSubWindowDialog.CraftResultData(_nameText.text, _object3DPreview.GetTexture(), beforeMysekaiRankTotalExp, afterMysekaiRankTotalExp, _craftCount, isFirstCraft), _object3DPreview.PreviewScale);
			}
			else
			{
				isFinished = true;
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnCloseCreateResponseDialog()
		{
			bool isFinished = false;
			if (_isCreatedCanvas)
			{
				isFinished = true;
			}
			else
			{
				global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.CardTotalPowerChangeSubWindowDialog>(null, () =>
				{
					isFinished = true;
				}, allowCloseExternal: true, global::Sekai.DialogType.CardTotalPowerChangeSubWindowDialog).Setup(new global::Sekai.CardThumbnailViewDataBase(_currCardData.UserCard), _beforeTotalScore, _afterTotalScore);
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
		}

		private void OnFinishedCardTotalPowerBonusDialog()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.UpdateHarvestUser, new global::Sekai.Mysekai.UpdateHarvestUserEventData());
			_onCrafted?.Invoke();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetCanvas()
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_canvasID);
			_nameText.text = masterFixture.name;
			_noneSelectedObj.SetActive(value: false);
			SetupMaterialCostList(masterFixture.id);
			if (_currCardData != null)
			{
				await SetupCanvasAsync();
			}
			else
			{
				await SetupCanvasSampleAsync(masterFixture);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupCanvasAsync()
		{
			global::Sekai.CardThumbnailViewDataBase currCardData = _currCardData;
			await _object3DPreview.SetupCanvasAsync(_canvasID, currCardData.CardId, !currCardData.IsIllustNormal, true);
			_object3DPreview.gameObject.SetActive(value: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupCanvasSampleAsync(global::Sekai.ApiData.MasterMysekaiFixture master)
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(global::Sekai.MysekaiCraftType.mysekai_canvas, master.id);
			await _object3DPreview.SetupAsync(mysekaiBlueprint, 1);
			_object3DPreview.gameObject.SetActive(value: true);
		}

		private void SetCardPerformance(int bonus)
		{
			global::Sekai.CardThumbnailViewDataBase currCardData = _currCardData;
			global::Sekai.UserCard userCard = currCardData.UserCard;
			global::Sekai.MasterCard masterCard = currCardData.MasterCard;
			int num;
			int num2;
			int num3;
			if (userCard != null)
			{
				num = global::Sekai.CardUtility.GetTotalPowerBy(masterCard, userCard, global::Sekai.CardParameterType.param1, isIncludeCanvasBonus: false);
				global::Sekai.CardThumbnailViewDataBase currCardData2 = _currCardData;
				num2 = global::Sekai.CardUtility.GetTotalPowerBy(currCardData2.MasterCard, currCardData2.UserCard, global::Sekai.CardParameterType.param2, isIncludeCanvasBonus: false);
				global::Sekai.CardThumbnailViewDataBase currCardData3 = _currCardData;
				num3 = global::Sekai.CardUtility.GetTotalPowerBy(currCardData3.MasterCard, currCardData3.UserCard, global::Sekai.CardParameterType.param3, isIncludeCanvasBonus: false);
			}
			else
			{
				num = global::Sekai.CardUtility.GetDefaultParameterBy(masterCard, currCardData.Lv, global::Sekai.CardParameterType.param1);
				global::Sekai.CardThumbnailViewDataBase currCardData4 = _currCardData;
				num2 = global::Sekai.CardUtility.GetDefaultParameterBy(currCardData4.MasterCard, currCardData4.Lv, global::Sekai.CardParameterType.param2);
				global::Sekai.CardThumbnailViewDataBase currCardData5 = _currCardData;
				num3 = global::Sekai.CardUtility.GetDefaultParameterBy(currCardData5.MasterCard, currCardData5.Lv, global::Sekai.CardParameterType.param3);
			}
			_beforeTotalScore = num2 + num3 + num;
			bool isCreatedCanvas = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases?.Any((global::Sekai.ApiData.UserMysekaiCanvas x) =>
			{
				global::Sekai.MasterCard masterCard2 = _currCardData.MasterCard;
				return x.cardId == masterCard2.id;
			}) ?? false;
			_afterTotalScore = _beforeTotalScore + bonus;
			global::Sekai.UI.CustomTextMesh finishBeforeText = _finishBeforeText;
			_isCreatedCanvas = isCreatedCanvas;
			finishBeforeText.gameObject.SetActive(_isCreatedCanvas);
			_finishAfterText.gameObject.SetActive(_isCreatedCanvas);
			_memberScore.gameObject.SetActive(!_isCreatedCanvas);
			if (_isCreatedCanvas)
			{
				_finishBeforeText.SetText(_afterTotalScore.ToString());
				_finishAfterText.SetText(global::Sekai.WordingManager.Get("WORD_CANVAS_MENBER_CARD_FINISH"));
			}
			else
			{
				_memberScore.SetUpChangeAfterColorFormat(_beforeTotalScore, _afterTotalScore);
			}
		}

		private int GetMaterialCost()
		{
			object selectedObj = _selectedObj;
			if (selectedObj != null)
			{
				_currCardData = selectedObj as global::Sekai.CardThumbnailViewDataBase;
				if (selectedObj is global::Sekai.CardThumbnailViewDataBase)
				{
					global::Sekai.CardThumbnailViewDataBase cardThumbnailViewDataBase = selectedObj as global::Sekai.CardThumbnailViewDataBase;
				}
			}
			else
			{
				_currCardData = null;
			}
			int characterId = _currCardData.MasterCard.characterId;
			int mysekaiMaterialId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterialGameCharacterRelationByMaterialId(characterId).mysekaiMaterialId;
			global::Sekai.ApiData.MasterMysekaiMaterial material = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(mysekaiMaterialId);
			global::Sekai.ApiData.MasterCardMysekaiCanvasBonus masterCardMysekaiCanvasBonus = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardMysekaiCanvasBonus().FirstOrDefault((global::Sekai.ApiData.MasterCardMysekaiCanvasBonus x) =>
			{
				global::Sekai.MasterCard masterCard = _currCardData.MasterCard;
				return x.cardRarityType == masterCard.cardRarityType;
			});
			_selectedMemberIcon.Setup(_currCardData, null);
			_selectedMemberIcon.gameObject.SetActive(value: true);
			SetCardPerformance(masterCardMysekaiCanvasBonus.TotalPowerBonus);
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiBlueprintMysekaiCanvasRelation().Where((global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation x) =>
			{
				CanvasPreview canvasPreview = this;
				return x.mysekaiBlueprintId == canvasPreview._canvasID;
			}).FirstOrDefault((global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiCanvasRelation x) => global::CP.TextUtility.StringToEnum(x.cardRarityType, global::Sekai.MysekaiMaterialRarityType.rarity_1) == material.MysekaiMaterialRarityType)?.quantity ?? 1;
		}

		private void SetupMaterialCostList(int craftTargetId)
		{
			if ((from blueprint in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprints()
				where blueprint.MysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_canvas
				select blueprint).FirstOrDefault((global::Sekai.ApiData.MasterMysekaiBlueprint blueprint) => blueprint.craftTargetId == craftTargetId) != null)
			{
				SetupMaterialCostList(null);
			}
			else
			{
				global::CP.LogUtility.LogError($"MysekaiBlueprintが見つからない. \n craftTargetId:{craftTargetId}");
			}
		}

		private void SetupMaterialCostList(global::Sekai.ApiData.MasterMysekaiBlueprint masterBlueprint)
		{
			global::Sekai.CardThumbnailViewDataBase currCardData = _currCardData;
			global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost masterMysekaiBlueprintMysekaiMaterialCost = new global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost();
			if (currCardData != null)
			{
				_additionalMaterialCost = masterMysekaiBlueprintMysekaiMaterialCost;
				global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation masterMysekaiMaterialGameCharacterRelation = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterialGameCharacterRelation().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiMaterialGameCharacterRelation x) =>
				{
					global::Sekai.MasterCard masterCard = _currCardData.MasterCard;
					return x.gameCharacterId == masterCard.characterId;
				});
				global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost additionalMaterialCost = _additionalMaterialCost;
				additionalMaterialCost.mysekaiMaterialId = masterMysekaiMaterialGameCharacterRelation.mysekaiMaterialId;
				additionalMaterialCost.quantity = GetMaterialCost();
			}
			else
			{
				int canvasMaterialId = MysekaiCanvasUtility.CanvasMaterialId;
				masterMysekaiBlueprintMysekaiMaterialCost.quantity = 1;
				masterMysekaiBlueprintMysekaiMaterialCost.id = canvasMaterialId;
				_additionalMaterialCost = masterMysekaiBlueprintMysekaiMaterialCost;
			}
			MaterialCostList materialCostList = _materialCostList;
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>();
			list.Add(_additionalMaterialCost);
			materialCostList.SetupAdditionalMaterial(list, _craftCount);
			_isMemberMaterialEnough = _materialCostList.IsEnoughMaterialToCraft;
		}

		private void UpdateMaterialCostList(global::Sekai.ApiData.MasterMysekaiBlueprint masterBlueprint)
		{
			_materialCostList.Setup(masterBlueprint, _craftCount, false, _additionalMaterialCost);
		}
	}
}
