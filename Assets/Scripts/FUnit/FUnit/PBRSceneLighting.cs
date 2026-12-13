using System;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class PBRSceneLighting : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class EnvironmentLighting
		{
			public enum AmbientType
			{
				IrradianceMap,
				Tricolor,
				SingleColor
			}

			[global::UnityEngine.HeaderAttribute("Indirect Diffuse (Ambient)")]
			public AmbientType ambientType;

			public global::UnityEngine.Color skyColor;

			public global::UnityEngine.Color horizonColor;

			public global::UnityEngine.Color groundColor;

			public global::UnityEngine.Texture irradianceMap;

			[global::UnityEngine.RangeAttribute(0f, 8f)]
			public float irradianceIntensity;

			[global::UnityEngine.HeaderAttribute("Indirect Specular (Reflection)")]
			public global::UnityEngine.Texture environmentMap;

			[global::UnityEngine.RangeAttribute(0f, 8f)]
			public float environmentIntensity;

			public int environmentMipMapCount;
		}

		public bool applyEveryFrame = true;

		[global::UnityEngine.RangeAttribute(0f, 8f)]
		public float intensity = 1f;

		public EnvironmentLighting environment;

		public global::UnityEngine.Texture brdfSpecularLookupTexture;

		private static readonly int IndirectDiffuseStyleProperty = global::UnityEngine.Shader.PropertyToID("_IndirectDiffuseStyle");

		private static readonly int AmbientSkyColorProperty = global::UnityEngine.Shader.PropertyToID("_AmbientSkyColor");

		private static readonly int AmbientHorizonColorProperty = global::UnityEngine.Shader.PropertyToID("_AmbientHorizonColor");

		private static readonly int AmbientGroundColorProperty = global::UnityEngine.Shader.PropertyToID("_AmbientGroundColor");

		private static readonly int IrradianceMapProperty = global::UnityEngine.Shader.PropertyToID("_IrradianceMap");

		private static readonly int IrradianceIntensityProperty = global::UnityEngine.Shader.PropertyToID("_IrradianceIntensity");

		private static readonly int EnvironmentMapProperty = global::UnityEngine.Shader.PropertyToID("_EnvironmentMap");

		private static readonly int EnvironmentIntensityProperty = global::UnityEngine.Shader.PropertyToID("_EnvironmentIntensity");

		private static readonly int EnvironmentDetailScaleProperty = global::UnityEngine.Shader.PropertyToID("_EnvironmentDetailScale");

		private static readonly int SpecularBRDFMapProperty = global::UnityEngine.Shader.PropertyToID("_SpecularBRDFMap");

		public void SetEnvironment(EnvironmentLighting inEnvironment)
		{
			environment = inEnvironment;
			ApplyEnvironment(environment);
		}

		public void ApplyEnvironment(EnvironmentLighting inEnvironment)
		{
			EnvironmentLighting.AmbientType ambientType = inEnvironment.ambientType;
			global::UnityEngine.Shader.SetGlobalInt(IndirectDiffuseStyleProperty, (ambientType != EnvironmentLighting.AmbientType.SingleColor) ? (((ambientType == EnvironmentLighting.AmbientType.Tricolor) ? 1 : 0) & 1) : ((int)ambientType));
			float r = inEnvironment.skyColor.r;
			float g = inEnvironment.skyColor.g;
			float num = intensity;
			float b = inEnvironment.skyColor.b;
			float a = inEnvironment.skyColor.a;
			global::UnityEngine.Shader.SetGlobalColor(AmbientSkyColorProperty, new global::UnityEngine.Color
			{
				r = r * num,
				g = g * num,
				b = b * num,
				a = a * num
			});
			float r2 = inEnvironment.horizonColor.r;
			float g2 = inEnvironment.horizonColor.g;
			float num2 = intensity;
			float b2 = inEnvironment.horizonColor.b;
			float a2 = inEnvironment.horizonColor.a;
			global::UnityEngine.Shader.SetGlobalColor(AmbientHorizonColorProperty, new global::UnityEngine.Color
			{
				r = r2 * num2,
				g = g2 * num2,
				b = b2 * num2,
				a = a2 * num2
			});
			float r3 = inEnvironment.groundColor.r;
			float g3 = inEnvironment.groundColor.g;
			float num3 = intensity;
			float b3 = inEnvironment.groundColor.b;
			float a3 = inEnvironment.groundColor.a;
			global::UnityEngine.Shader.SetGlobalColor(AmbientGroundColorProperty, new global::UnityEngine.Color
			{
				r = r3 * num3,
				g = g3 * num3,
				b = b3 * num3,
				a = a3 * num3
			});
			global::UnityEngine.Shader.SetGlobalTexture(IrradianceMapProperty, inEnvironment.irradianceMap);
			global::UnityEngine.Shader.SetGlobalFloat(IrradianceIntensityProperty, inEnvironment.irradianceIntensity * intensity);
			global::UnityEngine.Shader.SetGlobalTexture(EnvironmentMapProperty, inEnvironment.environmentMap);
			global::UnityEngine.Shader.SetGlobalFloat(EnvironmentIntensityProperty, inEnvironment.environmentIntensity * intensity);
			int environmentMipMapCount = inEnvironment.environmentMipMapCount;
			global::UnityEngine.Shader.SetGlobalFloat(EnvironmentDetailScaleProperty, (environmentMipMapCount <= 1) ? 1 : environmentMipMapCount);
		}

		private static int AmbientTypeToInt(EnvironmentLighting.AmbientType inAmbientType)
		{
			return (inAmbientType != EnvironmentLighting.AmbientType.SingleColor) ? (((inAmbientType == EnvironmentLighting.AmbientType.Tricolor) ? 1 : 0) & 1) : ((int)inAmbientType);
		}

		private void Start()
		{
			global::UnityEngine.Shader.SetGlobalTexture(SpecularBRDFMapProperty, brdfSpecularLookupTexture);
			ApplyEnvironment(environment);
		}

		private void Update()
		{
			if (applyEveryFrame)
			{
				global::UnityEngine.Shader.SetGlobalTexture(SpecularBRDFMapProperty, brdfSpecularLookupTexture);
				ApplyEnvironment(environment);
			}
		}
	}
}
