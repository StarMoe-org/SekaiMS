using System;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.Inventory;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public class FixtureDescription : FixtureDescriptionPage
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _gridSizeText;

		[global::UnityEngine.SerializeField]
		private MysekaiBlueprint3DPreview _blueprint3DPreview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Inventory.HashTagListView _hashTagListView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Inventory.RecycleLabel _recycleLabel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _upperContentNode;

		[global::UnityEngine.SerializeField]
		private SystemFixtureIcon _systemFixtureIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _layoutCostRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _layoutCostText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _fixtureBonusText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _fixtureBonusRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _itemPreview;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_itemPreview")]
		private global::Sekai.UI.CustomRawImage _itemImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _textureLoader;

		private int _fixtureId;

		private int _textureId;

		private int _cardId;

		private bool _isSpecialTraining;

		private global::System.Action _onClose;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(int fixtureId, int textureId, global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus, global::System.Action onClose)
		{
			_fixtureId = fixtureId;
			_textureId = textureId;
			_onClose = onClose;
			SetupFixtureBonus(masterFixtureBonus);
			await SetFixture();
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup(int fixtureId, int cardId, bool isSpecialTraining, global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus, global::System.Action onClose)
		{
			_fixtureId = fixtureId;
			_cardId = cardId;
			_isSpecialTraining = isSpecialTraining;
			_onClose = onClose;
			SetupFixtureBonus(masterFixtureBonus);
			await SetFixture();
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupCanvas(int fixtureId, int cardId, int textureId, string characterName, bool isSpecialTraining, int canvasBonusValue, string cardName, global::System.Action onClose)
		{
			_fixtureId = fixtureId;
			_textureId = textureId;
			_cardId = cardId;
			_isSpecialTraining = isSpecialTraining;
			_onClose = onClose;
			_fixtureBonusText.text = global::CP.TextUtility.FormatText(global::Sekai.WordingManager.Get("WORD_CANVAS_BONUS_DESCRIPTION"), cardName, characterName, canvasBonusValue);
			await SetFixture();
		}

		public void SetHashTagSE(global::Sekai.UI.SeType seType)
		{
			_hashTagListView.SetSEType(seType);
		}

		private void SetupFixtureBonus(global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterFixtureBonus)
		{
			global::UnityEngine.GameObject gameObject = _fixtureBonusRoot.gameObject;
			if (masterFixtureBonus != null)
			{
				gameObject.SetActive(value: true);
				global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup[] mysekaiFixtureGameCharacterGroupsById = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterGroupsById(masterFixtureBonus.MysekaiFixtureGameCharacterGroupId);
				if (mysekaiFixtureGameCharacterGroupsById != null)
				{
					global::Sekai.ApiData.MasterMysekaiFixtureGameCharacterGroup masterMysekaiFixtureGameCharacterGroup = mysekaiFixtureGameCharacterGroupsById.FirstOrDefault();
					if (masterMysekaiFixtureGameCharacterGroup != null)
					{
						string characterFullName = global::Sekai.CharacterUtility.GetCharacterFullName(masterMysekaiFixtureGameCharacterGroup.gameCharacterId);
						global::Sekai.UI.CustomTextMesh fixtureBonusText = _fixtureBonusText;
						string text = global::Sekai.WordingManager.Get("WORD_FIXTURE_BONUS_DESCRIPTION");
						object[] array = new object[2] { characterFullName, null };
						object obj = masterFixtureBonus.BonusRatePercentage;
						if (obj != null)
						{
							array[1] = obj;
							fixtureBonusText.text = global::CP.TextUtility.FormatText(text, array);
						}
						else
						{
							array[1] = obj;
							fixtureBonusText.text = global::CP.TextUtility.FormatText(text, array);
						}
						return;
					}
				}
				global::CP.LogUtility.LogError($"MasterMysekaiFixtureGameCharacterGroupがnull mysekaiFixtureGameCharacterGroupId: {masterFixtureBonus.MysekaiFixtureGameCharacterGroupId}");
				_fixtureBonusRoot.gameObject.SetActive(value: false);
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}

		private void SetupLayoutCost(global::Sekai.ApiData.MasterMysekaiFixture mysekaiFixture)
		{
			global::UnityEngine.GameObject gameObject = _layoutCostText.gameObject;
			if (mysekaiFixture != null)
			{
				gameObject.SetActive(value: true);
				_layoutCostText.text = MysekaiFixtureUtility.GetLayoutCostText(mysekaiFixture);
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetFixture()
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_fixtureId);
			_systemFixtureIcon.Setup(masterFixture).Forget();
			_nameText.text = masterFixture.name;
			_gridSizeText.text = MysekaiFixtureUtility.GetGridSizeText(masterFixture);
			_gridSizeText.transform.parent.gameObject.SetActive(!_gridSizeText.text.IsNullOrEmpty());
			global::Sekai.UI.UIPartsHashTagViewModel[] viewModels = MysekaiFixtureTagUtility.CreateHashTagViewModels(masterFixture, global::System.Array.Empty<int>(), OnSelectedTag);
			_hashTagListView.Setup(viewModels).Forget();
			_recycleLabel.Setup(masterFixture.isDisassembled);
			SetupLayoutCost(masterFixture);
			bool active = _gridSizeText.transform.parent.gameObject.activeSelf || _recycleLabel.gameObject.activeSelf;
			_upperContentNode.SetActive(active);
			if (masterFixture.FixtureType == global::Sekai.MysekaiFixtureType.plant)
			{
				SetPlantPreview(masterFixture);
			}
			else
			{
				await SetFixturePreview(masterFixture);
			}
		}

		private void SetPlantPreview(global::Sekai.ApiData.MasterMysekaiFixture master)
		{
			_blueprint3DPreview.gameObject.SetActive(value: false);
			_itemPreview.SetActive(value: false);
			string fileName = string.Format("{0}_{1}", master.assetbundleName, master.id);
			string mysekaiFixturePlantPreviewImage = global::Sekai.AssetBundleNames.GetMysekaiFixturePlantPreviewImage(master.assetbundleName, master.id);
			_textureLoader.Unload();
			_textureLoader.Load(mysekaiFixturePlantPreviewImage, fileName, OnSuccess);
		}

		private void OnSuccess(global::Sekai.AssetManager.BundleElement _)
		{
			_itemImage.SetNativeSize();
			_itemPreview.SetActive(value: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetFixturePreview(global::Sekai.ApiData.MasterMysekaiFixture master)
		{
			_itemPreview.SetActive(value: false);
			if (master == null)
			{
				return;
			}
			int cardId = _cardId;
			if (cardId != 0)
			{
				await _blueprint3DPreview.SetupCanvasAsync(master.id, cardId, _isSpecialTraining, isNeedRotator: false);
			}
			else
			{
				global::Sekai.MysekaiFixtureType fixtureType = master.FixtureType;
				global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint((global::Sekai.MysekaiCraftType)((((fixtureType == global::Sekai.MysekaiFixtureType.canvas) ? 1 : 0) & 1) << 1), master.id);
				MysekaiBlueprint3DPreview blueprint3DPreview = _blueprint3DPreview;
				if (mysekaiBlueprint == null)
				{
					await blueprint3DPreview.SetupAsync(master, 1, isNeedRotator: false);
				}
				else
				{
					await blueprint3DPreview.SetupAsync(mysekaiBlueprint, _textureId, isNeedRotator: false);
				}
			}
			if (!global::CP.GameObjectUtility.IsNull(_blueprint3DPreview) && !global::CP.GameObjectUtility.IsNull(gameObject))
			{
				_blueprint3DPreview.gameObject.SetActive(value: true);
			}
		}

		private void OnSelectedTag(global::Sekai.UI.UIPartsHashTagViewModel tagViewModel)
		{
			if (TryGetSearchTargetType(out var searchTargetType))
			{
				MysekaiFixtureFilteredData mysekaiFixtureFilteredData = MysekaiFixtureFilteredData.LoadFromStorage(searchTargetType);
				mysekaiFixtureFilteredData.SetData(tagViewModel.TagId);
				FixtureFilterSettingChangedEventData eventData = new FixtureFilterSettingChangedEventData(mysekaiFixtureFilteredData);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.FixtureFilterSettingChanged, eventData);
				_onClose();
			}
		}

		private static bool TryGetSearchTargetType(out MysekaiFixtureFilteredData.SearchTargetType searchTargetType)
		{
			MysekaiFixtureFilteredData.SearchTargetType searchTargetType2;
			bool result;
			switch (global::Sekai.ScreenManager.Instance.GetCurrentUIScreenType())
			{
			case global::Sekai.MenuScreenType.MysekaiInventory:
				searchTargetType2 = MysekaiFixtureFilteredData.SearchTargetType.Inventory;
				result = true;
				break;
			default:
				searchTargetType2 = MysekaiFixtureFilteredData.SearchTargetType.Craft;
				result = false;
				break;
			case global::Sekai.MenuScreenType.MysekaiCraft:
				searchTargetType2 = MysekaiFixtureFilteredData.SearchTargetType.Craft;
				result = true;
				break;
			case global::Sekai.MenuScreenType.SiteEditMode:
				searchTargetType2 = MysekaiFixtureFilteredData.SearchTargetType.SiteEdit;
				result = true;
				break;
			}
			searchTargetType = searchTargetType2;
			return result;
		}

		private void OnDestroy()
		{
			_textureLoader.Unload();
			_blueprint3DPreview.Dispose();
		}
	}
}
