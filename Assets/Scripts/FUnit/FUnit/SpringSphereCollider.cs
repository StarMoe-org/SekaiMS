using System;
using UnityEngine;

namespace FUnit
{
	public class SpringSphereCollider : SpringCollider
	{
		[global::UnityEngine.TooltipAttribute("半径")]
		public float radius = 0.1f;

		public global::UnityEngine.Renderer linkedRenderer;

		public override SpringBone.CollisionStatus CheckForCollisionAndReact(global::UnityEngine.Vector3 headPosition, float boneLength, ref global::UnityEngine.Vector3 tailPosition, float tailRadius, ref global::UnityEngine.Vector3 hitNormal)
		{
			global::UnityEngine.Vector3 localHeadPosition = myTransform.InverseTransformPoint(headPosition);
			global::UnityEngine.Vector3 localTailPosition = myTransform.InverseTransformPoint(tailPosition);
			global::UnityEngine.Vector3 vector = myTransform.InverseTransformDirection(tailRadius, 0f, 0f);
			SpringBone.CollisionStatus collisionStatus = CheckForCollisionAndReact(sphereRadius: radius, localHeadPosition: localHeadPosition, localTailPosition: ref localTailPosition, localTailRadius: (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), sphereLocalOrigin: default);
			if (collisionStatus != SpringBone.CollisionStatus.NoCollision)
			{
				tailPosition = myTransform.TransformPoint(localTailPosition);
				global::UnityEngine.Transform transform = myTransform;
				float z;
				float y;
				float x;
				if ((float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + (localTailPosition.x * localTailPosition.x + localTailPosition.y * localTailPosition.y)) > 1E-05f)
				{
					float num = localTailPosition.x / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + (localTailPosition.x * localTailPosition.x + localTailPosition.y * localTailPosition.y));
					float num2 = localTailPosition.y / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + (localTailPosition.x * localTailPosition.x + localTailPosition.y * localTailPosition.y));
					z = localTailPosition.z / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + (localTailPosition.x * localTailPosition.x + localTailPosition.y * localTailPosition.y));
					y = num2;
					x = num;
				}
				else
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Vector3 vector2 = transform.TransformDirection(new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				});
				float z2;
				float y2;
				float x2;
				if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
				{
					float num3 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
					float num4 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
					z2 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
					y2 = num4;
					x2 = num3;
				}
				else
				{
					x2 = global::UnityEngine.Vector3.zero.x;
					y2 = global::UnityEngine.Vector3.zero.y;
					z2 = global::UnityEngine.Vector3.zero.z;
				}
				hitNormal = new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z2
				};
			}
			return collisionStatus;
		}

		public static SpringBone.CollisionStatus CheckForCollisionAndReact(global::UnityEngine.Matrix4x4 sphereToWorld, global::UnityEngine.Matrix4x4 worldToSphere, float sphereRadius, global::UnityEngine.Vector3 headPosition, float _, ref global::UnityEngine.Vector3 tailPosition, float tailRadius, ref global::UnityEngine.Vector3 hitNormal)
		{
			global::UnityEngine.Matrix4x4 matrix4x = worldToSphere;
			global::UnityEngine.Vector3 localHeadPosition = matrix4x.MultiplyPoint(headPosition);
			global::UnityEngine.Vector3 localTailPosition = matrix4x.MultiplyPoint(tailPosition);
			global::UnityEngine.Vector3 vector = matrix4x.MultiplyVector(new global::UnityEngine.Vector3
			{
				x = tailRadius
			});
			SpringBone.CollisionStatus collisionStatus = CheckForCollisionAndReact(localHeadPosition, ref localTailPosition, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), default, sphereRadius);
			if (collisionStatus != SpringBone.CollisionStatus.NoCollision)
			{
				global::UnityEngine.Matrix4x4 matrix4x2 = sphereToWorld;
				tailPosition = matrix4x2.MultiplyPoint(localTailPosition);
				float z;
				float y;
				float x;
				if ((float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + (localTailPosition.x * localTailPosition.x + localTailPosition.y * localTailPosition.y)) > 1E-05f)
				{
					float num = localTailPosition.x / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + (localTailPosition.x * localTailPosition.x + localTailPosition.y * localTailPosition.y));
					float num2 = localTailPosition.y / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + (localTailPosition.x * localTailPosition.x + localTailPosition.y * localTailPosition.y));
					z = localTailPosition.z / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + (localTailPosition.x * localTailPosition.x + localTailPosition.y * localTailPosition.y));
					y = num2;
					x = num;
				}
				else
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Vector3 vector2 = matrix4x2.MultiplyVector(new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				});
				float z2;
				float y2;
				float x2;
				if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
				{
					float num3 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
					float num4 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
					z2 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
					y2 = num4;
					x2 = num3;
				}
				else
				{
					x2 = global::UnityEngine.Vector3.zero.x;
					y2 = global::UnityEngine.Vector3.zero.y;
					z2 = global::UnityEngine.Vector3.zero.z;
				}
				hitNormal = new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z2
				};
			}
			return collisionStatus;
		}

		private static SpringBone.CollisionStatus CheckForCollisionAndReact(global::UnityEngine.Vector3 localHeadPosition, ref global::UnityEngine.Vector3 localTailPosition, float localTailRadius, global::UnityEngine.Vector3 sphereLocalOrigin, float sphereRadius)
		{
			float x = localTailPosition.x;
			float y = localTailPosition.y;
			float z = localTailPosition.z;
			if (!((x - sphereLocalOrigin.x) * (x - sphereLocalOrigin.x) + (y - sphereLocalOrigin.y) * (y - sphereLocalOrigin.y) + (z - sphereLocalOrigin.z) * (z - sphereLocalOrigin.z) >= (localTailRadius + sphereRadius) * (localTailRadius + sphereRadius)))
			{
				if (!((localHeadPosition.z - sphereLocalOrigin.z) * (localHeadPosition.z - sphereLocalOrigin.z) + ((localHeadPosition.x - sphereLocalOrigin.x) * (localHeadPosition.x - sphereLocalOrigin.x) + (localHeadPosition.y - sphereLocalOrigin.y) * (localHeadPosition.y - sphereLocalOrigin.y)) <= sphereRadius * sphereRadius))
				{
					Circle3 intersection = default;
					if (ComputeIntersection(localHeadPosition, (float)global::System.Math.Sqrt((x - localHeadPosition.x) * (x - localHeadPosition.x) + (y - localHeadPosition.y) * (y - localHeadPosition.y) + (z - localHeadPosition.z) * (z - localHeadPosition.z)), sphereLocalOrigin, localTailRadius + sphereRadius, ref intersection))
					{
						localTailPosition = ComputeNewTailPosition(intersection, localTailPosition);
					}
					return SpringBone.CollisionStatus.TailCollision;
				}
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt((x - sphereLocalOrigin.x) * (x - sphereLocalOrigin.x) + (y - sphereLocalOrigin.y) * (y - sphereLocalOrigin.y) + (z - sphereLocalOrigin.z) * (z - sphereLocalOrigin.z)) > 1E-05f)
				{
					float num = (x - sphereLocalOrigin.x) / (float)global::System.Math.Sqrt((x - sphereLocalOrigin.x) * (x - sphereLocalOrigin.x) + (y - sphereLocalOrigin.y) * (y - sphereLocalOrigin.y) + (z - sphereLocalOrigin.z) * (z - sphereLocalOrigin.z));
					float num2 = (y - sphereLocalOrigin.y) / (float)global::System.Math.Sqrt((x - sphereLocalOrigin.x) * (x - sphereLocalOrigin.x) + (y - sphereLocalOrigin.y) * (y - sphereLocalOrigin.y) + (z - sphereLocalOrigin.z) * (z - sphereLocalOrigin.z));
					num3 = (z - sphereLocalOrigin.z) / (float)global::System.Math.Sqrt((x - sphereLocalOrigin.x) * (x - sphereLocalOrigin.x) + (y - sphereLocalOrigin.y) * (y - sphereLocalOrigin.y) + (z - sphereLocalOrigin.z) * (z - sphereLocalOrigin.z));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num5 = global::UnityEngine.Vector3.zero.x;
					num4 = global::UnityEngine.Vector3.zero.y;
					num3 = global::UnityEngine.Vector3.zero.z;
				}
				localTailPosition = new global::UnityEngine.Vector3
				{
					x = sphereLocalOrigin.x + (localTailRadius + sphereRadius) * num5,
					y = sphereLocalOrigin.y + (localTailRadius + sphereRadius) * num4,
					z = sphereLocalOrigin.z + (localTailRadius + sphereRadius) * num3
				};
				return SpringBone.CollisionStatus.HeadIsEmbedded;
			}
			return SpringBone.CollisionStatus.NoCollision;
		}

		public static bool ComputeIntersection(global::UnityEngine.Vector3 originA, float radiusA, global::UnityEngine.Vector3 originB, float radiusB, ref Circle3 intersection)
		{
			if (!((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) <= 9.9999994E-11f) && !(radiusA * radiusA * (((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))) * 4f) - (radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)) * (radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)) <= 1E-05f))
			{
				intersection = new Circle3
				{
					origin = 
					{
						x = originA.x + (originB.x - originA.x) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)))) * ((radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))) * 0.5f)),
						y = originA.y + (originB.y - originA.y) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)))) * ((radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))) * 0.5f)),
						z = originA.z + (originB.z - originA.z) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)))) * ((radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))) * 0.5f))
					},
					upVector = 
					{
						x = (originB.x - originA.x) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)))),
						y = (originB.y - originA.y) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)))),
						z = (originB.z - originA.z) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))))
					},
					radius = 1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))) * 0.5f * (float)global::System.Math.Sqrt(radiusA * radiusA * (((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))) * 4f) - (radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)) * (radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)))
				};
				return true;
			}
			return false;
		}

		public static global::UnityEngine.Vector3 ComputeNewTailPosition(Circle3 intersection, global::UnityEngine.Vector3 tailPosition)
		{
			float z;
			float y2;
			float x2;
			if ((tailPosition.z - intersection.upVector.z * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.z) * (tailPosition.z - intersection.upVector.z * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.z) + ((tailPosition.x - intersection.upVector.x * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.x) * (tailPosition.x - intersection.upVector.x * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.x) + (tailPosition.y - intersection.upVector.y * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.y) * (tailPosition.y - intersection.upVector.y * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.y)) <= 9.9999994E-11f)
			{
				float x = tailPosition.x;
				float y = tailPosition.y;
				z = tailPosition.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				float num = intersection.origin.x + (tailPosition.x - intersection.upVector.x * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.x) * (intersection.radius / (float)global::System.Math.Sqrt((tailPosition.z - intersection.upVector.z * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.z) * (tailPosition.z - intersection.upVector.z * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.z) + ((tailPosition.x - intersection.upVector.x * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.x) * (tailPosition.x - intersection.upVector.x * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.x) + (tailPosition.y - intersection.upVector.y * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.y) * (tailPosition.y - intersection.upVector.y * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.y))));
				float num2 = intersection.origin.y + (tailPosition.y - intersection.upVector.y * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.y) * (intersection.radius / (float)global::System.Math.Sqrt((tailPosition.z - intersection.upVector.z * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.z) * (tailPosition.z - intersection.upVector.z * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.z) + ((tailPosition.x - intersection.upVector.x * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.x) * (tailPosition.x - intersection.upVector.x * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.x) + (tailPosition.y - intersection.upVector.y * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.y) * (tailPosition.y - intersection.upVector.y * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.y))));
				z = intersection.origin.z + (tailPosition.z - intersection.upVector.z * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.z) * (intersection.radius / (float)global::System.Math.Sqrt((tailPosition.z - intersection.upVector.z * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.z) * (tailPosition.z - intersection.upVector.z * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.z) + ((tailPosition.x - intersection.upVector.x * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.x) * (tailPosition.x - intersection.upVector.x * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.x) + (tailPosition.y - intersection.upVector.y * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.y) * (tailPosition.y - intersection.upVector.y * (intersection.upVector.x * (tailPosition.x - intersection.origin.x) + intersection.upVector.y * (tailPosition.y - intersection.origin.y) + intersection.upVector.z * (tailPosition.z - intersection.origin.z)) - intersection.origin.y))));
				y2 = num2;
				x2 = num;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}
	}
}
