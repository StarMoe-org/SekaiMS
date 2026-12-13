using System;
using UnityEngine;

namespace FUnit
{
	public class MatchVectorToObjects : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Transform object1;

		public global::UnityEngine.Transform object2;

		private global::UnityEngine.Vector3 originalPosition;

		private void Start()
		{
			originalPosition = transform.localPosition;
		}

		private void LateUpdate()
		{
			if (!(object1 == null) && !(object2 == null))
			{
				global::UnityEngine.Vector3 position = object2.position;
				global::UnityEngine.Vector3 position2 = object1.position;
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1E-05f)
				{
					float num = (position.y - position2.y) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					float num2 = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					num3 = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num4 = global::UnityEngine.Vector3.zero.x;
					num5 = global::UnityEngine.Vector3.zero.y;
					num3 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Vector3 right = base.transform.right;
				float num8;
				float num9;
				float num10;
				if ((float)global::System.Math.Sqrt((num5 * right.x - num4 * right.y) * (num5 * right.x - num4 * right.y) + ((num3 * right.y - num5 * right.z) * (num3 * right.y - num5 * right.z) + (num4 * right.z - num3 * right.x) * (num4 * right.z - num3 * right.x))) > 1E-05f)
				{
					float num6 = (num3 * right.y - num5 * right.z) / (float)global::System.Math.Sqrt((num5 * right.x - num4 * right.y) * (num5 * right.x - num4 * right.y) + ((num3 * right.y - num5 * right.z) * (num3 * right.y - num5 * right.z) + (num4 * right.z - num3 * right.x) * (num4 * right.z - num3 * right.x)));
					float num7 = (num4 * right.z - num3 * right.x) / (float)global::System.Math.Sqrt((num5 * right.x - num4 * right.y) * (num5 * right.x - num4 * right.y) + ((num3 * right.y - num5 * right.z) * (num3 * right.y - num5 * right.z) + (num4 * right.z - num3 * right.x) * (num4 * right.z - num3 * right.x)));
					num8 = (num5 * right.x - num4 * right.y) / (float)global::System.Math.Sqrt((num5 * right.x - num4 * right.y) * (num5 * right.x - num4 * right.y) + ((num3 * right.y - num5 * right.z) * (num3 * right.y - num5 * right.z) + (num4 * right.z - num3 * right.x) * (num4 * right.z - num3 * right.x)));
					num9 = num7;
					num10 = num6;
				}
				else
				{
					num10 = global::UnityEngine.Vector3.zero.x;
					num9 = global::UnityEngine.Vector3.zero.y;
					num8 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Transform transform = base.transform;
				global::UnityEngine.Vector3 position3 = transform.position;
				transform.LookAt(new global::UnityEngine.Vector3
				{
					x = num10 + position3.x,
					y = num9 + position3.y,
					z = num8 + position3.z
				}, new global::UnityEngine.Vector3
				{
					x = num4,
					y = num5,
					z = num3
				});
				transform.localPosition = originalPosition;
			}
		}
	}
}
