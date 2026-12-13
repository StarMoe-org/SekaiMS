using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoAlbumFlipAnimation : global::UnityEngine.MonoBehaviour
	{
		private static readonly string PrevStateName = "Prev";

		private static readonly string NextStateName = "Next";

		private static readonly string BoardBaseSpriteName = "bg_base_photo_album_wh";

		private static readonly string BoardBaseShadowSpriteName = "bg_base_shadow_photo_album";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _boardBaseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _boardBaseShadowImage;

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(global::Sekai.AssetBundleLoader assetBundleLoader, global::System.Threading.CancellationToken ct)
		{
			Hide();
			await SetupImageAsync(assetBundleLoader, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupImageAsync(global::Sekai.AssetBundleLoader assetBundleLoader, global::System.Threading.CancellationToken ct)
		{
			if (assetBundleLoader != null)
			{
				global::UnityEngine.Sprite boardBaseSprite = null;
				global::UnityEngine.Sprite boardBaseShadowSprite = null;
				using global::System.Threading.CancellationTokenSource linkedCancellationTokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(ct, this.GetCancellationTokenOnDestroy());
				global::System.Threading.CancellationToken token = linkedCancellationTokenSource.Token;
				await global::Cysharp.Threading.Tasks.UniTask.WhenAll(assetBundleLoader.LoadResourceAsync<global::UnityEngine.Sprite>(BoardBaseSpriteName, token).ContinueWith((global::UnityEngine.Sprite x) =>
				{
					boardBaseSprite = x;
					return x;
				}), assetBundleLoader.LoadResourceAsync<global::UnityEngine.Sprite>(BoardBaseShadowSpriteName, token).ContinueWith((global::UnityEngine.Sprite x) =>
				{
					boardBaseShadowSprite = x;
					return x;
				}));
				if (!(boardBaseSprite == null))
				{
					if (!(boardBaseShadowSprite == null))
					{
						_boardBaseImage.sprite = boardBaseSprite;
						_boardBaseShadowImage.sprite = boardBaseShadowSprite;
						return;
					}
					throw new global::System.ArgumentNullException("Sprite:" + BoardBaseShadowSpriteName + "のロードに失敗しました。");
				}
				throw new global::System.ArgumentNullException("Sprite:" + BoardBaseSpriteName + "のロードに失敗しました。");
			}
			throw new global::System.ArgumentNullException("AssetBundleLoader is null.");
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayPrevAnimationAsync()
		{
			Show();
			await _animator.CrossFadeInFixedTimeAsync(PrevStateName, 0f);
			Hide();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayNextAnimationAsync()
		{
			Show();
			await _animator.CrossFadeInFixedTimeAsync(NextStateName, 0f);
			Hide();
		}

		private void Show()
		{
			_canvasGroup.alpha = 1f;
		}

		private void Hide()
		{
			_canvasGroup.alpha = 0f;
		}
	}
}
