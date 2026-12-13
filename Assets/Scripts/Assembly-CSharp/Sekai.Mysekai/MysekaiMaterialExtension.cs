using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public static class MysekaiMaterialExtension
	{
		private const float DITHER_DEFAULT_VALUE = 1f;

		public static void ResetDither(this global::UnityEngine.Material material)
		{
			material.SetDitherAlpha(1f);
		}

		public static void SetDitherActive(this global::UnityEngine.Material material, bool active)
		{
			material.TrySetInt(ShaderPropertyId.UseDither, active ? 1 : 0);
		}

		public static void SetCameraDitherActive(this global::UnityEngine.Material material, bool active)
		{
			material.TrySetInt(ShaderPropertyId.UseCameraDither, active ? 1 : 0);
		}

		public static void SetDitherAlpha(this global::UnityEngine.Material material, float value)
		{
			int value2;
			int value3;
			if (value > 0.999f)
			{
				material.EnableKeyword("_DISABLE_DITHER");
				material.DisableKeyword("_ENABLE_DITHER");
				value2 = 0;
				value3 = 1;
			}
			else
			{
				material.DisableKeyword("_DISABLE_DITHER");
				material.EnableKeyword("_ENABLE_DITHER");
				value2 = 1;
				value3 = 0;
			}
			material.TrySetInt(ShaderPropertyId.UseDither, value2);
			material.TrySetInt(ShaderPropertyId.DisableDither, value3);
			if (material.HasProperty(global::Sekai.ShaderPropertyID.MysekaiCharacter.DitherAlpha))
			{
				material.TrySetFloat(global::Sekai.ShaderPropertyID.MysekaiCharacter.DitherAlpha, value);
			}
		}

		public static float GetDitherAlpha(this global::UnityEngine.Material material)
		{
			if (material.HasProperty(global::Sekai.ShaderPropertyID.MysekaiCharacter.DitherAlpha))
			{
				return material.GetFloat(global::Sekai.ShaderPropertyID.MysekaiCharacter.DitherAlpha);
			}
			return 1f;
		}

		public static void EnableAlphaClip(this global::UnityEngine.Material material, bool on)
		{
			material.TrySetInt(ShaderPropertyId.ObjectShader.UseAlphaClip, on ? 1 : 0);
			if (on)
			{
				material.EnableKeyword("_USE_ALPHA_CLIP");
			}
			else
			{
				material.DisableKeyword("_USE_ALPHA_CLIP");
			}
		}

		public static void EnableAlphaClip(this global::UnityEngine.MaterialPropertyBlock propertyBlock, bool on)
		{
			propertyBlock.SetInt(ShaderPropertyId.ObjectShader.UseAlphaClip, on ? 1 : 0);
		}

		public static bool HasItemShader(this global::UnityEngine.Material material)
		{
			if (!(material.shader == null))
			{
				if (!material.shader.name.Equals("Mysekai/Object"))
				{
					return false;
				}
				int num = material.GetInt(ShaderPropertyId.ObjectShader.ObjectShaderUsage);
				return (num == 4) | (num == 13);
			}
			return false;
		}

		public static void SetColorMask(this global::UnityEngine.Material material, global::UnityEngine.Rendering.ColorWriteMask colorWriteMask)
		{
			material.TrySetInt(ShaderPropertyId.ColorMask, (int)colorWriteMask);
		}

		public static void SetMysekaiEmissionOverride(this global::UnityEngine.Material material, MysekaiPhenomenaEmissionOverrideMode mode)
		{
			material.TrySetInt(ShaderPropertyId.ObjectShader.PhenomenaEmissionOverrideMode, (int)mode);
		}

		public static void SetRareType(this global::UnityEngine.Material material, TreeRarityType rarityType)
		{
			material.TrySetInt(ShaderPropertyId.Tree.TreeRarityType, (int)rarityType);
			if (rarityType != TreeRarityType.None)
			{
				if ((uint)(rarityType + -1) <= 1u)
				{
					material.TrySetInt(ShaderPropertyId.UseRare, 1);
					material.EnableKeyword("_USE_RARE");
				}
			}
			else
			{
				material.TrySetInt(ShaderPropertyId.UseRare, 0);
				material.DisableKeyword("_USE_RARE");
			}
		}

		public static void SetPhenomenaLighting(this global::UnityEngine.Material material, bool on)
		{
			if (material.shader == null)
			{
				return;
			}
			int value;
			if (on)
			{
				material.TryDisableKeyword("_SKIP_PHENOMENA_LIGHT");
				value = 0;
			}
			else
			{
				material.TryEnableKeyword("_SKIP_PHENOMENA_LIGHT");
				value = 1;
			}
			material.TrySetInt(ShaderPropertyId.SkipPhenomenaLighting, value);
			string name = material.shader.name;
			int nameId;
			if (!(name == "Mysekai/Object"))
			{
				if (!(name == "Mysekai/Effect/UberUnlit"))
				{
					nameId = ShaderPropertyId.ObjectShader.UsePhenomenaLighting;
				}
				else
				{
					material.TrySetInt(ShaderPropertyId.EffectUberUnlit.PhenomenaLightingEnabled, on ? 1 : 0);
					nameId = ShaderPropertyId.EffectUberUnlit.PhenomenaLightEnabled;
				}
			}
			else
			{
				nameId = ShaderPropertyId.ObjectShader.UsePhenomenaLighting;
			}
			material.TrySetInt(nameId, on ? 1 : 0);
		}

		public static void SetManualEmission(this global::UnityEngine.Material material, bool on)
		{
			material.TrySetInt(ShaderPropertyId.ObjectShader.EnableManualEmission, on ? 1 : 0);
		}

		public static void SetFixtureShaderBlendMode(this global::UnityEngine.Material material, FixtureObjectBlendMode blendMode)
		{
			material.TrySetInt(ShaderPropertyId.ObjectShader.FixtureObjectBlendMode, (int)blendMode);
		}

		public static void SetFixtureProperty(this global::UnityEngine.Material material, int propertyId, int value)
		{
			material.TrySetInt(propertyId, value);
		}

		public static void SetLocalMapping(this global::UnityEngine.Material material, bool on)
		{
			if (on)
			{
				material.EnableKeyword("_USE_LOCAL_MAPPING");
			}
			else
			{
				material.DisableKeyword("_USE_LOCAL_MAPPING");
			}
			material.TrySetInt(ShaderPropertyId.ObjectShader.MainTextureLocalMapping, on ? 1 : 0);
		}

		public static void SetLocalMapping(this global::UnityEngine.MaterialPropertyBlock material, bool on)
		{
			material.SetInt(ShaderPropertyId.ObjectShader.MainTextureLocalMapping, on ? 1 : 0);
		}

		public static bool TryGetInt(this global::UnityEngine.Material material, int nameId, out int value)
		{
			bool flag = material.HasProperty(nameId);
			value = (flag ? material.GetInt(nameId) : 0);
			return flag;
		}

		public static bool TryGetFloat(this global::UnityEngine.Material material, int nameId, out float value)
		{
			bool flag = material.HasProperty(nameId);
			value = (flag ? ((float)material.GetInt(nameId)) : 0f);
			return flag;
		}

		public static void TrySetInt(this global::UnityEngine.Material material, int nameId, int value)
		{
			if (material.HasProperty(nameId) && material.GetInt(nameId) != value)
			{
				material.SetInt(nameId, value);
			}
		}

		public static void TryEnableKeyword(this global::UnityEngine.Material material, string keyword)
		{
			if (!material.IsKeywordEnabled(keyword))
			{
				material.EnableKeyword(keyword);
			}
		}

		public static void TryDisableKeyword(this global::UnityEngine.Material material, string keyword)
		{
			if (material.IsKeywordEnabled(keyword))
			{
				material.DisableKeyword(keyword);
			}
		}

		public static void TrySetInt(this global::UnityEngine.Material material, string name, int value)
		{
			if (material.HasProperty(name) && material.GetInt(name) != value)
			{
				material.SetInt(name, value);
			}
		}

		public static void TrySetFloat(this global::UnityEngine.Material material, int nameId, float value)
		{
			if (material.HasProperty(nameId))
			{
				float num = material.GetFloat(nameId);
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (!(global::System.Math.Abs(value - num) < ((!(((!(global::System.Math.Abs(num) > global::System.Math.Abs(value))) ? global::System.Math.Abs(value) : global::System.Math.Abs(num)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num) > global::System.Math.Abs(value))) ? global::System.Math.Abs(value) : global::System.Math.Abs(num)) * 1E-06f))))
				{
					material.SetFloat(nameId, value);
				}
			}
		}

		public static void TrySetVector(this global::UnityEngine.Material material, int nameId, global::UnityEngine.Vector3 value)
		{
			if (material.HasProperty(nameId))
			{
				global::UnityEngine.Vector4 vector = material.GetVector(nameId);
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (!((vector.z - value.z) * (vector.z - value.z) + ((vector.x - value.x) * (vector.x - value.x) + (vector.y - value.y) * (vector.y - value.y)) <= epsilon))
				{
					material.SetVector(nameId, new global::UnityEngine.Vector4
					{
						x = value.x,
						y = value.y,
						z = value.z
					});
				}
			}
		}

		public static void TrySetTexture(this global::UnityEngine.Material material, int nameId, global::UnityEngine.Texture value)
		{
			if (!(material.GetTexture(nameId) == value))
			{
				material.SetTexture(nameId, value);
			}
		}

		private static string GetShaderName(global::UnityEngine.Material material)
		{
			global::UnityEngine.Shader shader = material.shader;
			if (shader == null)
			{
				return "null";
			}
			return shader.name;
		}
	}
}
