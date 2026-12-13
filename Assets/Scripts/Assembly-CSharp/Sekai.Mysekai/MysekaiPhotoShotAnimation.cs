using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoShotAnimation : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string MYSEKAI_PHOTO_SHOT_PT_FX_NAME = "fx_mysekai_photo_shot_pt";

		private const string MYSEKAI_PHOTO_SHOT_ANIMATION_STATE_NAME = "PhotoShot";

		private const string MYSEKAI_PHOTO_SHOT_CAMERA_TEX_NAME = "tex_mysekai_photo_shot_camera";

		private const string MYSEKAI_PHOTO_SHOT_PARTS_TEX_NAME = "tex_mysekai_photo_shot_parts";

		private const string MYSEKAI_PHOTO_SHOT_FILM_TEX_NAME = "img_film_default";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _fxPhotoShotRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _photoShotAnimator;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsPhotoFramePreview _photoFramePreview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] _photoCameraImages;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _photoFramePartsImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _photoFilmImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _photoFrameShadowCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.AnimationClipEvent _showPhotoFramePreviewEvent;

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(global::Sekai.AssetBundleLoader assetBundleLoader)
		{
			if (assetBundleLoader == null)
			{
				return;
			}
			global::UnityEngine.Texture2D cameraTexture = null;
			global::UnityEngine.Texture2D partsTexture = null;
			global::UnityEngine.Texture2D filmTexture = null;
			global::UnityEngine.GameObject fxGameObject = null;
			global::System.Threading.CancellationToken cancellationTokenOnDestroy = this.GetCancellationTokenOnDestroy();
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(assetBundleLoader.LoadResourceAsync<global::UnityEngine.Texture2D>("tex_mysekai_photo_shot_camera", cancellationTokenOnDestroy).ContinueWith((global::UnityEngine.Texture2D x) =>
			{
				cameraTexture = x;
				return x;
			}), assetBundleLoader.LoadResourceAsync<global::UnityEngine.Texture2D>("tex_mysekai_photo_shot_parts", cancellationTokenOnDestroy).ContinueWith((global::UnityEngine.Texture2D x) =>
			{
				partsTexture = x;
				return x;
			}), assetBundleLoader.LoadResourceAsync<global::UnityEngine.Texture2D>("img_film_default", cancellationTokenOnDestroy).ContinueWith((global::UnityEngine.Texture2D x) =>
			{
				filmTexture = x;
				return x;
			}), assetBundleLoader.LoadResourceAsync<global::UnityEngine.GameObject>("fx_mysekai_photo_shot_pt", cancellationTokenOnDestroy).ContinueWith((global::UnityEngine.GameObject x) =>
			{
				fxGameObject = x;
				return x;
			}));
			if (cameraTexture == null || partsTexture == null || filmTexture == null || fxGameObject == null)
			{
				return;
			}
			global::Sekai.UI.CustomRawImage[] photoCameraImages = _photoCameraImages;
			int num = photoCameraImages.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					photoCameraImages[(nint)num3].texture = cameraTexture;
					num = photoCameraImages.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			_photoFramePartsImage.texture = partsTexture;
			_photoFilmImage.texture = filmTexture;
			global::UnityEngine.GameObject gameObject = fxGameObject;
			if (!(gameObject == null))
			{
				UnityEngine.Object.Instantiate(gameObject, _fxPhotoShotRoot);
				_showPhotoFramePreviewEvent.Callback = (string _) =>
				{
					ShowPhotoFrame();
				};
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimationAsync(global::UnityEngine.Texture2D photoTexture, int frameId, global::System.Threading.CancellationToken ct)
		{
			if (_photoFramePreview != null)
			{
				_photoFramePreview.Setup(photoTexture, frameId);
				HidePhotoFrame();
			}
			if (_photoShotAnimator != null)
			{
				uint seId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("se_camera");
				await _photoShotAnimator.PlayFromStartAsync("PhotoShot", -1, ct);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(seId);
			}
		}

		public void ShowPhotoFrame()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhotoDecorations.IsNullOrEmpty())
			{
				HidePhotoFrame();
				return;
			}
			if (_photoFramePreview != null)
			{
				_photoFramePreview.ShowFrame();
			}
			if (_photoFrameShadowCanvasGroup != null)
			{
				_photoFrameShadowCanvasGroup.alpha = 1f;
			}
		}

		private void HidePhotoFrame()
		{
			if (_photoFramePreview != null)
			{
				_photoFramePreview.HideFrame();
			}
			if (_photoFrameShadowCanvasGroup != null)
			{
				_photoFrameShadowCanvasGroup.alpha = 0f;
			}
		}

		public void RefreshFrame(int frameId)
		{
			if (_photoFramePreview != null)
			{
				_photoFramePreview.RefreshFrame(frameId);
			}
		}

		public void Dispose()
		{
			_fxPhotoShotRoot.DestroyAllChildren();
		}
	}
}
