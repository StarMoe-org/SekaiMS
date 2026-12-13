using System;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Mysekai.Inventory;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class SecretShopItemDetailView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string RESOURCE_NOTATION_WORDING_KEY = "MSG_SECRET_SHOP_RESOURCE_NOTATION";

		private const string RESOURCE_EXCHANGE_LIMIT_NOTATION_WORDING_KEY = "MSG_SECRET_SHOP_RESOURCE_EXCHANGE_LIMIT_NOTATION";

		[global::UnityEngine.SerializeField]
		private SecretShopHeaderView _headerView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private MysekaiBlueprintPreview _blueprintPreview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _resourceItemPreviewTextureLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _resourceItemQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _pageTitleText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _blueprintNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsMarquee _blueprintName;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _blueprintContentRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _resourceAndToolContentRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _gridSizeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _layoutCostText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Inventory.DescriptionView _descriptionView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _resourceAndToolDescriptionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _resourceAndToolPossessionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _consumeJewelQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _notationText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _hasBlueprintBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		[global::UnityEngine.SerializeField]
		private MysekaiCharacterReactionCountView _reactionCountView;

		public void Setup()
		{
			_headerView.Setup();
		}

		public void Refresh(SecretShopItemDetailViewModel viewModel)
		{
			if (viewModel != null)
			{
				if (viewModel.IsResourceItem)
				{
					RefreshResourceItem(viewModel);
				}
				else
				{
					RefreshBlueprintItem(viewModel);
				}
			}
			else
			{
				Hide();
			}
		}

		private void RefreshBlueprintItem(SecretShopItemDetailViewModel viewModel)
		{
			_blueprintNameText.SetText(viewModel.BlueprintName);
			global::UnityEngine.Transform transform = _blueprintNameText.transform;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
			_blueprintName.Init();
			_pageTitleText.SetText(viewModel.PickupTitle);
			SwitchContentRoot(isResourceItem: false);
			_gridSizeText.SetText(viewModel.GridSize);
			_gridSizeText.transform.parent.gameObject.SetActive(!_gridSizeText.text.IsNullOrEmpty());
			_layoutCostText.text = MysekaiFixtureUtility.GetLayoutCostText(viewModel.FirstPutCost, viewModel.SecondPutCost);
			int consumeJewelQuantity = viewModel.ConsumeJewelQuantity;
			_consumeJewelQuantityText.SetText(consumeJewelQuantity.ToString());
			_notationText.text = global::Sekai.WordingManager.Get("MSG_SECRET_SHOP_BLUEPRINT_NOTATION");
			HideResourceItemPreview();
			_blueprintPreview.gameObject.SetActive(value: true);
			_blueprintPreview.SetupAsync(viewModel.MasterMysekaiBlueprint).Forget();
			_descriptionView.Setup(viewModel.HashTagViewModels);
			_hasBlueprintBalloon.Enable = viewModel.HasBlueprint;
			_selectedButton.RemoveAllAndAddListener(viewModel.InvokeOnPurchase);
			_reactionCountView.gameObject.SetActive(value: true);
			_reactionCountView.Setup(viewModel.MasterMysekaiBlueprint, _blueprintPreview.GetSelectedMysekaiColorId);
		}

		private void RefreshResourceItem(SecretShopItemDetailViewModel viewModel)
		{
			_blueprintNameText.SetText(viewModel.ResourceItemName);
			global::UnityEngine.Transform transform = _blueprintNameText.transform;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
			_blueprintName.Init();
			_pageTitleText.SetText(viewModel.PickupBreadcrumb);
			SwitchContentRoot(isResourceItem: true);
			_resourceAndToolDescriptionText.SetText(viewModel.ResourceDescription);
			int ownedResourceItemCount = viewModel.OwnedResourceItemCount;
			_resourceAndToolPossessionText.SetText(ownedResourceItemCount.ToString());
			int consumeJewelQuantity = viewModel.ConsumeJewelQuantity;
			_consumeJewelQuantityText.SetText(consumeJewelQuantity.ToString());
			_notationText.text = global::Sekai.WordingManager.Get(viewModel.IsUnlimited ? "MSG_SECRET_SHOP_RESOURCE_NOTATION" : "MSG_SECRET_SHOP_RESOURCE_EXCHANGE_LIMIT_NOTATION");
			_resourceItemQuantityText.SetText(global::Sekai.WordingManager.GetFormat("WORD_SECRET_SHOP_RESOURCE_QUANTITY", viewModel.ResourceItemQuantity));
			SetupResourcePreview(viewModel.ThumbnailDetail);
			_hasBlueprintBalloon.Enable = false;
			_selectedButton.RemoveAllAndAddListener(viewModel.InvokeOnPurchase);
			_reactionCountView.gameObject.SetActive(value: false);
		}

		private void SwitchContentRoot(bool isResourceItem)
		{
			_blueprintContentRoot.SetActive(!isResourceItem);
			_resourceAndToolContentRoot.SetActive(isResourceItem);
		}

		private void SetupResourcePreview(global::Sekai.ResourceBoxDetail detail)
		{
			string bundleName;
			string assetName;
			if (detail.ResourceType == global::Sekai.Constants.ResourceType.mysekai_tool)
			{
				global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(global::Sekai.MysekaiCraftType.mysekai_tool, detail.resourceId);
				HideResourceItemPreview();
				global::UnityEngine.GameObject gameObject = _blueprintPreview.gameObject;
				if (mysekaiBlueprint == null)
				{
					gameObject.SetActive(value: false);
					return;
				}
				gameObject.SetActive(value: true);
				_blueprintPreview.SetupAsync(mysekaiBlueprint).Forget();
			}
			else if (MysekaiSecretShopUtility.TryGetResourceThumbnailAsset(detail, out bundleName, out assetName))
			{
				ShowResourceItemPreview(bundleName, assetName);
			}
			else
			{
				HideResourceItemPreview();
				_blueprintPreview.gameObject.SetActive(value: false);
			}
		}

		private void ShowResourceItemPreview(string assetBundleName, string assetName)
		{
			_blueprintPreview.gameObject.SetActive(value: false);
			_resourceItemPreviewTextureLoader.gameObject.SetActive(value: true);
			_resourceItemPreviewTextureLoader.Unload();
			_resourceItemPreviewTextureLoader.Load(assetBundleName, assetName);
		}

		private void HideResourceItemPreview()
		{
			_resourceItemPreviewTextureLoader.Unload();
			_resourceItemPreviewTextureLoader.gameObject.SetActive(value: false);
		}

		public void Show()
		{
			_canvasGroup.alpha = 1f;
			_canvasGroup.blocksRaycasts = true;
			_canvasGroup.interactable = true;
		}

		public void Hide()
		{
			_canvasGroup.alpha = 0f;
			_canvasGroup.blocksRaycasts = false;
			_canvasGroup.interactable = false;
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowFadeAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			await _canvasGroup.DOFade(1f, 0.2f).ToAwaiter().ToUniTask(cancellationToken)
				.SuppressCancellationThrow();
			Show();
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideFadeAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			await _canvasGroup.DOFade(0f, 0.2f).ToAwaiter().ToUniTask(cancellationToken)
				.SuppressCancellationThrow();
			Hide();
		}

		public void DisposePreview()
		{
			_blueprintPreview.Dispose();
			_resourceItemPreviewTextureLoader.Unload();
		}

		public void Dispose()
		{
			DisposePreview();
			_headerView.Dispose();
			_reactionCountView.Dispose();
		}
	}
}
