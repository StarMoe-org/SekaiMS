using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	public class HeadLookController : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public struct HeadLookBone
		{
			public global::UnityEngine.Transform transform;

			public float rotationLimit;

			public float weight;
		}

		public HeadLookBone[] lookBones;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform lookTarget;

		private global::UnityEngine.Transform cachedTransform;

		private global::UnityEngine.Vector3 lookTargetPosition;

		private bool hasLookTarget;

		public global::UnityEngine.Transform LookTarget
		{
			get
			{
				return lookTarget;
			}
			set
			{
				lookTarget = value;
				hasLookTarget = lookTarget != null;
			}
		}

		private void Awake()
		{
			cachedTransform = transform;
		}

		private void Start()
		{
			OnValidate();
		}

		private void OnValidate()
		{
			hasLookTarget = lookTarget != null;
		}

		private void LateUpdate()
		{
			lookTargetPosition = UpdateTargetPosition();
			global::UnityEngine.Vector3 vector = GetTargetForwardDirection();
			global::UnityEngine.Vector3 right = transform.right;
			float num = global::ReSekai.Decompiler.NativeImports.acosf(vector.z * right.z + (vector.x * right.x + vector.y * right.y));
			HeadLookBone[] array = lookBones;
			if (array.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				float rotationLimit = array[(nint)num2].rotationLimit;
				float weight = array[(nint)num2].weight;
				array[(nint)num2].transform.localRotation = global::UnityEngine.Quaternion.Euler(0f, (!(num * 57.29578f * weight >= 0f)) ? (-((!(global::System.Math.Abs(num * 57.29578f * weight) < rotationLimit)) ? rotationLimit : global::System.Math.Abs(num * 57.29578f * weight))) : ((!(global::System.Math.Abs(num * 57.29578f * weight) < rotationLimit)) ? rotationLimit : global::System.Math.Abs(num * 57.29578f * weight)), 0f);
				if (num3 + 1 >= array.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
			global::UnityEngine.Vector3 GetTargetForwardDirection()
			{
				float x = lookTargetPosition.x;
				float y = lookTargetPosition.y;
				float z = lookTargetPosition.z;
				global::UnityEngine.Vector3 position = transform.position;
				float z2;
				float y2;
				float x2;
				if ((float)global::System.Math.Sqrt((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y))) > 1E-05f)
				{
					float num4 = (x - position.x) / (float)global::System.Math.Sqrt((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y)));
					float num5 = (y - position.y) / (float)global::System.Math.Sqrt((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y)));
					z2 = (z - position.z) / (float)global::System.Math.Sqrt((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y)));
					y2 = num5;
					x2 = num4;
				}
				else
				{
					x2 = global::UnityEngine.Vector3.zero.x;
					y2 = global::UnityEngine.Vector3.zero.y;
					z2 = global::UnityEngine.Vector3.zero.z;
				}
				return new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z2
				};
			}
			global::UnityEngine.Vector3 UpdateTargetPosition()
			{
				if (hasLookTarget)
				{
					return lookTarget.position;
				}
				global::UnityEngine.Vector3 position = cachedTransform.position;
				global::UnityEngine.Vector3 forward = cachedTransform.forward;
				return new global::UnityEngine.Vector3
				{
					x = position.x + forward.x,
					y = position.y + forward.y,
					z = position.z + forward.z
				};
			}
		}
	}
}
