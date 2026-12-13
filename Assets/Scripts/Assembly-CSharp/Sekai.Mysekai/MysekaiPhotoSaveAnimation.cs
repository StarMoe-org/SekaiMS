using System;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoSaveAnimation : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private MysekaiPhotoAlbumPageView _photoAlbumPageView;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		private global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData[] _photoAlbumThumbnailViewDataList;

		private bool _isLoadedPhotoAlbumAsset;

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(global::System.Threading.CancellationToken ct)
		{
			try
			{
				_photoAlbumThumbnailViewDataList = MysekaiPhotoAlbumUtility.CreateChunkedPhotoAlbumThumbnailViewDataList(MysekaiPhotoAlbumUtility.PhotoCountToDisplayPerPage, global::Sekai.SortOrderBy.Asc, null).First().ToArray();
				_isLoadedPhotoAlbumAsset = false;
				await LoadAssetBundleAsync(ct);
				await _photoAlbumPageView.SetupAsync(_assetBundleLoader, ct);
				_photoAlbumPageView.Show();
				await _photoAlbumPageView.PlayAnimationAsync(ct);
				RefreshPhotoAlbumView();
				HideLatestPhotoAlbumThumbnail();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				_photoAlbumPageView.Hide();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadAssetBundleAsync(global::System.Threading.CancellationToken ct)
		{
			_assetBundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownload_Old("mysekai/ui/mysekai_photo_album", ct);
			if (_assetBundleLoader == null)
			{
				throw new global::System.ArgumentNullException("AssetBundle:mysekai/ui/mysekai_photo_albumのロードに失敗しました。");
			}
			_isLoadedPhotoAlbumAsset = true;
		}

		private void RefreshPhotoAlbumView()
		{
			_photoAlbumPageView.Refresh(_photoAlbumThumbnailViewDataList);
		}

		private void HideLatestPhotoAlbumThumbnail()
		{
			_photoAlbumPageView.HidePhotoAlbumThumbnail(0);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAsync(global::System.Threading.CancellationToken ct)
		{
			await _photoAlbumPageView.PlayAddPhotoAnimationAsync(0, ct);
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

		public async global::Cysharp.Threading.Tasks.UniTask ShowAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await _canvasGroup.DOFade(1f, 0.2f).ToAwaiter().ToUniTask(ct)
				.SuppressCancellationThrow();
			Show();
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await _canvasGroup.DOFade(0f, 0.2f).ToAwaiter().ToUniTask(ct)
				.SuppressCancellationThrow();
			Hide();
		}

		public void Dispose()
		{
			if (_photoAlbumPageView is null)
			{
				throw new global::System.NullReferenceException();
			}
			DisposeAssetBundle();
		}

		private void DisposeAssetBundle()
		{
			if (_isLoadedPhotoAlbumAsset)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("mysekai/ui/mysekai_photo_album");
				_isLoadedPhotoAlbumAsset = false;
			}
		}
	}
}
