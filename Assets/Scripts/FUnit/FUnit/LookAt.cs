using System;
using UnityEngine;

namespace FUnit
{
	public class LookAt : global::UnityEngine.MonoBehaviour
	{
		public enum LookAxis
		{
			X,
			Y,
			Z
		}

		public LookAxis lookAxis = LookAxis.Z;

		public global::UnityEngine.Transform target;

		public global::UnityEngine.Vector3 targetOffset;

		public global::UnityEngine.Transform upTarget;

		[global::UnityEngine.ContextMenu("Apply Now")]
		public void Apply()
		{
			Update();
		}

		private void Update()
		{
			if (target == null)
			{
				return;
			}
			global::UnityEngine.Vector3 worldPosition = target.TransformPoint(targetOffset);
			if (upTarget != null)
			{
				global::UnityEngine.Vector3 position = upTarget.position;
				global::UnityEngine.Vector3 position2 = transform.position;
				float z;
				float y;
				float x;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1E-05f)
				{
					float num = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					float num2 = (position.y - position2.y) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					z = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					y = num2;
					x = num;
				}
				else
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				transform.LookAt(worldPosition, new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				});
			}
			else
			{
				transform.LookAt(worldPosition);
			}
			if (lookAxis == LookAxis.Y)
			{
				transform.Rotate(90f, 0f, 0f, global::UnityEngine.Space.Self);
			}
		}

		private void OnDrawGizmos()
		{
			if (!(target == null))
			{
				global::UnityEngine.Vector3 position = transform.position;
				GizmoUtil.DrawArrow(position, target.TransformPoint(targetOffset), new global::UnityEngine.Color
				{
					b = 1f,
					a = 1f
				});
				if (upTarget != null)
				{
					GizmoUtil.DrawArrow(position, upTarget.position, new global::UnityEngine.Color
					{
						g = 1f,
						a = 1f
					});
				}
			}
		}
	}
}
