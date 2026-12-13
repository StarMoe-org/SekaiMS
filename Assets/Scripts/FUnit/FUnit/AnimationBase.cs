using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class AnimationBase : global::UnityEngine.ScriptableObject
	{
		public int frameCount;

		public float length;

		public float frameRate = 30f;

		public global::UnityEngine.WrapMode wrapMode;

		public void SetFrameCountAndRate(int inCount, float inRate)
		{
			frameCount = inCount;
			length = (float)inCount / inRate;
			frameRate = inRate;
		}

		public int RoundTimeToFrame(float inTime)
		{
			float num = frameRate;
			int result;
			if ((float)global::System.Math.Floor(num * inTime) == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Floor(num * inTime);
				result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			return result;
		}

		public static string GetFixedName(string inOriginalName, string inSuffix)
		{
			string[] array = inOriginalName.Split('@');
			string text = ((array.Length >= 2) ? array[1] : inOriginalName);
			if (text.EndsWith(inSuffix))
			{
				return text.Substring(0, text.Length + -2);
			}
			return text;
		}
	}
}
