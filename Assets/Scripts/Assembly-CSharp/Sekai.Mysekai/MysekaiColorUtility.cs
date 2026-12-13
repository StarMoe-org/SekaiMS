using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiColorUtility
	{
		public static global::UnityEngine.Color Lerp(global::UnityEngine.Color a, global::UnityEngine.Color b, float t)
		{
			if (global::UnityEngine.QualitySettings.activeColorSpace != global::UnityEngine.ColorSpace.Gamma)
			{
				global::UnityEngine.Color result = default;
				float r = a.r;
				float num = b.r - a.r;
				float num5;
				if (!(t < 0f))
				{
					float num2 = 1f;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num5 = ((t == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(t < num2)) ? num2 : t))))));
				}
				else
				{
					num5 = 0f;
				}
				result.r = r + num * num5;
				float g = a.g;
				float num6 = b.g - a.g;
				float num10;
				if (!(t < 0f))
				{
					float num7 = 1f;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					num10 = ((t == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(t < num7)) ? num7 : t))))));
				}
				else
				{
					num10 = 0f;
				}
				result.g = g + num6 * num10;
				float b2 = a.b;
				float num11 = b.b - a.b;
				float num15;
				if (!(t < 0f))
				{
					float num12 = 1f;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					num15 = ((t == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(t < num12)) ? num12 : t))))));
				}
				else
				{
					num15 = 0f;
				}
				result.b = b2 + num11 * num15;
				float a2 = a.a;
				float num16 = b.a - a.a;
				float num20;
				if (!(t < 0f))
				{
					float num17 = 1f;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					num20 = ((t == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(t < num17)) ? num17 : t))))));
				}
				else
				{
					num20 = 0f;
				}
				result.a = a2 + num16 * num20;
				return result;
			}
			global::UnityEngine.Color color = GammaToLinearSpace(a);
			global::UnityEngine.Color color2 = GammaToLinearSpace(b);
			global::UnityEngine.Color color3 = default;
			float r2 = color.r;
			float num24;
			if (!(t < 0f))
			{
				float num21 = 1f;
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				num24 = ((t == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(t < num21)) ? num21 : t))))));
			}
			else
			{
				num24 = 0f;
			}
			color3.r = r2 + num24 * (color2.r - color.r);
			float g2 = color.g;
			float num28;
			if (!(t < 0f))
			{
				float num25 = 1f;
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
				num28 = ((t == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(t < num25)) ? num25 : t))))));
			}
			else
			{
				num28 = 0f;
			}
			color3.g = g2 + num28 * (color2.g - color.g);
			float b3 = color.b;
			float num32;
			if (!(t < 0f))
			{
				float num29 = 1f;
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
				num32 = ((t == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(t < num29)) ? num29 : t))))));
			}
			else
			{
				num32 = 0f;
			}
			color3.b = b3 + num32 * (color2.b - color.b);
			float a3 = color.a;
			float num36;
			if (!(t < 0f))
			{
				float num33 = 1f;
				uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
				num36 = ((t == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(t < num33)) ? num33 : t))))));
			}
			else
			{
				num36 = 0f;
			}
			color3.a = a3 + num36 * (color2.a - color.a);
			return LinearToGammaSpace(color3);
		}

		private static global::UnityEngine.Color LinearToGammaSpace(global::UnityEngine.Color color)
		{
			float r = global::UnityEngine.Mathf.LinearToGammaSpace(color.r);
			float g = global::UnityEngine.Mathf.LinearToGammaSpace(color.g);
			float b = global::UnityEngine.Mathf.LinearToGammaSpace(color.b);
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = color.a
			};
		}

		private static global::UnityEngine.Color GammaToLinearSpace(global::UnityEngine.Color color)
		{
			float r = global::UnityEngine.Mathf.GammaToLinearSpace(color.r);
			float g = global::UnityEngine.Mathf.GammaToLinearSpace(color.g);
			float b = global::UnityEngine.Mathf.GammaToLinearSpace(color.b);
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = color.a
			};
		}
	}
}
