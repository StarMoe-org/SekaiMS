using System;
using DG.Tweening;
using ReSekai.Decompiler;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiEditTutorialNavigateView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _clipRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _clipCircle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _clipBackground;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _swipeContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _swipeTrail;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _pointContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _colliderContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _colliderLeft;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _colliderRight;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _colliderTop;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _colliderBottom;

		private global::DG.Tweening.Sequence _sequence;

		private global::UnityEngine.Vector2 _screenSize;

		public void Initialize(global::UnityEngine.Vector2 screenSize)
		{
			_screenSize = screenSize;
			Reset();
		}

		public void Reset()
		{
			_clipBackground.gameObject.SetActive(value: false);
			_clipRect.gameObject.SetActive(value: false);
			_clipCircle.gameObject.SetActive(value: false);
			_swipeContent.SetActive(value: false);
			_pointContent.SetActive(value: false);
			_colliderContent.SetActive(value: false);
			StopFingerNavigate();
		}

		public void SetupRect(global::UnityEngine.Rect rect)
		{
			_clipRect.rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = rect.x,
				y = rect.y
			};
			_clipRect.rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			};
			_clipBackground.gameObject.SetActive(value: true);
			_clipRect.gameObject.SetActive(value: true);
			_clipCircle.gameObject.SetActive(value: false);
			AdjustCollider(rect.x, rect.y, rect.width, rect.height);
		}

		public void SetupCircle(global::UnityEngine.Vector2 pos)
		{
			_clipCircle.rectTransform.anchoredPosition = pos;
			_clipBackground.gameObject.SetActive(value: true);
			_clipRect.gameObject.SetActive(value: false);
			_clipCircle.gameObject.SetActive(value: true);
			global::UnityEngine.Vector2 sizeDelta = _clipCircle.rectTransform.sizeDelta;
			global::UnityEngine.Vector2 sizeDelta2 = _clipCircle.rectTransform.sizeDelta;
			AdjustCollider(pos.x, pos.y, sizeDelta.x, sizeDelta2.y);
		}

		private void AdjustCollider(float posx, float posy, float width, float height)
		{
			global::UnityEngine.GameObject colliderContent = _colliderContent;
			float x = _screenSize.x;
			float y = _screenSize.y;
			colliderContent.SetActive(value: true);
			global::UnityEngine.RectTransform colliderTop = _colliderTop;
			global::UnityEngine.Vector2 sizeDelta = colliderTop.sizeDelta;
			colliderTop.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x,
				y = y * 0.5f + height * -0.5f - posy
			};
			global::UnityEngine.RectTransform colliderBottom = _colliderBottom;
			global::UnityEngine.Vector2 sizeDelta2 = colliderBottom.sizeDelta;
			colliderBottom.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta2.x,
				y = y * 0.5f + height * -0.5f + posy
			};
			global::UnityEngine.RectTransform colliderLeft = _colliderLeft;
			global::UnityEngine.Vector2 sizeDelta3 = colliderLeft.sizeDelta;
			colliderLeft.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x * 0.5f + width * -0.5f + posx,
				y = sizeDelta3.y
			};
			global::UnityEngine.RectTransform colliderRight = _colliderRight;
			global::UnityEngine.Vector2 sizeDelta4 = colliderRight.sizeDelta;
			colliderRight.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x * 0.5f + width * -0.5f - posx,
				y = sizeDelta4.y
			};
		}

		public void PlayTapNavigate(global::UnityEngine.Vector2 pos)
		{
			StopFingerNavigate();
			_pointContent.SetActive(value: true);
			(_pointContent.transform as global::UnityEngine.RectTransform).anchoredPosition = pos;
		}

		public void PlaySwipeNavigate(global::UnityEngine.Vector2 from, global::UnityEngine.Vector2 to)
		{
			StopFingerNavigate();
			_swipeContent.SetActive(value: true);
			float x = from.x;
			float y = from.y;
			float num = global::ReSekai.Decompiler.NativeImports.atan2f(to.y - y, to.x - x);
			_swipeTrail.rotation = global::UnityEngine.Quaternion.Euler(0f, 0f, num * 57.29578f);
			global::DG.Tweening.Sequence s = global::DG.Tweening.DOTween.Sequence().OnStart(() =>
			{
				global::UnityEngine.RectTransform swipeTrail2 = _swipeTrail;
				global::UnityEngine.Vector2 sizeDelta2 = swipeTrail2.sizeDelta;
				swipeTrail2.sizeDelta = new global::UnityEngine.Vector2
				{
					y = sizeDelta2.y
				};
				_swipeTrail.anchoredPosition = from;
			});
			global::UnityEngine.RectTransform swipeTrail = _swipeTrail;
			global::UnityEngine.Vector2 sizeDelta = swipeTrail.sizeDelta;
			_sequence = s.Append(swipeTrail.DOSizeDelta(new global::UnityEngine.Vector2
			{
				x = (float)global::System.Math.Sqrt((to.x - x) * (to.x - x) + (to.y - y) * (to.y - y)),
				y = sizeDelta.y
			}, 1f).SetEase(global::DG.Tweening.Ease.InOutQuad)).AppendInterval(0.5f).SetLoops(-1, global::DG.Tweening.LoopType.Restart);
		}

		public void StopFingerNavigate()
		{
			global::DG.Tweening.Sequence sequence = _sequence;
			if (sequence != null)
			{
				sequence.Kill();
				_sequence = null;
			}
			_swipeContent.SetActive(value: false);
			_pointContent.SetActive(value: false);
		}
	}
}
