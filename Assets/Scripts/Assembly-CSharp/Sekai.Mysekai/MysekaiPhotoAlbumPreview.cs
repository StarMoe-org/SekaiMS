using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoAlbumPreview : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _rootCanvasGroup;

		[global::UnityEngine.SerializeField]
		public global::Sekai.EventSystemGestureListener _gestureListener;

		[global::UnityEngine.SerializeField]
		public global::Sekai.EventSystemGestureHandler _gestureHandler;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsPhotoFramePreview _photoFramePreview;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic _targetGraphic;

		private global::UnityEngine.RectTransform TargetRectTransform => _targetGraphic.rectTransform;

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(int photoSeq)
		{
			global::Sekai.ApiData.UserMysekaiPhoto userMysekaiPhoto = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiPhoto(photoSeq);
			global::Sekai.ApiData.UserMysekaiPhoto userMysekaiPhoto2 = userMysekaiPhoto;
			if (userMysekaiPhoto2 == null)
			{
				throw new global::System.ArgumentNullException("userMysekaiPhoto is null.");
			}
			global::UnityEngine.Texture2D photoTexture = await MysekaiPhotoAlbumUtility.GetCacheOrDownloadPhotoThumbnailTexture(userMysekaiPhoto2.imagePath);
			_photoFramePreview.Setup(photoTexture, userMysekaiPhoto.mysekaiPhotoDecorationId);
			_targetGraphic.rectTransform.localScale = global::UnityEngine.Vector3.one;
			_targetGraphic.rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
			_gestureHandler.OnDragEvent.RemoveAllListeners();
			_gestureHandler.OnDragEvent.AddListener(OnDrag);
			_gestureListener.ClearGestureHandler();
			_gestureListener.AddGestureHandler(_gestureHandler);
			_gestureListener.OnPinchScale.RemoveAllListeners();
			_gestureListener.OnPinchScale.AddListener(OnPinchScale);
		}

		private void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			MoveTarget(eventData.delta);
		}

		private void MoveTarget(global::UnityEngine.Vector2 delta)
		{
			float x = global::UnityEngine.Vector2.zero.x;
			if (delta.x == x)
			{
				float y = global::UnityEngine.Vector2.zero.y;
				if (delta.y != y)
				{
					UpdateTargetPosition(delta);
				}
			}
			else
			{
				UpdateTargetPosition(delta);
			}
		}

		private void UpdateTargetPosition(global::UnityEngine.Vector2 position)
		{
			global::UnityEngine.RectTransform rectTransform = _targetGraphic.rectTransform;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = position.x + anchoredPosition.x,
				y = position.y + anchoredPosition.y
			};
			FitTargetPositionInScreen();
		}

		private void FitTargetPositionInScreen()
		{
			(float, float) tuple = CalculateMoveMaxDimensions(_targetGraphic.rectTransform.localScale, _targetGraphic.rectTransform.rect, _targetGraphic.canvas.rootCanvas);
			global::UnityEngine.Vector2 anchoredPosition = _targetGraphic.rectTransform.anchoredPosition;
			global::UnityEngine.Vector2 anchoredPosition2 = _targetGraphic.rectTransform.anchoredPosition;
			global::UnityEngine.RectTransform rectTransform = _targetGraphic.rectTransform;
			global::UnityEngine.Vector2 anchoredPosition3 = default;
			float x = default;
			if (!(anchoredPosition.x < -tuple.Item1))
			{
				if (anchoredPosition.x > tuple.Item1)
				{
					(x, _) = tuple;
				}
				else
				{
					x = anchoredPosition.x;
				}
			}
			else
			{
				x = -tuple.Item1;
			}
			anchoredPosition3.x = x;
			anchoredPosition3.y = ((anchoredPosition2.y < -tuple.Item2) ? (-tuple.Item2) : ((!(anchoredPosition2.y > tuple.Item2)) ? anchoredPosition2.y : tuple.Item2));
			rectTransform.anchoredPosition = anchoredPosition3;
		}

		private (float, float) CalculateMoveMaxDimensions(global::UnityEngine.Vector3 localScale, global::UnityEngine.Rect rect, global::UnityEngine.Canvas canvas)
		{
			global::UnityEngine.Rect pixelRect = canvas.pixelRect;
			float scaleFactor = canvas.scaleFactor;
			global::UnityEngine.Rect pixelRect2 = canvas.pixelRect;
			float scaleFactor2 = canvas.scaleFactor;
			(float, float) tuple = default;
			return (global::System.Math.Abs((localScale.x + -1f) * rect.width * 0.5f + (rect.width - pixelRect.width / scaleFactor) * 0.5f), global::System.Math.Abs((localScale.y + -1f) * rect.height * 0.5f + (rect.height - pixelRect2.height / scaleFactor2) * 0.5f));
		}

		private void OnPinchScale(global::Sekai.PointerGestureData gestureData)
		{
			float normalizeDeltaScale = gestureData.NormalizeDeltaScale;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			float num = global::System.Math.Abs(0f - normalizeDeltaScale);
			float num2 = global::System.Math.Abs(normalizeDeltaScale);
			float num3 = 0f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = global::System.Math.Abs(normalizeDeltaScale);
				float num8 = 0f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
			}
			else
			{
				num12 = epsilon * 8f;
			}
			if (!(num < num12))
			{
				UpdateTargetScale(gestureData.DeltaScale);
			}
		}

		private void UpdateTargetScale(float deltaScale)
		{
			global::UnityEngine.Vector3 localScale = _targetGraphic.rectTransform.localScale;
			float photoAlbumPreviewPinchScaleOffsetRate = global::Sekai.ClientConfig.Mysekai.PhotoAlbumPreviewPinchScaleOffsetRate;
			float photoAlbumPreviewMinPinchScale = global::Sekai.ClientConfig.Mysekai.PhotoAlbumPreviewMinPinchScale;
			float photoAlbumPreviewMaxPinchScale = global::Sekai.ClientConfig.Mysekai.PhotoAlbumPreviewMaxPinchScale;
			_targetGraphic.rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = ((localScale.x + photoAlbumPreviewPinchScaleOffsetRate * deltaScale < photoAlbumPreviewMinPinchScale) ? photoAlbumPreviewMinPinchScale : ((!(localScale.x + photoAlbumPreviewPinchScaleOffsetRate * deltaScale > photoAlbumPreviewMaxPinchScale)) ? (localScale.x + photoAlbumPreviewPinchScaleOffsetRate * deltaScale) : photoAlbumPreviewMaxPinchScale)),
				y = ((localScale.x + photoAlbumPreviewPinchScaleOffsetRate * deltaScale < photoAlbumPreviewMinPinchScale) ? photoAlbumPreviewMinPinchScale : ((!(localScale.x + photoAlbumPreviewPinchScaleOffsetRate * deltaScale > photoAlbumPreviewMaxPinchScale)) ? (localScale.x + photoAlbumPreviewPinchScaleOffsetRate * deltaScale) : photoAlbumPreviewMaxPinchScale)),
				z = 1f
			};
			FitTargetPositionInScreen();
		}

		public void Show()
		{
			_rootCanvasGroup.alpha = 1f;
		}

		public void Hide()
		{
			_rootCanvasGroup.alpha = 0f;
		}
	}
}
