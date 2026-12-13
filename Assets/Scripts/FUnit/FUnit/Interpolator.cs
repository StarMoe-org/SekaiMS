using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	public class Interpolator : global::UnityEngine.MonoBehaviour
	{
		public float timeScale;

		private float inverseTransitionTime;

		private global::System.Func<float, float> curveFunction;

		private global::System.Action<float> onUpdate;

		public bool IsInterpolating => NormalizedTime < 1f;

		public float NormalizedTime { get; private set; }

		public float CurrentValue { get; set; }

		public static float LinearCurve(float inTime)
		{
			return inTime;
		}

		public static float AccelerateInOutCurve(float inTime)
		{
			if (inTime < 0.5f)
			{
				return (inTime + inTime) * ((inTime + inTime) * 0.5f);
			}
			return (2f - (inTime + inTime)) * ((2f - (inTime + inTime)) * -0.5f) + 1f;
		}

		public static float AccelerateOutCurve(float inTime)
		{
			return 1f - (1f - inTime) * (1f - inTime);
		}

		public static float SlowInOutCurve(float inTime)
		{
			return global::ReSekai.Decompiler.NativeImports.atanf((inTime + -0.5f) * 20f) * 0.33987534f + 0.5f;
		}

		public static float SmoothStep(float inTime)
		{
			float num4;
			if (!(inTime < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(inTime);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				num4 = ((inTime == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(inTime < num)) ? num : inTime))))));
			}
			else
			{
				num4 = 0f;
			}
			float num8;
			if (!(inTime < 0f))
			{
				float num5 = 1f;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(inTime);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				num8 = ((inTime == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(inTime < num5)) ? num5 : inTime))))));
			}
			else
			{
				num8 = 0f;
			}
			float num9 = num4 * num8;
			float num13;
			if (!(inTime < 0f))
			{
				float num10 = 1f;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(inTime);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				num13 = ((inTime == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(inTime < num10)) ? num10 : inTime))))));
			}
			else
			{
				num13 = 0f;
			}
			float num17;
			if (!(inTime < 0f))
			{
				float num14 = 1f;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(inTime);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				num17 = ((inTime == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(inTime < num14)) ? num14 : inTime))))));
			}
			else
			{
				num17 = 0f;
			}
			return num9 * (3f - (num13 + num17));
		}

		public void Interpolate(float transitionTime, global::System.Func<float, float> newCurveFunction = null, global::System.Action<float> onUpdateHandler = null)
		{
			onUpdate = onUpdateHandler;
			curveFunction = ((newCurveFunction == null) ? new global::System.Func<float, float>(AccelerateInOutCurve) : newCurveFunction);
			if (!(transitionTime <= 0.001f))
			{
				inverseTransitionTime = 1f / transitionTime;
				NormalizedTime = 0f;
			}
			else
			{
				inverseTransitionTime = 1f;
				NormalizedTime = 1f;
				UpdateCurrentValue();
			}
		}

		public void StopInterpolating(bool inJumpToTarget)
		{
			NormalizedTime = 1f;
			if (inJumpToTarget)
			{
				UpdateCurrentValue();
			}
		}

		private void UpdateCurrentValue()
		{
			float num = curveFunction(NormalizedTime);
			global::System.Action<float> action = onUpdate;
			CurrentValue = num;
			action?.Invoke(num);
		}

		private void Awake()
		{
			NormalizedTime = 1f;
			CurrentValue = 0f;
			timeScale = 1f;
			inverseTransitionTime = 1f;
			curveFunction = AccelerateInOutCurve;
		}

		private void LateUpdate()
		{
			if (NormalizedTime < 1f)
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num = timeScale;
				float num2 = inverseTransitionTime;
				float num3 = NormalizedTime;
				float num9;
				if (!(num3 + num2 * (deltaTime * num) < 0f))
				{
					float num4 = num3 + num2 * (deltaTime * num);
					float num5 = 1f;
					float num6 = num4;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
				}
				else
				{
					num9 = 0f;
				}
				NormalizedTime = num9;
				UpdateCurrentValue();
			}
		}
	}
}
