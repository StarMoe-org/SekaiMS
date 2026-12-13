using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class AngleLimits
	{
		[global::UnityEngine.TooltipAttribute("角度制限が有効かどうか")]
		public bool active;

		[global::UnityEngine.TooltipAttribute("角度制限の下限")]
		[global::UnityEngine.RangeAttribute(-180f, 0f)]
		public float min;

		[global::UnityEngine.TooltipAttribute("角度制限の上限")]
		[global::UnityEngine.RangeAttribute(0f, 180f)]
		public float max;

		[global::System.NonSerializedAttribute]
		public float cosMin;

		[global::System.NonSerializedAttribute]
		public float cosMax;

		[global::System.NonSerializedAttribute]
		public bool bothLimitsAreZero;

		public static global::UnityEngine.Vector3 GetAngleVector(global::UnityEngine.Vector3 sideVector, global::UnityEngine.Vector3 forwardVector, float degrees)
		{
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(degrees * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
			return new global::UnityEngine.Vector3
			{
				x = sideVector.x * sine + forwardVector.x * cosine,
				y = sideVector.y * sine + forwardVector.y * cosine,
				z = sideVector.z * sine + forwardVector.z * cosine
			};
		}

		public void UpdateProperties()
		{
			float num = min;
			float num2 = global::ReSekai.Decompiler.NativeImports.cosf(num * ((float)3.141592653589793 / 180f));
			float num3 = max;
			float num8;
			if (!(num2 < -1f))
			{
				float num4 = 1f;
				float num5 = num2;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			else
			{
				num8 = -1f;
			}
			cosMin = num8;
			float num9 = global::ReSekai.Decompiler.NativeImports.cosf(num3 * ((float)3.141592653589793 / 180f));
			float num14;
			if (!(num9 < -1f))
			{
				float num10 = 1f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
			}
			else
			{
				num14 = -1f;
			}
			cosMax = num14;
			bothLimitsAreZero = num > -0.0001f && num3 < 0.0001f;
		}
	}
}
