using System;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Scripts.Mysekai.Site
{
	public class SiteWipeController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material _mat;

		private global::UnityEngine.Vector2 _contentSize;

		private float _currentScale;

		private float _targetScale;

		private global::DG.Tweening.Tweener _scaleTweenr;

		private global::UnityEngine.Texture2D _defaultTexture;

		private bool _isOverrideSize;

		private void Awake()
		{
			_contentSize = new global::UnityEngine.Vector2
			{
				x = 6000f,
				y = 6000f
			};
			_currentScale = 0f;
		}

		private void Initialize()
		{
			_contentSize = new global::UnityEngine.Vector2
			{
				x = 6000f,
				y = 6000f
			};
			_currentScale = 0f;
		}

		public void SetPosition(global::UnityEngine.Vector2 position)
		{
			float x = _contentSize.x;
			float y = _contentSize.y;
			_mat.SetFloat(global::Sekai.ShaderPropertyID.OFFSET_X_ID, position.x / x);
			_mat.SetFloat(global::Sekai.ShaderPropertyID.OFFSET_Y_ID, position.y / y);
		}

		public void FadeOut(float duration, global::UnityEngine.Vector2 position, global::System.Action onFinished, float targetScale, float currentScale)
		{
			if (_mat == null)
			{
				_contentSize = new global::UnityEngine.Vector2
				{
					x = 6000f,
					y = 6000f
				};
				_currentScale = 0f;
			}
			_mat.SetFloat(global::Sekai.ShaderPropertyID.SCALE_ID, currentScale);
			SetPosition(position);
			_scaleTweenr = global::DG.Tweening.DOTween.To(() => currentScale, (float s) =>
			{
				SiteWipeController siteWipeController = this;
				currentScale = s;
				siteWipeController._mat.SetFloat(global::Sekai.ShaderPropertyID.SCALE_ID, currentScale);
			}, targetScale, duration);
			global::DG.Tweening.Tweener tweener = _scaleTweenr.SetEase(global::DG.Tweening.Ease.InCirc);
			_scaleTweenr.OnComplete(() =>
			{
				global::CP.SystemUtility.SafeCallback(onFinished);
			});
		}

		public void FadeIn(float duration, global::UnityEngine.Vector2 position, global::System.Action onFinished, float targetScale, float currentScale)
		{
			if (_mat == null)
			{
				_contentSize = new global::UnityEngine.Vector2
				{
					x = 6000f,
					y = 6000f
				};
				_currentScale = 0f;
			}
			_mat.SetFloat(global::Sekai.ShaderPropertyID.SCALE_ID, currentScale);
			SetPosition(position);
			_scaleTweenr = global::DG.Tweening.DOTween.To(() => currentScale, (float s) =>
			{
				SiteWipeController siteWipeController = this;
				currentScale = s;
				siteWipeController._mat.SetFloat(global::Sekai.ShaderPropertyID.SCALE_ID, currentScale);
			}, targetScale, duration);
			global::DG.Tweening.Tweener tweener = _scaleTweenr.SetEase(global::DG.Tweening.Ease.OutCirc);
			_scaleTweenr.OnComplete(() =>
			{
				global::CP.SystemUtility.SafeCallback(onFinished);
			});
		}

		public SiteWipeController()
		{
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			_currentScale = 0.25f;
			_contentSize = zero;
		}
	}
}
