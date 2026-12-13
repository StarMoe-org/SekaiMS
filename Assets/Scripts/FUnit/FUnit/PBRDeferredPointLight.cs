using System;
using UnityEngine;

namespace FUnit
{
	public class PBRDeferredPointLight : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Shader pointLightShader;

		public global::UnityEngine.Camera pointLightCamera;

		public bool useLightComponent = true;

		public float range;

		public global::UnityEngine.Color color;

		public float intensity;

		public float areaLightRadius;

		public float meshScale;

		private static readonly int ColorAndAreaRadiusProperty = global::UnityEngine.Shader.PropertyToID("_ColorAndAreaRadius");

		private static readonly int WorldPositionProperty = global::UnityEngine.Shader.PropertyToID("_WorldPosition");

		private global::UnityEngine.Material material;

		private global::UnityEngine.Renderer rendererComponent;

		private global::UnityEngine.Light lightComponent;

		private void ComputeLightColorAndRange(out global::UnityEngine.Color outColor, out float outRange)
		{
			float num = this.color.g;
			float num2 = this.color.b;
			float a = this.color.a;
			float num3 = intensity;
			bool flag = useLightComponent;
			float num4 = range;
			float num5 = this.color.r;
			if (flag)
			{
				if (null == lightComponent)
				{
					lightComponent = GetComponent<global::UnityEngine.Light>();
				}
				if (!(null != lightComponent))
				{
					outColor = new global::UnityEngine.Color
					{
						r = num3 * num5,
						g = num3 * num,
						b = num3 * num2,
						a = num3 * a
					};
					outRange = num4;
					return;
				}
				global::UnityEngine.Color color = lightComponent.color;
				num3 = lightComponent.intensity;
				num4 = lightComponent.range;
				float r = color.r;
				float g = color.g;
				float b = color.b;
				a = color.a;
				num2 = b;
				num = g;
				num5 = r;
			}
			outColor = new global::UnityEngine.Color
			{
				r = num3 * num5,
				g = num3 * num,
				b = num3 * num2,
				a = num3 * a
			};
			outRange = num4;
		}

		private void ReacquireMaterial()
		{
			if (!(material != null))
			{
				material = new global::UnityEngine.Material(pointLightShader);
				if (null != rendererComponent)
				{
					rendererComponent.material = material;
				}
			}
		}

		private void Start()
		{
			if (TryGetComponent<global::UnityEngine.Renderer>(out rendererComponent))
			{
				rendererComponent.enabled = true;
			}
			ReacquireMaterial();
		}

		private void LateUpdate()
		{
			float num = areaLightRadius;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			areaLightRadius = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3))))));
			ComputeLightColorAndRange(out var outColor, out var outRange);
			global::UnityEngine.Vector3 position = base.transform.position;
			float w = areaLightRadius;
			ReacquireMaterial();
			if (!(null == this.material) && !(null == pointLightCamera))
			{
				global::UnityEngine.Transform transform = base.transform;
				float num6 = meshScale;
				global::UnityEngine.Vector3 localScale = default;
				float num7 = outRange;
				float num8 = 0.001f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				localScale.x = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * num6;
				localScale.y = 1f;
				float num12 = outRange;
				float num13 = 0.001f;
				float num14 = num12;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				localScale.z = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : ((!(num14 > num13)) ? num13 : num14)))))) * num6;
				transform.localScale = localScale;
				global::UnityEngine.Transform transform2 = pointLightCamera.transform;
				global::UnityEngine.Transform transform3 = base.transform;
				global::UnityEngine.Vector3 position2 = transform.position;
				global::UnityEngine.Vector3 forward = transform2.forward;
				transform3.LookAt(worldUp: transform2.up, worldPosition: new global::UnityEngine.Vector3
				{
					x = position2.x - forward.x,
					y = position2.y - forward.y,
					z = position2.z - forward.z
				});
				base.transform.Rotate(90f, 0f, 0f);
				this.material.SetVector(ColorAndAreaRadiusProperty, new global::UnityEngine.Vector4
				{
					x = outColor.r,
					y = outColor.g,
					z = outColor.b,
					w = w
				});
				global::UnityEngine.Material material = this.material;
				int worldPositionProperty = WorldPositionProperty;
				global::UnityEngine.Vector4 value = new global::UnityEngine.Vector4
				{
					x = position.x,
					y = position.y,
					z = position.z
				};
				float num17 = outRange;
				float num18 = 0.001f;
				float num19 = num17;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				float num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num21)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num20)) : ((!(num19 > num18)) ? num18 : num19))))));
				float num23 = outRange;
				float num24 = 0.001f;
				float num25 = num23;
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				value.w = 1f / (num22 * ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 & num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num27)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num26)) : ((!(num25 > num24)) ? num24 : num25)))))));
				material.SetVector(worldPositionProperty, value);
			}
		}

		private void OnDrawGizmos()
		{
			ComputeLightColorAndRange(out var outColor, out var outRange);
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				r = outColor.r,
				g = outColor.g,
				b = outColor.b,
				a = 0.2f
			};
			global::UnityEngine.Vector3 position = transform.position;
			global::UnityEngine.Gizmos.DrawWireSphere(position, areaLightRadius);
			global::UnityEngine.Gizmos.DrawWireSphere(position, outRange);
		}

		public PBRDeferredPointLight()
		{
			color.a = 1f;
			intensity = 1f;
			range = 10f;
			color.r = 1f;
			color.g = 1f;
			color.b = 1f;
			meshScale = 0.1f;
		}
	}
}
