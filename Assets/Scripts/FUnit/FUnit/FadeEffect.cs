using System;
using UnityEngine;

namespace FUnit
{
	public class FadeEffect : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.Color targetColor;

		private global::UnityEngine.Color deltaColor;

		private float fadeTimeRemaining;

		private global::UnityEngine.Renderer fadeRenderer;

		private global::UnityEngine.Material material;

		public global::System.Action OnFadeComplete { get; set; }

		public bool IsFadeComplete => fadeTimeRemaining <= 0f;

		public global::UnityEngine.Color Color
		{
			get
			{
				AcquireMaterial();
				return material.color;
			}
		}

		public float Alpha
		{
			get
			{
				AcquireMaterial();
				return material.color.a;
			}
		}

		public void SetColor(global::UnityEngine.Color inColor)
		{
			AcquireMaterial();
			material.color = inColor;
			fadeTimeRemaining = 0f;
		}

		public void EndFadeImmediately()
		{
			AcquireMaterial();
			material.color = targetColor;
			global::System.Action action = OnFadeComplete;
			fadeTimeRemaining = 0f;
			action?.Invoke();
		}

		public void FadeToColor(global::UnityEngine.Color inColor, float inFadeTime)
		{
			AcquireMaterial();
			global::UnityEngine.Material material = this.material;
			targetColor = inColor;
			fadeTimeRemaining = inFadeTime;
			if (!(inFadeTime <= 0f))
			{
				global::UnityEngine.Color color = material.color;
				float num = fadeTimeRemaining;
				deltaColor = new global::UnityEngine.Color
				{
					r = (inColor.r - color.r) / num,
					g = (inColor.g - color.g) / num,
					b = (inColor.b - color.b) / num,
					a = (inColor.a - color.a) / num
				};
			}
			else
			{
				material.color = inColor;
			}
		}

		public void FadeToAlpha(float inAlpha, float inFadeTime)
		{
			AcquireMaterial();
			global::UnityEngine.Color color = this.material.color;
			global::UnityEngine.Material material = this.material;
			targetColor = new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b,
				a = inAlpha
			};
			fadeTimeRemaining = inFadeTime;
			float b;
			float a;
			float r;
			float g;
			if (!(inFadeTime <= 0f))
			{
				global::UnityEngine.Color color2 = material.color;
				float num = fadeTimeRemaining;
				deltaColor = new global::UnityEngine.Color
				{
					r = (color.r - color2.r) / num,
					g = (color.g - color2.g) / num,
					b = (color.b - color2.b) / num,
					a = (inAlpha - color2.a) / num
				};
				if (!((inAlpha - color2.a) / num * ((inAlpha - color2.a) / num) + ((color.b - color2.b) / num * ((color.b - color2.b) / num) + ((color.r - color2.r) / num * ((color.r - color2.r) / num) + (color.g - color2.g) / num * ((color.g - color2.g) / num))) < 9.9999994E-11f))
				{
					return;
				}
				material = this.material;
				fadeTimeRemaining = 0f;
				b = targetColor.b;
				a = targetColor.a;
				r = targetColor.r;
				g = targetColor.g;
			}
			else
			{
				float r2 = color.r;
				float g2 = color.g;
				float b2 = color.b;
				a = inAlpha;
				b = b2;
				g = g2;
				r = r2;
			}
			material.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			OnFadeComplete?.Invoke();
		}

		private void AcquireMaterial()
		{
			if (fadeRenderer == null)
			{
				fadeRenderer = GetComponent<global::UnityEngine.Renderer>();
			}
			if (material == null)
			{
				material = fadeRenderer.material;
			}
		}

		private void Start()
		{
			fadeTimeRemaining = 0f;
			AcquireMaterial();
			SetColor(targetColor = material.color);
		}

		private void LateUpdate()
		{
			float num = fadeTimeRemaining;
			if (num > 0f)
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				global::UnityEngine.Material material = this.material;
				fadeTimeRemaining = num - deltaTime;
				if (!(num - deltaTime <= 0f))
				{
					global::UnityEngine.Color color = material.color;
					float r = deltaColor.r;
					float g = deltaColor.g;
					float b = deltaColor.b;
					float a = deltaColor.a;
					float deltaTime2 = global::UnityEngine.Time.deltaTime;
					material.color = new global::UnityEngine.Color
					{
						r = color.r + r * deltaTime2,
						g = color.g + g * deltaTime2,
						b = color.b + b * deltaTime2,
						a = color.a + a * deltaTime2
					};
				}
				else
				{
					material.color = targetColor;
					OnFadeComplete?.Invoke();
				}
			}
			global::UnityEngine.Material material2 = this.material;
			fadeRenderer.enabled = material2.color.a > 0f;
		}
	}
}
