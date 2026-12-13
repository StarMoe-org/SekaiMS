using System;
using FUnit.GameObjectExtensions;
using UnityEngine;
using UnityEngine.Animations;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class ElbowConstraint
	{
		public global::UnityEngine.Transform arm;

		public global::UnityEngine.Transform forearm;

		public global::UnityEngine.Transform hand;

		public global::UnityEngine.Transform elbowBone;

		public bool flipAxes;

		public float angleThreshold = 1f;

		public static ElbowConstraint CreateFromBoneNames(global::UnityEngine.GameObject rootObject, string armName, string forearmName, string handName, string elbowBoneName, bool shouldFlipAxes)
		{
			global::UnityEngine.Transform transform = rootObject.FindChildByName(armName);
			global::UnityEngine.Transform transform2 = rootObject.FindChildByName(forearmName);
			global::UnityEngine.Transform transform3 = rootObject.FindChildByName(handName);
			global::UnityEngine.Transform transform4 = rootObject.FindChildByName(elbowBoneName);
			if (transform4 != null && transform4.TryGetComponent<global::UnityEngine.Animations.RotationConstraint>(out var component))
			{
				component.constraintActive = false;
				component.enabled = false;
			}
			ElbowConstraint elbowConstraint = new ElbowConstraint();
			elbowConstraint.arm = transform;
			elbowConstraint.forearm = transform2;
			elbowConstraint.hand = transform3;
			elbowConstraint.elbowBone = transform4;
			elbowConstraint.flipAxes = shouldFlipAxes;
			return elbowConstraint;
		}

		public void ApplyOld()
		{
			if (!(arm == null) && !(forearm == null) && !(hand == null) && !(elbowBone == null))
			{
				global::UnityEngine.Transform transform = arm;
				elbowBone.rotation = global::UnityEngine.Quaternion.Lerp(transform.rotation, forearm.rotation, 0.5f);
			}
		}

		public void Apply()
		{
			if (!(arm == null) && !(forearm == null) && !(hand == null) && !(elbowBone == null))
			{
				global::UnityEngine.Vector3 position = arm.position;
				global::UnityEngine.Vector3 position2 = forearm.position;
				global::UnityEngine.Vector3 position3 = hand.position;
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y))) > 1E-05f)
				{
					float num = (position2.z - position.z) / (float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y)));
					float num2 = (position2.x - position.x) / (float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y)));
					num3 = (position2.y - position.y) / (float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y)));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num4 = global::UnityEngine.Vector3.zero.x;
					num3 = global::UnityEngine.Vector3.zero.y;
					num5 = global::UnityEngine.Vector3.zero.z;
				}
				float num8;
				float num9;
				float num10;
				if ((float)global::System.Math.Sqrt((position3.z - position2.z) * (position3.z - position2.z) + ((position3.x - position2.x) * (position3.x - position2.x) + (position3.y - position2.y) * (position3.y - position2.y))) > 1E-05f)
				{
					float num6 = (position3.z - position2.z) / (float)global::System.Math.Sqrt((position3.z - position2.z) * (position3.z - position2.z) + ((position3.x - position2.x) * (position3.x - position2.x) + (position3.y - position2.y) * (position3.y - position2.y)));
					float num7 = (position3.x - position2.x) / (float)global::System.Math.Sqrt((position3.z - position2.z) * (position3.z - position2.z) + ((position3.x - position2.x) * (position3.x - position2.x) + (position3.y - position2.y) * (position3.y - position2.y)));
					num8 = (position3.y - position2.y) / (float)global::System.Math.Sqrt((position3.z - position2.z) * (position3.z - position2.z) + ((position3.x - position2.x) * (position3.x - position2.x) + (position3.y - position2.y) * (position3.y - position2.y)));
					num9 = num7;
					num10 = num6;
				}
				else
				{
					num9 = global::UnityEngine.Vector3.zero.x;
					num8 = global::UnityEngine.Vector3.zero.y;
					num10 = global::UnityEngine.Vector3.zero.z;
				}
				float num13;
				float num14;
				float num15;
				if ((float)global::System.Math.Sqrt((num10 - num5) * (num10 - num5) + ((num9 - num4) * (num9 - num4) + (num8 - num3) * (num8 - num3))) > 1E-05f)
				{
					float num11 = (num9 - num4) / (float)global::System.Math.Sqrt((num10 - num5) * (num10 - num5) + ((num9 - num4) * (num9 - num4) + (num8 - num3) * (num8 - num3)));
					float num12 = (num8 - num3) / (float)global::System.Math.Sqrt((num10 - num5) * (num10 - num5) + ((num9 - num4) * (num9 - num4) + (num8 - num3) * (num8 - num3)));
					num13 = (num10 - num5) / (float)global::System.Math.Sqrt((num10 - num5) * (num10 - num5) + ((num9 - num4) * (num9 - num4) + (num8 - num3) * (num8 - num3)));
					num14 = num12;
					num15 = num11;
				}
				else
				{
					num15 = global::UnityEngine.Vector3.zero.x;
					num14 = global::UnityEngine.Vector3.zero.y;
					num13 = global::UnityEngine.Vector3.zero.z;
				}
				float num16;
				float num17;
				float num18;
				if (!((num3 * num15 - num4 * num14) * (num3 * num15 - num4 * num14) + ((num5 * num14 - num3 * num13) * (num5 * num14 - num3 * num13) + (num4 * num13 - num5 * num15) * (num4 * num13 - num5 * num15)) <= 9.999999E-09f))
				{
					num16 = num3 * num15 - num4 * num14;
					num17 = num5 * num14 - num3 * num13;
					num18 = num4 * num13 - num5 * num15;
				}
				else
				{
					global::UnityEngine.Vector3 up = arm.up;
					global::UnityEngine.Vector3 up2 = hand.up;
					float num19 = up.z + up2.z;
					float num20 = up.x + up2.x;
					num18 = up.y + up2.y;
					num17 = num20;
					num16 = num19;
				}
				bool flag = flipAxes;
				float z;
				float y;
				float x;
				if ((float)global::System.Math.Sqrt((flag ? (-num16) : num16) * (flag ? (-num16) : num16) + ((flag ? (-num17) : num17) * (flag ? (-num17) : num17) + (flag ? (-num18) : num18) * (flag ? (-num18) : num18))) > 1E-05f)
				{
					float num21 = (flag ? (-num17) : num17) / (float)global::System.Math.Sqrt((flag ? (-num16) : num16) * (flag ? (-num16) : num16) + ((flag ? (-num17) : num17) * (flag ? (-num17) : num17) + (flag ? (-num18) : num18) * (flag ? (-num18) : num18)));
					float num22 = (flag ? (-num18) : num18) / (float)global::System.Math.Sqrt((flag ? (-num16) : num16) * (flag ? (-num16) : num16) + ((flag ? (-num17) : num17) * (flag ? (-num17) : num17) + (flag ? (-num18) : num18) * (flag ? (-num18) : num18)));
					z = (flag ? (-num16) : num16) / (float)global::System.Math.Sqrt((flag ? (-num16) : num16) * (flag ? (-num16) : num16) + ((flag ? (-num17) : num17) * (flag ? (-num17) : num17) + (flag ? (-num18) : num18) * (flag ? (-num18) : num18)));
					y = num22;
					x = num21;
				}
				else
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				elbowBone.rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = num15,
					y = num14,
					z = num13
				}, new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				});
			}
		}
	}
}
