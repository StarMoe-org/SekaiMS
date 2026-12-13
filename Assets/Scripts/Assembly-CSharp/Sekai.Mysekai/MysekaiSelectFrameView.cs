using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiSelectFrameView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private MysekaiPhotoShotAnimation _photoShotAnimation;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller _scroller;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _selectedPhotoFrameNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _savePhotoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _photoShotSkipButton;

		private global::System.Action<int, string> _onSavePhoto;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private global::UnityEngine.Texture2D _photoTexture;

		private global::Sekai.UIPartsPhotoFrameThumbnail.ViewData[] _photoFrameThumbnailViewDataList;

		private int _selectedPhotoFrameId;

		private int _prevSavedPhotoFrameId;

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(global::Sekai.AssetBundleLoader assetBundleLoader, global::System.Action<int, string> onSavePhoto)
		{
			await _photoShotAnimation.SetupAsync(assetBundleLoader);
			_onSavePhoto = onSavePhoto;
			_savePhotoButton.RemoveAllAndAddListener(OnSavePhoto);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			_photoShotSkipButton.RemoveAllAndAddListener(OnSkipPhotoShotAnimation);
		}

		public void InitToken()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
		}

		public void Refresh()
		{
			global::Sekai.ApiData.UserMysekaiPhotoDecoration[] mysekaiPhotoDecorationsInPossession = MysekaiPhotoShotUtility.GetMysekaiPhotoDecorationsInPossession();
			int num = mysekaiPhotoDecorationsInPossession.FirstOrDefault()?.mysekaiPhotoDecorationId ?? 0;
			int prevSavedPhotoFrameId = _prevSavedPhotoFrameId;
			_selectedPhotoFrameId = ((prevSavedPhotoFrameId != 0) ? prevSavedPhotoFrameId : num);
			RefreshSelectedPhotoFrame();
			int selectedPhotoFrameId = _selectedPhotoFrameId;
			try
			{
				_photoFrameThumbnailViewDataList = MysekaiPhotoShotUtility.CreatePhotoFrameThumbnailViewDataList(mysekaiPhotoDecorationsInPossession, selectedPhotoFrameId, OnSelectedPhotoFrame);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				_photoFrameThumbnailViewDataList = global::System.Array.Empty<global::Sekai.UIPartsPhotoFrameThumbnail.ViewData>();
			}
			RefreshScroller();
		}

		public void SetPhotoTexture(global::UnityEngine.Texture2D photoTexture)
		{
			_photoTexture = photoTexture;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayPhotoShotAnimation()
		{
			global::Sekai.ScreenManager.Instance.SetLayerCanvasGroup(global::Sekai.DisplayLayerType.Layer_Header, interactable: false, blockRaycasts: false);
			global::Sekai.ScreenManager.Instance.FadeOutLayer(global::Sekai.DisplayLayerType.Layer_Header, 0f, 0f);
			_photoShotSkipButton.SetActive(isActive: true);
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			await _photoShotAnimation.PlayAnimationAsync(_photoTexture, _selectedPhotoFrameId, cancellationTokenSource.Token);
			global::Sekai.ScreenManager.Instance.SetLayerCanvasGroup(global::Sekai.DisplayLayerType.Layer_Header, interactable: true);
			global::Sekai.ScreenManager.Instance.FadeInLayer(global::Sekai.DisplayLayerType.Layer_Header, 0f, 0.1f);
			_photoShotSkipButton.SetActive(isActive: false);
		}

		private void OnSelectedPhotoFrame(int photoFrameId)
		{
			_selectedPhotoFrameId = photoFrameId;
			RefreshSelectedPhotoFrame();
			global::Sekai.UIPartsPhotoFrameThumbnail.ViewData[] photoFrameThumbnailViewDataList = _photoFrameThumbnailViewDataList;
			if (photoFrameThumbnailViewDataList.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.UIPartsPhotoFrameThumbnail.ViewData viewData = photoFrameThumbnailViewDataList[(nint)num];
					viewData.SetSelected(viewData.Id == photoFrameId);
					if (num2 + 1 >= photoFrameThumbnailViewDataList.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				RefreshScroller();
			}
			else
			{
				RefreshScroller();
			}
		}

		private void RefreshSelectedPhotoFrame()
		{
			_photoShotAnimation.RefreshFrame(_selectedPhotoFrameId);
			string text = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiPhotoFilm(_selectedPhotoFrameId)?.name;
			if (text == null)
			{
				text = string.Empty;
			}
			_selectedPhotoFrameNameText.SetText(text);
		}

		public void RefreshScroller()
		{
			_scroller.onUpdateItem.RemoveAllListeners();
			_scroller.onUpdateItem.AddListener(OnUpdateItem);
			global::Sekai.UIPartsPhotoFrameThumbnail.ViewData[] photoFrameThumbnailViewDataList = _photoFrameThumbnailViewDataList;
			_scroller.Refresh(photoFrameThumbnailViewDataList.Length, resetContentPosition: false);
		}

		private void OnUpdateItem(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			global::Sekai.UIPartsPhotoFrameThumbnail component = instance.GetComponent<global::Sekai.UIPartsPhotoFrameThumbnail>();
			if (component != null)
			{
				global::Sekai.UIPartsPhotoFrameThumbnail.ViewData[] photoFrameThumbnailViewDataList = _photoFrameThumbnailViewDataList;
				int num = photoFrameThumbnailViewDataList.Length;
				component.Setup(photoFrameThumbnailViewDataList[dataIndex]);
			}
		}

		private void OnSavePhoto()
		{
			string arg = MysekaiPhotoShotUtility.EncodePhotoTexture(_photoTexture);
			_onSavePhoto?.Invoke(_selectedPhotoFrameId, arg);
			_prevSavedPhotoFrameId = _selectedPhotoFrameId;
		}

		private void OnSkipPhotoShotAnimation()
		{
			_cancellationTokenSource.SafeCancel();
			_photoShotAnimation.ShowPhotoFrame();
		}

		public void Show()
		{
			_canvasGroup.alpha = 1f;
			_canvasGroup.interactable = true;
			_canvasGroup.blocksRaycasts = true;
		}

		public void Hide()
		{
			_canvasGroup.alpha = 0f;
			_canvasGroup.interactable = false;
			_canvasGroup.blocksRaycasts = false;
		}

		public void Dispose()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			_photoShotAnimation.Dispose();
			_onSavePhoto = null;
		}
	}
}
