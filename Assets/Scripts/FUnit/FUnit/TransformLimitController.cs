using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class TransformLimitController : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class TransformLimits : IFUnitConstraint
		{
			public bool isEnabled = true;

			public global::UnityEngine.Transform target;

			public bool enableRotXMin;

			public bool enableRotYMin;

			public bool enableRotZMin;

			public global::UnityEngine.Vector3 rotMin;

			public bool enableRotXMax;

			public bool enableRotYMax;

			public bool enableRotZMax;

			public global::UnityEngine.Vector3 rotMax;

			public bool Enabled
			{
				get
				{
					return isEnabled;
				}
				set
				{
					isEnabled = value;
				}
			}

			public global::System.Collections.Generic.IList<global::UnityEngine.Transform> FindDependencies()
			{
				return new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			}

			public global::UnityEngine.Transform GetConstrainedObject()
			{
				return target;
			}

			public bool IsValid()
			{
				return target != null;
			}

			public global::System.Collections.Generic.IList<global::UnityEngine.Transform> GetTargets()
			{
				return global::System.Array.Empty<global::UnityEngine.Transform>();
			}

			public void Initialize()
			{
			}

			public void Apply()
			{
				global::UnityEngine.Vector3 vector = MayaEulerAngles.QuaternionToMayaEuler(target.localRotation);
				float num;
				if (!enableRotXMin)
				{
					num = vector.x;
				}
				else
				{
					float x = rotMin.x;
					num = ((!(vector.x > x)) ? x : vector.x);
				}
				float num2;
				if (!enableRotYMin)
				{
					num2 = vector.y;
				}
				else
				{
					float y = rotMin.y;
					num2 = ((!(vector.y > y)) ? y : vector.y);
				}
				float num3;
				if (!enableRotZMin)
				{
					num3 = vector.z;
				}
				else
				{
					float z = rotMin.z;
					num3 = ((!(vector.z > z)) ? z : vector.z);
				}
				if (enableRotXMax)
				{
					float x2 = rotMax.x;
					num = ((!(num < x2)) ? x2 : num);
				}
				if (enableRotYMax)
				{
					float y2 = rotMax.y;
					num2 = ((!(num2 < y2)) ? y2 : num2);
				}
				if (enableRotZMax)
				{
					float z2 = rotMax.z;
					num3 = ((!(num3 < z2)) ? z2 : num3);
				}
				target.localRotation = MayaEulerAngles.MayaEulerToQuaternion(new global::UnityEngine.Vector3
				{
					x = num,
					y = num2,
					z = num3
				});
			}
		}

		public TransformLimits[] limits;

		public void Apply()
		{
			TransformLimits[] array = limits;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].Apply();
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void Start()
		{
		}
	}
}
