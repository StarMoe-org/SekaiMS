using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class CurveAnimator
	{
		public enum CurveType
		{
			[global::UnityEngine.TooltipAttribute("正弦波を使用")]
			Sine,
			[global::UnityEngine.TooltipAttribute("リニア")]
			Linear,
			[global::UnityEngine.TooltipAttribute("FixedValueを返す。他のパラメータは無視されます。")]
			Fixed,
			[global::UnityEngine.TooltipAttribute("UserCurveを使用")]
			User
		}

		[global::UnityEngine.TooltipAttribute("カーブの種類")]
		public CurveType curveType;

		[global::UnityEngine.TooltipAttribute("周期（最初に戻るまでの秒数）")]
		public double curvePeriod = 1.0;

		[global::UnityEngine.TooltipAttribute("CurveTypeがFixedの場合返される数値。他のパラメータは無視されます。")]
		[global::UnityEngine.HeaderAttribute("Fixed Value")]
		public float fixedValue = 1f;

		[global::UnityEngine.TooltipAttribute("CurveTypeがUserの場合に使われるカーブ")]
		[global::UnityEngine.HeaderAttribute("User Curve")]
		public global::UnityEngine.AnimationCurve userCurve = new global::UnityEngine.AnimationCurve();

		[global::UnityEngine.TooltipAttribute("入力時間に加算されるオフセット値（秒）")]
		[global::UnityEngine.HeaderAttribute("Time")]
		public double timeOffset;

		[global::UnityEngine.TooltipAttribute("入力時間に乗算されるスケール値")]
		public double timeScale = 1.0;

		[global::UnityEngine.TooltipAttribute("出力の下限")]
		[global::UnityEngine.HeaderAttribute("Output")]
		public float min;

		[global::UnityEngine.TooltipAttribute("出力の上限")]
		public float max = 1f;

		public float Evaluate(double time)
		{
			CurveType curveType = this.curveType;
			if ((uint)curveType <= 3u)
			{
				switch (curveType)
				{
				case CurveType.User:
				{
					double num9 = timeOffset;
					double num10 = timeScale;
					double num11 = curvePeriod;
					global::UnityEngine.AnimationCurve animationCurve = userCurve;
					float num12 = min;
					float num13 = max;
					float num14 = animationCurve.Evaluate((float)(num10 * (num9 + time) / num11 - global::System.Math.Floor(num10 * (num9 + time) / num11)));
					float num15 = num13 - num12;
					float num20;
					if (!(num14 < 0f))
					{
						float num16 = 1f;
						float num17 = num14;
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
						uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
					}
					else
					{
						num20 = 0f;
					}
					return num12 + num15 * num20;
				}
				case CurveType.Fixed:
					return fixedValue;
				case CurveType.Linear:
				{
					double num4 = timeOffset;
					double num5 = timeScale;
					double num6 = curvePeriod;
					double num7 = global::ReSekai.Decompiler.NativeImports.fmod(num5 * (num4 + time), num6);
					float num3 = min;
					float num8 = max;
					return (float)(((num7 / num6 <= 0.5) ? (num7 / num6 + num7 / num6) : (2.0 - (num7 / num6 + num7 / num6))) * (double)(num8 - num3) + (double)num3);
				}
				default:
				{
					double num = timeOffset;
					double num2 = global::ReSekai.Decompiler.NativeImports.cos(timeScale * (num + time) * (3.141592653589793 * 2.0 / curvePeriod));
					float num3 = min;
					return (float)((0.5 - num2 * 0.5) * (double)(max - num3) + (double)num3);
				}
				}
			}
			throw new global::System.ArgumentOutOfRangeException("curveType");
		}
	}
}
