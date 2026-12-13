using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class AnimationFrameSet
	{
		[global::System.SerializableAttribute]
		public class FrameValuePair
		{
			public float frameTime;

			public float frameValue;

			public float inverseFrameInterval;

			public FrameValuePair(float inFrameTime, float inValue)
			{
				frameTime = inFrameTime;
				frameValue = inValue;
				inverseFrameInterval = 1f;
			}
		}

		private const int MinimumFrameCount = 2;

		[global::UnityEngine.SerializeField]
		private FrameValuePair[] frameValues;

		public AnimationFrameSet(FrameValuePair[] inFrameValues)
		{
			SetFrameValues(inFrameValues);
		}

		public void SetFrameValues(FrameValuePair[] inFrameValues)
		{
			float inValue;
			int num;
			long num2;
			bool flag;
			if (inFrameValues == null)
			{
				inValue = 0f;
				frameValues = new FrameValuePair[2];
				num = 0;
				num2 = 0L;
				flag = true;
			}
			else
			{
				int num3 = inFrameValues.Length;
				if (num3 > 1)
				{
					frameValues = inFrameValues;
					goto IL_0238;
				}
				if (num3 != 1)
				{
					inValue = 0f;
					frameValues = new FrameValuePair[2];
					num = 0;
					num2 = 0L;
					flag = true;
				}
				else
				{
					inValue = inFrameValues[0].frameValue;
					frameValues = new FrameValuePair[2];
					num = 0;
					num2 = 0L;
					flag = true;
				}
			}
			while (true)
			{
				FrameValuePair[] array = frameValues;
				FrameValuePair frameValuePair = new FrameValuePair(num, inValue);
				object obj = frameValuePair;
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
				{
					array[(nint)num2] = frameValuePair;
					if (!flag)
					{
						break;
					}
					num = 1;
					num2 = 1L;
					flag = false;
					continue;
				}
				throw new global::System.ArrayTypeMismatchException();
			}
			IL_0238:
			FrameValuePair[] array2 = frameValues;
			int num4 = array2.Length;
			if (num4 + -1 < 1)
			{
				return;
			}
			int num5 = 0;
			long num6 = 0L;
			while (true)
			{
				if ((uint)num5 >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				FrameValuePair frameValuePair2 = array2[num5 + 1];
				if (frameValuePair2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FrameValuePair frameValuePair3 = array2[(nint)num6];
				frameValuePair3.inverseFrameInterval = 1f / (frameValuePair2.frameTime - frameValuePair3.frameTime);
				if (num5 + 1 >= num4 + -1)
				{
					break;
				}
				num6 = (uint)(num5 + 1);
				num5++;
			}
		}

		public float GetValueAt(float inTime)
		{
			FrameValuePair[] array = frameValues;
			int num = array.Length;
			FrameValuePair frameValuePair = array[0];
			if (!(frameValuePair.frameTime >= inTime))
			{
				frameValuePair = array[num + -1];
				if (frameValuePair.frameTime <= inTime)
				{
					return frameValuePair.frameValue;
				}
				int num4;
				long num5;
				if (num >= 2)
				{
					long num2 = 1L;
					int num3 = 1;
					while (true)
					{
						if (!(array[(nint)num2].frameTime > inTime))
						{
							if (num != num3 + 1)
							{
								num2 = (uint)(num3 + 1);
								num3++;
								continue;
							}
							num4 = 0;
							num5 = 0L;
							break;
						}
						num4 = num3 + -1;
						num5 = (uint)(num3 + -1);
						break;
					}
				}
				else
				{
					num4 = 0;
					num5 = 0L;
				}
				if ((uint)num4 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num4 + 1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				FrameValuePair frameValuePair2 = array[(nint)num5];
				if (frameValuePair2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FrameValuePair frameValuePair3 = array[num4 + 1];
				float frameTime = frameValuePair2.frameTime;
				float frameValue = frameValuePair2.frameValue;
				float inverseFrameInterval = frameValuePair2.inverseFrameInterval;
				return (1f - (inTime - frameTime) * inverseFrameInterval) * frameValue + (inTime - frameTime) * inverseFrameInterval * frameValuePair3.frameValue;
			}
			return frameValuePair.frameValue;
		}
	}
}
