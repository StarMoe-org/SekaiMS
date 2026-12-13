using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	public class WristTwistController : ConstraintBase
	{
		public global::UnityEngine.Transform handBone;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float weight = 1f;

		private global::UnityEngine.Vector3 initialPosition;

		private global::UnityEngine.Quaternion initialRotation;

		private global::UnityEngine.Quaternion initialHandRotation;

		private global::UnityEngine.Quaternion inverseInitialHandRotation;

		public override void UpdateConstraint()
		{
			if (!(handBone == null))
			{
				global::UnityEngine.Transform transform = base.transform;
				global::UnityEngine.Quaternion localRotation = transform.localRotation;
				transform.localRotation = initialRotation;
				global::UnityEngine.Transform transform2 = handBone;
				float x = inverseInitialHandRotation.x;
				float y = inverseInitialHandRotation.y;
				float z = inverseInitialHandRotation.z;
				float w = inverseInitialHandRotation.w;
				global::UnityEngine.Quaternion localRotation2 = transform2.localRotation;
				global::UnityEngine.Vector3 vector = new global::UnityEngine.Quaternion
				{
					x = y * localRotation2.z + (w * localRotation2.x + x * localRotation2.w) - z * localRotation2.y,
					y = z * localRotation2.x + (w * localRotation2.y + y * localRotation2.w) - x * localRotation2.z,
					z = x * localRotation2.y + (w * localRotation2.z + z * localRotation2.w) - y * localRotation2.x,
					w = w * localRotation2.w - x * localRotation2.x - y * localRotation2.y - z * localRotation2.z
				} * new global::UnityEngine.Vector3
				{
					z = 1f
				};
				float num = ((!((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) > 1E-05f)) ? global::UnityEngine.Vector3.zero.z : (vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y))));
				float value;
				if (!(num < -1f))
				{
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					value = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					value = -1f;
				}
				float num6 = global::ReSekai.Decompiler.NativeImports.acosf(value);
				transform.Rotate((!((new global::UnityEngine.Quaternion
				{
					x = y * localRotation2.z + (w * localRotation2.x + x * localRotation2.w) - z * localRotation2.y,
					y = z * localRotation2.x + (w * localRotation2.y + y * localRotation2.w) - x * localRotation2.z,
					z = x * localRotation2.y + (w * localRotation2.z + z * localRotation2.w) - y * localRotation2.x,
					w = w * localRotation2.w - x * localRotation2.x - y * localRotation2.y - z * localRotation2.z
				} * new global::UnityEngine.Vector3
				{
					y = 1f
				}).z < 0f)) ? (num6 * 57.29578f) : (-(num6 * 57.29578f)), 0f, 0f, global::UnityEngine.Space.Self);
				transform.localRotation = global::UnityEngine.Quaternion.Lerp(localRotation, transform.localRotation, weight);
				transform.localScale = global::UnityEngine.Vector3.one;
				transform.localPosition = initialPosition;
			}
		}

		private void Start()
		{
			if (!(handBone == null))
			{
				global::UnityEngine.Transform transform = base.transform;
				initialPosition = transform.localPosition;
				global::UnityEngine.Quaternion localRotation = transform.localRotation;
				global::UnityEngine.Transform transform2 = handBone;
				initialRotation = localRotation;
				inverseInitialHandRotation = global::UnityEngine.Quaternion.Inverse(initialHandRotation = transform2.localRotation);
			}
		}

		private void OnDrawGizmos()
		{
			if (!(handBone == null))
			{
				global::UnityEngine.Quaternion rotation = handBone.parent.rotation;
				global::UnityEngine.Transform transform = handBone;
				float x = initialHandRotation.x;
				float y = initialHandRotation.y;
				float z = initialHandRotation.z;
				float w = initialHandRotation.w;
				global::UnityEngine.Vector3 position = transform.position;
				global::UnityEngine.Vector3 right = global::UnityEngine.Vector3.right;
				global::UnityEngine.Vector3 vector = new global::UnityEngine.Quaternion
				{
					x = rotation.y * z + (rotation.w * x + rotation.x * w) - rotation.z * y,
					y = rotation.z * x + (rotation.w * y + rotation.y * w) - rotation.x * z,
					z = rotation.x * y + (rotation.w * z + rotation.z * w) - rotation.y * x,
					w = rotation.w * w - rotation.x * x - rotation.y * y - rotation.z * z
				} * right;
				GizmoUtil.DrawArrow(position, new global::UnityEngine.Vector3
				{
					x = position.x + vector.x,
					y = position.y + vector.y,
					z = position.z + vector.z
				}, new global::UnityEngine.Color
				{
					r = 1f,
					a = 1f
				});
				global::UnityEngine.Vector3 up = global::UnityEngine.Vector3.up;
				global::UnityEngine.Vector3 vector2 = new global::UnityEngine.Quaternion
				{
					x = rotation.y * z + (rotation.w * x + rotation.x * w) - rotation.z * y,
					y = rotation.z * x + (rotation.w * y + rotation.y * w) - rotation.x * z,
					z = rotation.x * y + (rotation.w * z + rotation.z * w) - rotation.y * x,
					w = rotation.w * w - rotation.x * x - rotation.y * y - rotation.z * z
				} * up;
				GizmoUtil.DrawArrow(position, new global::UnityEngine.Vector3
				{
					x = position.x + vector2.x,
					y = position.y + vector2.y,
					z = position.z + vector2.z
				}, new global::UnityEngine.Color
				{
					g = 1f,
					a = 1f
				});
				global::UnityEngine.Vector3 forward = global::UnityEngine.Vector3.forward;
				global::UnityEngine.Vector3 vector3 = new global::UnityEngine.Quaternion
				{
					x = rotation.y * z + (rotation.w * x + rotation.x * w) - rotation.z * y,
					y = rotation.z * x + (rotation.w * y + rotation.y * w) - rotation.x * z,
					z = rotation.x * y + (rotation.w * z + rotation.z * w) - rotation.y * x,
					w = rotation.w * w - rotation.x * x - rotation.y * y - rotation.z * z
				} * forward;
				GizmoUtil.DrawArrow(position, new global::UnityEngine.Vector3
				{
					x = position.x + vector3.x,
					y = position.y + vector3.y,
					z = position.z + vector3.z
				}, new global::UnityEngine.Color
				{
					b = 1f,
					a = 1f
				});
				GizmoUtil.DrawTransform(base.transform, 0.1f);
			}
		}
	}
}
