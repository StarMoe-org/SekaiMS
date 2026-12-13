using System;
using UnityEngine;

namespace FUnit
{
	public class UpperArmTwistBones : global::UnityEngine.MonoBehaviour
	{
		public enum Axis
		{
			X,
			Y,
			Z
		}

		[global::System.SerializableAttribute]
		public struct TwistBones
		{
			public global::UnityEngine.Transform upperArmBone;

			public global::UnityEngine.Transform forearmBone;

			public global::UnityEngine.Transform[] twistBones;

			public Axis upAxis;
		}

		private enum ArmSide
		{
			Left,
			Right
		}

		public TwistBones leftArmTwistBones;

		public TwistBones rightArmTwistBones;

		private static void OrientTwistBones(TwistBones armTwistBones, ArmSide armSide)
		{
			if (armTwistBones.upperArmBone == null || armTwistBones.forearmBone == null)
			{
				return;
			}
			global::UnityEngine.Vector3 position = armTwistBones.upperArmBone.position;
			global::UnityEngine.Vector3 position2 = armTwistBones.forearmBone.position;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y))) > 1E-05f)
			{
				float num = (position2.x - position.x) / (float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y)));
				float num2 = (position2.y - position.y) / (float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y)));
				num3 = (position2.z - position.z) / (float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num5 = global::UnityEngine.Vector3.zero.x;
				num4 = global::UnityEngine.Vector3.zero.y;
				num3 = global::UnityEngine.Vector3.zero.z;
			}
			if (armTwistBones.twistBones.Length < 1)
			{
				return;
			}
			long num6 = 0L;
			int num7 = 0;
			while (true)
			{
				global::UnityEngine.Transform transform = armTwistBones.twistBones[(nint)num6];
				global::UnityEngine.Vector3 position3 = transform.position;
				global::UnityEngine.Vector3 position4 = armTwistBones.upperArmBone.position;
				transform.rotation = global::UnityEngine.Quaternion.LookRotation(upwards: armTwistBones.upperArmBone.forward, forward: new global::UnityEngine.Vector3
				{
					x = num5,
					y = num4,
					z = num3
				});
				float xAngle;
				float yAngle;
				if (armTwistBones.upAxis != Axis.Y)
				{
					if (armTwistBones.upAxis != Axis.X)
					{
						goto IL_055f;
					}
					if (armSide == ArmSide.Left)
					{
						transform.Rotate(0f, 90f, 0f, global::UnityEngine.Space.Self);
						goto IL_0526;
					}
					transform.Rotate(0f, -90f, 0f, global::UnityEngine.Space.Self);
					xAngle = -90f;
					yAngle = 0f;
				}
				else
				{
					if (armSide != ArmSide.Left)
					{
						goto IL_0526;
					}
					transform.Rotate(90f, 0f, 0f, global::UnityEngine.Space.Self);
					xAngle = 0f;
					yAngle = 180f;
				}
				transform.Rotate(xAngle, yAngle, 0f, global::UnityEngine.Space.Self);
				IL_055f:
				transform.position = new global::UnityEngine.Vector3
				{
					x = position.x + num5 * (float)global::System.Math.Sqrt((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + (position3.y - position4.y) * (position3.y - position4.y))),
					y = position.y + num4 * (float)global::System.Math.Sqrt((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + (position3.y - position4.y) * (position3.y - position4.y))),
					z = position.z + num3 * (float)global::System.Math.Sqrt((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + (position3.y - position4.y) * (position3.y - position4.y)))
				};
				if (num7 + 1 >= armTwistBones.twistBones.Length)
				{
					break;
				}
				num6 = (uint)(num7 + 1);
				num7++;
				continue;
				IL_0526:
				xAngle = -90f;
				yAngle = 0f;
				transform.Rotate(xAngle, yAngle, 0f, global::UnityEngine.Space.Self);
				goto IL_055f;
			}
		}

		private void LateUpdate()
		{
			OrientTwistBones(leftArmTwistBones, ArmSide.Left);
			OrientTwistBones(rightArmTwistBones, ArmSide.Right);
		}

		private static void DrawAxes(global::UnityEngine.Transform sourceTransform, float axisScale)
		{
			if (sourceTransform == null)
			{
				return;
			}
			global::UnityEngine.Color[] array = new global::UnityEngine.Color[3];
			int num = array.Length;
			array[0] = new global::UnityEngine.Color
			{
				r = 1f,
				a = 1f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Color
			{
				g = 1f,
				a = 1f
			};
			array[2] = new global::UnityEngine.Color
			{
				b = 1f,
				a = 1f
			};
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[3] { sourceTransform.right, sourceTransform.up, sourceTransform.forward };
			global::UnityEngine.Vector3 position = sourceTransform.position;
			int num2 = array2.Length;
			if (num2 < 1)
			{
				return;
			}
			long num3 = 0L;
			while (true)
			{
				global::UnityEngine.Gizmos.color = array[(nint)num3];
				float x = array2[(nint)num3].x;
				float y = array2[(nint)num3].y;
				float z = array2[(nint)num3].z;
				global::UnityEngine.Gizmos.DrawLine(position, new global::UnityEngine.Vector3
				{
					x = position.x + x * axisScale,
					y = position.y + y * axisScale,
					z = position.z + z * axisScale
				});
				if ((uint)num2 == num3 + 1L)
				{
					break;
				}
				num3++;
			}
		}

		private static void DrawTwistBones(TwistBones twistBones, float axisScale)
		{
			float axisScale2 = axisScale;
			DrawAxes(twistBones.upperArmBone, axisScale);
			DrawAxes(twistBones.forearmBone, axisScale2);
			global::System.Array.ForEach(action: (global::UnityEngine.Transform bone) =>
			{
				DrawAxes(bone, axisScale2);
			}, array: twistBones.twistBones);
		}

		private void OnDrawGizmos()
		{
			DrawTwistBones(leftArmTwistBones, 0.1f);
			DrawTwistBones(rightArmTwistBones, 0.1f);
		}
	}
}
