using System;
using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class BulkHarvestChargeGaugeView : global::UnityEngine.MonoBehaviour
	{
		private const float FADE_TIME = 0.1f;

		private const float MAX_RATE = 1f;

		private const string MAX_EFFECT_PREFAB_NAME = "fx_mysekai_bulk_harvest_gauge_charge";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _gaugeImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _maxEffectRoot;

		private global::DG.Tweening.Tweener _alphaTweener;

		private global::UnityEngine.GameObject _maxEffectObject;

		private global::Sekai.AssetBundleLoader _maxEffectBundleLoader;

		public void Setup()
		{
			LoadMaxEffect();
			HideImmediate();
		}

		internal void HideImmediate()
		{
			if (!(_canvasGroup == null))
			{
				global::DG.Tweening.Tweener alphaTweener = _alphaTweener;
				if (alphaTweener != null)
				{
					alphaTweener.Kill();
					_alphaTweener = null;
				}
				SetMaxEffectActive(isActive: false);
				_canvasGroup.alpha = 0f;
				_canvasGroup.gameObject.SetActive(value: false);
			}
		}

		public void SetRate(float rate)
		{
			if (!(_gaugeImage == null))
			{
				global::Sekai.UI.CustomImage gaugeImage = _gaugeImage;
				float fillAmount;
				if (!(rate < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					fillAmount = ((rate == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(rate < num)) ? num : rate))))));
				}
				else
				{
					fillAmount = 0f;
				}
				gaugeImage.fillAmount = fillAmount;
				float num7;
				if (!(rate < 0f))
				{
					float num4 = 1f;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num7 = ((rate == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(rate < num4)) ? num4 : rate))))));
				}
				else
				{
					num7 = 0f;
				}
				SetMaxEffectActive(num7 >= 1f);
			}
		}

		public void Show()
		{
			if (!(_gaugeImage == null) && !(_canvasGroup == null))
			{
				_alphaTweener?.Kill(complete: true);
				_canvasGroup.gameObject.SetActive(value: true);
				_alphaTweener = _canvasGroup.DOFade(1f, 0.1f);
			}
		}

		public void Hide()
		{
			if (!(_canvasGroup == null))
			{
				_alphaTweener?.Kill(complete: true);
				SetMaxEffectActive(isActive: false);
				_alphaTweener = _canvasGroup.DOFade(0f, 0.1f).OnComplete(() =>
				{
					_canvasGroup.gameObject.SetActive(value: false);
				});
			}
		}

		private void SetMaxEffectActive(bool isActive)
		{
			if (!(_maxEffectObject == null) && _maxEffectObject.activeSelf != isActive)
			{
				_maxEffectObject.SetActive(isActive);
			}
		}

		internal void LoadMaxEffect()
		{
			global::UnityEngine.GameObject gameObject = LoadMaxEffectPrefab();
			if (!(gameObject == null))
			{
				_maxEffectObject = global::CP.GameObjectUtility.Instantiate(gameObject, _maxEffectRoot);
				_maxEffectObject.SetActive(value: false);
			}
		}

		private global::UnityEngine.GameObject LoadMaxEffectPrefab()
		{
			try
			{
				_maxEffectBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui_anim/bulk_harvest_gauge_charge");
				return _maxEffectBundleLoader.LoadResource<global::UnityEngine.GameObject>("fx_mysekai_bulk_harvest_gauge_charge");
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return null;
			}
		}

		private void OnDestroy()
		{
			global::DG.Tweening.Tweener alphaTweener = _alphaTweener;
			if (alphaTweener != null)
			{
				alphaTweener.Kill();
				_alphaTweener = null;
			}
			if (_maxEffectBundleLoader != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_maxEffectBundleLoader);
				_maxEffectBundleLoader = null;
			}
		}
	}
}
