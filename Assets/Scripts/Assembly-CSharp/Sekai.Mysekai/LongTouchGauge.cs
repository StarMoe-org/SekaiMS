using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class LongTouchGauge : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _gauge;

		private float _longTouchThreshold;

		private float _elapsedTime;

		private global::UnityEngine.Camera _uiCamera;

		private const float MAX_GAUGE_VALUE = 1f;

		private global::UnityEngine.RectTransform _rectTransform;

		public void Setup()
		{
			ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (layerComponent != null)
			{
				_longTouchThreshold = layerComponent.LongTouchThreshold;
			}
			_uiCamera = global::Sekai.ScreenManager.Instance.GetUICamera();
			_rectTransform = GetComponent<global::UnityEngine.RectTransform>();
		}

		public void Show()
		{
			_canvasGroup.alpha = 1f;
			global::Sekai.UI.CustomImage gauge = _gauge;
			_elapsedTime = 0f;
			gauge.fillAmount = 0f;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_pick_furniture_gauge");
		}

		public void Hide()
		{
			_canvasGroup.alpha = 0f;
		}

		public void Update()
		{
			if (gameObject.activeSelf)
			{
				float elapsedTime = _elapsedTime;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				global::Sekai.UI.CustomImage gauge = _gauge;
				_elapsedTime = elapsedTime + deltaTime;
				float longTouchThreshold = _longTouchThreshold;
				float num = (elapsedTime + deltaTime) / longTouchThreshold;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				gauge.fillAmount = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
		}

		public void UpdatePosition(global::UnityEngine.Vector2 screenPosition)
		{
			global::UnityEngine.Transform transform = _gauge.canvas.transform;
			if (global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(cam: _uiCamera, rect: (transform is not null) ? (transform as global::UnityEngine.RectTransform) : null, screenPoint: screenPosition, localPoint: out var localPoint))
			{
				_rectTransform.anchoredPosition = localPoint;
			}
		}
	}
}
