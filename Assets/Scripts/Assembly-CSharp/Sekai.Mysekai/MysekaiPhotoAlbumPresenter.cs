using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoAlbumPresenter : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private MysekaiPhotoAlbumView _photoAlbumView;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			await _photoAlbumView.SetupAsync(OnSelectedPhotoAlbumThumbnail, _cancellationTokenSource.Token);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimationAsync(global::System.Threading.CancellationToken ct)
		{
			await _photoAlbumView.PlayAnimationAsync(ct);
		}

		private void OnSelectedPhotoAlbumThumbnail(int photoSeq)
		{
			MysekaiPhotoAlbumUtility.ShowPhotoAlbumPreviewScreen(photoSeq);
		}

		public void Dispose()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			_photoAlbumView.Dispose();
		}
	}
}
