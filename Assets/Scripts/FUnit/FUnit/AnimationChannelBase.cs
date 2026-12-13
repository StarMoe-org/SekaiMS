using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class AnimationChannelBase
	{
		public delegate TValue InterpFunc<TValue>(TValue inA, TValue inB, float inT);

		[global::UnityEngine.SerializeField]
		protected int[] keyFrames;

		public int KeyFrameCount => keyFrames.Length;

		public static float FloatLerp(float inA, float inB, float inT)
		{
			return inB * inT + (1f - inT) * inA;
		}

		public static global::UnityEngine.Vector3 Vector3Lerp(global::UnityEngine.Vector3 inA, global::UnityEngine.Vector3 inB, float inT)
		{
			global::UnityEngine.Vector3 result = default;
			float x = inA.x;
			float num = inB.x - inA.x;
			float num5;
			if (!(inT < 0f))
			{
				float num2 = 1f;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(inT);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num5 = ((inT == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(inT < num2)) ? num2 : inT))))));
			}
			else
			{
				num5 = 0f;
			}
			result.x = x + num * num5;
			float y = inA.y;
			float num6 = inB.y - inA.y;
			float num10;
			if (!(inT < 0f))
			{
				float num7 = 1f;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(inT);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				num10 = ((inT == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(inT < num7)) ? num7 : inT))))));
			}
			else
			{
				num10 = 0f;
			}
			result.y = y + num6 * num10;
			float z = inA.z;
			float num11 = inB.z - inA.z;
			float num15;
			if (!(inT < 0f))
			{
				float num12 = 1f;
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(inT);
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				num15 = ((inT == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(inT < num12)) ? num12 : inT))))));
			}
			else
			{
				num15 = 0f;
			}
			result.z = z + num11 * num15;
			return result;
		}

		public static TValue GetValueAtFrame<TValue>(KeyFrame<TValue>[] inKeyFrames, int inFrame, int frameCount, global::UnityEngine.WrapMode wrapMode, TValue inDefault)
		{
			TValue val = default;
			int num;
			switch (wrapMode)
			{
			default:
				num = inFrame;
				break;
			case global::UnityEngine.WrapMode.Loop:
			{
				int num2 = inFrame;
				int num3 = inFrame;
				int num4 = frameCount;
				int num5 = num3;
				num = num2 - num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				} * frameCount;
				break;
			}
			case global::UnityEngine.WrapMode.ClampForever:
				num = ((inFrame >= frameCount) ? frameCount : inFrame);
				break;
			}
			val = inDefault;
			int num6 = inKeyFrames.Length;
			if (num6 >= 1)
			{
				if ((long)(uint)num6 == 0L)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num7 = 0L;
				while (true)
				{
					if (inKeyFrames[(nint)num7].frame > num)
					{
						return val;
					}
					val = inKeyFrames[(nint)num7].value;
					if ((uint)num6 + -1L == num7)
					{
						return val;
					}
					if ((uint)(num7 + 1L) >= (uint)inKeyFrames.Length)
					{
						break;
					}
					num7++;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			return val;
		}

		public static TValue GetSnappedValueAtTime<TValue>(int[] inKeyFrames, TValue[] inKeyValues, float inTime, int frameCount, float frameRate, TValue inDefault)
		{
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(inTime * frameRate, frameCount);
			int num2 = inKeyFrames.Length;
			TValue referenceHolder = default;
			if (num2 != 0)
			{
				if (num2 == 1)
				{
					int num3 = inKeyFrames[0];
					int num4;
					if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
					{
						num4 = int.MinValue;
					}
					else
					{
						float num5 = (float)global::System.Math.Floor(num);
						num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
					}
					return (num4 >= num3) ? inKeyValues[0] : inDefault;
				}
				else
				{
					uint num9;
					long num10;
					if (num2 >= 1)
					{
						int num6 = inKeyFrames[0];
						int num7;
						if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
						{
							num7 = int.MinValue;
						}
						else
						{
							float num8 = (float)global::System.Math.Floor(num);
							num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
						}
						if (num6 > num7)
						{
							num9 = 0u;
							num10 = 0L;
						}
						else
						{
							int num11 = 1;
							long num12 = 1L;
							while (true)
							{
								if (num2 == num11)
								{
									num9 = (uint)(num2 + -1);
									num10 = (uint)(num2 + -1);
									break;
								}
								int num13 = inKeyFrames[(nint)num12];
								int num14;
								if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
								{
									num14 = int.MinValue;
								}
								else
								{
									float num15 = (float)global::System.Math.Floor(num);
									num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
								}
								if (num13 <= num14)
								{
									num12 = (uint)(num11 + 1);
									num11++;
									continue;
								}
								num9 = (uint)(num11 + -1);
								num10 = (uint)(num11 + -1);
								break;
							}
						}
					}
					else
					{
						num9 = 0u;
						num10 = 0L;
					}
					if (num9 >= (uint)inKeyValues.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					return inKeyValues[(nint)num10];
				}
			}
			else
			{
				return inDefault;
			}
			return referenceHolder;
		}

		public static TValue GetInterpedValueAtTime<TValue>(int[] inKeyFrames, TValue[] inKeyValues, float inTime, int frameCount, float frameRate, TValue inDefault, InterpFunc<TValue> inInterpFunc)
		{
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(inTime * frameRate, frameCount);
			int num2 = inKeyFrames.Length;
			if (num2 != 0)
			{
				TValue inA;
				TValue inB;
				if (num2 == 1)
				{
					int num3 = inKeyFrames[0];
					int num4;
					if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
					{
						num4 = int.MinValue;
					}
					else
					{
						float num5 = (float)global::System.Math.Floor(num);
						num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
					}
					if (num4 < num3)
					{
						inA = inDefault;
						inB = inKeyValues[0];
						if (inInterpFunc == null)
						{
							throw new global::System.NullReferenceException();
						}
						return inInterpFunc(inA, inB, num / (float)num3);
					}
					return inKeyValues[0];
				}
				uint num9;
				long num10;
				if (num2 >= 1)
				{
					int num6 = inKeyFrames[0];
					int num7;
					if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
					{
						num7 = int.MinValue;
					}
					else
					{
						float num8 = (float)global::System.Math.Floor(num);
						num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
					}
					if (num6 > num7)
					{
						num9 = 0u;
						num10 = 0L;
					}
					else
					{
						int num11 = 1;
						long num12 = 1L;
						while (true)
						{
							if (num2 == num11)
							{
								num9 = (uint)(num2 + -1);
								num10 = (uint)(num2 + -1);
								break;
							}
							int num13 = inKeyFrames[(nint)num12];
							int num14;
							if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
							{
								num14 = int.MinValue;
							}
							else
							{
								float num15 = (float)global::System.Math.Floor(num);
								num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
							}
							if (num13 <= num14)
							{
								num12 = (uint)(num11 + 1);
								num11++;
								continue;
							}
							num9 = (uint)(num11 + -1);
							num10 = (uint)(num11 + -1);
							break;
						}
					}
				}
				else
				{
					num9 = 0u;
					num10 = 0L;
				}
				uint num16 = num9;
				uint num17 = num9 + 1;
				uint num18 = num9 + 1;
				int num19 = num2;
				int num20 = (int)num18;
				if ((int)num16 > (int)num17 - num19 switch
				{
					0 => 0, 
					-1 => -num20, 
					_ => num20 / num19, 
				} * num2)
				{
					if (num9 >= (uint)inKeyValues.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					return inKeyValues[(nint)num10];
				}
				uint num21 = num9 + 1;
				uint num22 = num9 + 1;
				int num23 = num2;
				int num24 = (int)num22;
				if ((uint)((int)num21 - num23 switch
				{
					0 => 0, 
					-1 => -num24, 
					_ => num24 / num23, 
				} * num2) >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (num9 >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				uint num25 = num9 + 1;
				uint num26 = num9 + 1;
				int num27 = num2;
				int num28 = (int)num26;
				int num29 = inKeyFrames[(int)num25 - num27 switch
				{
					0 => 0, 
					-1 => -num28, 
					_ => num28 / num27, 
				} * num2];
				int num30 = inKeyFrames[(nint)num10];
				int num31 = inKeyValues.Length;
				if (num9 >= (uint)num31)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				inA = inKeyValues[(nint)num10];
				uint num32 = num9 + 1;
				uint num33 = num9 + 1;
				int num34 = num2;
				int num35 = (int)num33;
				if ((uint)((int)num32 - num34 switch
				{
					0 => 0, 
					-1 => -num35, 
					_ => num35 / num34, 
				} * num2) >= (uint)num31)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				uint num36 = num9 + 1;
				uint num37 = num9 + 1;
				int num38 = num2;
				int num39 = (int)num37;
				inB = inKeyValues[(int)num36 - num38 switch
				{
					0 => 0, 
					-1 => -num39, 
					_ => num39 / num38, 
				} * num2];
				if (inInterpFunc == null)
				{
					throw new global::System.NullReferenceException();
				}
				return inInterpFunc(inA, inB, (num - (float)num30) / (float)((num29 - num30 <= 1) ? 1 : (num29 - num30)));
			}
			return inDefault;
		}

		protected int GetPrecedingKeyFrameIndex(int frame, int totalFrameCount, global::UnityEngine.WrapMode wrapMode)
		{
			int num;
			if (wrapMode != global::UnityEngine.WrapMode.Loop)
			{
				num = frame;
			}
			else
			{
				int num2 = frame;
				int num3 = frame;
				int num4 = totalFrameCount;
				int num5 = num3;
				num = num2 - num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				} * totalFrameCount;
			}
			int[] array = keyFrames;
			int num6 = array.Length;
			if (num6 >= 1)
			{
				if (array[0] > num)
				{
					return 0;
				}
				int num7 = 1;
				long num8 = 1L;
				while (true)
				{
					if (num6 == num7)
					{
						return num6 + -1;
					}
					if (array[(nint)num8] > num)
					{
						break;
					}
					num8 = (uint)(num7 + 1);
					num7++;
				}
				return num7 + -1;
			}
			return 0;
		}

		protected static void SplitKeyFrames<T>(KeyFrame<T>[] sourceFrames, out int[] frames, out T[] values)
		{
			int num = sourceFrames.Length;
			frames = new int[num];
			values = new T[num];
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				KeyFrame<T> keyFrame = sourceFrames[(nint)num2];
				int[] array = frames;
				ref int frame = ref keyFrame.frame;
				if ((uint)num2 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = frame;
				KeyFrame<T> keyFrame2 = sourceFrames[(nint)num2];
				T[] array2 = values;
				T value = keyFrame2.value;
				if ((uint)num2 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)num2] = value;
				if ((uint)num2 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
		}
	}
}
