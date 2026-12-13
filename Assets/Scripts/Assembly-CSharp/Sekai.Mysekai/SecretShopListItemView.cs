using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class SecretShopListItemView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const float BASE_BG_IMAGE_ALPHA = 0.3f;

		private const float BAR_CODE_BG_IMAGE_ALPHA = 0.6f;

		private const string BASE_SPRITE_NAME = "btn_secretshop_r16_dbl";

		private const string DAILY_TYPE_TEXTURE_NAME = "label_secretshop_daily";

		private const string WEEKLY_TYPE_TEXTURE_NAME = "label_secretshop_weekly";

		private const string LIMITED_TYPE_TEXTURE_NAME = "label_secretshop_limited";

		private const string HAS_BLUEPRINT_LABEL_TEXTURE_NAME = "label_mark_property_blueprint";

		private const string SOLDOUT_LABEL_SPRITE_NAME = "label_soldout_tag";

		private const string BASE_BG_TEXTURE_NAME = "bg_package_wh";

		private const string BAR_CODE_TEXTURE = "img_barcode_wh_h56";

		private const string WEEKLY_ITEM_COLOR = "#98CDFF";

		private const string DAILY_ITEM_COLOR = "#7ED";

		private const string LIMITED_ITEM_COLOR = "#F7A";

		private const string RESOURCE_ITEM_COLOR = "#7ED";

		[global::UnityEngine.SerializeField]
		private MysekaiBlueprint3DPreview _blueprint3DPreview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _previewFixedImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _dailyWeekylyTypeRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _shopItemNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _consumeJewelQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBlueprintIcon _blueprintIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _hasBlueprintCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _disabledCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _soldOutCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _baseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _baseBGImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _barCodeBGImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _barCodeImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _hasBlueprintLabelRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _soldOutLabelImage;

		private string _loadedThumbnailBundleName;

		private global::UnityEngine.Texture2D _generatedPreviewTexture;

		private global::System.Threading.CancellationTokenSource _previewCancellationTokenSource;

		private static readonly global::System.Threading.SemaphoreSlim PreviewCaptureSemaphore = new global::System.Threading.SemaphoreSlim(1, 1);

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _quantityText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _exchangeLimitObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _remainingCountText;

		public void Setup(SecretShopListItemViewModel secretShopListItemViewModel)
		{
			_shopItemNameText.SetText(secretShopListItemViewModel.ShopItemName);
			int consumeJewelQuantity = secretShopListItemViewModel.ConsumeJewelQuantity;
			_consumeJewelQuantityText.SetText(consumeJewelQuantity.ToString());
			_blueprintIcon.Setup();
			if (secretShopListItemViewModel.IsResourceItem)
			{
				SetupResourceItem(secretShopListItemViewModel);
			}
			else
			{
				SetupBlueprintItem(secretShopListItemViewModel);
			}
		}

		private void SetupBlueprintItem(SecretShopListItemViewModel viewModel)
		{
			SetupPreviewAsync(viewModel.MasterMysekaiBlueprint).Forget();
			_blueprintIcon.Show();
			_hasBlueprintCanvasGroup.alpha = (viewModel.HasBlueprint ? 1f : 0f);
			_disabledCanvasGroup.alpha = (viewModel.IsAvailable ? 0f : 1f);
			_soldOutCanvasGroup.alpha = (viewModel.IsBought ? 1f : 0f);
			SetupSelectedButton(!viewModel.IsBought, viewModel.InvokeOnSelected);
			_quantityText.SetActive(value: false);
			_exchangeLimitObject.SetActive(value: false);
			SetupBaseVisual(viewModel.BlueprintShopItemLotteryType switch
			{
				global::Sekai.MysekaiBlueprintShopItemLotteryType.daily => "#7ED", 
				global::Sekai.MysekaiBlueprintShopItemLotteryType.weekly => "#98CDFF", 
				_ => string.Empty, 
			});
			_dailyWeekylyTypeRawImage.gameObject.SetActive(value: true);
			_dailyWeekylyTypeRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", (viewModel.BlueprintShopItemLotteryType != global::Sekai.MysekaiBlueprintShopItemLotteryType.weekly) ? "label_secretshop_daily" : "label_secretshop_weekly");
		}

		private void SetupResourceItem(SecretShopListItemViewModel viewModel)
		{
			SetupResourceThumbnail(viewModel.ThumbnailDetail);
			_blueprintIcon.Hide();
			_hasBlueprintCanvasGroup.alpha = 0f;
			_disabledCanvasGroup.alpha = (viewModel.IsAvailable ? 0f : 1f);
			bool isUnlimited = viewModel.IsUnlimited;
			_soldOutCanvasGroup.alpha = (isUnlimited ? 0f : ((viewModel.RemainingExchangeCount >= 1) ? 0f : 1f));
			SetupSelectedButton(viewModel.IsAvailable, viewModel.InvokeOnSelected);
			global::Sekai.ResourceBoxDetail thumbnailDetail = viewModel.ThumbnailDetail;
			global::Sekai.UI.CustomTextMesh quantityText = _quantityText;
			global::Sekai.Constants.ResourceType resourceType = thumbnailDetail.ResourceType;
			quantityText.SetActive(resourceType != global::Sekai.Constants.ResourceType.mysekai_tool);
			if (resourceType != global::Sekai.Constants.ResourceType.mysekai_tool)
			{
				global::Sekai.UI.CustomTextMesh quantityText2 = _quantityText;
				object[] array = new object[1];
				object obj = viewModel.ThumbnailDetail.resourceQuantity;
				if (obj != null)
				{
					array[0] = obj;
					quantityText2.SetText(global::Sekai.WordingManager.GetFormat("WORD_SECRET_SHOP_RESOURCE_QUANTITY", array));
				}
				else
				{
					array[0] = obj;
					quantityText2.SetText(global::Sekai.WordingManager.GetFormat("WORD_SECRET_SHOP_RESOURCE_QUANTITY", array));
				}
			}
			_exchangeLimitObject.SetActive(!viewModel.IsUnlimited);
			_remainingCountText.SetText(global::Sekai.WordingManager.GetFormat("WORD_SECRET_SHOP_EXCHANGE_LIMIT", viewModel.RemainingExchangeCount));
			SetupBaseVisual(viewModel.IsUnlimited ? "#7ED" : "#F7A");
			_dailyWeekylyTypeRawImage.gameObject.SetActive(!viewModel.IsUnlimited);
			if (!viewModel.IsUnlimited)
			{
				_dailyWeekylyTypeRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "label_secretshop_limited");
			}
		}

		private void SetupBaseVisual(string baseBgColorCode)
		{
			_baseImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_secret_shop", "btn_secretshop_r16_dbl");
			_baseImage.type = global::UnityEngine.UI.Image.Type.Sliced;
			_baseBGImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_secret_shop", "bg_package_wh");
			_baseBGImage.type = global::UnityEngine.UI.Image.Type.Sliced;
			_baseBGImage.color = global::Sekai.ColorUtility.ColorCodeToColor(baseBgColorCode);
			_baseBGImage.Alpha = 0.3f;
			global::Sekai.UI.CustomImage baseBGImage = _baseBGImage;
			_barCodeBGImage.color = baseBGImage.color;
			_barCodeBGImage.Alpha = 0.6f;
			_barCodeImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "img_barcode_wh_h56");
			_hasBlueprintLabelRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "label_mark_property_blueprint");
			_soldOutLabelImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_secret_shop", "label_soldout_tag");
			_soldOutLabelImage.type = global::UnityEngine.UI.Image.Type.Sliced;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupPreviewAsync(global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _previewCancellationTokenSource);
			global::System.Threading.CancellationToken ct = _previewCancellationTokenSource.Token;
			DestroyGeneratedPreviewTexture();
			_blueprint3DPreview.gameObject.SetActive(value: true);
			_previewFixedImage.enabled = false;
			try
			{
				await PreviewCaptureSemaphore.WaitAsync(ct);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
			try
			{
				global::UnityEngine.Texture2D texture2D = await _blueprint3DPreview.CreateTextureAsync(masterMysekaiBlueprint, 1, isNeedRotator: true, ct);
				if (!ct.IsCancellationRequested && !global::CP.GameObjectUtility.IsNull(_previewFixedImage))
				{
					if (!(texture2D == null))
					{
						_generatedPreviewTexture = texture2D;
						_previewFixedImage.texture = _generatedPreviewTexture;
						_previewFixedImage.enabled = true;
						_blueprint3DPreview.Dispose();
					}
				}
				else if (texture2D != null)
				{
					UnityEngine.Object.Destroy(texture2D);
				}
			}
			finally
			{
				PreviewCaptureSemaphore.Release();
			}
		}

		private void DestroyGeneratedPreviewTexture()
		{
			if (_generatedPreviewTexture == null)
			{
				return;
			}
			if (!global::CP.GameObjectUtility.IsNull(_previewFixedImage))
			{
				if (!(_previewFixedImage.texture == _generatedPreviewTexture))
				{
					UnityEngine.Object.Destroy(_generatedPreviewTexture);
					_generatedPreviewTexture = null;
					return;
				}
				_previewFixedImage.texture = null;
			}
			UnityEngine.Object.Destroy(_generatedPreviewTexture);
			_generatedPreviewTexture = null;
		}

		private void SetupResourceThumbnail(global::Sekai.ResourceBoxDetail detail)
		{
			string bundleName;
			string assetName;
			if (detail.ResourceType == global::Sekai.Constants.ResourceType.mysekai_tool)
			{
				global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(global::Sekai.MysekaiCraftType.mysekai_tool, detail.resourceId);
				if (mysekaiBlueprint != null)
				{
					SetupPreviewAsync(mysekaiBlueprint).Forget();
				}
			}
			else if (MysekaiSecretShopUtility.TryGetResourceThumbnailAsset(detail, out bundleName, out assetName))
			{
				LoadThumbnailTexture(bundleName, assetName);
			}
		}

		private void LoadThumbnailTexture(string assetBundleName, string assetName)
		{
			DestroyGeneratedPreviewTexture();
			UnloadThumbnailTexture();
			_loadedThumbnailBundleName = assetBundleName;
			_blueprint3DPreview.gameObject.SetActive(value: false);
			_previewFixedImage.enabled = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAndDownload(assetBundleName, assetName, doCache: true, showDLIndicator: false, OnLoadedThumbnailTexture);
		}

		private void OnLoadedThumbnailTexture(global::Sekai.AssetManager.BundleElement bundleElement)
		{
			if (!global::CP.GameObjectUtility.IsNull(_previewFixedImage) && bundleElement.LoadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.Success)
			{
				global::Sekai.UI.CustomRawImage previewFixedImage = _previewFixedImage;
				UnityEngine.Object loadedResource = bundleElement.LoadedResource;
				previewFixedImage.texture = ((loadedResource is null) ? null : (loadedResource as global::UnityEngine.Texture2D));
				_previewFixedImage.enabled = true;
			}
		}

		private void UnloadThumbnailTexture()
		{
			if (!string.IsNullOrEmpty(_loadedThumbnailBundleName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_loadedThumbnailBundleName);
				_loadedThumbnailBundleName = null;
			}
		}

		private void SetupSelectedButton(bool isSelectable, global::System.Action onSelected)
		{
			global::Sekai.UI.CustomButton selectedButton = _selectedButton;
			if (isSelectable)
			{
				selectedButton.enabled = true;
				_selectedButton.RemoveAllAndAddListener(() =>
				{
					onSelected();
				});
			}
			else
			{
				selectedButton.enabled = false;
				_selectedButton.RemoveAllListeners();
			}
		}

		public void Dispose()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _previewCancellationTokenSource);
			DestroyGeneratedPreviewTexture();
			UnloadThumbnailTexture();
			_blueprint3DPreview.Dispose();
		}

		private void OnDestroy()
		{
			Dispose();
		}
	}
}
