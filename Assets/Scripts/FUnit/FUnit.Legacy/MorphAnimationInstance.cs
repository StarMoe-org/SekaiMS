using System;
using UnityEngine;

namespace FUnit.Legacy
{
	[global::System.SerializableAttribute]
	public class MorphAnimationInstance
	{
		public float weight;

		public float currentTime;

		public bool isLooping;

		public float timeScale = 1f;

		public global::FUnit.IAnimationSyncSource syncSource;

		private const float InversePlaybackFrameRate = 1f / 60f;

		private MorphAnimation animation;

		private float inverseBlendDuration;

		private float blendTimeRemaining;

		private bool isFadingOut;

		public bool IsPlaying
		{
			get
			{
				if (null != animation)
				{
					if (isFadingOut)
					{
						return false;
					}
					if (isLooping)
					{
						return true;
					}
					MorphAnimation morphAnimation = animation;
					return currentTime < morphAnimation.length;
				}
				return false;
			}
		}

		public bool IsFadingOut => isFadingOut;

		public MorphAnimation Animation => animation;

		public bool HasAnimation => null != animation;

		public float NormalizedTime
		{
			get
			{
				if (!(null != animation))
				{
					return 0f;
				}
				MorphAnimation morphAnimation = animation;
				return currentTime / morphAnimation.length;
			}
			set
			{
				if (null != animation)
				{
					currentTime = animation.length * value;
				}
			}
		}

		public MorphAnimationInstance()
		{
			animation = null;
			syncSource = null;
			weight = 0f;
			currentTime = 0f;
			isLooping = false;
			inverseBlendDuration = 0f;
			blendTimeRemaining = 0f;
			isFadingOut = false;
			timeScale = 1f;
		}

		public MorphAnimationInstance(MorphAnimation inAnim, float inBlendTime, bool inLooping, global::FUnit.IAnimationSyncSource inSyncSource = null)
		{
			SetAnimation(inAnim, inBlendTime, inLooping, inSyncSource);
		}

		public void Copy(MorphAnimationInstance inSource)
		{
			animation = inSource.animation;
			float num = inSource.weight;
			float num2 = inSource.currentTime;
			weight = num;
			currentTime = num2;
			isFadingOut = inSource.isFadingOut;
			isLooping = inSource.isLooping;
			float num3 = inSource.inverseBlendDuration;
			float num4 = inSource.blendTimeRemaining;
			inverseBlendDuration = num3;
			blendTimeRemaining = num4;
			syncSource = inSource.syncSource;
			timeScale = inSource.timeScale;
		}

		public void Clear()
		{
			animation = null;
			syncSource = null;
			weight = 0f;
			currentTime = 0f;
			isLooping = false;
			inverseBlendDuration = 0f;
			blendTimeRemaining = 0f;
			isFadingOut = false;
			timeScale = 1f;
		}

		public void SetAnimation(MorphAnimation inAnim, float inBlendTime, bool inLooping, global::FUnit.IAnimationSyncSource inSyncSource = null, float inTimeScale = 1f)
		{
			animation = inAnim;
			syncSource = inSyncSource;
			currentTime = 0f;
			weight = ((!(inBlendTime * (1f / 60f) > 0f)) ? 1f : 0f);
			inverseBlendDuration = ((!(inBlendTime * (1f / 60f) > 0f)) ? 0f : (1f / (inBlendTime * (1f / 60f))));
			blendTimeRemaining = inBlendTime * (1f / 60f);
			isLooping = inLooping;
			isFadingOut = false;
			timeScale = inTimeScale;
		}

		public void FadeOut(float inFadeTime)
		{
			blendTimeRemaining = inFadeTime;
			float num;
			if (inFadeTime > 0f)
			{
				num = 1f / inFadeTime;
			}
			else
			{
				weight = 0f;
				num = 0f;
			}
			inverseBlendDuration = num;
			isFadingOut = true;
		}

		public void Update()
		{
			if (null == animation)
			{
				return;
			}
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num = blendTimeRemaining;
			float num2 = timeScale;
			if (num > 0f)
			{
				float num3 = inverseBlendDuration;
				bool flag = isFadingOut;
				blendTimeRemaining = num - deltaTime * num2;
				float num10;
				if (!flag)
				{
					float num9;
					if (!((num - deltaTime * num2) * num3 < 0f))
					{
						float num4 = (num - deltaTime * num2) * num3;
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
					num10 = 1f - num9;
				}
				else if (!((num - deltaTime * num2) * num3 < 0f))
				{
					float num11 = (num - deltaTime * num2) * num3;
					float num12 = 1f;
					float num13 = num11;
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					num10 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
				}
				else
				{
					num10 = 0f;
				}
				weight = num10;
			}
			global::FUnit.IAnimationSyncSource animationSyncSource = syncSource;
			float length;
			if (animationSyncSource != null)
			{
				float time = animationSyncSource.Time;
				global::FUnit.IAnimationSyncSource animationSyncSource2 = syncSource;
				currentTime = time;
				length = animationSyncSource2.Length;
				if (!isLooping && syncSource.WrapMode != global::UnityEngine.WrapMode.Loop)
				{
					float num16 = currentTime;
					currentTime = ((!(num16 < length)) ? length : num16);
					return;
				}
			}
			else
			{
				float num17 = currentTime;
				MorphAnimation morphAnimation = animation;
				currentTime = deltaTime * num2 + num17;
				bool flag2 = isLooping;
				length = morphAnimation.length;
				if (!flag2)
				{
					float num16 = deltaTime * num2 + num17;
					currentTime = ((!(num16 < length)) ? length : num16);
					return;
				}
			}
			float num18 = currentTime;
			float num19 = num18;
			float num20 = length;
			float num21 = 0.0001f;
			float num22 = num20;
			uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
			uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
			if (!(num19 > ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 & num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num24)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : ((!(num22 > num21)) ? num21 : num22))))))))
			{
				return;
			}
			while (true)
			{
				float num25 = num18;
				float num26 = length;
				float num27 = 0.0001f;
				float num28 = num26;
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				float num31 = num25 - ((num28 == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 & num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num30)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num29)) : ((!(num28 > num27)) ? num27 : num28))))));
				float num32 = length;
				float num33 = 0.0001f;
				float num34 = num32;
				uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
				uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
				if (!(num31 > ((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 & num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num36)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num35)) : ((!(num34 > num33)) ? num33 : num34))))))))
				{
					break;
				}
				float num37 = num18;
				float num38 = length;
				float num39 = 0.0001f;
				float num40 = num38;
				uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
				uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
				num18 = num37 - ((num40 != num39) ? (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) <= 2139095040) ? (((num42 & 0x7FFFFFFF) <= 2139095040) ? ((!(num40 > num39)) ? num39 : num40) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num41))) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num42))))) : global::System.BitConverter.Int32BitsToSingle((int)(num41 & num42)));
			}
			float num43 = num18;
			float num44 = length;
			float num45 = 0.0001f;
			float num46 = num44;
			uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
			uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
			currentTime = num43 - ((num46 == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 & num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num48)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num47)) : ((!(num46 > num45)) ? num45 : num46))))));
		}
	}
}
