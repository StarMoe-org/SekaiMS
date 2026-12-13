using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class AnimationChannelQuaternion : AnimationChannelBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Quaternion[] keyValues;

		public AnimationChannelQuaternion(KeyFrame<global::UnityEngine.Quaternion>[] inFrames)
		{
			AnimationChannelBase.SplitKeyFrames(inFrames, out keyFrames, out keyValues);
		}

		public static AnimationChannelQuaternion CreateFrom(int[] indices, float[] values)
		{
			if (indices != null)
			{
				if (values == null)
				{
					return null;
				}
				int num = indices.Length;
				if (num * 6 > values.Length)
				{
					return null;
				}
				KeyFrame<global::UnityEngine.Quaternion>[] array = new KeyFrame<global::UnityEngine.Quaternion>[num];
				if (num >= 1)
				{
					int num2 = 0;
					long num3 = 0L;
					long num4 = 0L;
					while (true)
					{
						int num5 = values.Length;
						if ((uint)num2 >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num2 + 1) >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num2 + 2) >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num2 + 3) >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num2 + 4) >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num2 + 5) >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float x = values[(nint)num3];
						float y = values[num2 + 1];
						float y2 = values[num2 + 4];
						float z = values[num2 + 2];
						float x2 = values[num2 + 3];
						float z2 = values[num2 + 5];
						KeyFrame<global::UnityEngine.Quaternion> keyFrame = new KeyFrame<global::UnityEngine.Quaternion>(inValue: global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
						{
							x = x,
							y = y,
							z = z
						}, new global::UnityEngine.Vector3
						{
							x = x2,
							y = y2,
							z = z2
						}), inFrame: indices[(nint)num4]);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (keyFrame != null && !(keyFrame is KeyFrame<global::UnityEngine.Quaternion>))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num4] = keyFrame;
						if ((long)(uint)num * 6L == num3 + 6L)
						{
							break;
						}
						num2 += 6;
						num3 += 6L;
						num4++;
					}
					return new AnimationChannelQuaternion(array);
				}
				return new AnimationChannelQuaternion(array);
			}
			return null;
		}

		public global::UnityEngine.Quaternion GetValueAtFrame(int frame, int totalFrameCount, global::UnityEngine.WrapMode wrapMode)
		{
			int precedingKeyFrameIndex = GetPrecedingKeyFrameIndex(frame, totalFrameCount, wrapMode);
			global::UnityEngine.Quaternion[] array = keyValues;
			float w;
			float z;
			float y;
			float x;
			if (precedingKeyFrameIndex < array.Length)
			{
				w = array[precedingKeyFrameIndex].w;
				z = array[precedingKeyFrameIndex].z;
				y = array[precedingKeyFrameIndex].y;
				x = array[precedingKeyFrameIndex].x;
			}
			else
			{
				w = global::UnityEngine.Quaternion.identity.w;
				z = global::UnityEngine.Quaternion.identity.z;
				y = global::UnityEngine.Quaternion.identity.y;
				x = global::UnityEngine.Quaternion.identity.x;
			}
			return new global::UnityEngine.Quaternion
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
		}

		public global::UnityEngine.Quaternion GetValueAtFrame(int frame, int totalFrameCount, global::UnityEngine.WrapMode wrapMode, global::UnityEngine.Quaternion defaultValue)
		{
			int precedingKeyFrameIndex = GetPrecedingKeyFrameIndex(frame, totalFrameCount, wrapMode);
			global::UnityEngine.Quaternion[] array = keyValues;
			float w;
			float z2;
			float y2;
			float x2;
			if (precedingKeyFrameIndex >= array.Length)
			{
				float x = defaultValue.x;
				float y = defaultValue.y;
				float z = defaultValue.z;
				w = defaultValue.w;
				z2 = z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = array[precedingKeyFrameIndex].x;
				y2 = array[precedingKeyFrameIndex].y;
				z2 = array[precedingKeyFrameIndex].z;
				w = array[precedingKeyFrameIndex].w;
			}
			return new global::UnityEngine.Quaternion
			{
				x = x2,
				y = y2,
				z = z2,
				w = w
			};
		}

		public global::UnityEngine.Quaternion GetSnappedValueAtTime(float time, int totalFrameCount, float frameRate, global::UnityEngine.Quaternion defaultValue)
		{
			return AnimationChannelBase.GetSnappedValueAtTime(keyFrames, keyValues, time, totalFrameCount, frameRate, defaultValue);
		}

		public global::UnityEngine.Quaternion GetInterpedValueAtTime(float time, int totalFrameCount, float frameRate, global::UnityEngine.Quaternion defaultValue)
		{
			return AnimationChannelBase.GetInterpedValueAtTime(keyFrames, keyValues, time, totalFrameCount, frameRate, defaultValue, global::UnityEngine.Quaternion.Lerp);
		}
	}
}
