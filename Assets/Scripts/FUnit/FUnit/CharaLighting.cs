using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class CharaLighting : global::UnityEngine.MonoBehaviour
	{
		private enum KeyLightType
		{
			Costume,
			Hair,
			Skin
		}

		[global::System.SerializableAttribute]
		public class SpotLightData
		{
			public global::UnityEngine.Vector3 position = global::UnityEngine.Vector3.zero;

			public global::UnityEngine.Quaternion rotation;

			public float spotAngle;

			[global::UnityEngine.ColorUsageAttribute(false, true)]
			public global::UnityEngine.Color color;

			[global::UnityEngine.RangeAttribute(0f, 1f)]
			public float diffuseFactor;

			public SpotLightData()
			{
				global::UnityEngine.Quaternion identity = global::UnityEngine.Quaternion.identity;
				color = new global::UnityEngine.Color
				{
					a = 1f
				};
				diffuseFactor = 1f;
				rotation = identity;
			}
		}

		[global::System.SerializableAttribute]
		public class PointLightData
		{
			public global::UnityEngine.Vector3 position;

			public float range;

			[global::UnityEngine.ColorUsageAttribute(false, true)]
			public global::UnityEngine.Color color;

			[global::UnityEngine.RangeAttribute(0f, 1f)]
			public float diffuseFactor;

			public PointLightData()
			{
				global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
				color = new global::UnityEngine.Color
				{
					a = 1f
				};
				position = zero;
				diffuseFactor = 1f;
			}
		}

		public static class ShaderProperties
		{
			public static readonly int RimLightDir = global::UnityEngine.Shader.PropertyToID("_RimLightDir");

			public static readonly int RimLightColor = global::UnityEngine.Shader.PropertyToID("_RimLightColor");

			public static readonly int RimLightOverflow = global::UnityEngine.Shader.PropertyToID("_RimLightOverflow");

			public static readonly int BackRimLight = global::UnityEngine.Shader.PropertyToID("_BackRimLight");

			public static readonly int KeyLightDir = global::UnityEngine.Shader.PropertyToID("_DirectionalLightDir1");

			public static readonly int KeyLightColor = global::UnityEngine.Shader.PropertyToID("_DirectionalLightColor1");

			public static readonly int AdditiveColorData = global::UnityEngine.Shader.PropertyToID("_AdditiveColorData");

			public static readonly int AdditiveColor = global::UnityEngine.Shader.PropertyToID("_AdditiveColor");

			public static readonly int ChangeColor = global::UnityEngine.Shader.PropertyToID("_ChangeColor");

			public static readonly int EyeGlow = global::UnityEngine.Shader.PropertyToID("_GlowRatio");

			public static readonly int HighlightGlow = global::UnityEngine.Shader.PropertyToID("_HighlightGlow");

			public static readonly int HighlightColor = global::UnityEngine.Shader.PropertyToID("_HighlightColor");

			public static readonly int BaseHeight = global::UnityEngine.Shader.PropertyToID("_BaseHeight");

			public static readonly int HeightGradation = global::UnityEngine.Shader.PropertyToID("_HeightGradation");

			public static readonly int CharaShadowColor = global::UnityEngine.Shader.PropertyToID("_CharaShadowColor");

			public static readonly int SpotLightPos1 = global::UnityEngine.Shader.PropertyToID("_SpotLightPos1");

			public static readonly int SpotLightDir1 = global::UnityEngine.Shader.PropertyToID("_SpotLightDir1");

			public static readonly int SpotLightColor1 = global::UnityEngine.Shader.PropertyToID("_SpotLightColor1");

			public static readonly int PointLightPos1 = global::UnityEngine.Shader.PropertyToID("_PointLightPos1");

			public static readonly int PointLightColor1 = global::UnityEngine.Shader.PropertyToID("_PointLightColor1");
		}

		private class RendererInfo
		{
			public readonly global::UnityEngine.Renderer renderer;

			public readonly int materialCount;

			public readonly KeyLightType keyLightType;

			public RendererInfo(global::UnityEngine.Renderer renderer, int materialCount, KeyLightType keyLightType)
			{
				this.renderer = renderer;
				this.materialCount = materialCount;
				this.keyLightType = keyLightType;
			}
		}

		private class EyeRendererInfo : RendererInfo
		{
			public readonly EyeLookNew.EyeSide side;

			public EyeRendererInfo(EyeLookNew.EyeRenderer eyeRenderer, int materialCount, KeyLightType keyLightType)
				: base(eyeRenderer.renderer, materialCount, keyLightType)
			{
				side = eyeRenderer.side;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass41_0
		{
			public CharaLighting _003C_003E4__this;

			public global::UnityEngine.Vector3 rimLightDir;

			public global::UnityEngine.Vector4 additiveColorAndDiffuseFactor;

			public global::UnityEngine.Vector4 additiveColorData;

			public global::UnityEngine.Vector3 keyLightDir;

			public global::UnityEngine.Vector4 spotLightPosition1;

			public global::UnityEngine.Vector4 spotLightDirectionAndCone1;

			public global::UnityEngine.Vector4 spotLightColor1;

			public global::UnityEngine.Vector4 pointLightPositionAndRange1;

			public global::UnityEngine.Vector4 pointLightColor1;
		}

		private static readonly global::System.Collections.Generic.List<string> SkinColorTargetMaterialNames = new global::System.Collections.Generic.List<string> { "skin", "face", "eye", "tooth" };

		private static readonly string HairColorTargetMaterialName = "hair";

		public global::UnityEngine.Vector3 rimLightForward;

		[global::UnityEngine.ColorUsageAttribute(false, true)]
		public global::UnityEngine.Color rimLightColor;

		public float rimLightOverflow;

		public float backRimLight;

		public global::UnityEngine.Vector3 keyLightForward;

		[global::UnityEngine.ColorUsageAttribute(false, true)]
		public global::UnityEngine.Color keyLightSkinColor;

		[global::UnityEngine.ColorUsageAttribute(false, true)]
		public global::UnityEngine.Color keyLightCostumeColor;

		[global::UnityEngine.ColorUsageAttribute(false, true)]
		public global::UnityEngine.Color keyLightHairColor;

		[global::UnityEngine.ColorUsageAttribute(false, true)]
		public global::UnityEngine.Color additiveColor;

		public float additiveColorHeightThreshold;

		public float additiveColorHeightGradient;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float additiveColorDiffuseFactor;

		[global::UnityEngine.ColorUsageAttribute(true, true)]
		public global::UnityEngine.Color leftEyeChangeColor;

		[global::UnityEngine.ColorUsageAttribute(true, true)]
		public global::UnityEngine.Color rightEyeChangeColor;

		public float eyeGlow;

		public float highlightGlow;

		[global::UnityEngine.ColorUsageAttribute(true, true)]
		public global::UnityEngine.Color highlightColor;

		public float heightGradationBaseHeight;

		public float heightGradation;

		[global::UnityEngine.ColorUsageAttribute(false, true)]
		public global::UnityEngine.Color shadowColor;

		public SpotLightData spotLightData1;

		public PointLightData pointLightData1;

		private global::UnityEngine.MaterialPropertyBlock lightingPropertyBlock;

		private readonly global::System.Collections.Generic.List<global::FUnit.CharaLighting.RendererInfo> characterRendererInfos;

		private readonly global::System.Collections.Generic.List<global::FUnit.CharaLighting.EyeRendererInfo> eyeRendererInfos;

		private const float MinRadius = 0.001f;

		public void Initialize(global::System.Collections.Generic.List<global::UnityEngine.Renderer> characterRenderers, global::System.Collections.Generic.IList<global::FUnit.EyeLookNew.EyeRenderer> eyeRenderers)
		{
			global::System.Collections.Generic.List<global::FUnit.CharaLighting.RendererInfo> list = characterRendererInfos;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<global::FUnit.CharaLighting.EyeRendererInfo> list2 = eyeRendererInfos;
			int count2 = list2.Count;
			list2.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Material> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Material>();
			foreach (global::UnityEngine.Renderer characterRenderer in characterRenderers)
			{
				characterRenderer.GetSharedMaterials(list3);
				characterRendererInfos.Add(new RendererInfo(characterRenderer, list3.Count, GetKeyLightType(characterRenderer)));
			}
			foreach (EyeLookNew.EyeRenderer eyeRenderer in eyeRenderers)
			{
				eyeRenderer.renderer.GetSharedMaterials(list3);
				eyeRendererInfos.Add(new EyeRendererInfo(eyeRenderer, list3.Count, KeyLightType.Costume));
			}
			lightingPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
		}

		public void UpdatePropertiesManually()
		{
			UpdateProperties();
		}

		private global::UnityEngine.Color GetCharacterKeyLightColor(KeyLightType type)
		{
			float r;
			float g;
			float b;
			float a;
			switch (type)
			{
			case KeyLightType.Costume:
				r = keyLightCostumeColor.r;
				g = keyLightCostumeColor.g;
				b = keyLightCostumeColor.b;
				a = keyLightCostumeColor.a;
				break;
			default:
				throw new global::System.ArgumentOutOfRangeException("type", type, null);
			case KeyLightType.Hair:
				r = keyLightHairColor.r;
				g = keyLightHairColor.g;
				b = keyLightHairColor.b;
				a = keyLightHairColor.a;
				break;
			case KeyLightType.Skin:
				r = keyLightSkinColor.r;
				g = keyLightSkinColor.g;
				b = keyLightSkinColor.b;
				a = keyLightSkinColor.a;
				break;
			}
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}

		private static KeyLightType GetKeyLightType(global::UnityEngine.Renderer renderer)
		{
			global::UnityEngine.Material sharedMaterial = renderer.sharedMaterial;
			if (sharedMaterial != null)
			{
				string text = sharedMaterial.name;
				foreach (string skinColorTargetMaterialName in SkinColorTargetMaterialNames)
				{
					if (!text.Contains(skinColorTargetMaterialName, global::System.StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					return KeyLightType.Skin;
				}
				if (!text.Contains(HairColorTargetMaterialName, global::System.StringComparison.OrdinalIgnoreCase))
				{
					return KeyLightType.Costume;
				}
				return KeyLightType.Hair;
			}
			return KeyLightType.Costume;
		}

		public static void ComputeSpotLightProperties(SpotLightData spotLightData, out global::UnityEngine.Vector4 spotLightPosition, out global::UnityEngine.Vector4 spotLightDirectionAndCone, out global::UnityEngine.Vector4 spotLightColorAndDiffuseFactor)
		{
			float x = spotLightData.position.x;
			float y = spotLightData.position.y;
			float z = spotLightData.position.z;
			spotLightPosition = new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z
			};
			global::UnityEngine.Quaternion rotation = spotLightData.rotation;
			float x2 = global::UnityEngine.Vector3.forward.x;
			float y2 = global::UnityEngine.Vector3.forward.y;
			float z2 = global::UnityEngine.Vector3.forward.z;
			global::UnityEngine.Vector3 vector = rotation * new global::UnityEngine.Vector3
			{
				x = -x2,
				y = -y2,
				z = -z2
			};
			spotLightDirectionAndCone = new global::UnityEngine.Vector4
			{
				x = vector.x,
				y = vector.y,
				z = vector.z
			};
			spotLightDirectionAndCone.w = global::ReSekai.Decompiler.NativeImports.cosf(spotLightData.spotAngle * ((float)3.141592653589793 / 360f));
			float x3 = global::UnityEngine.Mathf.GammaToLinearSpace(spotLightData.color.r);
			float y3 = global::UnityEngine.Mathf.GammaToLinearSpace(spotLightData.color.g);
			float z3 = global::UnityEngine.Mathf.GammaToLinearSpace(spotLightData.color.b);
			float a = spotLightData.color.a;
			spotLightColorAndDiffuseFactor = new global::UnityEngine.Vector4
			{
				x = x3,
				y = y3,
				z = z3,
				w = a
			};
			spotLightColorAndDiffuseFactor.w = spotLightData.diffuseFactor;
		}

		public static void ComputePointLightProperties(PointLightData pointLightData, out global::UnityEngine.Vector4 pointLightPositionAndRange, out global::UnityEngine.Vector4 pointLightColorAndDiffuseFactor)
		{
			float x = pointLightData.position.x;
			float y = pointLightData.position.y;
			float z = pointLightData.position.z;
			pointLightPositionAndRange = new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z
			};
			float range = pointLightData.range;
			float num = 0.001f;
			float num2 = range;
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			float num5 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : ((!(num2 > num)) ? num : num2))))));
			float num6 = 0.001f;
			float num7 = range;
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			pointLightPositionAndRange.w = 1f / (num5 * ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : ((!(num7 > num6)) ? num6 : num7)))))));
			float x2 = global::UnityEngine.Mathf.GammaToLinearSpace(pointLightData.color.r);
			float y2 = global::UnityEngine.Mathf.GammaToLinearSpace(pointLightData.color.g);
			float z2 = global::UnityEngine.Mathf.GammaToLinearSpace(pointLightData.color.b);
			float a = pointLightData.color.a;
			pointLightColorAndDiffuseFactor = new global::UnityEngine.Vector4
			{
				x = x2,
				y = y2,
				z = z2,
				w = a
			};
			pointLightColorAndDiffuseFactor.w = pointLightData.diffuseFactor;
		}

		private void LateUpdate()
		{
			UpdateProperties();
		}

		private void UpdateProperties()
		{
			if (characterRendererInfos == null)
			{
				return;
			}
			float x = rimLightForward.x;
			float y = rimLightForward.y;
			float z = rimLightForward.z;
			float x2 = keyLightForward.x;
			float y2 = keyLightForward.y;
			float z2 = keyLightForward.z;
			float num = additiveColorHeightThreshold;
			float num2 = additiveColorHeightGradient;
			float r = additiveColor.r;
			float g = additiveColor.g;
			float b = additiveColor.b;
			float w = additiveColorDiffuseFactor;
			ComputeSpotLightProperties(spotLightData1, out var spotLightPosition, out var spotLightDirectionAndCone, out var spotLightColorAndDiffuseFactor);
			ComputePointLightProperties(pointLightData1, out var pointLightPositionAndRange, out var pointLightColorAndDiffuseFactor);
			global::System.Collections.Generic.List<global::FUnit.CharaLighting.RendererInfo>.Enumerator enumerator = characterRendererInfos.GetEnumerator();
			_003C_003Ec__DisplayClass41_0 obj = new _003C_003Ec__DisplayClass41_0
			{
				_003C_003E4__this = this,
				rimLightDir = 
				{
					x = -x,
					y = -y,
					z = -z
				},
				additiveColorAndDiffuseFactor = 
				{
					x = r,
					y = g,
					z = b,
					w = w
				}
			};
			ref global::UnityEngine.Vector4 reference = ref obj.additiveColorData;
			float num8;
			if (!(1f / num2 < -1000f))
			{
				float num3 = 1f / num2;
				float num4 = 1000f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			else
			{
				num8 = -1000f;
			}
			reference.x = num + num8 * -0.5f;
			ref global::UnityEngine.Vector4 reference2 = ref obj.additiveColorData;
			float y3;
			if (!(1f / num2 < -1000f))
			{
				float num9 = 1f / num2;
				float num10 = 1000f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				y3 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
			}
			else
			{
				y3 = -1000f;
			}
			reference2.y = y3;
			obj.additiveColorData.z = num;
			obj.additiveColorData.w = num2;
			obj.keyLightDir.x = -x2;
			obj.keyLightDir.y = -y2;
			obj.keyLightDir.z = -z2;
			obj.spotLightPosition1 = spotLightPosition;
			obj.spotLightDirectionAndCone1 = spotLightDirectionAndCone;
			obj.spotLightColor1 = spotLightColorAndDiffuseFactor;
			obj.pointLightPositionAndRange1 = pointLightPositionAndRange;
			obj.pointLightColor1 = pointLightColorAndDiffuseFactor;
			_003C_003Ec__DisplayClass41_0 obj2 = obj;
			try
			{
				while (enumerator.MoveNext())
				{
					RendererInfo current = enumerator.Current;
					if (current.renderer != null && current.renderer.gameObject.activeInHierarchy && current.materialCount >= 1)
					{
						_003CUpdateProperties_003Eg__SetPropertyBlock_007C41_0(current, GetCharacterKeyLightColor(current.keyLightType), ref obj2);
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			foreach (EyeRendererInfo eyeRendererInfo in eyeRendererInfos)
			{
				_003C_003Ec__DisplayClass41_0 obj3 = default;
				_003CUpdateProperties_003Eg__SetEyePropertyBlock_007C41_1(eyeRendererInfo, ref obj3);
			}
		}

		public CharaLighting()
		{
			global::UnityEngine.Vector3 forward = global::UnityEngine.Vector3.forward;
			rimLightColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			rimLightForward = forward;
			global::UnityEngine.Vector3 forward2 = global::UnityEngine.Vector3.forward;
			keyLightHairColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			additiveColor = new global::UnityEngine.Color
			{
				a = 1f
			};
			leftEyeChangeColor = default;
			rightEyeChangeColor = default;
			keyLightSkinColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			keyLightCostumeColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			highlightGlow = 1f;
			highlightColor.r = 1f;
			highlightColor.g = 1f;
			highlightColor.b = 1f;
			highlightColor.a = 1f;
			heightGradation = 1f;
			shadowColor.r = 1f;
			shadowColor.g = 1f;
			shadowColor.b = 1f;
			keyLightForward = forward2;
			shadowColor.a = 1f;
			spotLightData1 = new SpotLightData();
			pointLightData1 = new PointLightData();
			characterRendererInfos = new global::System.Collections.Generic.List<global::FUnit.CharaLighting.RendererInfo>();
			eyeRendererInfos = new global::System.Collections.Generic.List<global::FUnit.CharaLighting.EyeRendererInfo>();
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CUpdateProperties_003Eg__SetPropertyBlock_007C41_0(RendererInfo rendererInfo, global::UnityEngine.Color newKeyLightColor, ref _003C_003Ec__DisplayClass41_0 P_2)
		{
			int materialCount = rendererInfo.materialCount;
			if (materialCount < 1)
			{
				return;
			}
			global::UnityEngine.Renderer renderer = rendererInfo.renderer;
			int num = 0;
			while (true)
			{
				renderer.GetPropertyBlock(lightingPropertyBlock, num);
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = lightingPropertyBlock;
				float y = P_2.rimLightDir.y;
				float z = P_2.rimLightDir.z;
				float x = P_2.rimLightDir.x;
				materialPropertyBlock.SetVector(ShaderProperties.RimLightDir, new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z
				});
				lightingPropertyBlock.SetColor(ShaderProperties.RimLightColor, rimLightColor);
				lightingPropertyBlock.SetFloat(ShaderProperties.RimLightOverflow, rimLightOverflow);
				lightingPropertyBlock.SetFloat(ShaderProperties.BackRimLight, backRimLight);
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock2 = lightingPropertyBlock;
				float x2 = P_2.additiveColorAndDiffuseFactor.x;
				float y2 = P_2.additiveColorAndDiffuseFactor.y;
				float z2 = P_2.additiveColorAndDiffuseFactor.z;
				float w = P_2.additiveColorAndDiffuseFactor.w;
				materialPropertyBlock2.SetColor(ShaderProperties.AdditiveColor, new global::UnityEngine.Color
				{
					r = x2,
					g = y2,
					b = z2,
					a = w
				});
				lightingPropertyBlock.SetVector(ShaderProperties.AdditiveColorData, P_2.additiveColorData);
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock3 = lightingPropertyBlock;
				float y3 = P_2.keyLightDir.y;
				float z3 = P_2.keyLightDir.z;
				float x3 = P_2.keyLightDir.x;
				materialPropertyBlock3.SetVector(ShaderProperties.KeyLightDir, new global::UnityEngine.Vector4
				{
					x = x3,
					y = y3,
					z = z3
				});
				lightingPropertyBlock.SetFloat(ShaderProperties.BaseHeight, heightGradationBaseHeight);
				lightingPropertyBlock.SetFloat(ShaderProperties.HeightGradation, heightGradation);
				lightingPropertyBlock.SetColor(ShaderProperties.CharaShadowColor, shadowColor);
				lightingPropertyBlock.SetColor(ShaderProperties.KeyLightColor, newKeyLightColor);
				lightingPropertyBlock.SetVector(ShaderProperties.SpotLightPos1, P_2.spotLightPosition1);
				lightingPropertyBlock.SetVector(ShaderProperties.SpotLightDir1, P_2.spotLightDirectionAndCone1);
				lightingPropertyBlock.SetVector(ShaderProperties.SpotLightColor1, P_2.spotLightColor1);
				lightingPropertyBlock.SetVector(ShaderProperties.PointLightPos1, P_2.pointLightPositionAndRange1);
				lightingPropertyBlock.SetVector(ShaderProperties.PointLightColor1, P_2.pointLightColor1);
				renderer.SetPropertyBlock(lightingPropertyBlock, num);
				if (materialCount == num + 1)
				{
					break;
				}
				num++;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CUpdateProperties_003Eg__SetEyePropertyBlock_007C41_1(EyeRendererInfo rendererInfo, ref _003C_003Ec__DisplayClass41_0 P_1)
		{
			int materialCount = rendererInfo.materialCount;
			if (materialCount < 1)
			{
				return;
			}
			global::UnityEngine.Renderer renderer = rendererInfo.renderer;
			EyeLookNew.EyeSide side = rendererInfo.side;
			int num = 0;
			while (true)
			{
				renderer.GetPropertyBlock(lightingPropertyBlock, num);
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = lightingPropertyBlock;
				global::UnityEngine.Color color = leftEyeChangeColor;
				global::UnityEngine.Color color2 = rightEyeChangeColor;
				materialPropertyBlock.SetColor(ShaderProperties.ChangeColor, (side != EyeLookNew.EyeSide.Left) ? color2 : color);
				lightingPropertyBlock.SetFloat(ShaderProperties.EyeGlow, eyeGlow);
				lightingPropertyBlock.SetFloat(ShaderProperties.HighlightGlow, highlightGlow);
				lightingPropertyBlock.SetColor(ShaderProperties.HighlightColor, highlightColor);
				renderer.SetPropertyBlock(lightingPropertyBlock, num);
				if (materialCount == num + 1)
				{
					break;
				}
				num++;
			}
		}
	}
}
