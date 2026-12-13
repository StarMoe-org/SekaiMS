using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class AnimationChannelFloat : AnimationChannelBase
	{
		[global::UnityEngine.SerializeField]
		private float[] keyValues;

		public AnimationChannelFloat(KeyFrame<float>[] inFrames)
		{
			AnimationChannelBase.SplitKeyFrames(inFrames, out keyFrames, out keyValues);
		}

		public float GetValueAtFrame(int frame, int totalFrameCount, global::UnityEngine.WrapMode wrapMode, float defaultValue = 0f)
		{
			int precedingKeyFrameIndex = GetPrecedingKeyFrameIndex(frame, totalFrameCount, wrapMode);
			float[] array = keyValues;
			if (precedingKeyFrameIndex >= array.Length)
			{
				return defaultValue;
			}
			return array[precedingKeyFrameIndex];
		}

		public float GetSnappedValueAtTime(float time, int totalFrameCount, float frameRate, float defaultValue)
		{
			return AnimationChannelBase.GetSnappedValueAtTime(keyFrames, keyValues, time, totalFrameCount, frameRate, defaultValue);
		}

		public float GetInterpedValueAtTime(float time, int totalFrameCount, float frameRate, float defaultValue)
		{
			return AnimationChannelBase.GetInterpedValueAtTime(keyFrames, keyValues, time, totalFrameCount, frameRate, defaultValue, global::UnityEngine.Mathf.Lerp);
		}
	}
}
