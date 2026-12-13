using System;
using CP;
using JetBrains.Annotations;
using NaughtyAttributes;
using Sekai.Mysekai.Data;
using Sekai.Mysekai.Environment.Extension;
using Sekai.Mysekai.Rendering;
using Sekai.Rendering.Mysekai;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class EnvironmentShaderView : global::UnityEngine.MonoBehaviour
	{
		public static class Settings
		{
			public static global::UnityEngine.Color LightAdditiveColor = new global::UnityEngine.Color
			{
				a = 1f
			};

			public static float LightAdditiveIntensity = 0f;
		}

		private global::Sekai.Mysekai.Data.SiteEnvironmentConfig _destinationConfig;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::Sekai.Mysekai.Data.MysekaiGraphicsConfig _graphicsConfig;

		private SiteEnvironmentViewModel _viewModel;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private bool _isHomeSite;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private float _fadeProgress;

		private bool _isDestinationHomeSite;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.Mysekai.Data.SiteEnvironmentConfig CurrentConfig
		{
			get
			{
				return SiteEnvironmentViewModel.Instance.CurrentConfig;
			}
			set
			{
				SiteEnvironmentViewModel.Instance.CurrentConfig = value;
			}
		}

		public float FadeProgress
		{
			get
			{
				return _fadeProgress;
			}
			set
			{
				_fadeProgress = value;
			}
		}

		public void Setup()
		{
			_graphicsConfig = MysekaiGraphicsConfigLoader.LoadFromResource();
		}

		public void SetEnvironmentData(EnvironmentLoadData environmentLoadData)
		{
			_fadeProgress = 0f;
			CurrentConfig = environmentLoadData.Config;
			_destinationConfig = null;
			_isHomeSite = environmentLoadData.siteName == "home";
			global::UnityEngine.Shader.SetGlobalColor(ShaderPropertyId.SkyBottomColor, environmentLoadData.SkyBottomColor);
			if (CurrentConfig != null)
			{
				global::UnityEngine.Shader.SetGlobalInt(ShaderPropertyId.PhenomenaEmissionType, (int)CurrentConfig.EmissionType);
			}
		}

		public void PrepareCrossFade(EnvironmentLoadData prevData, EnvironmentLoadData nextData)
		{
			_fadeProgress = 0f;
			CurrentConfig = prevData.Config;
			_destinationConfig = nextData.Config;
			_isHomeSite = prevData.siteName == "home";
			_isDestinationHomeSite = nextData.siteName == "home";
		}

		public void OnUpdate()
		{
			SiteEnvironmentViewModel viewModel = _viewModel;
			if (viewModel == null)
			{
				_viewModel = SiteEnvironmentViewModel.Instance;
				viewModel = _viewModel;
				if (viewModel == null)
				{
					global::CP.LogUtility.LogError("ViewModelが設定されていません");
					return;
				}
			}
			global::UnityEngine.Light light = viewModel.Shader.Light;
			if (light != null && CurrentConfig != null)
			{
				global::UnityEngine.Vector3 vector = CurrentConfig.GetLightSettings().GetLightDirection(_isHomeSite);
				float z;
				float num;
				float num2;
				if (!(_destinationConfig != null))
				{
					float x = vector.x;
					float y = vector.y;
					z = vector.z;
					num = y;
					num2 = x;
				}
				else
				{
					vector = global::UnityEngine.Vector3.Slerp(b: _destinationConfig.GetLightSettings().GetLightDirection(_isDestinationHomeSite), t: _fadeProgress, a: vector);
					float x2 = vector.x;
					float y2 = vector.y;
					z = vector.z;
					num = y2;
					num2 = x2;
				}
				light.transform.forward = new global::UnityEngine.Vector3
				{
					x = -num2,
					y = -num,
					z = -z
				};
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.DirectionalLightVector = vector;
				if ((uint)CurrentConfig.RendererType >= 2u)
				{
					throw new global::System.ArgumentOutOfRangeException();
				}
				light.shadows = global::UnityEngine.LightShadows.Soft;
			}
			if (CurrentConfig != null)
			{
				global::Sekai.Mysekai.Data.LightSettingsData lightSettings = CurrentConfig.GetLightSettings();
				global::Sekai.Mysekai.Data.LightSettingsData lightSettingsData;
				if (!(_destinationConfig != null))
				{
					lightSettingsData = lightSettings;
				}
				else
				{
					global::Sekai.Mysekai.Data.LightSettingsData lightSettings2 = _destinationConfig.GetLightSettings();
					lightSettingsData = ((lightSettings2 != null) ? lightSettings2 : lightSettings);
				}
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.CharacterDirectionalLightColor = lightSettings.CharacterDirectionalLightColor.BlendWith(lightSettingsData.CharacterDirectionalLightColor, _fadeProgress);
				BlendAdditiveColor(ref global::Sekai.Rendering.Mysekai.MysekaiLightSettings.CharacterDirectionalLightColor, Settings.LightAdditiveColor, Settings.LightAdditiveIntensity);
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.PhenomenaDirectionalLightColor = lightSettings.PhenomenaDirectionalLightColor.BlendWith(lightSettingsData.PhenomenaDirectionalLightColor, _fadeProgress);
				BlendAdditiveColor(ref global::Sekai.Rendering.Mysekai.MysekaiLightSettings.PhenomenaDirectionalLightColor, Settings.LightAdditiveColor, Settings.LightAdditiveIntensity);
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.CharacterSkinShadeColor = lightSettings.CharacterSkinShadeColor.BlendWith(lightSettingsData.CharacterSkinShadeColor, _fadeProgress);
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.CharacterBodyShadeColor = lightSettings.CharacterBodyShadeColor.BlendWith(lightSettingsData.CharacterBodyShadeColor, _fadeProgress);
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.PhenomenaShadeColor = lightSettings.PhenomenaShadeColor.BlendWith(lightSettingsData.PhenomenaShadeColor, _fadeProgress);
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.DropShadowColor1 = lightSettings.DropShadowColor1.BlendWith(lightSettingsData.DropShadowColor1, _fadeProgress);
				_viewModel.TreasureShadow.Blit();
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.DropShadowColor2 = lightSettings.DropShadowColor2.BlendWith(lightSettingsData.DropShadowColor2, _fadeProgress);
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.DropShadowEdgeSmoothness = lightSettings.DropShadowEdgeSmoothness.BlendWith(lightSettingsData.DropShadowEdgeSmoothness, _fadeProgress);
			}
			if (_graphicsConfig != null)
			{
				global::Sekai.Rendering.Mysekai.MysekaiDitherSettings.DitherLength = _graphicsConfig.SiteObjectDitherDistanceLength;
				global::Sekai.Rendering.Mysekai.MysekaiDitherSettings.CircleDitherSize = _graphicsConfig.SiteObjectCircleDitherSize;
			}
			if (_graphicsConfig != null)
			{
				global::Sekai.Mysekai.Data.MysekaiGraphicsConfig.Object3DPreviewLightSettingsData object3DPreviewLightSettings = _graphicsConfig.Object3DPreviewLightSettings;
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.Object3DPreviewLightColor = object3DPreviewLightSettings.LightColor;
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.Object3DPreviewShadeColor = object3DPreviewLightSettings.ShadeColor;
				global::Sekai.Rendering.Mysekai.MysekaiLightSettings.Object3DPreviewLightDirection = object3DPreviewLightSettings.GetLightDirection();
			}
			if (!global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.IsDisableCloudShadow)
			{
				if (!(CurrentConfig != null))
				{
					global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.CloudShadowOpacity, 0f);
				}
				else
				{
					global::Sekai.Mysekai.Data.GlobalCloudSettings cloudSettings = CurrentConfig.GetCloudSettings();
					global::UnityEngine.Shader.SetGlobalTexture(value: cloudSettings.CloudShadowTexture, nameID: ShaderPropertyId.CloudShadowTexture);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(ShaderPropertyId.CloudShadowTextureScale, 1f / cloudSettings.CloudShadowTextureSize);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: cloudSettings.CloudShadowOpacity, nameId: ShaderPropertyId.CloudShadowOpacity);
					float y3 = cloudSettings.CloudScrollVelocity.y;
					float cloudScrollSpeed = cloudSettings.CloudScrollSpeed;
					float x3 = cloudSettings.CloudScrollVelocity.x;
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalVectorSafe(ShaderPropertyId.CloudScrollSpeed, new global::UnityEngine.Vector4
					{
						x = x3 * cloudScrollSpeed,
						y = y3 * cloudScrollSpeed
					});
				}
			}
			else
			{
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.CloudShadowOpacity, 0f);
			}
			if (CurrentConfig != null && _graphicsConfig != null)
			{
				global::Sekai.Mysekai.Data.GlobalCharacterSettingsData globalCharacterSettings = CurrentConfig.GetGlobalCharacterSettings();
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(value: globalCharacterSettings.OutlineColor, nameId: ShaderPropertyId.Character.OutlineColor);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(ShaderPropertyId.Character.OutlineDepthOffset, globalCharacterSettings.OutlineDepthOffset * 0.001f);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(ShaderPropertyId.Character.OutlineWidth, globalCharacterSettings.OutlineWidth * 0.001f);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: globalCharacterSettings.OutlineWidthMinRate, nameId: ShaderPropertyId.Character.OutlineWidthMinRate);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: globalCharacterSettings.OutlineWidthMaxRate, nameId: ShaderPropertyId.Character.OutlineWidthMaxRate);
				global::Sekai.Mysekai.Data.MysekaiGraphicsConfigCharacterData characterSettings = _graphicsConfig.CharacterSettings;
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: characterSettings.FaceSphereShadowEdge, nameId: ShaderPropertyId.Character.FaceSphereShadowEdge);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: characterSettings.FaceSphereShadowSmoothness, nameId: ShaderPropertyId.Character.FaceSphereShadowSmoothness);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(value: _graphicsConfig.StencilShadowColor, nameId: ShaderPropertyId.Character.StencilShadowColor);
			}
			if (_graphicsConfig != null)
			{
				global::UnityEngine.Shader.SetGlobalTexture(value: _graphicsConfig.TreeSettings.RareOverlayTexture, nameID: ShaderPropertyId.Tree.RareOverlayTexture);
			}
			if (_graphicsConfig != null)
			{
				global::Sekai.Mysekai.Data.MysekaiDropItemShadeSettings dropItemShadeSettings = _graphicsConfig.DropItemShadeSettings;
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: dropItemShadeSettings.PhenomenaLightIntensity, nameId: ShaderPropertyId.DropItem.PhenomenaLightIntensity);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: dropItemShadeSettings.NormalShadingIntensity, nameId: ShaderPropertyId.DropItem.NormalShadingIntensity);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: dropItemShadeSettings.NormalShadingEdgeSmoothness, nameId: ShaderPropertyId.DropItem.NormalShadingEdgeSmoothness);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: dropItemShadeSettings.NormalShadingEdgeThreshold, nameId: ShaderPropertyId.DropItem.NormalShadingEdgeThreshold);
			}
			if (CurrentConfig != null)
			{
				global::Sekai.Mysekai.Data.GlobalFixtureSettingsData globalFixtureSettings = CurrentConfig.GetGlobalFixtureSettings();
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(value: globalFixtureSettings.OutlineColor, nameId: ShaderPropertyId.Fixture.OutlineColor);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(ShaderPropertyId.Fixture.OutlineDepthOffset, globalFixtureSettings.OutlineDepthOffset * 0.001f);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(ShaderPropertyId.Fixture.OutlineWidth, globalFixtureSettings.OutlineWidth * 0.001f);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: globalFixtureSettings.OutlineWidthMinRate, nameId: ShaderPropertyId.Fixture.OutlineWidthMinRate);
				global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: globalFixtureSettings.OutlineWidthMaxRate, nameId: ShaderPropertyId.Fixture.OutlineWidthMaxRate);
			}
			if (_graphicsConfig != null)
			{
				global::Sekai.Mysekai.Data.MysekaiObjectShadeSettings mysekaiObjectShadeSettings = _graphicsConfig.MysekaiObjectShadeSettings;
				if (mysekaiObjectShadeSettings != null)
				{
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: mysekaiObjectShadeSettings.EdgeThreshold, nameId: ShaderPropertyId.ObjectShader.EdgeThreshold);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: mysekaiObjectShadeSettings.EdgeSmoothness, nameId: ShaderPropertyId.ObjectShader.EdgeSmoothness);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: mysekaiObjectShadeSettings.ShadowMaskEdge1, nameId: ShaderPropertyId.ObjectShader.ShadowMaskEdge1);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: mysekaiObjectShadeSettings.ShadowMaskEdge2, nameId: ShaderPropertyId.ObjectShader.ShadowMaskEdge2);
				}
			}
			if (!global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.IsDisableWind)
			{
				if (!(CurrentConfig != null))
				{
					global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.VertexWaveAnimationAmount, 0f);
				}
				else
				{
					global::Sekai.Mysekai.Data.GlobalWindSettingsData windSettingsData = CurrentConfig.WindSettingsData;
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: windSettingsData.WindSpeed, nameId: ShaderPropertyId.WindSpeed);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(value: windSettingsData.WindColor, nameId: ShaderPropertyId.WindColor);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: windSettingsData.VertexWaveAnimationAmount, nameId: ShaderPropertyId.VertexWaveAnimationAmount);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: windSettingsData.VertexWaveExponent, nameId: ShaderPropertyId.VertexWaveExponent);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: windSettingsData.VertexRandomAnimationAmount, nameId: ShaderPropertyId.VertexRandomAnimationAmount);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: windSettingsData.VertexRandomAnimationSpeed, nameId: ShaderPropertyId.VertexRandomAnimationSpeed);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: windSettingsData.WindWaveDistortionAmount, nameId: ShaderPropertyId.WindWaveDistortionAmount);
					global::Sekai.Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(value: windSettingsData.WindWaveDistortionFrequency, nameId: ShaderPropertyId.WindWaveDistortionFrequency);
					global::UnityEngine.Shader.SetGlobalTexture(value: windSettingsData.WindNoiseTexture, nameID: ShaderPropertyId.WindNoiseTexture);
				}
			}
			else
			{
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.VertexWaveAnimationAmount, 0f);
			}
			EnvironmentShaderViewModel shader = _viewModel.Shader;
			global::UnityEngine.Color dissoveEdgeColor = shader.SiteExtensionData.DissoveEdgeColor;
			float x4 = shader.SiteExtensionData.CenterPosition.x;
			float y4 = shader.SiteExtensionData.CenterPosition.y;
			float z2 = shader.SiteExtensionData.CenterPosition.z;
			float dissolveSmoothness = shader.SiteExtensionData.DissolveSmoothness;
			global::UnityEngine.Color fadeColor = shader.SiteExtensionData.FadeColor;
			float radius = shader.SiteExtensionData.Radius;
			float innerRadius = shader.SiteExtensionData.InnerRadius;
			float fadeMinRadius = shader.SiteExtensionData.FadeMinRadius;
			float fadeMaxRadius = shader.SiteExtensionData.FadeMaxRadius;
			float limitLineWidth = shader.SiteExtensionData.LimitLineWidth;
			if (!shader.SiteExtensionData.IsActive)
			{
				global::UnityEngine.Shader.DisableKeyword("_USE_MYSEKAI_SITE_EXTENSION");
			}
			else
			{
				global::UnityEngine.Shader.EnableKeyword("_USE_MYSEKAI_SITE_EXTENSION");
			}
			global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.SiteExtension.SiteExtensionRadius, radius);
			global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.SiteExtension.SiteExtensionInnerRadius, innerRadius);
			global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.SiteExtension.SiteExtensionSmoothness, dissolveSmoothness);
			global::UnityEngine.Shader.SetGlobalVector(ShaderPropertyId.SiteExtension.SiteExtensionCenter, new global::UnityEngine.Vector4
			{
				x = x4,
				y = y4,
				z = z2
			});
			global::UnityEngine.Shader.SetGlobalColor(ShaderPropertyId.SiteExtension.SiteExtensionEdgeColor, dissoveEdgeColor);
			global::UnityEngine.Shader.SetGlobalColor(ShaderPropertyId.SiteExtension.SiteExtensionFadeColor, fadeColor);
			global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.SiteExtension.SiteFadeMinRadius, fadeMinRadius);
			global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.SiteExtension.SiteFadeMaxRadius, fadeMaxRadius);
			global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.SiteExtension.SiteExtensionLimitLineWidth, limitLineWidth);
			if (_graphicsConfig != null)
			{
				global::Sekai.Mysekai.Data.MysekaiGraphicsConfig.RoadSettingsData road = _graphicsConfig.Road;
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.ObjectShader.RoadTextureScale, road.textureScale);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.ObjectShader.RoadShadowIntensity, road.roadShadowIntensity);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.ObjectShader.RoadShadowSize, road.roadShadowSize);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.ObjectShader.RoadShadowExponent, road.roadShadowExponent);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.ObjectShader.RoadCornerScale, road.roadCornerScale);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.ObjectShader.RoadCornerExponent, road.roadCornerExponent);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.ObjectShader.RoadEdgeShadowIntensity, road.edgeShadowIntensity);
				global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyId.ObjectShader.RoadEdgeShadowSize, road.edgeShadowSize);
			}
		}

		private static void BlendAdditiveColor(ref global::UnityEngine.Color color, global::UnityEngine.Color addColor, float intensity)
		{
			float num = global::UnityEngine.Mathf.GammaToLinearSpace(color.r);
			float num2 = global::UnityEngine.Mathf.GammaToLinearSpace(color.g);
			float num3 = global::UnityEngine.Mathf.GammaToLinearSpace(color.b);
			float a = color.a;
			float num4 = global::UnityEngine.Mathf.GammaToLinearSpace(addColor.r);
			float num5 = global::UnityEngine.Mathf.GammaToLinearSpace(addColor.g);
			float num6 = global::UnityEngine.Mathf.GammaToLinearSpace(addColor.b);
			float num7 = 0f;
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(intensity);
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			float r = global::UnityEngine.Mathf.LinearToGammaSpace(num + ((intensity == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(intensity > num7)) ? num7 : intensity)))))) * num4);
			float num10 = 0f;
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(intensity);
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			float g = global::UnityEngine.Mathf.LinearToGammaSpace(num2 + ((intensity == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(intensity > num10)) ? num10 : intensity)))))) * num5);
			float num13 = 0f;
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(intensity);
			uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
			float b = global::UnityEngine.Mathf.LinearToGammaSpace(num3 + ((intensity == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(intensity > num13)) ? num13 : intensity)))))) * num6);
			color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}
	}
}
