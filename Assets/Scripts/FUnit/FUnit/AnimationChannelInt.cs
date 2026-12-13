using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class AnimationChannelInt : AnimationChannelBase
	{
		[global::UnityEngine.SerializeField]
		private int[] keyValues;

		public AnimationChannelInt(KeyFrame<int>[] inFrames)
		{
			AnimationChannelBase.SplitKeyFrames(inFrames, out keyFrames, out keyValues);
		}

		public int GetValueAtFrame(int frame, int totalFrameCount, global::UnityEngine.WrapMode wrapMode, int defaultValue = 0)
		{
			int precedingKeyFrameIndex = GetPrecedingKeyFrameIndex(frame, totalFrameCount, wrapMode);
			int[] array = keyValues;
			if (precedingKeyFrameIndex >= array.Length)
			{
				return defaultValue;
			}
			return array[precedingKeyFrameIndex];
		}
	}
}
