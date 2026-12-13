using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class SpringBone : global::UnityEngine.MonoBehaviour
	{
		public enum CollisionStatus
		{
			NoCollision,
			HeadIsEmbedded,
			TailCollision
		}

		private const float Tolerance = 1E-05f;

		private const float ToleranceSq = 1E-08f;

		[global::UnityEngine.TooltipAttribute("元の位置に戻ろうとする力")]
		public float strength = 100f;

		[global::UnityEngine.RangeAttribute(0f, 2f)]
		[global::UnityEngine.TooltipAttribute("揺れを抑える力")]
		public float damping = 0.5f;

		[global::UnityEngine.RangeAttribute(-100f, 100f)]
		[global::UnityEngine.TooltipAttribute("重力")]
		public float gravity;

		[global::UnityEngine.TooltipAttribute("先端の位置を指定するオブジェクト")]
		public global::UnityEngine.Transform tailMarker;

		[global::UnityEngine.TooltipAttribute("コリジョンに当たった時の跳ねる割合")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float bounce = 0.4f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("ルートボーンの移動ブースト係数")]
		public float rootPositionBoost;

		[global::UnityEngine.TooltipAttribute("ルートボーンの回転ブースト係数")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float rootRotationBoost;

		[global::UnityEngine.TooltipAttribute("角度制限の軸を決めるノード")]
		public global::UnityEngine.Transform pivotNode;

		[global::UnityEngine.TooltipAttribute("Y角度制限")]
		public AngleLimits yAngleLimits = new AngleLimits();

		[global::UnityEngine.TooltipAttribute("Z角度制限")]
		public AngleLimits zAngleLimits = new AngleLimits();

		[global::UnityEngine.RangeAttribute(0f, 0.5f)]
		[global::UnityEngine.TooltipAttribute("当たり判定の半径")]
		public float radius = 0.015f;

		[global::UnityEngine.TooltipAttribute("このボーンに有効な球体コライダー")]
		public SpringSphereCollider[] sphereColliders;

		[global::UnityEngine.TooltipAttribute("このボーンに有効なカプセルコライダー")]
		public SpringCapsuleCollider[] capsuleColliders;

		[global::UnityEngine.TooltipAttribute("このボーンに有効な板コライダー")]
		public SpringPanelCollider[] panelColliders;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("外部から吹く風の影響")]
		public float windInfluence = 1f;

		[global::System.NonSerializedAttribute]
		public global::UnityEngine.Vector3 tailPos;

		[global::System.NonSerializedAttribute]
		public global::UnityEngine.Vector3 prevTailPos;

		private SpringManager manager;

		private global::UnityEngine.Transform cachedTransform;

		private global::UnityEngine.Transform cachedParent;

		private global::UnityEngine.Quaternion initialLocalRotation;

		private global::UnityEngine.Quaternion preUpdateLocalRotation;

		private global::UnityEngine.Vector3 boneAxis;

		private float boneLength;

		private float dampingCoefficient;

		private global::UnityEngine.Transform[] tailNodes;

		private bool isInitialized;

		private bool hasColliders;

		public bool resetTarget { get; set; } = true;

		public global::UnityEngine.Vector3 BoneAxis => boneAxis;

		public global::UnityEngine.Quaternion InitialLocalRotation => initialLocalRotation;

		public float DampingCoefficient => dampingCoefficient;

		public float BoneLength => boneLength;

		public global::UnityEngine.Vector3 GetHeadPosition()
		{
			return cachedTransform.position;
		}

		public void ResetTailPosition()
		{
			global::UnityEngine.Quaternion rotation = cachedTransform.parent.rotation;
			global::UnityEngine.Transform transform = cachedTransform;
			float z = initialLocalRotation.z;
			float w = initialLocalRotation.w;
			float x = initialLocalRotation.x;
			float y = initialLocalRotation.y;
			global::UnityEngine.Vector3 position = transform.position;
			global::UnityEngine.Vector3 vector = boneAxis;
			global::UnityEngine.Vector3 vector2 = new global::UnityEngine.Quaternion
			{
				x = rotation.y * z + (rotation.w * x + rotation.x * w) - rotation.z * y,
				y = rotation.z * x + (rotation.w * y + rotation.y * w) - rotation.x * z,
				z = rotation.x * y + (rotation.w * z + rotation.z * w) - rotation.y * x,
				w = rotation.w * w - rotation.x * x - rotation.y * y - rotation.z * z
			} * vector;
			float num = boneLength;
			tailPos = new global::UnityEngine.Vector3
			{
				x = position.x + vector2.x * num,
				y = position.y + vector2.y * num,
				z = position.z + vector2.z * num
			};
			prevTailPos = tailPos;
		}

		public void InitializeBone(SpringManager newManager, bool forceReset = false)
		{
			if (!forceReset && isInitialized)
			{
				return;
			}
			manager = newManager;
			cachedTransform = base.transform;
			tailNodes = CollectTailNodes(cachedTransform, tailMarker);
			cachedParent = cachedTransform.parent;
			if (cachedParent == null)
			{
				global::UnityEngine.Debug.LogError("<b>" + name + "</b> : No Parent", gameObject);
				return;
			}
			if (pivotNode == null)
			{
				pivotNode = cachedParent;
			}
			global::UnityEngine.Vector3 position = ComputeTailPosition(cachedTransform, tailNodes);
			global::UnityEngine.Quaternion localRotation = cachedTransform.localRotation;
			global::UnityEngine.Transform transform = cachedTransform;
			initialLocalRotation = localRotation;
			global::UnityEngine.Vector3 vector = transform.InverseTransformPoint(position);
			float z;
			float y;
			float x;
			if ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) > 1E-05f)
			{
				float num = vector.x / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
				float num2 = vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
				z = vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
				y = num2;
				x = num;
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Transform transform2 = cachedTransform;
			boneAxis = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			global::UnityEngine.Vector3 position2 = transform2.position;
			tailPos = position;
			AngleLimits angleLimits = yAngleLimits;
			global::UnityEngine.Vector3 vector2 = tailPos;
			boneLength = (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
			prevTailPos = vector2;
			angleLimits.UpdateProperties();
			zAngleLimits.UpdateProperties();
			RemoveNullColliders();
			SpringSphereCollider[] array = sphereColliders;
			SpringCapsuleCollider[] array2 = capsuleColliders;
			SpringPanelCollider[] array3 = panelColliders;
			int num3 = array.Length;
			int num4 = array2.Length;
			int num5 = array3.Length;
			float num6 = strength;
			float num7 = boneLength;
			hasColliders = num4 + num3 + num5 > 0;
			float num8;
			if (!(num7 > 1E-05f))
			{
				num8 = ((!(num6 > 1E-05f)) ? 0f : ((float)global::System.Math.Sqrt(num6) + (float)global::System.Math.Sqrt(num6)));
			}
			else
			{
				float value = gravity;
				num8 = ((!(num6 > 1E-05f)) ? 0f : ((float)global::System.Math.Sqrt(num6) + (float)global::System.Math.Sqrt(num6))) + ((float)global::System.Math.Sqrt(global::System.Math.Abs(value) / num7) + (float)global::System.Math.Sqrt(global::System.Math.Abs(value) / num7));
			}
			float num9 = damping;
			isInitialized = true;
			dampingCoefficient = num8 * num9;
		}

		public void RemoveNullColliders()
		{
			global::UnityEngine.GameObject logContext = gameObject;
			sphereColliders = RemoveNullCollidersFromArray(sphereColliders, logContext);
			capsuleColliders = RemoveNullCollidersFromArray(capsuleColliders, logContext);
			panelColliders = RemoveNullCollidersFromArray(panelColliders, logContext);
		}

		private static T[] RemoveNullCollidersFromArray<T>(T[] colliders, UnityEngine.Object logContext) where T : class
		{
			T[] array;
			if (colliders != null)
			{
				int num = colliders.Length;
				int num5;
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					T val;
					while (true)
					{
						val = colliders[(nint)num2];
						if (num2 + 1L >= num)
						{
							break;
						}
						long num4 = num2 + 1L;
						num3 = ((val != null) ? (num3 + 1) : num3);
						num2 = num4;
					}
					num5 = ((val != null) ? (num3 + 1) : num3);
				}
				else
				{
					num5 = 0;
				}
				if (num5 == num)
				{
					array = colliders;
				}
				else
				{
					array = new T[num5];
					int num6 = colliders.Length;
					if (num6 >= 1)
					{
						long num7 = 0L;
						long num8 = 0L;
						uint num9 = (uint)num6;
						int num10 = 0;
						while (true)
						{
							T val2 = colliders[(nint)num7];
							if (val2 != null)
							{
								array[(nint)num8] = val2;
								num9 = (uint)colliders.Length;
								num8 = (uint)(num10 + 1);
								num10++;
							}
							if (num7 + 1L >= (int)num9)
							{
								break;
							}
							num7++;
						}
					}
				}
			}
			else
			{
				array = global::System.Array.Empty<T>();
			}
			return array;
		}

		public global::UnityEngine.Vector3 ComputeTailPosition()
		{
			return ComputeTailPosition(cachedTransform, tailNodes);
		}

		public void AddCollider(SpringSphereCollider newCollider)
		{
			sphereColliders = AddCollider(sphereColliders, newCollider);
		}

		public void AddCollider(SpringCapsuleCollider newCollider)
		{
			capsuleColliders = AddCollider(capsuleColliders, newCollider);
		}

		public void AddCollider(SpringPanelCollider newCollider)
		{
			panelColliders = AddCollider(panelColliders, newCollider);
		}

		public void RemoveAllColliders()
		{
			sphereColliders = global::System.Array.Empty<SpringSphereCollider>();
			capsuleColliders = global::System.Array.Empty<SpringCapsuleCollider>();
			panelColliders = global::System.Array.Empty<SpringPanelCollider>();
		}

		public void RecordPreUpdateOrientation()
		{
			preUpdateLocalRotation = cachedTransform.localRotation;
		}

		public void UpdateSpring(global::UnityEngine.Vector3 headPosition, float deltaTime, float velocityScale, global::UnityEngine.Vector3 gravityDirection, global::UnityEngine.Vector3 externalForce)
		{
			SpringManager springManager = manager;
			float x = springManager.RootPositionMovement.x;
			float y = springManager.RootPositionMovement.y;
			float z = springManager.RootPositionMovement.z;
			float num = rootPositionBoost;
			float y2 = tailPos.y;
			float z2 = tailPos.z;
			float x2 = prevTailPos.x;
			global::UnityEngine.Vector3 vector = prevTailPos;
			float y3 = prevTailPos.y;
			float z3 = prevTailPos.z;
			float x3 = tailPos.x;
			global::UnityEngine.Vector3 vector2 = springManager.RootRotationMovement * vector;
			float num2 = rootRotationBoost;
			global::UnityEngine.Transform transform = cachedParent;
			prevTailPos = new global::UnityEngine.Vector3
			{
				x = x3 - x * num + num2 * (vector2.x - x2),
				y = y2 - y * num + (vector2.y - y3) * num2,
				z = z2 - z * num + (vector2.z - z3) * num2
			};
			global::UnityEngine.Quaternion rotation = transform.rotation;
			float x4 = initialLocalRotation.x;
			float y4 = initialLocalRotation.y;
			float z4 = initialLocalRotation.z;
			float w = initialLocalRotation.w;
			global::UnityEngine.Vector3 vector3 = boneAxis;
			global::UnityEngine.Vector3 vector4 = new global::UnityEngine.Quaternion
			{
				x = rotation.y * z4 + (rotation.w * x4 + rotation.x * w) - rotation.z * y4,
				y = rotation.z * x4 + (rotation.w * y4 + rotation.y * w) - rotation.x * z4,
				z = rotation.x * y4 + (rotation.w * z4 + rotation.z * w) - rotation.y * x4,
				w = rotation.w * w - rotation.x * x4 - rotation.y * y4 - rotation.z * z4
			} * vector3;
			SpringManager springManager2 = manager;
			float num3 = boneLength;
			float num4 = strength;
			float num5 = (springManager2.enableStrengthMultiplier ? springManager2.strengthMultiplier : 1f);
			float num6 = dampingCoefficient;
			float num7 = (springManager2.enableDampingMultiplier ? springManager2.dampingMultiplier : 1f);
			float num8 = headPosition.z + vector4.z * num3 - (z2 - z * num + (vector2.z - z3) * num2);
			float num9 = headPosition.z + vector4.z * num3;
			float num10 = z2 - z * num + (vector2.z - z3) * num2 + (headPosition.z + vector4.z * num3 - (z2 - z * num + (vector2.z - z3) * num2)) * (deltaTime * deltaTime * (num4 * num5));
			float num11 = z2 - z * num + (vector2.z - z3) * num2 - z3;
			float num12 = velocityScale - num6 * num7 * deltaTime;
			float num13 = 0f;
			float num14 = num12;
			uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
			float num17 = num8 * (num9 - (num10 + num11 * ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : ((!(num14 > num13)) ? num13 : num14))))))));
			float num18 = headPosition.x + num3 * vector4.x - (x3 - x * num + num2 * (vector2.x - x2));
			float num19 = headPosition.x + num3 * vector4.x;
			float num20 = x3 - x * num + num2 * (vector2.x - x2) + (headPosition.x + num3 * vector4.x - (x3 - x * num + num2 * (vector2.x - x2))) * (deltaTime * deltaTime * (num4 * num5));
			float num21 = x3 - x * num + num2 * (vector2.x - x2) - x2;
			float num22 = velocityScale - num6 * num7 * deltaTime;
			float num23 = 0f;
			float num24 = num22;
			uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
			uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
			float num27 = num18 * (num19 - (num20 + num21 * ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num26)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num25)) : ((!(num24 > num23)) ? num23 : num24))))))));
			float num28 = headPosition.y + vector4.y * num3 - (y2 - y * num + (vector2.y - y3) * num2);
			float num29 = headPosition.y + vector4.y * num3;
			float num30 = y2 - y * num + (vector2.y - y3) * num2 + (headPosition.y + vector4.y * num3 - (y2 - y * num + (vector2.y - y3) * num2)) * (deltaTime * deltaTime * (num4 * num5));
			float num31 = y2 - y * num + (vector2.y - y3) * num2 - y3;
			float num32 = velocityScale - num6 * num7 * deltaTime;
			float num33 = 0f;
			float num34 = num32;
			uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
			uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
			float num113;
			float num114;
			float num115;
			if (num17 + (num27 + num28 * (num29 - (num30 + num31 * ((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 & num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num36)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num35)) : ((!(num34 > num33)) ? num33 : num34))))))))) < 0f)
			{
				float num37 = headPosition.z + vector4.z * num3;
				float num38 = z2 - z * num + (vector2.z - z3) * num2 + (headPosition.z + vector4.z * num3 - (z2 - z * num + (vector2.z - z3) * num2)) * (deltaTime * deltaTime * (num4 * num5));
				float num39 = z2 - z * num + (vector2.z - z3) * num2 - z3;
				float num40 = velocityScale - num6 * num7 * deltaTime;
				float num41 = 0f;
				float num42 = num40;
				uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
				uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
				float num45 = num37 - (num38 + num39 * ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 & num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num44)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num43)) : ((!(num42 > num41)) ? num41 : num42)))))));
				float num46 = headPosition.z + vector4.z * num3;
				float num47 = z2 - z * num + (vector2.z - z3) * num2 + (headPosition.z + vector4.z * num3 - (z2 - z * num + (vector2.z - z3) * num2)) * (deltaTime * deltaTime * (num4 * num5));
				float num48 = z2 - z * num + (vector2.z - z3) * num2 - z3;
				float num49 = velocityScale - num6 * num7 * deltaTime;
				float num50 = 0f;
				float num51 = num49;
				uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
				uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
				float num54 = num45 * (num46 - (num47 + num48 * ((num51 == num50) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 & num53)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num53)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num52)) : ((!(num51 > num50)) ? num50 : num51))))))));
				float num55 = headPosition.x + num3 * vector4.x;
				float num56 = x3 - x * num + num2 * (vector2.x - x2) + (headPosition.x + num3 * vector4.x - (x3 - x * num + num2 * (vector2.x - x2))) * (deltaTime * deltaTime * (num4 * num5));
				float num57 = x3 - x * num + num2 * (vector2.x - x2) - x2;
				float num58 = velocityScale - num6 * num7 * deltaTime;
				float num59 = 0f;
				float num60 = num58;
				uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
				uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
				float num63 = num55 - (num56 + num57 * ((num60 == num59) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 & num62)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num62)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num61)) : ((!(num60 > num59)) ? num59 : num60)))))));
				float num64 = headPosition.x + num3 * vector4.x;
				float num65 = x3 - x * num + num2 * (vector2.x - x2) + (headPosition.x + num3 * vector4.x - (x3 - x * num + num2 * (vector2.x - x2))) * (deltaTime * deltaTime * (num4 * num5));
				float num66 = x3 - x * num + num2 * (vector2.x - x2) - x2;
				float num67 = velocityScale - num6 * num7 * deltaTime;
				float num68 = 0f;
				float num69 = num67;
				uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
				uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
				float num72 = num63 * (num64 - (num65 + num66 * ((num69 == num68) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 & num71)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num71)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num70)) : ((!(num69 > num68)) ? num68 : num69))))))));
				float num73 = headPosition.y + vector4.y * num3;
				float num74 = y2 - y * num + (vector2.y - y3) * num2 + (headPosition.y + vector4.y * num3 - (y2 - y * num + (vector2.y - y3) * num2)) * (deltaTime * deltaTime * (num4 * num5));
				float num75 = y2 - y * num + (vector2.y - y3) * num2 - y3;
				float num76 = velocityScale - num6 * num7 * deltaTime;
				float num77 = 0f;
				float num78 = num76;
				uint num79 = (uint)global::System.BitConverter.SingleToInt32Bits(num78);
				uint num80 = (uint)global::System.BitConverter.SingleToInt32Bits(num77);
				float num81 = num73 - (num74 + num75 * ((num78 == num77) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 & num80)) : (((num79 & 0x7FFFFFFF) > 2139095040 && (num79 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : (((num80 & 0x7FFFFFFF) > 2139095040 && (num80 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040) ? (((num80 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num80)) : (((num80 & 0x7FFFFFFF) > 2139095040) ? (((num79 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num79)) : ((!(num78 > num77)) ? num77 : num78)))))));
				float num82 = headPosition.y + vector4.y * num3;
				float num83 = y2 - y * num + (vector2.y - y3) * num2 + (headPosition.y + vector4.y * num3 - (y2 - y * num + (vector2.y - y3) * num2)) * (deltaTime * deltaTime * (num4 * num5));
				float num84 = y2 - y * num + (vector2.y - y3) * num2 - y3;
				float num85 = velocityScale - num6 * num7 * deltaTime;
				float num86 = 0f;
				float num87 = num85;
				uint num88 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
				uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num86);
				if (!(num54 + (num72 + num81 * (num82 - (num83 + num84 * ((num87 == num86) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 & num89)) : (((num88 & 0x7FFFFFFF) > 2139095040 && (num88 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num88 & 0x7FFFFFFF) > 2139095040) ? (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num89)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? (((num88 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num88)) : ((!(num87 > num86)) ? num86 : num87))))))))) > (headPosition.z + vector4.z * num3 - (z2 - z * num + (vector2.z - z3) * num2)) * (headPosition.z + vector4.z * num3 - (z2 - z * num + (vector2.z - z3) * num2)) + ((headPosition.y + vector4.y * num3 - (y2 - y * num + (vector2.y - y3) * num2)) * (headPosition.y + vector4.y * num3 - (y2 - y * num + (vector2.y - y3) * num2)) + (((z2 - z * num + (vector2.z - z3) * num2 - z3) * (1f / deltaTime) * ((z2 - z * num + (vector2.z - z3) * num2 - z3) * (1f / deltaTime)) + (1f / deltaTime * (x3 - x * num + num2 * (vector2.x - x2) - x2) * (1f / deltaTime * (x3 - x * num + num2 * (vector2.x - x2) - x2)) + (y2 - y * num + (vector2.y - y3) * num2 - y3) * (1f / deltaTime) * ((y2 - y * num + (vector2.y - y3) * num2 - y3) * (1f / deltaTime)))) * ((!(num4 > 1E-05f)) ? 1f : (1f / num4)) + (headPosition.x + num3 * vector4.x - (x3 - x * num + num2 * (vector2.x - x2))) * (headPosition.x + num3 * vector4.x - (x3 - x * num + num2 * (vector2.x - x2)))))))
				{
					float num90 = z2 - z * num + (vector2.z - z3) * num2 + (headPosition.z + vector4.z * num3 - (z2 - z * num + (vector2.z - z3) * num2)) * (deltaTime * deltaTime * (num4 * num5));
					float num91 = z2 - z * num + (vector2.z - z3) * num2 - z3;
					float num92 = velocityScale - num6 * num7 * deltaTime;
					float num93 = 0f;
					float num94 = num92;
					uint num95 = (uint)global::System.BitConverter.SingleToInt32Bits(num94);
					uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(num93);
					float num97 = num90 + num91 * ((num94 == num93) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 & num96)) : (((num95 & 0x7FFFFFFF) > 2139095040 && (num95 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040) ? (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num96)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? (((num95 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num95)) : ((!(num94 > num93)) ? num93 : num94))))));
					float num98 = x3 - x * num + num2 * (vector2.x - x2) + (headPosition.x + num3 * vector4.x - (x3 - x * num + num2 * (vector2.x - x2))) * (deltaTime * deltaTime * (num4 * num5));
					float num99 = x3 - x * num + num2 * (vector2.x - x2) - x2;
					float num100 = velocityScale - num6 * num7 * deltaTime;
					float num101 = 0f;
					float num102 = num100;
					uint num103 = (uint)global::System.BitConverter.SingleToInt32Bits(num102);
					uint num104 = (uint)global::System.BitConverter.SingleToInt32Bits(num101);
					float num105 = num98 + num99 * ((num102 == num101) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 & num104)) : (((num103 & 0x7FFFFFFF) > 2139095040 && (num103 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num104 & 0x7FFFFFFF) > 2139095040 && (num104 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040) ? (((num104 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num104)) : (((num104 & 0x7FFFFFFF) > 2139095040) ? (((num103 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num103)) : ((!(num102 > num101)) ? num101 : num102))))));
					float num106 = y2 - y * num + (vector2.y - y3) * num2 + (headPosition.y + vector4.y * num3 - (y2 - y * num + (vector2.y - y3) * num2)) * (deltaTime * deltaTime * (num4 * num5));
					float num107 = y2 - y * num + (vector2.y - y3) * num2 - y3;
					float num108 = velocityScale - num6 * num7 * deltaTime;
					float num109 = 0f;
					float num110 = num108;
					uint num111 = (uint)global::System.BitConverter.SingleToInt32Bits(num110);
					uint num112 = (uint)global::System.BitConverter.SingleToInt32Bits(num109);
					num113 = num106 + num107 * ((num110 == num109) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 & num112)) : (((num111 & 0x7FFFFFFF) > 2139095040 && (num111 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040 && (num112 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num111 & 0x7FFFFFFF) > 2139095040) ? (((num112 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num112)) : (((num112 & 0x7FFFFFFF) > 2139095040) ? (((num111 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num111)) : ((!(num110 > num109)) ? num109 : num110))))));
					num114 = num105;
					num115 = num97;
				}
				else
				{
					float num116 = headPosition.z + vector4.z * num3;
					float num117 = headPosition.x + num3 * vector4.x;
					num113 = headPosition.y + vector4.y * num3;
					num114 = num117;
					num115 = num116;
				}
			}
			else
			{
				float num118 = z2 - z * num + (vector2.z - z3) * num2 + (headPosition.z + vector4.z * num3 - (z2 - z * num + (vector2.z - z3) * num2)) * (deltaTime * deltaTime * (num4 * num5));
				float num119 = z2 - z * num + (vector2.z - z3) * num2 - z3;
				float num120 = velocityScale - num6 * num7 * deltaTime;
				float num121 = 0f;
				float num122 = num120;
				uint num123 = (uint)global::System.BitConverter.SingleToInt32Bits(num122);
				uint num124 = (uint)global::System.BitConverter.SingleToInt32Bits(num121);
				float num125 = num118 + num119 * ((num122 == num121) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 & num124)) : (((num123 & 0x7FFFFFFF) > 2139095040 && (num123 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : (((num124 & 0x7FFFFFFF) > 2139095040 && (num124 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : (((num123 & 0x7FFFFFFF) > 2139095040) ? (((num124 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num124)) : (((num124 & 0x7FFFFFFF) > 2139095040) ? (((num123 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num123)) : ((!(num122 > num121)) ? num121 : num122))))));
				float num126 = x3 - x * num + num2 * (vector2.x - x2) + (headPosition.x + num3 * vector4.x - (x3 - x * num + num2 * (vector2.x - x2))) * (deltaTime * deltaTime * (num4 * num5));
				float num127 = x3 - x * num + num2 * (vector2.x - x2) - x2;
				float num128 = velocityScale - num6 * num7 * deltaTime;
				float num129 = 0f;
				float num130 = num128;
				uint num131 = (uint)global::System.BitConverter.SingleToInt32Bits(num130);
				uint num132 = (uint)global::System.BitConverter.SingleToInt32Bits(num129);
				float num133 = num126 + num127 * ((num130 == num129) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 & num132)) : (((num131 & 0x7FFFFFFF) > 2139095040 && (num131 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040 && (num132 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040) ? (((num132 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num132)) : (((num132 & 0x7FFFFFFF) > 2139095040) ? (((num131 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num131)) : ((!(num130 > num129)) ? num129 : num130))))));
				float num134 = y2 - y * num + (vector2.y - y3) * num2 + (headPosition.y + vector4.y * num3 - (y2 - y * num + (vector2.y - y3) * num2)) * (deltaTime * deltaTime * (num4 * num5));
				float num135 = y2 - y * num + (vector2.y - y3) * num2 - y3;
				float num136 = velocityScale - num6 * num7 * deltaTime;
				float num137 = 0f;
				float num138 = num136;
				uint num139 = (uint)global::System.BitConverter.SingleToInt32Bits(num138);
				uint num140 = (uint)global::System.BitConverter.SingleToInt32Bits(num137);
				num113 = num134 + num135 * ((num138 == num137) ? global::System.BitConverter.Int32BitsToSingle((int)(num139 & num140)) : (((num139 & 0x7FFFFFFF) > 2139095040 && (num139 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num139 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040 && (num140 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num139 & 0x7FFFFFFF) > 2139095040) ? (((num140 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num139 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num140)) : (((num140 & 0x7FFFFFFF) > 2139095040) ? (((num139 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num139)) : ((!(num138 > num137)) ? num137 : num138))))));
				num114 = num133;
				num115 = num125;
			}
			bool enableGravityMultiplier = springManager2.enableGravityMultiplier;
			float num141 = gravity;
			float num142 = ((!enableGravityMultiplier) ? 1f : springManager2.gravityMultiplier);
			float z5;
			float y5;
			float x5;
			if (!((num115 + deltaTime * deltaTime * (externalForce.z + gravityDirection.z * (num141 * num142)) - headPosition.z) * (num115 + deltaTime * deltaTime * (externalForce.z + gravityDirection.z * (num141 * num142)) - headPosition.z) + ((num114 + deltaTime * deltaTime * (externalForce.x + gravityDirection.x * (num141 * num142)) - headPosition.x) * (num114 + deltaTime * deltaTime * (externalForce.x + gravityDirection.x * (num141 * num142)) - headPosition.x) + (num113 + deltaTime * deltaTime * (externalForce.y + gravityDirection.y * (num141 * num142)) - headPosition.y) * (num113 + deltaTime * deltaTime * (externalForce.y + gravityDirection.y * (num141 * num142)) - headPosition.y)) > num3 * num3))
			{
				float num143 = num114 + deltaTime * deltaTime * (externalForce.x + gravityDirection.x * (num141 * num142));
				float num144 = num113 + deltaTime * deltaTime * (externalForce.y + gravityDirection.y * (num141 * num142));
				z5 = num115 + deltaTime * deltaTime * (externalForce.z + gravityDirection.z * (num141 * num142));
				y5 = num144;
				x5 = num143;
			}
			else
			{
				float num145 = headPosition.x + (num114 + deltaTime * deltaTime * (externalForce.x + gravityDirection.x * (num141 * num142)) - headPosition.x) * (num3 / (float)global::System.Math.Sqrt((num115 + deltaTime * deltaTime * (externalForce.z + gravityDirection.z * (num141 * num142)) - headPosition.z) * (num115 + deltaTime * deltaTime * (externalForce.z + gravityDirection.z * (num141 * num142)) - headPosition.z) + ((num114 + deltaTime * deltaTime * (externalForce.x + gravityDirection.x * (num141 * num142)) - headPosition.x) * (num114 + deltaTime * deltaTime * (externalForce.x + gravityDirection.x * (num141 * num142)) - headPosition.x) + (num113 + deltaTime * deltaTime * (externalForce.y + gravityDirection.y * (num141 * num142)) - headPosition.y) * (num113 + deltaTime * deltaTime * (externalForce.y + gravityDirection.y * (num141 * num142)) - headPosition.y))));
				float num146 = headPosition.y + (num113 + deltaTime * deltaTime * (externalForce.y + gravityDirection.y * (num141 * num142)) - headPosition.y) * (num3 / (float)global::System.Math.Sqrt((num115 + deltaTime * deltaTime * (externalForce.z + gravityDirection.z * (num141 * num142)) - headPosition.z) * (num115 + deltaTime * deltaTime * (externalForce.z + gravityDirection.z * (num141 * num142)) - headPosition.z) + ((num114 + deltaTime * deltaTime * (externalForce.x + gravityDirection.x * (num141 * num142)) - headPosition.x) * (num114 + deltaTime * deltaTime * (externalForce.x + gravityDirection.x * (num141 * num142)) - headPosition.x) + (num113 + deltaTime * deltaTime * (externalForce.y + gravityDirection.y * (num141 * num142)) - headPosition.y) * (num113 + deltaTime * deltaTime * (externalForce.y + gravityDirection.y * (num141 * num142)) - headPosition.y))));
				z5 = headPosition.z + (num115 + deltaTime * deltaTime * (externalForce.z + gravityDirection.z * (num141 * num142)) - headPosition.z) * (num3 / (float)global::System.Math.Sqrt((num115 + deltaTime * deltaTime * (externalForce.z + gravityDirection.z * (num141 * num142)) - headPosition.z) * (num115 + deltaTime * deltaTime * (externalForce.z + gravityDirection.z * (num141 * num142)) - headPosition.z) + ((num114 + deltaTime * deltaTime * (externalForce.x + gravityDirection.x * (num141 * num142)) - headPosition.x) * (num114 + deltaTime * deltaTime * (externalForce.x + gravityDirection.x * (num141 * num142)) - headPosition.x) + (num113 + deltaTime * deltaTime * (externalForce.y + gravityDirection.y * (num141 * num142)) - headPosition.y) * (num113 + deltaTime * deltaTime * (externalForce.y + gravityDirection.y * (num141 * num142)) - headPosition.y))));
				y5 = num146;
				x5 = num145;
			}
			tailPos = new global::UnityEngine.Vector3
			{
				x = x5,
				y = y5,
				z = z5
			};
		}

		public void SatisfyConstraints(global::UnityEngine.Vector3 headPosition)
		{
			bool flag = SpringBoneSceneColliders.TryGetInstance(out var outInstance);
			if (hasColliders | flag)
			{
				RespondToCollisions(headPosition, flag, outInstance);
			}
			if (yAngleLimits.active || zAngleLimits.active)
			{
				(tailPos, prevTailPos) = ApplyAngleLimits(this, headPosition, tailPos, prevTailPos);
			}
			float x = tailPos.x;
			float y = tailPos.y;
			float z = tailPos.z;
			if ((x - headPosition.x) * (x - headPosition.x) + (y - headPosition.y) * (y - headPosition.y) + (z - headPosition.z) * (z - headPosition.z) > 1E-08f)
			{
				float num = boneLength;
				float x2 = prevTailPos.x;
				float y2 = prevTailPos.y;
				float z2 = prevTailPos.z;
				tailPos.x = headPosition.x + (x - headPosition.x) * (num / (float)global::System.Math.Sqrt((x - headPosition.x) * (x - headPosition.x) + (y - headPosition.y) * (y - headPosition.y) + (z - headPosition.z) * (z - headPosition.z)));
				tailPos.y = headPosition.y + (y - headPosition.y) * (num / (float)global::System.Math.Sqrt((x - headPosition.x) * (x - headPosition.x) + (y - headPosition.y) * (y - headPosition.y) + (z - headPosition.z) * (z - headPosition.z)));
				prevTailPos = new global::UnityEngine.Vector3
				{
					x = x2 + (headPosition.x + (x - headPosition.x) * (num / (float)global::System.Math.Sqrt((x - headPosition.x) * (x - headPosition.x) + (y - headPosition.y) * (y - headPosition.y) + (z - headPosition.z) * (z - headPosition.z))) - x),
					y = y2 + (headPosition.y + (y - headPosition.y) * (num / (float)global::System.Math.Sqrt((x - headPosition.x) * (x - headPosition.x) + (y - headPosition.y) * (y - headPosition.y) + (z - headPosition.z) * (z - headPosition.z))) - y),
					z = z2 + (headPosition.z + (z - headPosition.z) * (num / (float)global::System.Math.Sqrt((x - headPosition.x) * (x - headPosition.x) + (y - headPosition.y) * (y - headPosition.y) + (z - headPosition.z) * (z - headPosition.z))) - z)
				};
				tailPos.z = headPosition.z + (z - headPosition.z) * (num / (float)global::System.Math.Sqrt((x - headPosition.x) * (x - headPosition.x) + (y - headPosition.y) * (y - headPosition.y) + (z - headPosition.z) * (z - headPosition.z)));
			}
			else
			{
				global::UnityEngine.Quaternion rotation = cachedParent.rotation;
				float x3 = initialLocalRotation.x;
				float y3 = initialLocalRotation.y;
				float z3 = initialLocalRotation.z;
				float w = initialLocalRotation.w;
				global::UnityEngine.Vector3 vector = boneAxis;
				global::UnityEngine.Vector3 vector2 = new global::UnityEngine.Quaternion
				{
					x = rotation.y * z3 + (rotation.w * x3 + rotation.x * w) - rotation.z * y3,
					y = rotation.z * x3 + (rotation.w * y3 + rotation.y * w) - rotation.x * z3,
					z = rotation.x * y3 + (rotation.w * z3 + rotation.z * w) - rotation.y * x3,
					w = rotation.w * w - rotation.x * x3 - rotation.y * y3 - rotation.z * z3
				} * vector;
				float num2 = boneLength;
				tailPos.z = headPosition.z + vector2.z * num2;
				float z4 = tailPos.z;
				prevTailPos.z = z4;
				tailPos.x = headPosition.x + vector2.x * num2;
				tailPos.y = headPosition.y + vector2.y * num2;
				float x4 = tailPos.x;
				float y4 = tailPos.y;
				prevTailPos.x = x4;
				prevTailPos.y = y4;
			}
		}

		private void RespondToCollisions(global::UnityEngine.Vector3 headPosition, bool areThereSceneColliders, SpringBoneSceneColliders sceneColliders)
		{
			float x = tailPos.x;
			float y = tailPos.y;
			global::UnityEngine.Transform transform = cachedTransform;
			if (transform is null)
			{
				throw new global::System.NullReferenceException();
			}
			float x2 = radius;
			float x3 = prevTailPos.x;
			float y2 = prevTailPos.y;
			float z = tailPos.z;
			float z2 = prevTailPos.z;
			global::UnityEngine.Vector3 vector = transform.TransformDirection(new global::UnityEngine.Vector3
			{
				x = x2
			});
			global::UnityEngine.Vector3 hitNormal = new global::UnityEngine.Vector3
			{
				z = 1f
			};
			SpringCapsuleCollider[] array = capsuleColliders;
			bool flag;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				flag = false;
				while (true)
				{
					SpringCapsuleCollider springCapsuleCollider = array[(nint)num];
					if (springCapsuleCollider.cachedIsEnabled)
					{
						float z3 = tailPos.z;
						float z4 = springCapsuleCollider.boundMax.z;
						if (!(z3 - (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) > z4))
						{
							float y3 = tailPos.y;
							float y4 = springCapsuleCollider.boundMax.y;
							if (!(y3 - (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) > y4))
							{
								float x4 = tailPos.x;
								float x5 = springCapsuleCollider.boundMax.x;
								if (!(x4 - (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) > x5))
								{
									float x6 = springCapsuleCollider.boundMin.x;
									if (!((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) + x4 < x6))
									{
										float y5 = springCapsuleCollider.boundMin.y;
										if (!((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) + y3 < y5))
										{
											float z5 = springCapsuleCollider.boundMin.z;
											if (!((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) + z3 < z5))
											{
												CollisionStatus collisionStatus = springCapsuleCollider.CheckForCollisionAndReact(headPosition, boneLength, ref tailPos, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), ref hitNormal);
												flag = flag || collisionStatus != CollisionStatus.NoCollision;
											}
										}
									}
								}
							}
						}
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				flag = false;
			}
			SpringSphereCollider[] array2 = sphereColliders;
			if (array2.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					SpringSphereCollider springSphereCollider = array2[(nint)num3];
					if (springSphereCollider.cachedIsEnabled)
					{
						CollisionStatus collisionStatus2 = springSphereCollider.CheckForCollisionAndReact(headPosition, boneLength, ref tailPos, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), ref hitNormal);
						flag = flag || collisionStatus2 != CollisionStatus.NoCollision;
					}
					if (num4 + 1 >= array2.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			SpringPanelCollider[] array3 = panelColliders;
			if (array3.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					SpringPanelCollider springPanelCollider = array3[(nint)num5];
					if (springPanelCollider.cachedIsEnabled)
					{
						CollisionStatus collisionStatus3 = springPanelCollider.CheckForCollisionAndReact(headPosition, boneLength, ref tailPos, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), ref hitNormal);
						flag = flag || collisionStatus3 != CollisionStatus.NoCollision;
					}
					if (num6 + 1 >= array3.Length)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
			}
			if (areThereSceneColliders)
			{
				foreach (SpringCollider collider in sceneColliders.Colliders)
				{
					bool cachedIsEnabled = collider.cachedIsEnabled;
					bool collideWithOtherCharacters = collider.collideWithOtherCharacters;
					if ((((collider.Manager == manager) ? 1 : 0) | (((collideWithOtherCharacters ? 1 : 0) ^ 1) | ((cachedIsEnabled ? 1 : 0) ^ 1))) == 0)
					{
						CollisionStatus collisionStatus4 = collider.CheckForCollisionAndReact(headPosition, boneLength, ref tailPos, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), ref hitNormal);
						flag = flag || collisionStatus4 != CollisionStatus.NoCollision;
					}
				}
			}
			if (flag)
			{
				float x7 = hitNormal.x;
				float y6 = hitNormal.y;
				float z6 = hitNormal.z;
				float num7 = bounce;
				float x8 = tailPos.x;
				float y7 = tailPos.y;
				float z7 = tailPos.z;
				prevTailPos = new global::UnityEngine.Vector3
				{
					x = x7 * ((x - x3) * x7 + (y - y2) * y6 + (z - z2) * z6) * num7 + (x8 - (x - x3 - x7 * ((x - x3) * x7 + (y - y2) * y6 + (z - z2) * z6))),
					y = y6 * ((x - x3) * x7 + (y - y2) * y6 + (z - z2) * z6) * num7 + (y7 - (y - y2 - y6 * ((x - x3) * x7 + (y - y2) * y6 + (z - z2) * z6))),
					z = num7 * (z6 * ((x - x3) * x7 + (y - y2) * y6 + (z - z2) * z6)) + (z7 - (z - z2 - z6 * ((x - x3) * x7 + (y - y2) * y6 + (z - z2) * z6)))
				};
			}
		}

		public void ApplyRotation(global::UnityEngine.Vector3 headPosition)
		{
			global::UnityEngine.Transform transform = cachedParent;
			float y = tailPos.y;
			float z = tailPos.z;
			float x = tailPos.x;
			global::UnityEngine.Quaternion rotation = transform.rotation;
			float x2 = initialLocalRotation.x;
			float y2 = initialLocalRotation.y;
			float z2 = initialLocalRotation.z;
			float w = initialLocalRotation.w;
			global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.Inverse(new global::UnityEngine.Quaternion
			{
				x = rotation.y * z2 + (rotation.w * x2 + rotation.x * w) - rotation.z * y2,
				y = rotation.z * x2 + (rotation.w * y2 + rotation.y * w) - rotation.x * z2,
				z = rotation.x * y2 + (rotation.w * z2 + rotation.z * w) - rotation.y * x2,
				w = rotation.w * w - rotation.x * x2 - rotation.y * y2 - rotation.z * z2
			}) * new global::UnityEngine.Vector3
			{
				x = x - headPosition.x,
				y = y - headPosition.y,
				z = z - headPosition.z
			};
			global::UnityEngine.Transform transform2;
			float w3;
			float z5;
			float y5;
			float x5;
			if (vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y) > 1E-08f)
			{
				float z3;
				float y3;
				float x3;
				if ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) > 1E-05f)
				{
					float num = vector.x / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					float num2 = vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					z3 = vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					y3 = num2;
					x3 = num;
				}
				else
				{
					x3 = global::UnityEngine.Vector3.zero.x;
					y3 = global::UnityEngine.Vector3.zero.y;
					z3 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.FromToRotation(boneAxis, new global::UnityEngine.Vector3
				{
					x = x3,
					y = y3,
					z = z3
				});
				transform2 = cachedTransform;
				float z4 = initialLocalRotation.z;
				float w2 = initialLocalRotation.w;
				float x4 = initialLocalRotation.x;
				float y4 = initialLocalRotation.y;
				float num3 = quaternion.z * y4 + (quaternion.w * x4 + quaternion.x * w2) - quaternion.y * z4;
				float num4 = quaternion.x * z4 + (quaternion.w * y4 + quaternion.y * w2) - quaternion.z * x4;
				float num5 = quaternion.y * x4 + (quaternion.w * z4 + quaternion.z * w2) - quaternion.x * y4;
				w3 = quaternion.w * w2 - quaternion.x * x4 - quaternion.y * y4 - quaternion.z * z4;
				z5 = num5;
				y5 = num4;
				x5 = num3;
			}
			else
			{
				transform2 = cachedTransform;
				z5 = initialLocalRotation.z;
				w3 = initialLocalRotation.w;
				x5 = initialLocalRotation.x;
				y5 = initialLocalRotation.y;
			}
			transform2.localRotation = new global::UnityEngine.Quaternion
			{
				x = x5,
				y = y5,
				z = z5,
				w = w3
			};
		}

		public void BlendPreUpdateOrientation(float blendRatio)
		{
			global::UnityEngine.Transform transform = cachedTransform;
			transform.localRotation = global::UnityEngine.Quaternion.Lerp(preUpdateLocalRotation, transform.localRotation, blendRatio);
		}

		private static (global::UnityEngine.Vector3, global::UnityEngine.Vector3) ApplyAngleLimits(SpringBone bone, global::UnityEngine.Vector3 headPosition, global::UnityEngine.Vector3 tailPosition, global::UnityEngine.Vector3 previousTailPosition)
		{
			AngleLimits angleLimits = bone.yAngleLimits;
			bool active = angleLimits.active;
			AngleLimits angleLimits2 = bone.zAngleLimits;
			int num = ((active ? angleLimits.bothLimitsAreZero : active) ? 1 : 0);
			bool active2 = angleLimits2.active;
			int num2 = ((active2 ? angleLimits2.bothLimitsAreZero : active2) ? 1 : 0);
			global::UnityEngine.Transform transform = bone.pivotNode;
			float z;
			float y;
			float x;
			float z2;
			float y2;
			float x2;
			float pivZ;
			float pivY;
			float pivX;
			bool flag;
			if ((num2 & num) != 0)
			{
				global::UnityEngine.Vector3 right = transform.right;
				float num5;
				float num6;
				float num7;
				if ((float)global::System.Math.Sqrt(right.z * right.z + (right.x * right.x + right.y * right.y)) > 1E-05f)
				{
					float num3 = right.x / (float)global::System.Math.Sqrt(right.z * right.z + (right.x * right.x + right.y * right.y));
					float num4 = right.y / (float)global::System.Math.Sqrt(right.z * right.z + (right.x * right.x + right.y * right.y));
					num5 = right.z / (float)global::System.Math.Sqrt(right.z * right.z + (right.x * right.x + right.y * right.y));
					num6 = num4;
					num7 = num3;
				}
				else
				{
					num7 = global::UnityEngine.Vector3.zero.x;
					num6 = global::UnityEngine.Vector3.zero.y;
					num5 = global::UnityEngine.Vector3.zero.z;
				}
				float num8 = bone.boneLength;
				float num9 = headPosition.x - num7 * num8;
				float num10 = headPosition.y - num6 * num8;
				float num11 = headPosition.z - num5 * num8;
				float num12 = headPosition.x - num7 * num8;
				float num13 = headPosition.y - num6 * num8;
				z = headPosition.z - num5 * num8;
				y = num13;
				x = num12;
				z2 = num11;
				y2 = num10;
				x2 = num9;
			}
			else
			{
				global::UnityEngine.Vector3 vector = transform.InverseTransformVector(tailPosition.x - headPosition.x, tailPosition.y - headPosition.y, tailPosition.z - headPosition.z);
				if (vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y) > 1E-08f)
				{
					float num14 = vector.x / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					float num15 = vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					pivZ = vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					pivY = num15;
					pivX = num14;
				}
				else
				{
					pivX = global::UnityEngine.Vector3.right.x;
					pivY = global::UnityEngine.Vector3.right.y;
					pivZ = global::UnityEngine.Vector3.right.z;
				}
				if (angleLimits.active)
				{
					flag = ConstrainVector(angleLimits.cosMin, angleLimits.cosMax, angleLimits.bothLimitsAreZero, ref pivX, ref pivY, ref pivZ);
					if (angleLimits2.active)
					{
						goto IL_06b3;
					}
					if (flag)
					{
						goto IL_077c;
					}
					float x3 = tailPosition.x;
					float y3 = tailPosition.y;
					float z3 = tailPosition.z;
					float x4 = previousTailPosition.x;
					float y4 = previousTailPosition.y;
					z = previousTailPosition.z;
					y = y4;
					x = x4;
					z2 = z3;
					y2 = y3;
					x2 = x3;
				}
				else
				{
					if (angleLimits2.active)
					{
						flag = false;
						goto IL_06b3;
					}
					float x5 = tailPosition.x;
					float y5 = tailPosition.y;
					float z4 = tailPosition.z;
					float x6 = previousTailPosition.x;
					float y6 = previousTailPosition.y;
					z = previousTailPosition.z;
					y = y6;
					x = x6;
					z2 = z4;
					y2 = y5;
					x2 = x5;
				}
			}
			goto IL_0e95;
			IL_077c:
			global::UnityEngine.Vector3 vector2 = bone.pivotNode.TransformVector(new global::UnityEngine.Vector3
			{
				x = pivX,
				y = pivY,
				z = pivZ
			});
			float num18;
			float num19;
			float num20;
			if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
			{
				float num16 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
				float num17 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
				num18 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
				num19 = num17;
				num20 = num16;
			}
			else
			{
				num20 = global::UnityEngine.Vector3.zero.x;
				num19 = global::UnityEngine.Vector3.zero.y;
				num18 = global::UnityEngine.Vector3.zero.z;
			}
			float num21 = bone.boneLength;
			float num22 = bone.bounce;
			float num23 = headPosition.x + num20 * num21;
			float num24 = headPosition.y + num19 * num21;
			float num25 = headPosition.z + num18 * num21;
			float num26 = headPosition.x + num20 * num21;
			float num27 = tailPosition.x - (headPosition.x + num20 * num21);
			float num32;
			if (!(num22 < 0f))
			{
				float num28 = 1f;
				float num29 = num22;
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				num32 = ((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 < num28)) ? num28 : num29))))));
			}
			else
			{
				num32 = 0f;
			}
			float num33 = num26 + num27 * num32;
			float num34 = headPosition.y + num19 * num21;
			float num35 = tailPosition.y - (headPosition.y + num19 * num21);
			float num40;
			if (!(num22 < 0f))
			{
				float num36 = 1f;
				float num37 = num22;
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
				uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				num40 = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 < num36)) ? num36 : num37))))));
			}
			else
			{
				num40 = 0f;
			}
			float num41 = num34 + num35 * num40;
			float num42 = headPosition.z + num18 * num21;
			float num43 = tailPosition.z - (headPosition.z + num18 * num21);
			float num48;
			if (!(num22 < 0f))
			{
				float num44 = 1f;
				float num45 = num22;
				uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
				uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
				num48 = ((num45 == num44) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | num47)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : ((!(num45 < num44)) ? num44 : num45))))));
			}
			else
			{
				num48 = 0f;
			}
			z = num42 + num43 * num48;
			y = num41;
			x = num33;
			z2 = num25;
			y2 = num24;
			x2 = num23;
			IL_0e95:
			(global::UnityEngine.Vector3, global::UnityEngine.Vector3) result = default;
			result = (new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			}, new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			});
			return result;
			IL_06b3:
			bool flag2 = ConstrainVector(angleLimits2.cosMin, angleLimits2.cosMax, angleLimits2.bothLimitsAreZero, ref pivX, ref pivZ, ref pivY);
			if (flag || flag2)
			{
				goto IL_077c;
			}
			float x7 = tailPosition.x;
			float y7 = tailPosition.y;
			float z5 = tailPosition.z;
			float x8 = previousTailPosition.x;
			float y8 = previousTailPosition.y;
			z = previousTailPosition.z;
			y = y8;
			x = x8;
			z2 = z5;
			y2 = y7;
			x2 = x7;
			goto IL_0e95;
		}

		private static bool ConstrainVector(float cosMin, float cosMax, bool bothLimitsAreZero, ref float pivX, ref float pivY, ref float pivZ)
		{
			float num = pivX;
			float num2 = pivY;
			if (!(num * num + num2 * num2 < 1E-08f) && !(-num / (float)global::System.Math.Sqrt(num * num + num2 * num2) >= ((!(num2 > 0f)) ? cosMax : cosMin)))
			{
				float num19;
				if (((!(num2 > 0f)) ? cosMax : cosMin) > 0.9999f)
				{
					float num3 = pivZ;
					pivX = ((num > 0f && bothLimitsAreZero) ? (-((!(1f - num3 * num3 > 1E-08f)) ? 0f : (-(float)global::System.Math.Sqrt(1f - num3 * num3)))) : ((!(1f - num3 * num3 > 1E-08f)) ? 0f : (-(float)global::System.Math.Sqrt(1f - num3 * num3))));
					pivY = 0f;
					float num4 = pivX;
					float num5 = pivZ;
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					float num6 = global::System.Math.Abs(1f - (num4 * num4 + 0f + num5 * num5));
					float num7 = global::System.Math.Abs(num4 * num4 + 0f + num5 * num5);
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					float num17;
					if (((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f > epsilon * 8f)
					{
						float num12 = global::System.Math.Abs(num4 * num4 + 0f + num5 * num5);
						float num13 = 1f;
						float num14 = num12;
						uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
						uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
						num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : ((!(num14 > num13)) ? num13 : num14)))))) * 1E-06f;
					}
					else
					{
						num17 = epsilon * 8f;
					}
					float num18 = ((!(num6 < num17)) ? (1f / (float)global::System.Math.Sqrt(num4 * num4 + 0f + num5 * num5)) : 1f);
					pivX = num18 * pivX;
					pivY = num18 * pivY;
					num19 = num18 * pivZ;
				}
				else
				{
					pivX = (float)global::System.Math.Sqrt(num * num + num2 * num2) * -((!(num2 > 0f)) ? cosMax : cosMin);
					pivY = (float)global::System.Math.Sqrt(num * num + num2 * num2) * -((!(-num2 / (float)global::System.Math.Sqrt(num * num + num2 * num2) < 0f)) ? ((float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))) : (-(float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))));
					float num20 = pivX;
					float num21 = pivZ;
					if ((float)global::System.Math.Sqrt(num * num + num2 * num2) * -((!(-num2 / (float)global::System.Math.Sqrt(num * num + num2 * num2) < 0f)) ? ((float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))) : (-(float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin)))) * ((float)global::System.Math.Sqrt(num * num + num2 * num2) * -((!(-num2 / (float)global::System.Math.Sqrt(num * num + num2 * num2) < 0f)) ? ((float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))) : (-(float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))))) + num20 * num20 + num21 * num21 > 1E-08f)
					{
						pivX = num20 * (1f / (float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(num * num + num2 * num2) * -((!(-num2 / (float)global::System.Math.Sqrt(num * num + num2 * num2) < 0f)) ? ((float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))) : (-(float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin)))) * ((float)global::System.Math.Sqrt(num * num + num2 * num2) * -((!(-num2 / (float)global::System.Math.Sqrt(num * num + num2 * num2) < 0f)) ? ((float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))) : (-(float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))))) + num20 * num20 + num21 * num21));
						float num22 = pivY;
						pivY = 1f / (float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(num * num + num2 * num2) * -((!(-num2 / (float)global::System.Math.Sqrt(num * num + num2 * num2) < 0f)) ? ((float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))) : (-(float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin)))) * ((float)global::System.Math.Sqrt(num * num + num2 * num2) * -((!(-num2 / (float)global::System.Math.Sqrt(num * num + num2 * num2) < 0f)) ? ((float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))) : (-(float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))))) + num20 * num20 + num21 * num21) * num22;
						float num23 = pivZ;
						num19 = 1f / (float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(num * num + num2 * num2) * -((!(-num2 / (float)global::System.Math.Sqrt(num * num + num2 * num2) < 0f)) ? ((float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))) : (-(float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin)))) * ((float)global::System.Math.Sqrt(num * num + num2 * num2) * -((!(-num2 / (float)global::System.Math.Sqrt(num * num + num2 * num2) < 0f)) ? ((float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))) : (-(float)global::System.Math.Sqrt(1f - ((!(num2 > 0f)) ? cosMax : cosMin) * ((!(num2 > 0f)) ? cosMax : cosMin))))) + num20 * num20 + num21 * num21) * num23;
					}
					else
					{
						pivX = 1f;
						pivY = 0f;
						num19 = 0f;
					}
				}
				pivZ = num19;
				return true;
			}
			return false;
		}

		private T[] AddCollider<T>(T[] colliders, T newCollider) where T : global::UnityEngine.Component
		{
			T[] array;
			if (newCollider == null)
			{
				array = colliders;
			}
			else
			{
				if (global::System.Array.IndexOf(colliders, newCollider) != -1)
				{
					return colliders;
				}
				int num = colliders.Length;
				array = new T[num + 1];
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						if ((uint)num2 >= (uint)colliders.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)num2] = colliders[(nint)num2];
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
				}
				array[num] = newCollider;
			}
			return array;
		}

		public void CacheDampingCoefficient()
		{
			float num = strength;
			float num2 = boneLength;
			float num3;
			if (!(num2 > 1E-05f))
			{
				num3 = ((!(num > 1E-05f)) ? 0f : ((float)global::System.Math.Sqrt(num) + (float)global::System.Math.Sqrt(num)));
			}
			else
			{
				float value = gravity;
				num3 = ((!(num > 1E-05f)) ? 0f : ((float)global::System.Math.Sqrt(num) + (float)global::System.Math.Sqrt(num))) + ((float)global::System.Math.Sqrt(global::System.Math.Abs(value) / num2) + (float)global::System.Math.Sqrt(global::System.Math.Abs(value) / num2));
			}
			dampingCoefficient = num3 * damping;
		}

		private static void EndProfileSample()
		{
		}

		private static global::UnityEngine.Transform[] CollectTailNodes(global::UnityEngine.Transform cachedTransform, global::UnityEngine.Transform tailMarker)
		{
			global::UnityEngine.Transform[] array;
			if (tailMarker != null)
			{
				array = new global::UnityEngine.Transform[1];
				if (tailMarker is not null)
				{
					if (!(tailMarker is global::UnityEngine.Transform))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = tailMarker;
				}
				else
				{
					array[0] = tailMarker;
				}
			}
			else
			{
				int childCount = cachedTransform.childCount;
				global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>(childCount);
				if (childCount >= 1)
				{
					int num = 0;
					while (true)
					{
						global::UnityEngine.Transform child = cachedTransform.GetChild(num);
						if (!child.TryGetComponent<SpringBonePivot>(out var _))
						{
							list.Add(child);
						}
						if (childCount == num + 1)
						{
							break;
						}
						num++;
					}
					array = list.ToArray();
				}
				else
				{
					array = list.ToArray();
				}
			}
			return array;
		}

		private static global::UnityEngine.Vector3 ComputeTailPosition(global::UnityEngine.Transform selfTransform, global::UnityEngine.Transform[] tailNodes)
		{
			int num = tailNodes.Length;
			float z;
			float y2;
			float x2;
			if (num == 1)
			{
				global::UnityEngine.Vector3 position = tailNodes[0].position;
				float x = position.x;
				float y = position.y;
				z = position.z;
				y2 = y;
				x2 = x;
			}
			else if (num < 2)
			{
				global::UnityEngine.Transform parent = selfTransform.parent;
				global::UnityEngine.Vector3 position2 = parent.position;
				global::UnityEngine.Vector3 right = parent.right;
				float num2 = position2.x - right.x;
				float num3 = position2.y - right.y;
				z = position2.z - right.z;
				y2 = num3;
				x2 = num2;
			}
			else
			{
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num4 = 0L;
				int num5 = 0;
				float num6 = 0f;
				float num7 = 0f;
				float num8 = 0f;
				global::UnityEngine.Vector3 position3;
				while (true)
				{
					position3 = tailNodes[(nint)num4].position;
					if (num + -1 == num5)
					{
						break;
					}
					if ((uint)(num5 + 1) >= (uint)tailNodes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					ulong num9 = (uint)(num5 + 1);
					int num10 = num5 + 1;
					float num11 = num6 + position3.x;
					float num12 = num7 + position3.y;
					num8 += position3.z;
					num7 = num12;
					num6 = num11;
					num5 = num10;
					num4 = (long)num9;
				}
				float num13 = (num6 + position3.x) / (float)num;
				float num14 = (num7 + position3.y) / (float)num;
				z = (num8 + position3.z) / (float)num;
				y2 = num14;
				x2 = num13;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		private void Awake()
		{
			cachedTransform = transform;
		}
	}
}
