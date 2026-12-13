using System;
using UnityEngine;

namespace FUnit
{
	public class SpringCapsuleCollider : SpringCollider
	{
		public float radius = 0.075f;

		public float height = 0.3f;

		public global::UnityEngine.Renderer linkedRenderer;

		[global::System.NonSerializedAttribute]
		public global::UnityEngine.Vector3 boundMin;

		[global::System.NonSerializedAttribute]
		public global::UnityEngine.Vector3 boundMax;

		private global::UnityEngine.Matrix4x4 localToWorld;

		private global::UnityEngine.Matrix4x4 worldToLocal;

		private float radiusScale;

		public override void CachePerFrameData()
		{
			bool flag = enabled;
			global::UnityEngine.Transform transform = myTransform;
			cachedIsEnabled = flag;
			global::UnityEngine.Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
			global::UnityEngine.Transform transform2 = myTransform;
			localToWorld = localToWorldMatrix;
			worldToLocal = transform2.worldToLocalMatrix;
			float m = localToWorld.m00;
			float m2 = localToWorld.m10;
			float m3 = localToWorld.m20;
			float num = radius;
			float num2 = height;
			float m4 = localToWorld.m01;
			float m5 = localToWorld.m11;
			float m6 = localToWorld.m21;
			float m7 = worldToLocal.m00;
			float m8 = worldToLocal.m10;
			float m9 = worldToLocal.m20;
			float m10 = localToWorld.m03;
			float m11 = localToWorld.m13;
			float m12 = localToWorld.m23;
			boundMin = new global::UnityEngine.Vector3
			{
				x = ((!(m10 < m10 + m4 * num2)) ? (m10 + m4 * num2) : m10) - ((float)global::System.Math.Sqrt(num * m * (num * m) + num * m2 * (num * m2) + num * m3 * (num * m3)) + 0.0001f),
				y = ((!(m11 < m11 + num2 * m5)) ? (m11 + num2 * m5) : m11) - ((float)global::System.Math.Sqrt(num * m * (num * m) + num * m2 * (num * m2) + num * m3 * (num * m3)) + 0.0001f),
				z = ((!(m12 < m12 + num2 * m6)) ? (m12 + num2 * m6) : m12) - ((float)global::System.Math.Sqrt(num * m * (num * m) + num * m2 * (num * m2) + num * m3 * (num * m3)) + 0.0001f)
			};
			boundMax = new global::UnityEngine.Vector3
			{
				x = (float)global::System.Math.Sqrt(num * m * (num * m) + num * m2 * (num * m2) + num * m3 * (num * m3)) + 0.0001f + ((!(m10 > m10 + m4 * num2)) ? (m10 + m4 * num2) : m10),
				y = (float)global::System.Math.Sqrt(num * m * (num * m) + num * m2 * (num * m2) + num * m3 * (num * m3)) + 0.0001f + ((!(m11 > m11 + num2 * m5)) ? (m11 + num2 * m5) : m11),
				z = (float)global::System.Math.Sqrt(num * m * (num * m) + num * m2 * (num * m2) + num * m3 * (num * m3)) + 0.0001f + ((!(m12 > m12 + num2 * m6)) ? (m12 + num2 * m6) : m12)
			};
			radiusScale = (float)global::System.Math.Sqrt(m7 * m7 + m8 * m8 + m9 * m9);
		}

