using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class AnimationChannelVector3 : AnimationChannelBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3[] keyValues;

		public AnimationChannelVector3(KeyFrame<global::UnityEngine.Vector3>[] inFrames)
		{
			AnimationChannelBase.SplitKeyFrames(inFrames, out keyFrames, out keyValues);
		}

		public static AnimationChannelVector3 CreateFrom(int[] indices, float[] values)
		{
			if (indices != null)
			{
				if (values == null)
				{
					return null;
				}
				int num = indices.Length;
				if (num * 3 > values.Length)
				{
					return null;
				}
				KeyFrame<global::UnityEngine.Vector3>[] array = new KeyFrame<global::UnityEngine.Vector3>[num];
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					long num4 = 0L;
					while (true)
					{
						if ((uint)num2 >= (uint)indices.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num5 = values.Length;
						if ((uint)num3 >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num3 + 1) >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float z = values[num3 + 2];
						int inFrame = indices[(nint)num2];
						float x = values[(nint)num4];
						float y = values[num3 + 1];
						KeyFrame<global::UnityEngine.Vector3> keyFrame = new KeyFrame<global::UnityEngine.Vector3>(inFrame, new global::UnityEngine.Vector3
						{
							x = x,
							y = y,
							z = z
						});
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (keyFrame != null && !(keyFrame is KeyFrame<global::UnityEngine.Vector3>))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num2] = keyFrame;
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
						num4 = (uint)(num3 + 3);
						num3 += 3;
					}
					return new AnimationChannelVector3(array);
				}
				return new AnimationChannelVector3(array);
			}
			return null;
		}

		public global::UnityEngine.Vector3 GetValueAtFrame(int frame, int totalFrameCount, global::UnityEngine.WrapMode wrapMode)
		{
			int precedingKeyFrameIndex = GetPrecedingKeyFrameIndex(frame, totalFrameCount, wrapMode);
			global::UnityEngine.Vector3[] array = keyValues;
			float z;
			float y;
			float x;
			if (precedingKeyFrameIndex < array.Length)
			{
				z = array[precedingKeyFrameIndex].z;
				y = array[precedingKeyFrameIndex].y;
				x = array[precedingKeyFrameIndex].x;
			}
			else
			{
				z = global::UnityEngine.Vector3.zero.z;
				y = global::UnityEngine.Vector3.zero.y;
				x = global::UnityEngine.Vector3.zero.x;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public global::UnityEngine.Vector3 GetValueAtFrame(int frame, int totalFrameCount, global::UnityEngine.WrapMode wrapMode, global::UnityEngine.Vector3 defaultValue)
		{
			int precedingKeyFrameIndex = GetPrecedingKeyFrameIndex(frame, totalFrameCount, wrapMode);
			global::UnityEngine.Vector3[] array = keyValues;
			float z;
			float y2;
			float x2;
			if (precedingKeyFrameIndex >= array.Length)
			{
				float x = defaultValue.x;
				float y = defaultValue.y;
				z = defaultValue.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = array[precedingKeyFrameIndex].x;
				y2 = array[precedingKeyFrameIndex].y;
				z = array[precedingKeyFrameIndex].z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		public global::UnityEngine.Vector3 GetSnappedValueAtTime(float time, int totalFrameCount, float frameRate, global::UnityEngine.Vector3 defaultValue)
		{
			return AnimationChannelBase.GetSnappedValueAtTime(keyFrames, keyValues, time, totalFrameCount, frameRate, defaultValue);
		}

		public global::UnityEngine.Vector3 GetInterpedValueAtTime(float time, int totalFrameCount, float frameRate, global::UnityEngine.Vector3 defaultValue)
		{
			return AnimationChannelBase.GetInterpedValueAtTime(keyFrames, keyValues, time, totalFrameCount, frameRate, defaultValue, global::UnityEngine.Vector3.Lerp);
		}
	}
}
