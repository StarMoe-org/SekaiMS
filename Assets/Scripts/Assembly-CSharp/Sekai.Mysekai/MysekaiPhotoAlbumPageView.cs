using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoAlbumPageView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private static readonly string BoardBaseSpriteName = "bg_base_photo_album_wh";

		private static readonly string BoardBaseShadowSpriteName = "bg_base_shadow_photo_album";

		private static readonly string ClipTextureName = "img_photo_album_clip";

		private static readonly string PhotoAlbumShadowTextureName = "tmb_photoalbum_shadow";

		private static readonly string PhotoAlbumTapeSpriteName = "tape_wh_h32";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _boardBaseImageList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _boardBaseShadowImageList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _clipRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsPhotoAlbumThumbnail[] _photoAlbumThumbnailList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] _shadowImageList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _tapeImageList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _emptyText;

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(global::Sekai.AssetBundleLoader assetBundleLoader, global::System.Threading.CancellationToken ct)
		{
			await SetupImageAsync(assetBundleLoader, ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimationAsync(global::System.Threading.CancellationToken ct)
		{
			global::Cysharp.Threading.Tasks.UniTask[] array = new global::Cysharp.Threading.Tasks.UniTask[_photoAlbumThumbnailList.Length];
			global::Sekai.UIPartsPhotoAlbumThumbnail[] photoAlbumThumbnailList = _photoAlbumThumbnailList;
			int num = 0;
			long num2 = 0L;
			while (num < photoAlbumThumbnailList.Length)
			{
				array[(nint)num2] = photoAlbumThumbnailList[(nint)num2].SkipAddAnimationAsync(ct);
				photoAlbumThumbnailList = _photoAlbumThumbnailList;
				num++;
				num2++;
			}
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(array).SuppressCancellationThrow();
		}

		public void Refresh(global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData[] thumbnailViewDataList)
		{
			_emptyText.enabled = thumbnailViewDataList.IsNullOrEmpty();
			RefreshPhotoAlbumThumbnailList(thumbnailViewDataList);
		}

		public void RefreshSettingPhoto()
		{
			global::Sekai.UIPartsPhotoAlbumThumbnail[] photoAlbumThumbnailList = _photoAlbumThumbnailList;
			if (photoAlbumThumbnailList.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				photoAlbumThumbnailList[(nint)num].RefreshSetting();
				if (num2 + 1 >= photoAlbumThumbnailList.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void RefreshSelectedPhoto()
		{
			global::Sekai.UIPartsPhotoAlbumThumbnail[] photoAlbumThumbnailList = _photoAlbumThumbnailList;
			if (photoAlbumThumbnailList.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				photoAlbumThumbnailList[(nint)num].RefreshSelected();
				if (num2 + 1 >= photoAlbumThumbnailList.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void RefreshPhotoAlbumThumbnailList(global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData[] thumbnailViewDataList)
		{
			global::Sekai.UIPartsPhotoAlbumThumbnail[] photoAlbumThumbnailList = _photoAlbumThumbnailList;
			global::Sekai.UIPartsPhotoAlbumThumbnail[] photoAlbumThumbnailList2;
			int num3;
			long num4;
			if (photoAlbumThumbnailList.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					photoAlbumThumbnailList[(nint)num].Hide();
					if (num2 + 1 >= photoAlbumThumbnailList.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				photoAlbumThumbnailList2 = _photoAlbumThumbnailList;
				num3 = 4;
				num4 = 4L;
			}
			else
			{
				photoAlbumThumbnailList2 = _photoAlbumThumbnailList;
				num3 = 4;
				num4 = 4L;
			}
			while (true)
			{
				int num5 = photoAlbumThumbnailList2.Length;
				if (num3 + -4 >= num5)
				{
					return;
				}
				int num6 = thumbnailViewDataList.Length;
				if (num3 + -4 >= num6)
				{
					return;
				}
				if ((uint)(num3 + -4) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num3 + -4) >= (uint)num6)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.UIPartsPhotoAlbumThumbnail uIPartsPhotoAlbumThumbnail = photoAlbumThumbnailList2[(nint)(num4 + -4L)];
				if (uIPartsPhotoAlbumThumbnail is null)
				{
					break;
				}
				uIPartsPhotoAlbumThumbnail.Setup(thumbnailViewDataList[(nint)(num4 + -4L)]);
				uIPartsPhotoAlbumThumbnail.Show();
				photoAlbumThumbnailList2 = _photoAlbumThumbnailList;
				num3++;
				num4++;
			}
			throw new global::System.NullReferenceException();
		}

		public void HidePhotoAlbumThumbnail(int index)
		{
			global::Sekai.UIPartsPhotoAlbumThumbnail[] photoAlbumThumbnailList = _photoAlbumThumbnailList;
			if (photoAlbumThumbnailList.Length > index)
			{
				photoAlbumThumbnailList[index].Hide();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAddPhotoAnimationAsync(int thumbnailIndex, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.UIPartsPhotoAlbumThumbnail[] photoAlbumThumbnailList = _photoAlbumThumbnailList;
			if (thumbnailIndex < photoAlbumThumbnailList.Length)
			{
				global::Sekai.UIPartsPhotoAlbumThumbnail uIPartsPhotoAlbumThumbnail = photoAlbumThumbnailList[thumbnailIndex];
				uIPartsPhotoAlbumThumbnail.Show();
				await uIPartsPhotoAlbumThumbnail.PlayAddAnimation(ct);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupImageAsync(global::Sekai.AssetBundleLoader assetBundleLoader, global::System.Threading.CancellationToken ct)
		{
			if (assetBundleLoader != null)
			{
				global::UnityEngine.Sprite boardBaseSprite = null;
				global::UnityEngine.Sprite boardBaseShadowSprite = null;
				global::UnityEngine.Texture2D clipTexture = null;
				global::UnityEngine.Texture photoAlbumShadowTexture = null;
				global::UnityEngine.Sprite photoAlbumTapeSprite = null;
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
				}), assetBundleLoader.LoadResourceAsync<global::UnityEngine.Texture2D>(ClipTextureName, token).ContinueWith((global::UnityEngine.Texture2D x) =>
				{
					clipTexture = x;
					return x;
				}), assetBundleLoader.LoadResourceAsync<global::UnityEngine.Texture2D>(PhotoAlbumShadowTextureName, token).ContinueWith((global::System.Func<global::UnityEngine.Texture2D, global::UnityEngine.Texture>)((global::UnityEngine.Texture2D x) =>
				{
					photoAlbumShadowTexture = x;
					return x;
				})), assetBundleLoader.LoadResourceAsync<global::UnityEngine.Sprite>(PhotoAlbumTapeSpriteName, token).ContinueWith((global::UnityEngine.Sprite x) =>
				{
					photoAlbumTapeSprite = x;
					return x;
				}));
				if (!(boardBaseSprite == null))
				{
					if (!(boardBaseShadowSprite == null))
					{
						if (!(clipTexture == null))
						{
							if (!(photoAlbumShadowTexture == null))
							{
								if (!(photoAlbumTapeSprite == null))
								{
									global::Sekai.UI.CustomImage[] boardBaseImageList = _boardBaseImageList;
									int num = boardBaseImageList.Length;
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
											boardBaseImageList[(nint)num3].sprite = boardBaseSprite;
											num = boardBaseImageList.Length;
											if (num2 + 1 >= num)
											{
												break;
											}
											num3 = (uint)(num2 + 1);
											num2++;
										}
									}
									global::Sekai.UI.CustomImage[] boardBaseShadowImageList = _boardBaseShadowImageList;
									int num4 = boardBaseShadowImageList.Length;
									if (num4 >= 1)
									{
										int num5 = 0;
										long num6 = 0L;
										while (true)
										{
											if ((uint)num5 >= (uint)num4)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											boardBaseShadowImageList[(nint)num6].sprite = boardBaseShadowSprite;
											num4 = boardBaseShadowImageList.Length;
											if (num5 + 1 >= num4)
											{
												break;
											}
											num6 = (uint)(num5 + 1);
											num5++;
										}
									}
									global::Sekai.UI.CustomRawImage[] shadowImageList = _shadowImageList;
									int num7 = shadowImageList.Length;
									if (num7 >= 1)
									{
										int num8 = 0;
										long num9 = 0L;
										while (true)
										{
											if ((uint)num8 >= (uint)num7)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											shadowImageList[(nint)num9].texture = photoAlbumShadowTexture;
											num7 = shadowImageList.Length;
											if (num8 + 1 >= num7)
											{
												break;
											}
											num9 = (uint)(num8 + 1);
											num8++;
										}
									}
									global::Sekai.UI.CustomImage[] tapeImageList = _tapeImageList;
									int num10 = tapeImageList.Length;
									if (num10 >= 1)
									{
										int num11 = 0;
										long num12 = 0L;
										while (true)
										{
											if ((uint)num11 >= (uint)num10)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											global::Sekai.UI.CustomImage customImage = tapeImageList[(nint)num12];
											customImage.sprite = photoAlbumTapeSprite;
											customImage.type = global::UnityEngine.UI.Image.Type.Sliced;
											num10 = tapeImageList.Length;
											if (num11 + 1 >= num10)
											{
												break;
											}
											num12 = (uint)(num11 + 1);
											num11++;
										}
									}
									_clipRawImage.texture = clipTexture;
									return;
								}
								throw new global::System.ArgumentNullException("Sprite:" + PhotoAlbumTapeSpriteName + "のロードに失敗しました。");
							}
							throw new global::System.ArgumentNullException("Sprite:" + PhotoAlbumShadowTextureName + "のロードに失敗しました。");
						}
						throw new global::System.ArgumentNullException("Texture2D:" + ClipTextureName + "のロードに失敗しました。");
					}
					throw new global::System.ArgumentNullException("Sprite:" + BoardBaseShadowSpriteName + "のロードに失敗しました。");
				}
				throw new global::System.ArgumentNullException("Sprite:" + BoardBaseSpriteName + "のロードに失敗しました。");
			}
			throw new global::System.ArgumentNullException("AssetBundleLoader is null.");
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
		}
	}
}
