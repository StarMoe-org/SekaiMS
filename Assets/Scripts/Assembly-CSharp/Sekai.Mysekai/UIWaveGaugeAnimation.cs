using System;
using System.Linq;
using CP;
using Coffee.UIExtensions;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class UIWaveGaugeAnimation : global::UnityEngine.UI.MaskableGraphic, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _fadeCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Mask _mask;

		private global::UnityEngine.Material _targetMaterial;

		private float _progress;

		private readonly int _heightWaveBackPropertyID = global::UnityEngine.Shader.PropertyToID("_Height_WaveBack");

		private readonly int _heightWaveFrontPropertyID = global::UnityEngine.Shader.PropertyToID("_Height_WaveFront");

		protected override void Awake()
		{
			base.Awake();
			material = new global::UnityEngine.Material(global::UnityEngine.Resources.Load<global::UnityEngine.Material>("Mysekai/Materials/UI-WaveGaugeAnimation"));
		}

		public void SetProgress(float progress)
		{
			float progress2;
			if (!(progress < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(progress);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				progress2 = ((progress == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(progress < num)) ? num : progress))))));
			}
			else
			{
				progress2 = 0f;
			}
			_progress = progress2;
			SetMaterialDirty();
			if (_mask != null)
			{
				_mask.enabled = false;
				_mask.enabled = true;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeInAsync(float duration = 0.2f)
		{
			_fadeCanvasGroup.alpha = 0f;
			await _fadeCanvasGroup.DOFade(1f, duration).ToAwaiter();
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public override global::UnityEngine.Material GetModifiedMaterial(global::UnityEngine.Material baseMaterial)
		{
			global::UnityEngine.Material modifiedMaterial = base.GetModifiedMaterial(baseMaterial);
			global::UnityEngine.Material targetMaterial = _targetMaterial;
			if (targetMaterial is null)
			{
				global::UnityEngine.Material material = new global::UnityEngine.Material(modifiedMaterial);
				material.renderQueue = modifiedMaterial.renderQueue;
				material.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
				_targetMaterial = material;
				targetMaterial = _targetMaterial;
			}
			targetMaterial.CopyPropertiesFromMaterial(modifiedMaterial);
			_targetMaterial.SetFloat(_heightWaveBackPropertyID, _progress);
			_targetMaterial.SetFloat(_heightWaveFrontPropertyID, _progress);
			return _targetMaterial;
		}

		public void SetupEffect(global::UnityEngine.GameObject fxPrefab)
		{
			if (global::CP.GameObjectUtility.IsNull(fxPrefab))
			{
				return;
			}
			global::Coffee.UIExtensions.UIParticle component = UnityEngine.Object.Instantiate(fxPrefab, transform).GetComponent<global::Coffee.UIExtensions.UIParticle>();
			if (!global::CP.GameObjectUtility.IsNull(component))
			{
				component.particles.Select((global::UnityEngine.ParticleSystem x) => x.GetComponent<global::UnityEngine.ParticleSystemRenderer>()).ForEach((global::UnityEngine.ParticleSystemRenderer x) =>
				{
					x.material.shader = global::UnityEngine.Shader.Find("UI/Default");
				});
				component.Play();
			}
		}

		public void Dispose()
		{
		}
	}
}
