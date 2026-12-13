using System;
using UnityEngine;

namespace FUnit
{
	public class AudioClipMagnitudeToIndex : global::UnityEngine.MonoBehaviour
	{
		public AudioMagnitudeThresholds thresholds;

		private float[] currentSamples;

		public static int TimeToSamples(global::UnityEngine.AudioClip inClip, float inTime)
		{
			if (!(inClip == null))
			{
				if (inClip.length <= 0.0001f)
				{
					return 0;
				}
				int samples = inClip.samples;
				float length = inClip.length;
				double num3;
				if (!((float)samples / length * inTime >= 0f))
				{
					if ((((double)((float)samples / length * inTime) != global::System.Math.Truncate((float)samples / length * inTime)) ? ((double)((float)samples / length * inTime) - global::System.Math.Truncate((float)samples / length * inTime)) : (((double)((float)samples / length * inTime) == 0.0) ? ((double)((float)samples / length * inTime)) : ((!((double)((float)samples / length * inTime) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num = -1.0;
						double num2 = global::System.Math.Truncate((float)samples / length * inTime);
						num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((float)samples / length * inTime) + num) : global::System.Math.Truncate((float)samples / length * inTime));
					}
					else
					{
						num3 = global::System.Math.Ceiling((double)((float)samples / length * inTime) + -0.5);
					}
				}
				else if ((((double)((float)samples / length * inTime) != global::System.Math.Truncate((float)samples / length * inTime)) ? ((double)((float)samples / length * inTime) - global::System.Math.Truncate((float)samples / length * inTime)) : (((double)((float)samples / length * inTime) == 0.0) ? ((double)((float)samples / length * inTime)) : ((!((double)((float)samples / length * inTime) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num = 1.0;
					double num4 = global::System.Math.Truncate((float)samples / length * inTime);
					num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((float)samples / length * inTime) + num) : global::System.Math.Truncate((float)samples / length * inTime));
				}
				else
				{
					num3 = global::System.Math.Floor((double)((float)samples / length * inTime) + 0.5);
				}
				int result;
				if (num3 == double.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					double num5 = num3;
					result = ((num5 == num5) ? ((!(num5 < 2147483648.0)) ? int.MaxValue : ((num5 > -2147483648.0) ? ((int)num5) : int.MinValue)) : 0);
				}
				return result;
			}
			return 0;
		}

		public int GetTargetIndexFromAudioClip(global::UnityEngine.AudioClip audioClip, int sampleOffset, bool isLooping, int sampleCountToAverage)
		{
			if (audioClip != null)
			{
				if (audioClip.channels < 1)
				{
					return 0;
				}
				int samples = audioClip.samples;
				if (sampleCountToAverage < 1)
				{
					return 0;
				}
				if (samples < 1)
				{
					return 0;
				}
				if (!(thresholds != null))
				{
					return 0;
				}
				int samples2 = audioClip.samples;
				int inSampleStart;
				if (isLooping)
				{
					inSampleStart = (((uint)sampleOffset >> 31 << 31 == 0) ? ((samples2 >= sampleOffset) ? sampleOffset : samples2) : 0);
				}
				else
				{
					int num = sampleOffset;
					int num2 = sampleOffset;
					int num3 = samples2;
					int num4 = num2;
					inSampleStart = num - num3 switch
					{
						0 => 0, 
						-1 => -num4, 
						_ => num4 / num3, 
					} * samples2;
				}
				float[] samplesAtRange = GetSamplesAtRange(audioClip, inSampleStart, sampleCountToAverage);
				if (samplesAtRange == null)
				{
					return 0;
				}
				return MagnitudeToIndex(ComputeRootMeanSquareMagnitude(samplesAtRange), thresholds.thresholds);
			}
			return 0;
			static int MagnitudeToIndex(float value, float[] thresholds)
			{
				int num5 = thresholds.Length;
				if ((long)((ulong)(uint)num5 << 32) >= 1L)
				{
					long num6 = 0L;
					int num7 = 0;
					while (true)
					{
						if ((uint)num5 == num6)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (thresholds[(nint)num6] >= value)
						{
							num5 = num7;
							break;
						}
						if (num5 == num6 + 1L)
						{
							break;
						}
						num6++;
						num7++;
					}
				}
				return num5;
			}
		}

		private float[] GetSamplesAtRange(global::UnityEngine.AudioClip inClip, int inSampleStart, int inSamplesToAverage)
		{
			int samples = inClip.samples;
			int channels = inClip.channels;
			float[] array = currentSamples;
			while (true)
			{
				if (array != null)
				{
					int num = inSampleStart & ~((int)((uint)inSampleStart >> 31 << 31) >> 31);
					int num2 = num + inSamplesToAverage;
					int num3 = array.Length;
					if (((((num2 >= 0) ? ((num2 > samples - channels + 1) ? (samples - channels + 1) : num2) : 0) - num) & ~((int)((uint)(((num2 >= 0) ? ((num2 > samples - channels + 1) ? (samples - channels + 1) : num2) : 0) - num) >> 31 << 31) >> 31)) != num3)
					{
						array = null;
						continue;
					}
					break;
				}
				int num4 = inSampleStart & ~((int)((uint)inSampleStart >> 31 << 31) >> 31);
				int num5 = num4 + inSamplesToAverage;
				currentSamples = new float[(((num5 >= 0) ? ((num5 > samples - channels + 1) ? (samples - channels + 1) : num5) : 0) - num4) & ~((int)((uint)(((num5 >= 0) ? ((num5 > samples - channels + 1) ? (samples - channels + 1) : num5) : 0) - num4) >> 31 << 31) >> 31)];
				array = currentSamples;
				break;
			}
			bool data = inClip.GetData(array, inSampleStart & ~((int)((uint)inSampleStart >> 31 << 31) >> 31));
			return currentSamples;
		}

		private static float ComputeRootMeanSquareMagnitude(float[] inSamples)
		{
			int num = inSamples.Length;
			if (num == 0)
			{
				return 0f;
			}
			if (num < 1)
			{
				return 0f;
			}
			long num2 = 0L;
			long num3 = (uint)num;
			float num4 = 0f;
			float value;
			while (true)
			{
				value = inSamples[(nint)num2];
				if (num3 == 1L)
				{
					break;
				}
				long num5 = num2 + 1L;
				long num6 = num3 + -1L;
				num4 = ((!(num4 > global::System.Math.Abs(value))) ? global::System.Math.Abs(value) : num4);
				num3 = num6;
				num2 = num5;
			}
			return ((!(num4 > global::System.Math.Abs(value))) ? global::System.Math.Abs(value) : num4) * 0.70710677f;
		}

		private void Start()
		{
			if (!(thresholds != null))
			{
				thresholds = global::UnityEngine.ScriptableObject.CreateInstance<AudioMagnitudeThresholds>();
			}
		}
	}
}
