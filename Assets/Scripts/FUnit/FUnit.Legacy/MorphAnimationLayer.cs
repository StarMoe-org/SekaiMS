using System;
using UnityEngine;

namespace FUnit.Legacy
{
	public class MorphAnimationLayer
	{
		private struct Track
		{
			public MorphAnimation animation;

			public FUnitAnimationTrack animationTrack;

			public float weight;

			public bool isFadingOut;
		}

		public bool isPaused;

		public readonly float weight;

		public readonly float[] objectWeights;

		public bool isOverridingAnimationTime;

		public float overriddenAnimationTime;

		private const float DefaultFadeTime = 0.2f;

		private float fadeTimeRemaining;

		private float fadeWeightPerSecond;

		private int mainTrackIndex;

		private readonly Track[] tracks;

		public int TrackCount => tracks.Length;

		public MorphAnimationLayer(int inObjectWeightCount)
		{
			tracks = new Track[2];
			int num = 0;
			bool flag = true;
			while (true)
			{
				Track[] array = tracks;
				FUnitAnimationTrack animationTrack = new FUnitAnimationTrack();
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[num] = new Track
				{
					animationTrack = animationTrack
				};
				if (!flag)
				{
					break;
				}
				num = 1;
				flag = false;
			}
			weight = 1f;
			objectWeights = new float[inObjectWeightCount];
			if (inObjectWeightCount < 1)
			{
				return;
			}
			float[] array2 = objectWeights;
			long num2 = 0L;
			while (true)
			{
				array2[(nint)num2] = 1f;
				if ((uint)inObjectWeightCount == num2 + 1L)
				{
					break;
				}
				num2++;
			}
		}

