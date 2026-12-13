using CP;
using JetBrains.Annotations;
using Sekai.Mysekai.Rendering;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class EnvironmentSkyView : global::UnityEngine.MonoBehaviour
	{
		private static class ShaderPropertyId
		{
			public static readonly int FadeProgress = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_FadeProgress");

			public static readonly int RampTex1 = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RampTex1");

			public static readonly int RampTex2 = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RampTex2");

			public static readonly int AdditiveColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_AdditiveColor");
		}

		public static class Settings
		{
			public static global::UnityEngine.Color AdditiveColor = new global::UnityEngine.Color
			{
				a = 1f
			};

			public static float AdditiveIntensity = 0f;
		}

		private float _skyboxFadeProgress;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _effectRoot;

		[global::UnityEngine.SerializeField]
		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.MeshRenderer _skyMeshRenderer;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;

		public global::UnityEngine.Transform EffectRoot
		{
			get
			{
				global::UnityEngine.Transform effectRoot = _effectRoot;
				if (effectRoot is not null)
				{
					return effectRoot;
				}
				return transform;
			}
		}

		public float FadeProgress
		{
			get
			{
				return _skyboxFadeProgress;
			}
			set
			{
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
				_skyboxFadeProgress = value;
				if (materialPropertyBlock != null && !(_skyMeshRenderer == null))
				{
					_materialPropertyBlock.SetFloat(ShaderPropertyId.FadeProgress, value);
					_skyMeshRenderer.SetPropertyBlock(_materialPropertyBlock);
				}
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public SiteEnvironmentEffector EnvironmentSkyEffect { get; set; }

		public void OnUpdate()
		{
			if (_materialPropertyBlock == null)
			{
				_materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			if (_skyMeshRenderer == null)
			{
				return;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance && _skyMeshRenderer != null)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (player != null)
				{
					_skyMeshRenderer.transform.position = player.GetViewTransform().position;
				}
			}
			float r = Settings.AdditiveColor.r;
			float additiveIntensity = Settings.AdditiveIntensity;
			float num = global::UnityEngine.Mathf.GammaToLinearSpace(r);
			float num2 = global::UnityEngine.Mathf.GammaToLinearSpace(Settings.AdditiveColor.g);
			float num3 = global::UnityEngine.Mathf.GammaToLinearSpace(Settings.AdditiveColor.b);
			global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
			int additiveColor = ShaderPropertyId.AdditiveColor;
			float r2 = global::UnityEngine.Mathf.LinearToGammaSpace(additiveIntensity * num);
			float g = global::UnityEngine.Mathf.LinearToGammaSpace(additiveIntensity * num2);
			float b = global::UnityEngine.Mathf.LinearToGammaSpace(additiveIntensity * num3);
			materialPropertyBlock.SetColor(additiveColor, new global::UnityEngine.Color
			{
				r = r2,
				g = g,
				b = b
			});
			_skyMeshRenderer.SetPropertyBlock(_materialPropertyBlock);
		}

		public void Setup()
		{
			global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
			if (materialPropertyBlock == null)
			{
				_materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
				materialPropertyBlock = _materialPropertyBlock;
			}
			materialPropertyBlock.Clear();
			if (_skyMeshRenderer == null)
			{
				global::CP.LogUtility.LogError("_skyMeshRenderer が nullです。 EnvironmentSkyView のインスペクターを確認してください");
			}
			else
			{
				_skyMeshRenderer.SetPropertyBlock(_materialPropertyBlock);
			}
		}

		public void SetRampTexture(global::UnityEngine.Texture2D rampTexture1)
		{
			SetMaterialTexture(ShaderPropertyId.RampTex1, rampTexture1);
		}

		public void PrepareCrossFade(global::UnityEngine.Texture2D rampTexture1, global::UnityEngine.Texture2D rampTexture2)
		{
			bool flag = rampTexture1 == null;
			bool flag2 = rampTexture2 == null;
			SetMaterialTexture(ShaderPropertyId.RampTex1, rampTexture1);
			SetMaterialTexture(ShaderPropertyId.RampTex2, rampTexture2);
		}

		private void SetMaterialTexture(int id, global::UnityEngine.Texture2D texture)
		{
			if (!(texture == null) && !(_skyMeshRenderer == null))
			{
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
				if (materialPropertyBlock != null)
				{
					materialPropertyBlock.SetTexture(id, texture);
					_skyMeshRenderer.SetPropertyBlock(_materialPropertyBlock);
				}
			}
		}
	}
}
