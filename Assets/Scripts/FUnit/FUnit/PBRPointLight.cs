using System;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class PBRPointLight : global::UnityEngine.MonoBehaviour
	{
		public int lightNumber = 1;

		public bool useLightComponent = true;

		public float range;

		public global::UnityEngine.Color color;

		public float intensity;

		public float areaLightRadius;

		private string lightPosParameter;

		private string lightColorParameter;

		private int previousLightNumber;

		private global::UnityEngine.Light lightComponent;

		public global::UnityEngine.Color GetActualColor()
		{
			ComputeLightColorAndRange(out var outColor, out var _);
			return outColor;
		}

		private void OnDisable()
		{
			UpdateLightParameterNames();
			global::UnityEngine.Shader.SetGlobalColor(lightColorParameter, default);
		}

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

		private void UpdateLightParameterNames()
		{
			int num = previousLightNumber;
			int num2 = lightNumber;
			if (num != num2)
			{
				previousLightNumber = num2;
				string text = previousLightNumber.ToString();
				lightPosParameter = "_PointLightPos" + text;
				lightColorParameter = "_PointLightColor" + text;
			}
		}

		private void LateUpdate()
		{
			float num = intensity;
			float num2 = areaLightRadius;
			float num3 = 0f;
			float num4 = num;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			intensity = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4))))));
			float num7 = 0f;
			float num8 = num2;
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			areaLightRadius = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8))))));
			ComputeLightColorAndRange(out var outColor, out var outRange);
			global::UnityEngine.Vector3 position = transform.position;
			float a = areaLightRadius;
			UpdateLightParameterNames();
			string text = lightPosParameter;
			global::UnityEngine.Vector4 value = new global::UnityEngine.Vector4
			{
				x = position.x,
				y = position.y,
				z = position.z
			};
			float num11 = outRange;
			float num12 = 0.001f;
			float num13 = num11;
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
			uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			float num16 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : ((!(num13 > num12)) ? num12 : num13))))));
			float num17 = outRange;
			float num18 = 0.001f;
			float num19 = num17;
			uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
			value.w = 1f / (num16 * ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num21)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num20)) : ((!(num19 > num18)) ? num18 : num19)))))));
			global::UnityEngine.Shader.SetGlobalVector(text, value);
			global::UnityEngine.Shader.SetGlobalColor(lightColorParameter, new global::UnityEngine.Color
			{
				r = outColor.r,
				g = outColor.g,
				b = outColor.b,
				a = a
			});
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

		public PBRPointLight()
		{
			color.a = 1f;
			intensity = 1f;
			range = 10f;
			color.r = 1f;
			color.g = 1f;
			color.b = 1f;
			previousLightNumber = -1;
		}
	}
}
