using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	public static class MayaEulerAngles
	{
		public static global::UnityEngine.Vector3 UnityToMayaEuler(global::UnityEngine.Vector3 unityEuler)
		{
			return QuaternionToMayaEuler(global::UnityEngine.Quaternion.Euler(unityEuler.x, unityEuler.y, unityEuler.z));
		}

		public static global::UnityEngine.Vector3 QuaternionToMayaEuler(global::UnityEngine.Quaternion rotation, global::UnityEngine.Vector3 mayaJointOrient)
		{
			global::UnityEngine.Vector3 vector = QuaternionToMayaEuler(rotation);
			return new global::UnityEngine.Vector3
			{
				x = vector.x - mayaJointOrient.x,
				y = vector.y - mayaJointOrient.y,
				z = vector.z - mayaJointOrient.z
			};
		}

		public static global::UnityEngine.Vector3 QuaternionToMayaEuler(global::UnityEngine.Quaternion rotation)
		{
			global::UnityEngine.Vector3 vector = QuaternionToEulerXYZ(rotation);
			float num;
			if (!(vector.x > 360f))
			{
				num = vector.x;
			}
			else
			{
				float num2 = vector.x;
				while (num2 + -360f > 360f)
				{
					num2 += -360f;
				}
				num = num2 + -360f;
			}
			if (num <= -360f)
			{
				while (num + 360f <= -360f)
				{
					num += 360f;
				}
				num += 360f;
			}
			float num3;
			if (!(vector.y > 360f))
			{
				num3 = vector.y;
			}
			else
			{
				float num4 = vector.y;
				while (num4 + -360f > 360f)
				{
					num4 += -360f;
				}
				num3 = num4 + -360f;
			}
			if (num3 <= -360f)
			{
				while (num3 + 360f <= -360f)
				{
					num3 += 360f;
				}
				num3 += 360f;
			}
			float num5;
			if (!(vector.z > 360f))
			{
				num5 = vector.z;
			}
			else
			{
				float num6 = vector.z;
				while (num6 + -360f > 360f)
				{
					num6 += -360f;
				}
				num5 = num6 + -360f;
			}
			if (num5 <= -360f)
			{
				while (num5 + 360f <= -360f)
				{
					num5 += 360f;
				}
				num5 += 360f;
				return new global::UnityEngine.Vector3
				{
					x = num,
					y = -num3,
					z = -num5
				};
			}
			return new global::UnityEngine.Vector3
			{
				x = num,
				y = -num3,
				z = -num5
			};
			static global::UnityEngine.Vector3 QuaternionToEulerXYZ(global::UnityEngine.Quaternion q)
			{
				return ThreeAxisRotation(q.x * q.y + q.w * q.z + (q.x * q.y + q.w * q.z), q.w * q.w + q.x * q.x - q.y * q.y - q.z * q.z, (q.x * q.z - q.w * q.y) * -2f, q.y * q.z + q.w * q.x + (q.y * q.z + q.w * q.x), q.z * q.z + (q.w * q.w - q.x * q.x - q.y * q.y));
			}
			static global::UnityEngine.Vector3 ThreeAxisRotation(float r11, float r12, float r21, float r31, float r32)
			{
				float num7 = global::ReSekai.Decompiler.NativeImports.atan2f(r31, r32);
				float num8 = global::ReSekai.Decompiler.NativeImports.asinf(r21);
				float num9 = global::ReSekai.Decompiler.NativeImports.atan2f(r11, r12);
				return new global::UnityEngine.Vector3
				{
					x = num7 * 57.29578f,
					y = num8 * 57.29578f,
					z = num9 * 57.29578f
				};
			}
		}

		public static global::UnityEngine.Quaternion MayaEulerToQuaternion(global::UnityEngine.Vector3 mayaEuler, global::UnityEngine.Vector3 mayaJointOrient)
		{
			return MayaEulerToQuaternion(new global::UnityEngine.Vector3
			{
				x = mayaEuler.x + mayaJointOrient.x,
				y = mayaEuler.y + mayaJointOrient.y,
				z = mayaEuler.z + mayaJointOrient.z
			});
		}

		public static global::UnityEngine.Quaternion MayaEulerToQuaternion(global::UnityEngine.Vector3 mayaEulerAngles)
		{
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
			{
				z = mayaEulerAngles.z * (-(float)3.141592653589793 / 180f)
			} * 57.29578f);
			global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
			{
				y = mayaEulerAngles.y * (-(float)3.141592653589793 / 180f)
			} * 57.29578f);
			global::UnityEngine.Quaternion quaternion3 = global::UnityEngine.Quaternion.Euler(mayaEulerAngles.x, 0f, 0f);
			return new global::UnityEngine.Quaternion
			{
				x = quaternion3.z * (quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z) + (quaternion3.x * (quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z) + quaternion3.w * (quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y)) - quaternion3.y * (quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x),
				y = quaternion3.x * (quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x) + (quaternion3.y * (quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z) + quaternion3.w * (quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z)) - quaternion3.z * (quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y),
				z = quaternion3.y * (quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y) + (quaternion3.z * (quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z) + quaternion3.w * (quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x)) - quaternion3.x * (quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z),
				w = quaternion3.w * (quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z) - quaternion3.x * (quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y) - quaternion3.y * (quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z) - quaternion3.z * (quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x)
			};
		}
	}
}