		public override SpringBone.CollisionStatus CheckForCollisionAndReact(global::UnityEngine.Vector3 moverHeadPosition, float length, ref global::UnityEngine.Vector3 moverPosition, float moverRadius, ref global::UnityEngine.Vector3 hitNormal)
		{
			float m = worldToLocal.m00;
			float m2 = worldToLocal.m10;
			float m3 = worldToLocal.m01;
			float m4 = worldToLocal.m11;
			float m5 = worldToLocal.m20;
			float x = moverPosition.x;
			float y = moverPosition.y;
			float m6 = worldToLocal.m02;
			float m7 = worldToLocal.m12;
			float m8 = worldToLocal.m21;
			float m9 = worldToLocal.m22;
			float z = moverPosition.z;
			float m10 = worldToLocal.m03;
			float m11 = worldToLocal.m13;
			float m12 = worldToLocal.m23;
			float num = radiusScale;
			float num2 = height;
			if (!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) <= 0f) && !(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2))
			{
				return CheckForCylinderCollisionAndReact(capsuleRadius: radius, localToWorld: ref localToWorld, localHeadPosition: new global::UnityEngine.Vector3
				{
					x = m10 + (float)((double)m * (double)moverHeadPosition.x + (double)m3 * (double)moverHeadPosition.y + (double)m6 * (double)moverHeadPosition.z),
					y = m11 + (float)((double)m2 * (double)moverHeadPosition.x + (double)m4 * (double)moverHeadPosition.y + (double)m7 * (double)moverHeadPosition.z),
					z = m12 + (float)((double)moverHeadPosition.x * (double)m5 + (double)moverHeadPosition.y * (double)m8 + (double)moverHeadPosition.z * (double)m9)
				}, worldMoverPosition: ref moverPosition, localMoverRadius: num * moverRadius, localSpherePosition: new global::UnityEngine.Vector3
				{
					x = m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z),
					y = m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z),
					z = m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)
				}, hitNormal: ref hitNormal);
			}
			float num3 = radius;
			if (!((m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) * (m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) + ((m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) * (m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) + (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2))) >= (num * moverRadius + num3) * (num * moverRadius + num3)))
			{
				if (!((m12 + (float)((double)moverHeadPosition.x * (double)m5 + (double)moverHeadPosition.y * (double)m8 + (double)moverHeadPosition.z * (double)m9)) * (m12 + (float)((double)moverHeadPosition.x * (double)m5 + (double)moverHeadPosition.y * (double)m8 + (double)moverHeadPosition.z * (double)m9)) + ((m10 + (float)((double)m * (double)moverHeadPosition.x + (double)m3 * (double)moverHeadPosition.y + (double)m6 * (double)moverHeadPosition.z)) * (m10 + (float)((double)m * (double)moverHeadPosition.x + (double)m3 * (double)moverHeadPosition.y + (double)m6 * (double)moverHeadPosition.z)) + (m11 + (float)((double)m2 * (double)moverHeadPosition.x + (double)m4 * (double)moverHeadPosition.y + (double)m7 * (double)moverHeadPosition.z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (m11 + (float)((double)m2 * (double)moverHeadPosition.x + (double)m4 * (double)moverHeadPosition.y + (double)m7 * (double)moverHeadPosition.z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2))) <= num3 * num3))
				{
					Circle3 intersection = default;
					if (!SpringSphereCollider.ComputeIntersection(new global::UnityEngine.Vector3
					{
						x = m10 + (float)((double)m * (double)moverHeadPosition.x + (double)m3 * (double)moverHeadPosition.y + (double)m6 * (double)moverHeadPosition.z),
						y = m11 + (float)((double)m2 * (double)moverHeadPosition.x + (double)m4 * (double)moverHeadPosition.y + (double)m7 * (double)moverHeadPosition.z),
						z = m12 + (float)((double)moverHeadPosition.x * (double)m5 + (double)moverHeadPosition.y * (double)m8 + (double)moverHeadPosition.z * (double)m9)
					}, (float)global::System.Math.Sqrt((m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z) - (m12 + (float)((double)moverHeadPosition.x * (double)m5 + (double)moverHeadPosition.y * (double)m8 + (double)moverHeadPosition.z * (double)m9))) * (m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z) - (m12 + (float)((double)moverHeadPosition.x * (double)m5 + (double)moverHeadPosition.y * (double)m8 + (double)moverHeadPosition.z * (double)m9))) + ((m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z) - (m10 + (float)((double)m * (double)moverHeadPosition.x + (double)m3 * (double)moverHeadPosition.y + (double)m6 * (double)moverHeadPosition.z))) * (m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z) - (m10 + (float)((double)m * (double)moverHeadPosition.x + (double)m3 * (double)moverHeadPosition.y + (double)m6 * (double)moverHeadPosition.z))) + (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - (m11 + (float)((double)m2 * (double)moverHeadPosition.x + (double)m4 * (double)moverHeadPosition.y + (double)m7 * (double)moverHeadPosition.z))) * (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - (m11 + (float)((double)m2 * (double)moverHeadPosition.x + (double)m4 * (double)moverHeadPosition.y + (double)m7 * (double)moverHeadPosition.z))))), new global::UnityEngine.Vector3
					{
						y = ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)
					}, num * moverRadius + num3, ref intersection))
					{
						return SpringBone.CollisionStatus.NoCollision;
					}
					global::UnityEngine.Vector3 point = SpringSphereCollider.ComputeNewTailPosition(intersection, new global::UnityEngine.Vector3
					{
						x = m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z),
						y = m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z),
						z = m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)
					});
					moverPosition = localToWorld.MultiplyPoint(point);
					global::UnityEngine.Vector3 vector = localToWorld.MultiplyVector(new global::UnityEngine.Vector3
					{
						x = point.x * (1f / (float)global::System.Math.Sqrt(point.z * point.z + (point.x * point.x + (point.y - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (point.y - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2))))),
						y = (point.y - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (1f / (float)global::System.Math.Sqrt(point.z * point.z + (point.x * point.x + (point.y - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (point.y - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2))))),
						z = point.z * (1f / (float)global::System.Math.Sqrt(point.z * point.z + (point.x * point.x + (point.y - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (point.y - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)))))
					});
					hitNormal = new global::UnityEngine.Vector3
					{
						x = vector.x * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y))),
						y = vector.y * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y))),
						z = vector.z * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)))
					};
					return SpringBone.CollisionStatus.TailCollision;
				}
				moverPosition = localToWorld.MultiplyPoint(new global::UnityEngine.Vector3
				{
					x = (m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) * (1f / (float)global::System.Math.Sqrt((m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) * (m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) + ((m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) * (m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) + (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2))))) * (num * moverRadius + num3),
					y = ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2) + (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (1f / (float)global::System.Math.Sqrt((m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) * (m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) + ((m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) * (m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) + (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2))))) * (num * moverRadius + num3),
					z = (m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) * (1f / (float)global::System.Math.Sqrt((m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) * (m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) + ((m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) * (m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) + (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2))))) * (num * moverRadius + num3)
				});
				global::UnityEngine.Vector3 vector2 = localToWorld.MultiplyPoint3x4(new global::UnityEngine.Vector3
				{
					x = (m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) * (1f / (float)global::System.Math.Sqrt((m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) * (m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) + ((m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) * (m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) + (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2))))),
					y = (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (1f / (float)global::System.Math.Sqrt((m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) * (m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) + ((m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) * (m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) + (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2))))),
					z = (m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) * (1f / (float)global::System.Math.Sqrt((m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) * (m12 + (float)((double)m5 * (double)x + (double)m8 * (double)y + (double)m9 * (double)z)) + ((m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) * (m10 + (float)((double)m * (double)x + (double)m3 * (double)y + (double)m6 * (double)z)) + (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)) * (m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) - ((!(m11 + (float)((double)m2 * (double)x + (double)m4 * (double)y + (double)m7 * (double)z) >= num2)) ? 0f : num2)))))
				});
				hitNormal = new global::UnityEngine.Vector3
				{
					x = vector2.x * (1f / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y))),
					y = vector2.y * (1f / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y))),
					z = vector2.z * (1f / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)))
				};
				return SpringBone.CollisionStatus.HeadIsEmbedded;
			}
			return SpringBone.CollisionStatus.NoCollision;
		}

		public static SpringBone.CollisionStatus CheckForCollisionAndReact(global::UnityEngine.Matrix4x4 capsuleToWorld, global::UnityEngine.Matrix4x4 worldToCapsule, float capsuleRadius, float capsuleHeight, global::UnityEngine.Vector3 moverHeadPosition, ref global::UnityEngine.Vector3 moverPosition, float moverRadius, ref global::UnityEngine.Vector3 hitNormal)
		{
			global::UnityEngine.Matrix4x4 matrix4x = worldToCapsule;
			global::UnityEngine.Vector3 vector = matrix4x.MultiplyVector(new global::UnityEngine.Vector3
			{
				x = 1f
			});
			global::UnityEngine.Vector3 vector2 = matrix4x.MultiplyPoint3x4(moverHeadPosition);
			global::UnityEngine.Vector3 vector3 = matrix4x.MultiplyPoint3x4(moverPosition);
			if (!(vector3.y <= 0f) && !(vector3.y >= capsuleHeight))
			{
				global::UnityEngine.Matrix4x4 matrix4x2 = capsuleToWorld;
				return CheckForCylinderCollisionAndReact(ref matrix4x2, capsuleRadius, vector2, ref moverPosition, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * moverRadius, vector3, ref hitNormal);
			}
			if (!(vector3.z * vector3.z + (vector3.x * vector3.x + (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight))) >= ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * moverRadius + capsuleRadius) * ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * moverRadius + capsuleRadius)))
			{
				if (!(vector2.z * vector2.z + (vector2.x * vector2.x + (vector2.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (vector2.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight))) <= capsuleRadius * capsuleRadius))
				{
					Circle3 intersection = default;
					if (!SpringSphereCollider.ComputeIntersection(vector2, (float)global::System.Math.Sqrt((vector3.z - vector2.z) * (vector3.z - vector2.z) + ((vector3.x - vector2.x) * (vector3.x - vector2.x) + (vector3.y - vector2.y) * (vector3.y - vector2.y))), new global::UnityEngine.Vector3
					{
						y = ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)
					}, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * moverRadius + capsuleRadius, ref intersection))
					{
						return SpringBone.CollisionStatus.NoCollision;
					}
					global::UnityEngine.Vector3 point = SpringSphereCollider.ComputeNewTailPosition(intersection, vector3);
					global::UnityEngine.Matrix4x4 matrix4x3 = capsuleToWorld;
					moverPosition = matrix4x3.MultiplyPoint(point);
					global::UnityEngine.Vector3 vector4 = matrix4x3.MultiplyVector(new global::UnityEngine.Vector3
					{
						x = point.x * (1f / (float)global::System.Math.Sqrt(point.z * point.z + (point.x * point.x + (point.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (point.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight))))),
						y = (point.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (1f / (float)global::System.Math.Sqrt(point.z * point.z + (point.x * point.x + (point.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (point.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight))))),
						z = point.z * (1f / (float)global::System.Math.Sqrt(point.z * point.z + (point.x * point.x + (point.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (point.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)))))
					});
					hitNormal = new global::UnityEngine.Vector3
					{
						x = vector4.x * (1f / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y))),
						y = vector4.y * (1f / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y))),
						z = vector4.z * (1f / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y)))
					};
					return SpringBone.CollisionStatus.TailCollision;
				}
				global::UnityEngine.Matrix4x4 matrix4x4 = capsuleToWorld;
				moverPosition = matrix4x4.MultiplyPoint(new global::UnityEngine.Vector3
				{
					x = ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * moverRadius + capsuleRadius) * (vector3.x * (1f / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)))))),
					y = ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight) + ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * moverRadius + capsuleRadius) * ((vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (1f / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)))))),
					z = ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * moverRadius + capsuleRadius) * (vector3.z * (1f / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight))))))
				});
				global::UnityEngine.Vector3 vector5 = matrix4x4.MultiplyPoint3x4(new global::UnityEngine.Vector3
				{
					x = vector3.x * (1f / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight))))),
					y = (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (1f / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight))))),
					z = vector3.z * (1f / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)) * (vector3.y - ((!(vector3.y >= capsuleHeight)) ? 0f : capsuleHeight)))))
				});
				hitNormal = new global::UnityEngine.Vector3
				{
					x = vector5.x * (1f / (float)global::System.Math.Sqrt(vector5.z * vector5.z + (vector5.x * vector5.x + vector5.y * vector5.y))),
					y = vector5.y * (1f / (float)global::System.Math.Sqrt(vector5.z * vector5.z + (vector5.x * vector5.x + vector5.y * vector5.y))),
					z = vector5.z * (1f / (float)global::System.Math.Sqrt(vector5.z * vector5.z + (vector5.x * vector5.x + vector5.y * vector5.y)))
				};
				return SpringBone.CollisionStatus.HeadIsEmbedded;
			}
			return SpringBone.CollisionStatus.NoCollision;
		}

		private static SpringBone.CollisionStatus CheckForCylinderCollisionAndReact(ref global::UnityEngine.Matrix4x4 localToWorld, float capsuleRadius, global::UnityEngine.Vector3 localHeadPosition, ref global::UnityEngine.Vector3 worldMoverPosition, float localMoverRadius, global::UnityEngine.Vector3 localSpherePosition, ref global::UnityEngine.Vector3 hitNormal)
		{
			if (!(localSpherePosition.x * localSpherePosition.x + localSpherePosition.z * localSpherePosition.z > (capsuleRadius + localMoverRadius) * (capsuleRadius + localMoverRadius)))
			{
				worldMoverPosition = localToWorld.MultiplyPoint(new global::UnityEngine.Vector3
				{
					x = (capsuleRadius + localMoverRadius) * (localSpherePosition.x * (1f / (float)global::System.Math.Sqrt(localSpherePosition.x * localSpherePosition.x + localSpherePosition.z * localSpherePosition.z))),
					y = localSpherePosition.y,
					z = (capsuleRadius + localMoverRadius) * (localSpherePosition.z * (1f / (float)global::System.Math.Sqrt(localSpherePosition.x * localSpherePosition.x + localSpherePosition.z * localSpherePosition.z)))
				});
				global::UnityEngine.Vector3 vector = localToWorld.MultiplyVector(new global::UnityEngine.Vector3
				{
					x = localSpherePosition.x * (1f / (float)global::System.Math.Sqrt(localSpherePosition.x * localSpherePosition.x + localSpherePosition.z * localSpherePosition.z)),
					z = localSpherePosition.z * (1f / (float)global::System.Math.Sqrt(localSpherePosition.x * localSpherePosition.x + localSpherePosition.z * localSpherePosition.z))
				});
				hitNormal = new global::UnityEngine.Vector3
				{
					x = vector.x * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y))),
					y = vector.y * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y))),
					z = vector.z * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)))
				};
				return (localHeadPosition.x * localHeadPosition.x + localHeadPosition.z * localHeadPosition.z <= capsuleRadius * capsuleRadius) ? SpringBone.CollisionStatus.HeadIsEmbedded : SpringBone.CollisionStatus.TailCollision;
			}
			return SpringBone.CollisionStatus.NoCollision;
		}
	}
}