		public void CrossFadeAnimation(MorphAnimation inAnimation, float inCrossFadeTime = 0.2f, bool inLooping = false, global::FUnit.IAnimationSyncSource inSyncSource = null)
		{
			Track[] array = tracks;
			int num = mainTrackIndex;
			int num2 = array.Length;
			array[num].isFadingOut = true;
			int num3 = num + 1;
			int num4 = num + 1;
			int num5 = num2;
			int num6 = num4;
			mainTrackIndex = num3 - num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			} * num2;
			int num7 = num + 1;
			int num8 = num + 1;
			int num9 = num2;
			int num10 = num8;
			if ((uint)(num7 - num9 switch
			{
				0 => 0, 
				-1 => -num10, 
				_ => num10 / num9, 
			} * num2) >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num11 = num + 1;
			int num12 = num + 1;
			int num13 = num2;
			int num14 = num12;
			array[num11 - num13 switch
			{
				0 => 0, 
				-1 => -num14, 
				_ => num14 / num13, 
			} * num2].animation = inAnimation;
			FUnitAnimationTrack animationTrack = tracks[mainTrackIndex].animationTrack;
			animationTrack.isLooping = inLooping;
			animationTrack.SyncToAnimation(inSyncSource);
			Track[] array2 = tracks;
			int num15 = mainTrackIndex;
			array2[num15].isFadingOut = false;
			array2[num15].weight = 0f;
			if (inSyncSource == null)
			{
				array2[num15].animationTrack.currentTime = 0f;
			}
			fadeTimeRemaining = inCrossFadeTime;
			float num16 = 0.0001f;
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(inCrossFadeTime);
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			fadeWeightPerSecond = 1f / ((inCrossFadeTime == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : ((!(inCrossFadeTime > num16)) ? num16 : inCrossFadeTime))))));
		}

		public void FadeOutAnimation(float inFadeOutTime = 0.2f)
		{
			Track[] array = tracks;
			int num = array.Length;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2].isFadingOut = true;
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
				}
				fadeTimeRemaining = inFadeOutTime;
				float num3 = 0.0001f;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(inFadeOutTime);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				fadeWeightPerSecond = 1f / ((inFadeOutTime == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(inFadeOutTime > num3)) ? num3 : inFadeOutTime))))));
			}
			else
			{
				fadeTimeRemaining = inFadeOutTime;
				float num6 = 0.0001f;
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(inFadeOutTime);
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				fadeWeightPerSecond = 1f / ((inFadeOutTime == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : ((!(inFadeOutTime > num6)) ? num6 : inFadeOutTime))))));
			}
		}

		public MorphAnimation GetActiveAnimation()
		{
			return tracks[mainTrackIndex].animation;
		}

		public MorphAnimation GetAnimation(int inTrackIndex)
		{
			return tracks[inTrackIndex].animation;
		}

		public float GetAnimationTime(int inTrackIndex)
		{
			if (isOverridingAnimationTime)
			{
				return overriddenAnimationTime;
			}
			return tracks[inTrackIndex].animationTrack.currentTime;
		}

		public float GetAnimationTime()
		{
			if (isOverridingAnimationTime)
			{
				return overriddenAnimationTime;
			}
			return tracks[mainTrackIndex].animationTrack.currentTime;
		}

		public void SetAnimationTime(float newTime)
		{
			if (isOverridingAnimationTime)
			{
				overriddenAnimationTime = newTime;
			}
			tracks[mainTrackIndex].animationTrack.currentTime = newTime;
		}

		public FUnitAnimationTrack GetAnimationTrack(int inTrackIndex)
		{
			return tracks[inTrackIndex].animationTrack;
		}

		public float GetAnimationWeight(int inTrackIndex)
		{
			return tracks[inTrackIndex].weight;
		}

		public void PlayAnimation(MorphAnimation inAnimation, bool inLooping = false, global::FUnit.IAnimationSyncSource inSyncSource = null)
		{
			StopAnimation();
			tracks[mainTrackIndex].animation = inAnimation;
			FUnitAnimationTrack animationTrack = tracks[mainTrackIndex].animationTrack;
			animationTrack.isLooping = inLooping;
			animationTrack.SyncToAnimation(inSyncSource);
			Track[] array = tracks;
			int num = mainTrackIndex;
			array[num].weight = 1f;
			if (inSyncSource == null)
			{
				array[num].animationTrack.currentTime = 0f;
			}
		}

		public void StopAnimation()
		{
			Track[] array = tracks;
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num3].animation = null;
					tracks[(nint)num3].animationTrack.StopSyncing();
					array = tracks;
					num = array.Length;
					array[(nint)num3].weight = 0f;
					array[(nint)num3].isFadingOut = false;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				mainTrackIndex = 0;
			}
			else
			{
				mainTrackIndex = 0;
			}
		}

		public void Update()
		{
			if (isPaused)
			{
				return;
			}
			float deltaTime = global::UnityEngine.Time.deltaTime;
			if (deltaTime < 1E-05f)
			{
				return;
			}
			float num = fadeTimeRemaining;
			if (num > 0f)
			{
				fadeTimeRemaining = num - deltaTime;
			}
			Track[] array = tracks;
			int num2 = array.Length;
			if (num2 < 1)
			{
				return;
			}
			long num3 = 0L;
			while (true)
			{
				MorphAnimation animation = array[(nint)num3].animation;
				FUnitAnimationTrack animationTrack = array[(nint)num3].animationTrack;
				if (animation != null)
				{
					animationTrack.Update(animation);
				}
				Track[] array2 = tracks;
				if ((uint)num3 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				UpdateTrackFade(ref array2[(nint)num3], deltaTime, num > 0f);
				if ((uint)num2 == num3 + 1L)
				{
					return;
				}
				array = tracks;
				if (array == null)
				{
					break;
				}
				num3++;
			}
			throw new global::System.NullReferenceException();
		}

		private void UpdateTrackFade(ref Track track, float deltaTime, bool isFading)
		{
			if (track.animation == null)
			{
				return;
			}
			bool isFadingOut = track.isFadingOut;
			float num9;
			if (isFading)
			{
				float num = fadeWeightPerSecond;
				float num2 = track.weight;
				float num8;
				if (!(num2 + (isFadingOut ? (-num) : num) * deltaTime < 0f))
				{
					float num3 = num2 + (isFadingOut ? (-num) : num) * deltaTime;
					float num4 = 1f;
					float num5 = num3;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0f;
				}
				num9 = num8;
			}
			else
			{
				num9 = (isFadingOut ? 0f : 1f);
			}
			track.weight = num9;
			if (isFadingOut && num9 <= 0.001f)
			{
				track.animation = null;
				track.weight = 0f;
				track.isFadingOut = false;
			}
		}
	}
}
