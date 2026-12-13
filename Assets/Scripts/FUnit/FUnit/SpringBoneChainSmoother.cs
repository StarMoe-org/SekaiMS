using System;
using UnityEngine;

namespace FUnit
{
	public class SpringBoneChainSmoother : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("スムージング割合")]
		[global::UnityEngine.SerializeField]
		private float smoothing = 0.7f;

		[global::UnityEngine.TooltipAttribute("対象のSpringBoneの列")]
		[global::UnityEngine.SerializeField]
		private SpringBone[] bones;

		public float Smoothing
		{
			get
			{
				return smoothing;
			}
			set
			{
				smoothing = value;
			}
		}

		public SpringBone[] Bones => bones;

		public void Apply()
		{
			SpringBone[] array = bones;
			int num = array.Length;
			if (num < 2)
			{
				return;
			}
			int num4;
			if (num != 1)
			{
				float num2 = smoothing;
				int num3 = 1;
				num4 = num;
				long num5 = 1L;
				while (true)
				{
					if ((uint)(num3 + -1) >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num3 >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					SpringBone springBone = array[num3 + -1];
					if (springBone is null)
					{
						throw new global::System.NullReferenceException();
					}
					SpringBone springBone2 = array[(nint)num5];
					global::UnityEngine.Vector3 position = springBone.transform.position;
					if (springBone2 is null)
					{
						throw new global::System.NullReferenceException();
					}
					float z = springBone.tailPos.z;
					float x = springBone.tailPos.x;
					float y = springBone.tailPos.y;
					float x2 = springBone2.tailPos.x;
					float y2 = springBone2.tailPos.y;
					float z2 = springBone2.tailPos.z;
					float boneLength = springBone.BoneLength;
					float num8;
					float num9;
					float num10;
					if ((float)global::System.Math.Sqrt(((1f - num2) * z + num2 * (position.z * 0.5f + z2 * 0.5f) - position.z) * ((1f - num2) * z + num2 * (position.z * 0.5f + z2 * 0.5f) - position.z) + (((1f - num2) * x + num2 * (position.x * 0.5f + x2 * 0.5f) - position.x) * ((1f - num2) * x + num2 * (position.x * 0.5f + x2 * 0.5f) - position.x) + ((1f - num2) * y + num2 * (position.y * 0.5f + y2 * 0.5f) - position.y) * ((1f - num2) * y + num2 * (position.y * 0.5f + y2 * 0.5f) - position.y))) > 1E-05f)
					{
						float num6 = ((1f - num2) * x + num2 * (position.x * 0.5f + x2 * 0.5f) - position.x) / (float)global::System.Math.Sqrt(((1f - num2) * z + num2 * (position.z * 0.5f + z2 * 0.5f) - position.z) * ((1f - num2) * z + num2 * (position.z * 0.5f + z2 * 0.5f) - position.z) + (((1f - num2) * x + num2 * (position.x * 0.5f + x2 * 0.5f) - position.x) * ((1f - num2) * x + num2 * (position.x * 0.5f + x2 * 0.5f) - position.x) + ((1f - num2) * y + num2 * (position.y * 0.5f + y2 * 0.5f) - position.y) * ((1f - num2) * y + num2 * (position.y * 0.5f + y2 * 0.5f) - position.y)));
						float num7 = ((1f - num2) * y + num2 * (position.y * 0.5f + y2 * 0.5f) - position.y) / (float)global::System.Math.Sqrt(((1f - num2) * z + num2 * (position.z * 0.5f + z2 * 0.5f) - position.z) * ((1f - num2) * z + num2 * (position.z * 0.5f + z2 * 0.5f) - position.z) + (((1f - num2) * x + num2 * (position.x * 0.5f + x2 * 0.5f) - position.x) * ((1f - num2) * x + num2 * (position.x * 0.5f + x2 * 0.5f) - position.x) + ((1f - num2) * y + num2 * (position.y * 0.5f + y2 * 0.5f) - position.y) * ((1f - num2) * y + num2 * (position.y * 0.5f + y2 * 0.5f) - position.y)));
						num8 = ((1f - num2) * z + num2 * (position.z * 0.5f + z2 * 0.5f) - position.z) / (float)global::System.Math.Sqrt(((1f - num2) * z + num2 * (position.z * 0.5f + z2 * 0.5f) - position.z) * ((1f - num2) * z + num2 * (position.z * 0.5f + z2 * 0.5f) - position.z) + (((1f - num2) * x + num2 * (position.x * 0.5f + x2 * 0.5f) - position.x) * ((1f - num2) * x + num2 * (position.x * 0.5f + x2 * 0.5f) - position.x) + ((1f - num2) * y + num2 * (position.y * 0.5f + y2 * 0.5f) - position.y) * ((1f - num2) * y + num2 * (position.y * 0.5f + y2 * 0.5f) - position.y)));
						num9 = num7;
						num10 = num6;
					}
					else
					{
						num10 = global::UnityEngine.Vector3.zero.x;
						num9 = global::UnityEngine.Vector3.zero.y;
						num8 = global::UnityEngine.Vector3.zero.z;
					}
					springBone.tailPos = new global::UnityEngine.Vector3
					{
						x = position.x + num10 * boneLength,
						y = position.y + num9 * boneLength,
						z = position.z + boneLength * num8
					};
					springBone.ApplyRotation(position);
					springBone2.transform.position = new global::UnityEngine.Vector3
					{
						x = position.x + num10 * boneLength,
						y = position.y + num9 * boneLength,
						z = position.z + boneLength * num8
					};
					array = bones;
					num4 = array.Length;
					if (num == num3 + 1)
					{
						break;
					}
					num5 = (uint)(num3 + 1);
					num3++;
				}
			}
			else
			{
				num4 = num;
			}
			if ((uint)(num + -1) >= (uint)num4)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			SpringBone springBone3 = array[(nint)(((num & 0x1FFFFFFFFFFFFFFFL) + 2305843009213693951L) & 0x1FFFFFFFFFFFFFFFL)];
			springBone3.ApplyRotation(springBone3.transform.position);
		}
	}
}
