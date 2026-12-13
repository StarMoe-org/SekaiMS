using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoSelectPresenter : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private MysekaiPhotoAlbumView _photoAlbumView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _releaseButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _settingButton;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private int _settingPhotoSeq;

		private int _selectedPhotoSeq;

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			await _photoAlbumView.SetupAsync(OnSelectedPhotoAlbumThumbnail, _cancellationTokenSource.Token);
			RefreshSettingPhoto();
			_selectedPhotoSeq = MysekaiPhotoAlbumUtility.GetDefaultSelectedPhotoSeq();
			RefreshSelectedPhoto();
			SetupReleaseButton();
			SetupSettingButton();
			RefreshReleaseButton();
			RefreshSettingButton();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimationAsync(global::System.Threading.CancellationToken ct)
		{
			await _photoAlbumView.PlayAnimationAsync(ct);
		}

		private void RefreshSettingPhoto()
		{
			int settingPhotoSeq = MysekaiInfoUtility.GetSettingPhotoSeq();
			MysekaiPhotoAlbumView photoAlbumView = _photoAlbumView;
			_settingPhotoSeq = settingPhotoSeq;
			photoAlbumView.RefreshSettingPhoto(settingPhotoSeq);
		}

		private void RefreshSelectedPhoto()
		{
			_photoAlbumView.RefreshSelectedPhoto(_selectedPhotoSeq);
		}

		private void RefreshButton()
		{
			RefreshReleaseButton();
			RefreshSettingButton();
		}

		private void SetupReleaseButton()
		{
			_releaseButton.RemoveAllAndAddListener(OnClickReleaseButton);
		}

		private void OnClickReleaseButton()
		{
			ReleaseSettingPhotoProcessAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ReleaseSettingPhotoProcessAsync()
		{
			if (await MysekaiInfoUtility.ExecuteReleaseAPIAsync())
			{
				RefreshSettingPhoto();
				RefreshReleaseButton();
				RefreshSettingButton();
				global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_MYSEKAI_PHOTO_RELEASE_INFO"));
			}
		}

		private void RefreshReleaseButton()
		{
			int settingPhotoSeq = _settingPhotoSeq;
			_releaseButton.enabled = settingPhotoSeq > 0 && settingPhotoSeq == _selectedPhotoSeq;
		}

		private void SetupSettingButton()
		{
			_settingButton.RemoveAllAndAddListener(OnClickSettingButton);
		}

		private void OnClickSettingButton()
		{
			PhotoSettingProcessAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PhotoSettingProcessAsync()
		{
			if (await MysekaiInfoUtility.ExecuteSettingAPIAsync(_selectedPhotoSeq))
			{
				RefreshSettingPhoto();
				RefreshReleaseButton();
				RefreshSettingButton();
				global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_MYSEKAI_PHOTO_SETTING_INFO"));
			}
		}

		private void RefreshSettingButton()
		{
			_settingButton.enabled = _settingPhotoSeq != _selectedPhotoSeq;
		}

		private void OnSelectedPhotoAlbumThumbnail(int photoSeq)
		{
			_selectedPhotoSeq = photoSeq;
			RefreshSelectedPhoto();
			RefreshReleaseButton();
			RefreshSettingButton();
		}

		public void Dispose()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			_photoAlbumView.Dispose();
		}
	}
}
