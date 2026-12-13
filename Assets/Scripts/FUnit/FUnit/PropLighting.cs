using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class PropLighting : global::UnityEngine.MonoBehaviour
	{
		private static class ShaderProperties
		{
			public static readonly int RimLightDir = global::UnityEngine.Shader.PropertyToID("_RimLightDir");

			public static readonly int RimLightColor = global::UnityEngine.Shader.PropertyToID("_RimLightColor");

			public static readonly int RimLightOverflow = global::UnityEngine.Shader.PropertyToID("_RimLightOverflow");

			public static readonly int BackRimLight = global::UnityEngine.Shader.PropertyToID("_BackRimLight");

			public static readonly int KeyLightDir = global::UnityEngine.Shader.PropertyToID("_DirectionalLightDir1");

			public static readonly int KeyLightColor = global::UnityEngine.Shader.PropertyToID("_DirectionalLightColor1");

			public static readonly int AdditiveColorData = global::UnityEngine.Shader.PropertyToID("_AdditiveColorData");

			public static readonly int AdditiveColor = global::UnityEngine.Shader.PropertyToID("_AdditiveColor");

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

			public RendererInfo(global::UnityEngine.Renderer renderer, int materialCount)
			{
				this.renderer = renderer;
				this.materialCount = materialCount;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass23_0
		{
			public PropLighting _003C_003E4__this;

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
		public global::UnityEngine.Color additiveColor;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float additiveColorDiffuseFactor;

		public float additiveColorHeightThreshold;

		public float additiveColorHeightGradient;

		public float heightGradationBaseHeight;

		public float heightGradation;

		[global::UnityEngine.ColorUsageAttribute(false, true)]
		public global::UnityEngine.Color shadowColor;

		public CharaLighting.SpotLightData spotLightData1;

		public CharaLighting.PointLightData pointLightData1;

		private global::UnityEngine.MaterialPropertyBlock lightingPropertyBlock;

		private readonly global::System.Collections.Generic.List<global::FUnit.PropLighting.RendererInfo> propRendererInfos;

		public void Initialize(global::System.Collections.Generic.List<global::UnityEngine.Renderer> propRenderers)
		{
			global::System.Collections.Generic.List<global::FUnit.PropLighting.RendererInfo> list = propRendererInfos;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Material> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Material>();
			foreach (global::UnityEngine.Renderer propRenderer in propRenderers)
			{
				propRenderer.GetSharedMaterials(list2);
				propRendererInfos.Add(new RendererInfo(propRenderer, list2.Count));
			}
			lightingPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
		}

		public void UpdatePropertiesManually()
		{
			UpdateProperties();
		}

		private void LateUpdate()
		{
			UpdateProperties();
		}

		private void UpdateProperties()
		{
			if (propRendererInfos == null)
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
			CharaLighting.ComputeSpotLightProperties(spotLightData1, out var spotLightPosition, out var spotLightDirectionAndCone, out var spotLightColorAndDiffuseFactor);
			CharaLighting.ComputePointLightProperties(pointLightData1, out var pointLightPositionAndRange, out var pointLightColorAndDiffuseFactor);
			global::System.Collections.Generic.List<global::FUnit.PropLighting.RendererInfo>.Enumerator enumerator = propRendererInfos.GetEnumerator();
			_003C_003Ec__DisplayClass23_0 obj = new _003C_003Ec__DisplayClass23_0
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
			float num3 = ((!(num2 >= 0f)) ? (-1f) : 1f);
			float num4 = global::System.Math.Abs(num2);
			float num5 = 0.001f;
			float num6 = num4;
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			reference.x = num + num3 / ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 > num5)) ? num5 : num6)))))) * -0.5f;
			ref global::UnityEngine.Vector4 reference2 = ref obj.additiveColorData;
			float num9 = ((!(num2 >= 0f)) ? (-1f) : 1f);
			float num10 = global::System.Math.Abs(num2);
			float num11 = 0.001f;
			float num12 = num10;
			uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
			reference2.y = num9 / ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 > num11)) ? num11 : num12))))));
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
			_003C_003Ec__DisplayClass23_0 obj2 = obj;
			try
			{
				while (enumerator.MoveNext())
				{
					RendererInfo current = enumerator.Current;
					if (current.renderer != null && current.renderer.gameObject.activeInHierarchy && current.materialCount >= 1)
					{
						_003CUpdateProperties_003Eg__SetPropertyBlock_007C23_0(current, ref obj2);
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public PropLighting()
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
			keyLightCostumeColor = new global::UnityEngine.Color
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
			keyLightSkinColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			heightGradation = 1f;
			shadowColor.r = 1f;
			shadowColor.g = 1f;
			shadowColor.b = 1f;
			keyLightForward = forward2;
			shadowColor.a = 1f;
			spotLightData1 = new CharaLighting.SpotLightData();
			pointLightData1 = new CharaLighting.PointLightData();
			propRendererInfos = new global::System.Collections.Generic.List<global::FUnit.PropLighting.RendererInfo>();
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CUpdateProperties_003Eg__SetPropertyBlock_007C23_0(RendererInfo rendererInfo, ref _003C_003Ec__DisplayClass23_0 P_1)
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
				float y = P_1.rimLightDir.y;
				float z = P_1.rimLightDir.z;
				float x = P_1.rimLightDir.x;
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
				float x2 = P_1.additiveColorAndDiffuseFactor.x;
				float y2 = P_1.additiveColorAndDiffuseFactor.y;
				float z2 = P_1.additiveColorAndDiffuseFactor.z;
				float w = P_1.additiveColorAndDiffuseFactor.w;
				materialPropertyBlock2.SetColor(ShaderProperties.AdditiveColor, new global::UnityEngine.Color
				{
					r = x2,
					g = y2,
					b = z2,
					a = w
				});
				lightingPropertyBlock.SetVector(ShaderProperties.AdditiveColorData, P_1.additiveColorData);
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock3 = lightingPropertyBlock;
				float y3 = P_1.keyLightDir.y;
				float z3 = P_1.keyLightDir.z;
				float x3 = P_1.keyLightDir.x;
				materialPropertyBlock3.SetVector(ShaderProperties.KeyLightDir, new global::UnityEngine.Vector4
				{
					x = x3,
					y = y3,
					z = z3
				});
				lightingPropertyBlock.SetFloat(ShaderProperties.BaseHeight, heightGradationBaseHeight);
				lightingPropertyBlock.SetFloat(ShaderProperties.HeightGradation, heightGradation);
				lightingPropertyBlock.SetColor(ShaderProperties.CharaShadowColor, shadowColor);
				lightingPropertyBlock.SetColor(ShaderProperties.KeyLightColor, keyLightCostumeColor);
				lightingPropertyBlock.SetVector(ShaderProperties.SpotLightPos1, P_1.spotLightPosition1);
				lightingPropertyBlock.SetVector(ShaderProperties.SpotLightDir1, P_1.spotLightDirectionAndCone1);
				lightingPropertyBlock.SetVector(ShaderProperties.SpotLightColor1, P_1.spotLightColor1);
				lightingPropertyBlock.SetVector(ShaderProperties.PointLightPos1, P_1.pointLightPositionAndRange1);
				lightingPropertyBlock.SetVector(ShaderProperties.PointLightColor1, P_1.pointLightColor1);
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
