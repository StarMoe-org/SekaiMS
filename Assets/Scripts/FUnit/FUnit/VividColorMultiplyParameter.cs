using System;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class VividColorMultiplyParameter : global::UnityEngine.MonoBehaviour, IColorSource
	{
		public const float DefaultIntensity = 0.25f;

		[global::UnityEngine.HeaderAttribute("Color")]
		[global::UnityEngine.ContextMenuItemAttribute("Reset Color", "ResetColor")]
		public global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			r = 0.66667f,
			g = 0.66667f,
			b = 0.66667f
		};

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.ContextMenuItemAttribute("Reset Vivid Light Intensity", "ResetVividLightIntensity")]
		public float vividLightIntensity = 0.25f;

		[global::UnityEngine.HeaderAttribute("Shader Properties")]
		public string scaleProperty = "_LightColorScale";

		public string offsetProperty = "_LightColorOffset";

		public string postClampScaleProperty = "_LightColorPostClampScale";

		private int scalePropertyId;

		private int offsetPropertyId;

		private int postClampScalePropertyId;

		[global::UnityEngine.HeaderAttribute("Debug")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector4 preClampScale;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector4 preClampOffset;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector4 postClampScale;

		public global::UnityEngine.Color GetColor()
		{
			return color;
		}

		public static global::UnityEngine.Color GetDefaultColor()
		{
			return new global::UnityEngine.Color
			{
				r = 0.66667f,
				g = 0.66667f,
				b = 0.66667f
			};
		}

		public float GetIntensity()
		{
			return vividLightIntensity;
		}

		public void SetColor(global::UnityEngine.Color newColor)
		{
			color = newColor;
			UpdateColor();
		}

		public void SetIntensity(float newIntensity)
		{
			vividLightIntensity = newIntensity;
		}

		[global::UnityEngine.ContextMenu("Reset Color")]
		public void ResetColor()
		{
			color = new global::UnityEngine.Color
			{
				r = 0.66667f,
				g = 0.66667f,
				b = 0.66667f
			};
		}

		[global::UnityEngine.ContextMenu("Reset Vivid Light Intensity")]
		public void ResetVividLightIntensity()
		{
			vividLightIntensity = 0.25f;
		}

		public void UpdateColor()
		{
			float r = color.r;
			global::UnityEngine.Color blendColor = color;
			float g = color.g;
			float b = color.b;
			ComputeVividColorScaleAndOffset(blendColor, out preClampScale, out preClampOffset);
			float b2 = color.b;
			float a = color.a;
			float num = vividLightIntensity;
			float x = preClampScale.x;
			float y = preClampScale.y;
			float r2 = color.r;
			float g2 = color.g;
			float z = preClampScale.z;
			float w = preClampScale.w;
			int nameID = scalePropertyId;
			preClampScale.x = r * x;
			preClampScale.y = g * y;
			preClampScale.z = b * z;
			postClampScale = new global::UnityEngine.Vector4
			{
				x = 1f - a + r2 * (a * (1f - num)),
				y = 1f - a + g2 * (a * (1f - num)),
				z = 1f - a + b2 * (a * (1f - num)),
				w = a * num
			};
			global::UnityEngine.Shader.SetGlobalVector(nameID, new global::UnityEngine.Vector4
			{
				x = r * x,
				y = g * y,
				z = b * z,
				w = w
			});
			global::UnityEngine.Shader.SetGlobalVector(offsetPropertyId, preClampOffset);
			global::UnityEngine.Shader.SetGlobalVector(postClampScalePropertyId, postClampScale);
		}

		private static global::UnityEngine.Vector3 ClampValues(global::UnityEngine.Vector3 value, float min, float max)
		{
			return new global::UnityEngine.Vector3
			{
				x = ((value.x < min) ? min : ((!(value.x > max)) ? value.x : max)),
				y = ((value.y < min) ? min : ((!(value.y > max)) ? value.y : max)),
				z = ((value.z < min) ? min : ((!(value.z > max)) ? value.z : max))
			};
		}

		private static global::UnityEngine.Vector3 InvertVector(global::UnityEngine.Vector3 vector)
		{
			return new global::UnityEngine.Vector3
			{
				x = 1f / vector.x,
				y = 1f / vector.y,
				z = 1f / vector.z
			};
		}

		private static global::UnityEngine.Vector3 VectorConditional(global::UnityEngine.Vector3 compareVector, float compareValue, global::UnityEngine.Vector3 greaterResult, global::UnityEngine.Vector3 lesserResult)
		{
			return new global::UnityEngine.Vector3
			{
				x = ((compareVector.x >= compareValue) ? greaterResult.x : lesserResult.x),
				y = ((compareVector.y >= compareValue) ? greaterResult.y : lesserResult.y),
				z = ((compareVector.z >= compareValue) ? greaterResult.z : lesserResult.z)
			};
		}

		private static void ComputeVividColorScaleAndOffset(global::UnityEngine.Color blendColor, out global::UnityEngine.Vector4 scale, out global::UnityEngine.Vector4 offset)
		{
			float x = global::UnityEngine.Vector3.zero.x;
			float y = global::UnityEngine.Vector3.zero.y;
			float z = global::UnityEngine.Vector3.zero.z;
			float x2 = global::UnityEngine.Vector3.one.x;
			float y2 = global::UnityEngine.Vector3.one.y;
			float z2 = global::UnityEngine.Vector3.one.z;
			global::UnityEngine.Vector4 vector = default;
			float num5;
			if (!(blendColor.r < 0.00039215686f))
			{
				float r = blendColor.r;
				float num = 0.9996078f;
				float num2 = r;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				num5 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
			}
			else
			{
				num5 = 0.00039215686f;
			}
			float x3;
			if (!(num5 >= 0.5f))
			{
				float num10;
				if (!(blendColor.r < 0.00039215686f))
				{
					float r2 = blendColor.r;
					float num6 = 0.9996078f;
					float num7 = r2;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
				}
				else
				{
					num10 = 0.00039215686f;
				}
				float num15;
				if (!(blendColor.r < 0.00039215686f))
				{
					float r3 = blendColor.r;
					float num11 = 0.9996078f;
					float num12 = r3;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
				}
				else
				{
					num15 = 0.00039215686f;
				}
				x3 = 1f / (num10 + num15);
			}
			else
			{
				float num20;
				if (!(blendColor.r < 0.00039215686f))
				{
					float r4 = blendColor.r;
					float num16 = 0.9996078f;
					float num17 = r4;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
				else
				{
					num20 = 0.00039215686f;
				}
				float num25;
				if (!(blendColor.r < 0.00039215686f))
				{
					float r5 = blendColor.r;
					float num21 = 0.9996078f;
					float num22 = r5;
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
				}
				else
				{
					num25 = 0.00039215686f;
				}
				x3 = 1f / (2f - (num20 + num25));
			}
			vector.x = x3;
			float num30;
			if (!(blendColor.g < 0.00039215686f))
			{
				float g = blendColor.g;
				float num26 = 0.9996078f;
				float num27 = g;
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
				num30 = ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 < num26)) ? num26 : num27))))));
			}
			else
			{
				num30 = 0.00039215686f;
			}
			float y3;
			if (!(num30 >= 0.5f))
			{
				float num35;
				if (!(blendColor.g < 0.00039215686f))
				{
					float g2 = blendColor.g;
					float num31 = 0.9996078f;
					float num32 = g2;
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
					uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					num35 = ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(num32 < num31)) ? num31 : num32))))));
				}
				else
				{
					num35 = 0.00039215686f;
				}
				float num40;
				if (!(blendColor.g < 0.00039215686f))
				{
					float g3 = blendColor.g;
					float num36 = 0.9996078f;
					float num37 = g3;
					uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
					uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
					num40 = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 < num36)) ? num36 : num37))))));
				}
				else
				{
					num40 = 0.00039215686f;
				}
				y3 = 1f / (num35 + num40);
			}
			else
			{
				float num45;
				if (!(blendColor.g < 0.00039215686f))
				{
					float g4 = blendColor.g;
					float num41 = 0.9996078f;
					float num42 = g4;
					uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
					num45 = ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : ((!(num42 < num41)) ? num41 : num42))))));
				}
				else
				{
					num45 = 0.00039215686f;
				}
				float num50;
				if (!(blendColor.g < 0.00039215686f))
				{
					float g5 = blendColor.g;
					float num46 = 0.9996078f;
					float num47 = g5;
					uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
					uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
					num50 = ((num47 == num46) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | num49)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : ((!(num47 < num46)) ? num46 : num47))))));
				}
				else
				{
					num50 = 0.00039215686f;
				}
				y3 = 1f / (2f - (num45 + num50));
			}
			vector.y = y3;
			float num55;
			if (!(blendColor.b < 0.00039215686f))
			{
				float b = blendColor.b;
				float num51 = 0.9996078f;
				float num52 = b;
				uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
				uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
				num55 = ((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : ((!(num52 < num51)) ? num51 : num52))))));
			}
			else
			{
				num55 = 0.00039215686f;
			}
			float z3;
			if (!(num55 >= 0.5f))
			{
				float num60;
				if (!(blendColor.b < 0.00039215686f))
				{
					float b2 = blendColor.b;
					float num56 = 0.9996078f;
					float num57 = b2;
					uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num57);
					uint num59 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
					num60 = ((num57 == num56) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | num59)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040 && (num59 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : ((!(num57 < num56)) ? num56 : num57))))));
				}
				else
				{
					num60 = 0.00039215686f;
				}
				float num65;
				if (!(blendColor.b < 0.00039215686f))
				{
					float b3 = blendColor.b;
					float num61 = 0.9996078f;
					float num62 = b3;
					uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
					uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
					num65 = ((num62 == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | num64)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : ((!(num62 < num61)) ? num61 : num62))))));
				}
				else
				{
					num65 = 0.00039215686f;
				}
				z3 = 1f / (num60 + num65);
			}
			else
			{
				float num70;
				if (!(blendColor.b < 0.00039215686f))
				{
					float b4 = blendColor.b;
					float num66 = 0.9996078f;
					float num67 = b4;
					uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
					uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
					num70 = ((num67 == num66) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | num69)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : ((!(num67 < num66)) ? num66 : num67))))));
				}
				else
				{
					num70 = 0.00039215686f;
				}
				float num75;
				if (!(blendColor.b < 0.00039215686f))
				{
					float b5 = blendColor.b;
					float num71 = 0.9996078f;
					float num72 = b5;
					uint num73 = (uint)global::System.BitConverter.SingleToInt32Bits(num72);
					uint num74 = (uint)global::System.BitConverter.SingleToInt32Bits(num71);
					num75 = ((num72 == num71) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | num74)) : (((num73 & 0x7FFFFFFF) > 2139095040 && (num73 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040 && (num74 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : ((!(num72 < num71)) ? num71 : num72))))));
				}
				else
				{
					num75 = 0.00039215686f;
				}
				z3 = 1f / (2f - (num70 + num75));
			}
			vector.z = z3;
			scale = vector;
			global::UnityEngine.Vector4 vector2 = default;
			float num80;
			if (!(blendColor.r < 0.00039215686f))
			{
				float r6 = blendColor.r;
				float num76 = 0.9996078f;
				float num77 = r6;
				uint num78 = (uint)global::System.BitConverter.SingleToInt32Bits(num77);
				uint num79 = (uint)global::System.BitConverter.SingleToInt32Bits(num76);
				num80 = ((num77 == num76) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | num79)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040 && (num79 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : ((!(num77 < num76)) ? num76 : num77))))));
			}
			else
			{
				num80 = 0.00039215686f;
			}
			float x4;
			if (!(num80 >= 0.5f))
			{
				float num85;
				if (!(blendColor.r < 0.00039215686f))
				{
					float r7 = blendColor.r;
					float num81 = 0.9996078f;
					float num82 = r7;
					uint num83 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
					uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num81);
					num85 = ((num82 == num81) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | num84)) : (((num83 & 0x7FFFFFFF) > 2139095040 && (num83 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : ((!(num82 < num81)) ? num81 : num82))))));
				}
				else
				{
					num85 = 0.00039215686f;
				}
				float num90;
				if (!(blendColor.r < 0.00039215686f))
				{
					float r8 = blendColor.r;
					float num86 = 0.9996078f;
					float num87 = r8;
					uint num88 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
					uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num86);
					num90 = ((num87 == num86) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | num89)) : (((num88 & 0x7FFFFFFF) > 2139095040 && (num88 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num88 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : ((!(num87 < num86)) ? num86 : num87))))));
				}
				else
				{
					num90 = 0.00039215686f;
				}
				x4 = x2 - 1f / (num85 + num90);
			}
			else
			{
				x4 = x;
			}
			vector2.x = x4;
			float num95;
			if (!(blendColor.g < 0.00039215686f))
			{
				float g6 = blendColor.g;
				float num91 = 0.9996078f;
				float num92 = g6;
				uint num93 = (uint)global::System.BitConverter.SingleToInt32Bits(num92);
				uint num94 = (uint)global::System.BitConverter.SingleToInt32Bits(num91);
				num95 = ((num92 == num91) ? global::System.BitConverter.Int32BitsToSingle((int)(num93 | num94)) : (((num93 & 0x7FFFFFFF) > 2139095040 && (num93 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : (((num94 & 0x7FFFFFFF) > 2139095040 && (num94 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : (((num93 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : (((num94 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : ((!(num92 < num91)) ? num91 : num92))))));
			}
			else
			{
				num95 = 0.00039215686f;
			}
			float y4;
			if (!(num95 >= 0.5f))
			{
				float num100;
				if (!(blendColor.g < 0.00039215686f))
				{
					float g7 = blendColor.g;
					float num96 = 0.9996078f;
					float num97 = g7;
					uint num98 = (uint)global::System.BitConverter.SingleToInt32Bits(num97);
					uint num99 = (uint)global::System.BitConverter.SingleToInt32Bits(num96);
					num100 = ((num97 == num96) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | num99)) : (((num98 & 0x7FFFFFFF) > 2139095040 && (num98 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num99 & 0x7FFFFFFF) > 2139095040 && (num99 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num99 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num99 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num99 | 0x400000)) : ((!(num97 < num96)) ? num96 : num97))))));
				}
				else
				{
					num100 = 0.00039215686f;
				}
				float num105;
				if (!(blendColor.g < 0.00039215686f))
				{
					float g8 = blendColor.g;
					float num101 = 0.9996078f;
					float num102 = g8;
					uint num103 = (uint)global::System.BitConverter.SingleToInt32Bits(num102);
					uint num104 = (uint)global::System.BitConverter.SingleToInt32Bits(num101);
					num105 = ((num102 == num101) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | num104)) : (((num103 & 0x7FFFFFFF) > 2139095040 && (num103 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num104 & 0x7FFFFFFF) > 2139095040 && (num104 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num104 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : ((!(num102 < num101)) ? num101 : num102))))));
				}
				else
				{
					num105 = 0.00039215686f;
				}
				y4 = y2 - 1f / (num100 + num105);
			}
			else
			{
				y4 = y;
			}
			vector2.y = y4;
			float num110;
			if (!(blendColor.b < 0.00039215686f))
			{
				float b6 = blendColor.b;
				float num106 = 0.9996078f;
				float num107 = b6;
				uint num108 = (uint)global::System.BitConverter.SingleToInt32Bits(num107);
				uint num109 = (uint)global::System.BitConverter.SingleToInt32Bits(num106);
				num110 = ((num107 == num106) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | num109)) : (((num108 & 0x7FFFFFFF) > 2139095040 && (num108 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040 && (num109 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : (((num108 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : ((!(num107 < num106)) ? num106 : num107))))));
			}
			else
			{
				num110 = 0.00039215686f;
			}
			float z4;
			if (!(num110 >= 0.5f))
			{
				float num115;
				if (!(blendColor.b < 0.00039215686f))
				{
					float b7 = blendColor.b;
					float num111 = 0.9996078f;
					float num112 = b7;
					uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num112);
					uint num114 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
					num115 = ((num112 == num111) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | num114)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040 && (num114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : ((!(num112 < num111)) ? num111 : num112))))));
				}
				else
				{
					num115 = 0.00039215686f;
				}
				float num120;
				if (!(blendColor.b < 0.00039215686f))
				{
					float b8 = blendColor.b;
					float num116 = 0.9996078f;
					float num117 = b8;
					uint num118 = (uint)global::System.BitConverter.SingleToInt32Bits(num117);
					uint num119 = (uint)global::System.BitConverter.SingleToInt32Bits(num116);
					num120 = ((num117 == num116) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | num119)) : (((num118 & 0x7FFFFFFF) > 2139095040 && (num118 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040 && (num119 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : ((!(num117 < num116)) ? num116 : num117))))));
				}
				else
				{
					num120 = 0.00039215686f;
				}
				z4 = z2 - 1f / (num115 + num120);
			}
			else
			{
				z4 = z;
			}
			vector2.z = z4;
			offset = vector2;
		}

		private static void ComputeMultiplyVividColorScaleAndOffset(global::UnityEngine.Color blendColor, out global::UnityEngine.Vector4 scale, out global::UnityEngine.Vector4 offset)
		{
			ComputeVividColorScaleAndOffset(blendColor, out scale, out offset);
			float x = scale.x;
			float y = scale.y;
			float z = scale.z;
			scale.x = blendColor.r * x;
			scale.y = blendColor.g * y;
			scale.z = blendColor.b * z;
		}

		private static global::UnityEngine.Vector3 VectorExpand(float value)
		{
			return new global::UnityEngine.Vector3
			{
				x = value,
				y = value,
				z = value
			};
		}

		private global::UnityEngine.Vector4 GetPostClampScale()
		{
			float b = color.b;
			float a = color.a;
			float num = vividLightIntensity;
			float r = color.r;
			float g = color.g;
			return new global::UnityEngine.Vector4
			{
				x = 1f - a + r * (a * (1f - num)),
				y = 1f - a + g * (a * (1f - num)),
				z = 1f - a + b * (a * (1f - num)),
				w = a * num
			};
		}

		private void Start()
		{
			int num = global::UnityEngine.Shader.PropertyToID(scaleProperty);
			string text = offsetProperty;
			scalePropertyId = num;
			int num2 = global::UnityEngine.Shader.PropertyToID(text);
			string text2 = postClampScaleProperty;
			offsetPropertyId = num2;
			postClampScalePropertyId = global::UnityEngine.Shader.PropertyToID(text2);
		}

		private void LateUpdate()
		{
			UpdateColor();
		}
	}
}
