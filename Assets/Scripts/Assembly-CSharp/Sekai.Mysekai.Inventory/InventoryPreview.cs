using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Mysekai.ContentList;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class InventoryPreview : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _previewObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _emptyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsMarquee _nameMarqueeObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _fixtureObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.SystemFixtureIcon _systemFixtureIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _gridSizeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiBlueprint3DPreview _blueprint3DPreview;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _itemObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _itemPreview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _itemPreviewTextureLoader;

		[global::UnityEngine.SerializeField]
		private DescriptionView _descriptionView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _canNotRecycleInfo;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _recycleButton;

		private object _selectedObj;

		private int _selectedNum = 1;

		private global::UnityEngine.GameObject clone;

		private global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>[] _disassembleRewards;

		private global::Sekai.Mysekai.ContentList.ContentListType _contentListType;

		private global::System.Threading.CancellationTokenSource _previewSetupCts;

		public void Setup(object obj, global::Sekai.Mysekai.ContentList.ContentListType contentListType, global::System.Action<global::Sekai.SuiteUser> onDisassemble)
		{
			_contentListType = contentListType;
			global::Sekai.Mysekai.MysekaiInventoryUtility.OnDisassemble = onDisassemble;
			global::System.Delegate obj2 = global::System.Delegate.Combine(global::Sekai.Mysekai.MysekaiInventoryUtility.OnDisassemble, (global::System.Action<global::Sekai.SuiteUser>)((global::Sekai.SuiteUser suiteUser) =>
			{
				_recycleButton.interactable = true;
			}));
			global::System.Action<global::Sekai.SuiteUser> action;
			if (obj2 is null)
			{
				action = null;
			}
			else
			{
				action = obj2 as global::System.Action<global::Sekai.SuiteUser>;
				if (action == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			global::Sekai.Mysekai.MysekaiInventoryUtility.OnDisassemble = action;
			if (obj2 is not null && !(obj2 is global::System.Action<global::Sekai.SuiteUser>))
			{
				throw new global::System.InvalidCastException();
			}
			_selectedObj = obj;
			Setup();
		}

		private void Setup(object obj)
		{
			_selectedObj = obj;
			Setup();
		}

		public void Setup()
		{
			if (_selectedObj != null)
			{
				SetupPreviewAsync().Forget();
			}
			else
			{
				ShowEmpty();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupPreviewAsync()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _previewSetupCts);
			global::Sekai.Mysekai.ContentList.ContentListType contentListType = _contentListType;
			if ((uint)(contentListType + -6) <= 3u)
			{
				switch (contentListType + -6)
				{
				case global::Sekai.Mysekai.ContentList.ContentListType.Floor:
					await SetTool();
					break;
				case global::Sekai.Mysekai.ContentList.ContentListType.Fence:
					SetItem();
					break;
				case global::Sekai.Mysekai.ContentList.ContentListType.Road:
					SetMaterial();
					break;
				default:
					await SetFixture();
					break;
				}
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _previewSetupCts);
		}

		public void ShowEmpty()
		{
			_previewObject.SetActive(value: false);
			_recycleButton.SetActive(isActive: false);
			_canNotRecycleInfo.SetActive(value: false);
		}

		public void SetRecycleButtonAction(global::System.Action ChangeValueRecycle)
		{
			_recycleButton.RemoveAllAndAddListener(ChangeValueRecycle);
		}

		public void SetRecycleButtonState(bool state)
		{
			// SekaiMS: everything is owned ×9999 and nothing is disassembled: no recycle button, no "can't recycle" note.
			_recycleButton.SetActive(isActive: false);
			_canNotRecycleInfo.SetActive(value: false);
		}

		public void SetRecycleButtonEnable(bool state)
		{
			if (!SetRecycleButtonEnabledInTutorial())
			{
				_recycleButton.enabled = state;
				_recycleButton.interactable = state;
			}
		}

		private bool SetRecycleButtonEnabledInTutorial()
		{
			bool isTutorial = global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial;
			if (isTutorial)
			{
				_recycleButton.enabled = false;
			}
			return isTutorial;
		}

		public async global::Cysharp.Threading.Tasks.UniTask OpenDisassembleDialog()
		{
			try
			{
				object selectedObj = _selectedObj;
				if (selectedObj != null)
				{
					if (selectedObj is global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData)
					{
						await OpenFixtureDisassembleDialog();
					}
					else if (selectedObj is global::Sekai.UserResource)
					{
						await OpenOtherDisassembleDialog();
					}
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Mysekai.MysekaiInventoryUserDataNullException)
				{
					global::CP.LogUtility.LogException(ex);
					return;
				}
				throw ex;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OpenFixtureDisassembleDialog()
		{
			global::Sekai.UI.CustomButton recycleButton = _recycleButton;
			_selectedNum = 1;
			recycleButton.interactable = false;
			global::Sekai.Mysekai.MysekaiInventoryUtility.ViewData viewData = global::Sekai.Mysekai.MysekaiInventoryUtility.GetViewData(_selectedObj);
			global::Sekai.UIPartsSelectNumberItemCell.ViewData viewData2 = new global::Sekai.UIPartsSelectNumberItemCell.ViewData(viewData.Id, viewData.Quantity, viewData.Name, 0, _selectedNum);
			viewData2.UserResource = new global::Sekai.UserResource(viewData.Id, global::Sekai.Constants.ResourceType.mysekai_fixture, 1, viewData.Quantity);
			global::Sekai.MysekaiInventoryScrapFixtureDialog mysekaiInventoryScrapFixtureDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.MysekaiInventoryScrapFixtureDialog>(global::Sekai.DialogType.MysekaiInventoryScrapFixtureDialog, OnClickOKMysekaiInventoryScrapFixtureDialog, SetEnableRecycleButton);
			string description = global::Sekai.WordingManager.Get("WORD_DiSASSEMBLE_FIXTURE_CONFIRM");
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = _selectedObj as global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData;
			fixtureThumbnailData.quantity = viewData.Quantity;
			await mysekaiInventoryScrapFixtureDialog.Setup(viewData2, description, fixtureThumbnailData, _selectedNum);
		}

		private void OnClickOKMysekaiInventoryScrapFixtureDialog()
		{
			global::Sekai.Mysekai.MysekaiInventoryUtility.SendDisassembleApi(_selectedObj, _contentListType, SetEnableRecycleButton).Forget();
		}

		private void SetEnableRecycleButton()
		{
			_recycleButton.interactable = true;
		}

		private async global::Cysharp.Threading.Tasks.UniTask OpenOtherDisassembleDialog()
		{
			object selectedObj = _selectedObj;
			global::Sekai.UserResource userResource = ((selectedObj == null || !(selectedObj is global::Sekai.UserResource)) ? null : (selectedObj as global::Sekai.UserResource));
			global::Sekai.UI.CustomButton recycleButton = _recycleButton;
			_selectedNum = 1;
			recycleButton.interactable = false;
			global::Sekai.Mysekai.MysekaiInventoryUtility.ViewData viewData = global::Sekai.Mysekai.MysekaiInventoryUtility.GetViewData(_selectedObj);
			global::Sekai.UIPartsSelectNumberItemCell.ViewData viewData2 = new global::Sekai.UIPartsSelectNumberItemCell.ViewData(viewData.Id, viewData.Quantity, viewData.Name, 0, _selectedNum);
			viewData2.UserResource = new global::Sekai.UserResource(viewData.Id, userResource.ResourceType, 1, viewData.Quantity);
			global::Sekai.MysekaiInventoryScrapFixtureDialog mysekaiInventoryScrapFixtureDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.MysekaiInventoryScrapFixtureDialog>(global::Sekai.DialogType.MysekaiInventoryRecycleMaterialDialog, OnClickOKMysekaiInventoryScrapFixtureDialog, SetEnableRecycleButton);
			string description;
			string word;
			string title;
			if (_contentListType == global::Sekai.Mysekai.ContentList.ContentListType.Material)
			{
				description = global::Sekai.WordingManager.Get("WORD_RECYCLE_MATERIAL_CONFIRM");
				word = global::Sekai.WordingManager.Get("WORD_ELEMENT_COUNT");
				title = global::Sekai.WordingManager.Get("WORD_RECYCLE_MATERIAL");
			}
			else
			{
				description = global::Sekai.WordingManager.Get("WORD_RECYCLE_TOOL_CONFIRM");
				word = global::Sekai.WordingManager.Get("WORD_TOOL_COUNT");
				title = global::Sekai.WordingManager.Get("WORD_RECYCLE_TOOL");
			}
			await mysekaiInventoryScrapFixtureDialog.Setup(viewData2, description, word, title, GetResourceBoxDetail(userResource), _selectedNum);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetFixture()
		{
			_previewObject.SetActive(value: true);
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = _selectedObj as global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData;
			if (fixtureThumbnailData.MasterFixture.FixtureType == global::Sekai.MysekaiFixtureType.plant)
			{
				SetPlant();
				return;
			}
			global::Sekai.ApiData.MasterMysekaiFixture master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureThumbnailData.MasterFixture.id);
			RefreshNameText(master?.name);
			_itemObject.SetActive(value: false);
			_itemPreviewTextureLoader.Unload();
			_fixtureObject.SetActive(value: true);
			_systemFixtureIcon.Setup(master).Forget();
			_gridSizeText.text = global::Sekai.Mysekai.MysekaiFixtureUtility.GetGridSizeText(master);
			_gridSizeText.transform.parent.gameObject.SetActive(!_gridSizeText.text.IsNullOrEmpty());
			_blueprint3DPreview.gameObject.SetActive(value: true);
			_descriptionView.gameObject.SetActive(value: true);
			global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(fixtureThumbnailData.MasterFixture.id);
			if (mysekaiBlueprint == null)
			{
				await _blueprint3DPreview.SetupAsync(fixtureThumbnailData.MasterFixture, 1);
			}
			else
			{
				global::Sekai.Mysekai.FixtureColorData colorData = fixtureThumbnailData.ColorData;
				bool flag;
				int num;
				if (colorData == null)
				{
					flag = false;
					num = 0;
				}
				else
				{
					int? num2 = colorData.ColorTextureId;
					bool hasValue = num2.HasValue;
					num = num2.GetValueOrDefault();
					flag = hasValue;
				}
				bool hasValue2 = ((int?)fixtureThumbnailData.cardId).HasValue;
				global::Sekai.Mysekai.MysekaiBlueprint3DPreview blueprint3DPreview = _blueprint3DPreview;
				if (!hasValue2)
				{
					await blueprint3DPreview.SetupAsync(mysekaiBlueprint, (!flag) ? 1 : num);
				}
				else
				{
					await blueprint3DPreview.SetupCanvasAsync(canvasId: mysekaiBlueprint.craftTargetId, cardId: ((int?)fixtureThumbnailData.cardId).GetValueOrDefault(), token: _previewSetupCts.Token, isTraining: (bool?)fixtureThumbnailData.isSpecialTraining == true, isNeedRotator: false);
				}
			}
			global::Sekai.UI.UIPartsHashTagViewModel[] hashTagViewModels = GenerateTagViewModels(master);
			_descriptionView.Setup(hashTagViewModels);
		}

		private void RefreshNameText(string nameString)
		{
			_nameText.SetText(nameString);
			_nameText.ForceRebuildLayout();
			_nameMarqueeObject.SetActive(isActive: true);
			global::Sekai.UI.UIPartsMarquee nameMarqueeObject = _nameMarqueeObject;
			nameMarqueeObject.EnableMarquee = nameMarqueeObject.NeedsMarqueeMoveWidth();
			global::Sekai.UI.UIPartsMarquee nameMarqueeObject2 = _nameMarqueeObject;
			if (nameMarqueeObject2.EnableMarquee)
			{
				nameMarqueeObject2.Init();
			}
		}

		public void RefreshDescriptionView()
		{
			object selectedObj = _selectedObj;
			if (selectedObj != null && selectedObj is global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData)
			{
				global::Sekai.UI.UIPartsHashTagViewModel[] hashTagViewModels = GenerateTagViewModels(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture((selectedObj as global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData).MasterFixture.id));
				_descriptionView.Refresh(hashTagViewModels);
			}
		}

		private global::Sekai.UI.UIPartsHashTagViewModel[] GenerateTagViewModels(global::Sekai.ApiData.MasterMysekaiFixture master)
		{
			return global::Sekai.Mysekai.MysekaiFixtureTagUtility.CreateHashTagViewModels(master, global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.Inventory).TagIds, OnSelectedTag);
		}

		private void OnSelectedTag(global::Sekai.UI.UIPartsHashTagViewModel tagViewModel)
		{
			global::Sekai.Mysekai.MysekaiFixtureFilteredData mysekaiFixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.Inventory);
			mysekaiFixtureFilteredData.SetData(tagViewModel.TagId);
			global::Sekai.Mysekai.FixtureFilterSettingChangedEventData eventData = new global::Sekai.Mysekai.FixtureFilterSettingChangedEventData(mysekaiFixtureFilteredData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.FixtureFilterSettingChanged, eventData);
		}

		private void SetMaterial()
		{
			_previewObject.SetActive(value: true);
			object selectedObj = _selectedObj;
			global::Sekai.MasterDataManager instance;
			if (selectedObj != null)
			{
				if (!(selectedObj is global::Sekai.UserResource))
				{
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					throw new global::System.NullReferenceException();
				}
				global::Sekai.UserResource userResource = selectedObj as global::Sekai.UserResource;
				global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(userResource.resourceId);
				RefreshNameText(masterMysekaiMaterial?.name);
				_fixtureObject.SetActive(value: false);
				_systemFixtureIcon.SetActive(value: false);
				_blueprint3DPreview.gameObject.SetActive(value: false);
				_itemObject.SetActive(value: true);
				_descriptionView.gameObject.SetActive(value: true);
				_descriptionView.Setup(userResource.resourceId, userResource.resourceType, masterMysekaiMaterial.description, masterMysekaiMaterial.mysekaiSiteIds);
				string iconAssetbundleName = masterMysekaiMaterial.iconAssetbundleName;
				string mysekaiMaterialPreview = global::Sekai.AssetBundleNames.GetMysekaiMaterialPreview(iconAssetbundleName);
				_itemPreviewTextureLoader.Unload();
				_itemPreviewTextureLoader.Load(mysekaiMaterialPreview, iconAssetbundleName, ItemPreviewTextureLoadOnSuccess);
				return;
			}
			instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			throw new global::System.NullReferenceException();
		}

		private void ItemPreviewTextureLoadOnSuccess(global::Sekai.AssetManager.BundleElement onSuccess)
		{
			_itemPreview.SetNativeSize();
		}

		private void SetPlant()
		{
			_previewObject.SetActive(value: true);
			object selectedObj = _selectedObj;
			global::Sekai.MasterDataManager instance;
			if (selectedObj != null)
			{
				if (!(selectedObj is global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData))
				{
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					throw new global::System.NullReferenceException();
				}
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture((selectedObj as global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData).MasterFixture.id);
				RefreshNameText(masterFixture?.name);
				_fixtureObject.SetActive(value: false);
				_systemFixtureIcon.SetActive(value: false);
				_blueprint3DPreview.gameObject.SetActive(value: false);
				_itemObject.SetActive(value: true);
				_descriptionView.gameObject.SetActive(value: true);
				_gridSizeText.text = global::Sekai.Mysekai.MysekaiFixtureUtility.GetGridSizeText(masterFixture);
				_gridSizeText.transform.parent.gameObject.SetActive(!_gridSizeText.text.IsNullOrEmpty());
				global::Sekai.UI.UIPartsHashTagViewModel[] hashTagViewModels = GenerateTagViewModels(masterFixture);
				_descriptionView.Setup(hashTagViewModels);
				string fileName = string.Format("{0}_{1}", masterFixture.assetbundleName, masterFixture.id);
				string mysekaiFixturePlantPreviewImage = global::Sekai.AssetBundleNames.GetMysekaiFixturePlantPreviewImage(masterFixture.assetbundleName, masterFixture.id);
				_itemPreviewTextureLoader.Unload();
				_itemPreviewTextureLoader.Load(mysekaiFixturePlantPreviewImage, fileName, ItemPreviewTextureLoadOnSuccess);
				return;
			}
			instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			throw new global::System.NullReferenceException();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetTool()
		{
			_itemObject.SetActive(value: false);
			_previewObject.SetActive(value: true);
			_itemPreviewTextureLoader.Unload();
			object selectedObj = _selectedObj;
			global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(((selectedObj == null || !(selectedObj is global::Sekai.UserResource)) ? null : (selectedObj as global::Sekai.UserResource)).resourceId);
			RefreshNameText(mysekaiTool?.name);
			_fixtureObject.SetActive(value: false);
			_systemFixtureIcon.SetActive(value: false);
			_gridSizeText.text = "";
			_blueprint3DPreview.gameObject.SetActive(value: true);
			_descriptionView.gameObject.SetActive(value: true);
			_descriptionView.Setup(mysekaiTool.description);
			global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(global::Sekai.MysekaiCraftType.mysekai_tool, mysekaiTool.id);
			await _blueprint3DPreview.SetupAsync(mysekaiBlueprint, 0);
		}

		private void SetItem()
		{
			_previewObject.SetActive(value: true);
			object selectedObj = _selectedObj;
			global::Sekai.MasterDataManager instance;
			if (selectedObj != null)
			{
				if (!(selectedObj is global::Sekai.UserResource))
				{
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					throw new global::System.NullReferenceException();
				}
				global::Sekai.ApiData.MasterMysekaiItem mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem((selectedObj as global::Sekai.UserResource).resourceId);
				RefreshNameText(mysekaiItem?.name);
				_fixtureObject.SetActive(value: false);
				_systemFixtureIcon.SetActive(value: false);
				_blueprint3DPreview.gameObject.SetActive(value: false);
				_itemObject.SetActive(value: true);
				_descriptionView.gameObject.SetActive(value: true);
				_descriptionView.Setup(mysekaiItem.description);
				string iconAssetbundleName = mysekaiItem.iconAssetbundleName;
				string mysekaiItemPreview = global::Sekai.AssetBundleNames.GetMysekaiItemPreview(iconAssetbundleName);
				_itemPreviewTextureLoader.Unload();
				_itemPreviewTextureLoader.Load(mysekaiItemPreview, iconAssetbundleName, ItemPreviewTextureLoadOnSuccess);
				return;
			}
			instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			throw new global::System.NullReferenceException();
		}

		private global::Sekai.ResourceBoxDetail GetResourceBoxDetail(global::Sekai.UserResource resource)
		{
			global::Sekai.ApiData.MasterMysekaiRecycleResource masterMysekaiRecycleResource = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRecycleResource(resource.resourceId, resource.resourceType);
			global::Sekai.ResourceBoxDetail resourceBoxDetail;
			if (masterMysekaiRecycleResource != null)
			{
				global::Sekai.MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("mysekai_recycle", masterMysekaiRecycleResource.resourceBoxId);
				if (masterResourceBox != null)
				{
					if (masterResourceBox.IsExistDetails())
					{
						resourceBoxDetail = masterResourceBox.details[0];
						if (resourceBoxDetail == null)
						{
							global::CP.LogUtility.LogError("ResourceBoxDetailデータありません  resourceBoxID" + masterMysekaiRecycleResource.resourceBoxId);
							resourceBoxDetail = null;
						}
					}
					else
					{
						global::CP.LogUtility.LogError("ResourceBoxDetailデータありません  resourceBoxID" + masterMysekaiRecycleResource.resourceBoxId);
						resourceBoxDetail = null;
					}
				}
				else
				{
					global::CP.LogUtility.LogError("ResourceBoxDetailデータありません  resourceBoxID" + masterMysekaiRecycleResource.resourceBoxId);
					resourceBoxDetail = null;
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"リサイクルコインのマスタデータがありません  ResourceID:{resource.resourceId}, ResourceType:{resource.resourceType}");
				resourceBoxDetail = null;
			}
			return resourceBoxDetail;
		}

		public void Release()
		{
			_blueprint3DPreview.Dispose();
			_itemPreviewTextureLoader.Unload();
			global::Sekai.Mysekai.MysekaiInventoryUtility.OnDisassemble = null;
		}
	}
}
