using System;
using UnityEngine;

namespace FUnit
{
	public class SpringPanelCollider : SpringCollider
	{
		private enum Axis
		{
			X,
			Y,
			Z,
			Count
		}

		[global::UnityEngine.TooltipAttribute("板の横幅")]
		public float width = 0.25f;

		[global::UnityEngine.TooltipAttribute("板の縦幅")]
		public float height = 0.25f;

		public global::UnityEngine.Renderer linkedRenderer;

		private global::UnityEngine.Matrix4x4 localToWorld;

		private global::UnityEngine.Matrix4x4 worldToLocal;

		public override void CachePerFrameData()
		{
			bool flag = enabled;
			global::UnityEngine.Transform transform = myTransform;
			cachedIsEnabled = flag;
			global::UnityEngine.Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
			global::UnityEngine.Transform transform2 = myTransform;
			localToWorld = localToWorldMatrix;
			worldToLocal = transform2.worldToLocalMatrix;
		}

		public override SpringBone.CollisionStatus CheckForCollisionAndReact(global::UnityEngine.Vector3 headPosition, float boneLength, ref global::UnityEngine.Vector3 tailPosition, float tailRadius, ref global::UnityEngine.Vector3 hitNormal)
		{
			float m = worldToLocal.m00;
			float m2 = worldToLocal.m10;
			float x = tailPosition.x;
			float y = tailPosition.y;
			float z = tailPosition.z;
			float m3 = worldToLocal.m20;
			float m4 = worldToLocal.m21;
			float m5 = worldToLocal.m22;
			float m6 = worldToLocal.m23;
			SpringBone.CollisionStatus collisionStatus;
			if (!(m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5) >= (float)global::System.Math.Sqrt(m * tailRadius * (m * tailRadius) + m2 * tailRadius * (m2 * tailRadius) + m3 * tailRadius * (m3 * tailRadius))))
			{
				float m7 = worldToLocal.m01;
				float m8 = worldToLocal.m11;
				float m9 = worldToLocal.m02;
				float m10 = worldToLocal.m12;
				float m11 = worldToLocal.m03;
				float m12 = worldToLocal.m13;
				global::UnityEngine.Vector3 localHeadPosition = worldToLocal.MultiplyPoint3x4(headPosition);
				float num = width;
				if (global::System.Math.Abs(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z)) >= (float)global::System.Math.Sqrt(m * tailRadius * (m * tailRadius) + m2 * tailRadius * (m2 * tailRadius) + m3 * tailRadius * (m3 * tailRadius)) + num * 0.5f)
				{
					collisionStatus = SpringBone.CollisionStatus.NoCollision;
				}
				else
				{
					float num2 = height;
					if (global::System.Math.Abs(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z)) >= (float)global::System.Math.Sqrt(m * tailRadius * (m * tailRadius) + m2 * tailRadius * (m2 * tailRadius) + m3 * tailRadius * (m3 * tailRadius)) + num2 * 0.5f)
					{
						return SpringBone.CollisionStatus.NoCollision;
					}
					float m13 = worldToLocal.m00;
					float m14 = worldToLocal.m10;
					float m15 = worldToLocal.m20;
					float x2;
					float y2;
					float z2;
					if (m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5) <= 0f && localHeadPosition.z <= 0f)
					{
						if (global::System.Math.Abs(localHeadPosition.y) > num2 * 0.5f)
						{
							if (!(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) < 0f))
							{
								x2 = m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z);
								y2 = num2 * 0.5f;
								z2 = m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5);
								collisionStatus = SpringBone.CollisionStatus.TailCollision;
							}
							else
							{
								float num3 = m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z);
								float num4 = -(num2 * 0.5f);
								z2 = m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5);
								y2 = num4;
								x2 = num3;
								collisionStatus = SpringBone.CollisionStatus.TailCollision;
							}
						}
						else if (global::System.Math.Abs(localHeadPosition.x) > num * 0.5f)
						{
							x2 = ((!(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) < 0f)) ? (num * 0.5f) : (-(num * 0.5f)));
							y2 = m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z);
							z2 = m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5);
							collisionStatus = SpringBone.CollisionStatus.TailCollision;
						}
						else
						{
							float x3 = localHeadPosition.x;
							float y3 = localHeadPosition.y;
							float num5 = (float)global::System.Math.Sqrt(m * tailRadius * (m * tailRadius) + m2 * tailRadius * (m2 * tailRadius) + m3 * tailRadius * (m3 * tailRadius));
							collisionStatus = SpringBone.CollisionStatus.HeadIsEmbedded;
							z2 = num5;
							y2 = y3;
							x2 = x3;
						}
					}
					else if (global::System.Math.Abs(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z)) > num2 * 0.5f)
					{
						float num8;
						float num9;
						float num10;
						if ((float)global::System.Math.Sqrt((m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) * (m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) + ((m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) - ((!(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) < 0f)) ? (num2 * 0.5f) : (-(num2 * 0.5f)))) * (m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) - ((!(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) < 0f)) ? (num2 * 0.5f) : (-(num2 * 0.5f)))) + 0f)) > 1E-05f)
						{
							float num6 = 0f / (float)global::System.Math.Sqrt((m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) * (m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) + ((m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) - ((!(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) < 0f)) ? (num2 * 0.5f) : (-(num2 * 0.5f)))) * (m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) - ((!(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) < 0f)) ? (num2 * 0.5f) : (-(num2 * 0.5f)))) + 0f));
							float num7 = (m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) - ((!(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) < 0f)) ? (num2 * 0.5f) : (-(num2 * 0.5f)))) / (float)global::System.Math.Sqrt((m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) * (m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) + ((m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) - ((!(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) < 0f)) ? (num2 * 0.5f) : (-(num2 * 0.5f)))) * (m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) - ((!(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) < 0f)) ? (num2 * 0.5f) : (-(num2 * 0.5f)))) + 0f));
							num8 = (m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) / (float)global::System.Math.Sqrt((m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) * (m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) + ((m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) - ((!(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) < 0f)) ? (num2 * 0.5f) : (-(num2 * 0.5f)))) * (m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) - ((!(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) < 0f)) ? (num2 * 0.5f) : (-(num2 * 0.5f)))) + 0f));
							num9 = num7;
							num10 = num6;
						}
						else
						{
							num10 = global::UnityEngine.Vector3.zero.x;
							num9 = global::UnityEngine.Vector3.zero.y;
							num8 = global::UnityEngine.Vector3.zero.z;
						}
						float num11 = m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) + (float)global::System.Math.Sqrt(m * tailRadius * (m * tailRadius) + m2 * tailRadius * (m2 * tailRadius) + m3 * tailRadius * (m3 * tailRadius)) * num10;
						float num12 = ((!(m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) < 0f)) ? (num2 * 0.5f) : (-(num2 * 0.5f))) + (float)global::System.Math.Sqrt(m * tailRadius * (m * tailRadius) + m2 * tailRadius * (m2 * tailRadius) + m3 * tailRadius * (m3 * tailRadius)) * num9;
						z2 = (float)global::System.Math.Sqrt(m * tailRadius * (m * tailRadius) + m2 * tailRadius * (m2 * tailRadius) + m3 * tailRadius * (m3 * tailRadius)) * num8;
						y2 = num12;
						x2 = num11;
						collisionStatus = SpringBone.CollisionStatus.TailCollision;
					}
					else if (global::System.Math.Abs(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z)) > num * 0.5f)
					{
						float num15;
						float num16;
						float num17;
						if ((float)global::System.Math.Sqrt((m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) * (m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) + ((m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) - ((!(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) < 0f)) ? (num * 0.5f) : (-(num * 0.5f)))) * (m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) - ((!(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) < 0f)) ? (num * 0.5f) : (-(num * 0.5f)))) + 0f)) > 1E-05f)
						{
							float num13 = (m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) - ((!(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) < 0f)) ? (num * 0.5f) : (-(num * 0.5f)))) / (float)global::System.Math.Sqrt((m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) * (m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) + ((m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) - ((!(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) < 0f)) ? (num * 0.5f) : (-(num * 0.5f)))) * (m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) - ((!(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) < 0f)) ? (num * 0.5f) : (-(num * 0.5f)))) + 0f));
							float num14 = 0f / (float)global::System.Math.Sqrt((m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) * (m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) + ((m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) - ((!(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) < 0f)) ? (num * 0.5f) : (-(num * 0.5f)))) * (m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) - ((!(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) < 0f)) ? (num * 0.5f) : (-(num * 0.5f)))) + 0f));
							num15 = (m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) / (float)global::System.Math.Sqrt((m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) * (m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)) + ((m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) - ((!(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) < 0f)) ? (num * 0.5f) : (-(num * 0.5f)))) * (m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) - ((!(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) < 0f)) ? (num * 0.5f) : (-(num * 0.5f)))) + 0f));
							num16 = num14;
							num17 = num13;
						}
						else
						{
							num17 = global::UnityEngine.Vector3.zero.x;
							num16 = global::UnityEngine.Vector3.zero.y;
							num15 = global::UnityEngine.Vector3.zero.z;
						}
						float num18 = ((!(m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z) < 0f)) ? (num * 0.5f) : (-(num * 0.5f))) + (float)global::System.Math.Sqrt(m * tailRadius * (m * tailRadius) + m2 * tailRadius * (m2 * tailRadius) + m3 * tailRadius * (m3 * tailRadius)) * num17;
						float num19 = m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z) + (float)global::System.Math.Sqrt(m * tailRadius * (m * tailRadius) + m2 * tailRadius * (m2 * tailRadius) + m3 * tailRadius * (m3 * tailRadius)) * num16;
						z2 = (float)global::System.Math.Sqrt(m * tailRadius * (m * tailRadius) + m2 * tailRadius * (m2 * tailRadius) + m3 * tailRadius * (m3 * tailRadius)) * num15;
						y2 = num19;
						x2 = num18;
						collisionStatus = SpringBone.CollisionStatus.TailCollision;
					}
					else
					{
						global::UnityEngine.Vector3 localTailPosition = new global::UnityEngine.Vector3
						{
							x = m11 + (float)((double)m * (double)x + (double)m7 * (double)y + (double)m9 * (double)z),
							y = m12 + (float)((double)m2 * (double)x + (double)m8 * (double)y + (double)m10 * (double)z),
							z = m6 + (float)((double)m3 * (double)x + (double)y * (double)m4 + (double)z * (double)m5)
						};
						collisionStatus = CheckForCollisionWithAlignedPlaneAndReact(localHeadPosition, (float)global::System.Math.Sqrt(m13 * boneLength * (m13 * boneLength) + m14 * boneLength * (m14 * boneLength) + m15 * boneLength * (m15 * boneLength)), ref localTailPosition, (float)global::System.Math.Sqrt(m * tailRadius * (m * tailRadius) + m2 * tailRadius * (m2 * tailRadius) + m3 * tailRadius * (m3 * tailRadius)), Axis.Z);
						if (collisionStatus == SpringBone.CollisionStatus.NoCollision)
						{
							return collisionStatus;
						}
						float x4 = localTailPosition.x;
						float y4 = localTailPosition.y;
						z2 = localTailPosition.z;
						y2 = y4;
						x2 = x4;
					}
					tailPosition = localToWorld.MultiplyPoint(new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z2
					});
					float m16 = worldToLocal.m02;
					float m17 = worldToLocal.m12;
					float m18 = worldToLocal.m22;
					hitNormal = new global::UnityEngine.Vector3
					{
						x = m16 * (float)global::System.Math.Sqrt(m16 * m16 + m17 * m17 + m18 * m18),
						y = m17 * (float)global::System.Math.Sqrt(m16 * m16 + m17 * m17 + m18 * m18),
						z = m18 * (float)global::System.Math.Sqrt(m16 * m16 + m17 * m17 + m18 * m18)
					};
				}
			}
			else
			{
				collisionStatus = SpringBone.CollisionStatus.NoCollision;
			}
			return collisionStatus;
		}

		public static SpringBone.CollisionStatus CheckForCollisionAndReact(global::UnityEngine.Matrix4x4 panelToWorld, global::UnityEngine.Matrix4x4 worldToPanel, float panelWidth, float panelHeight, global::UnityEngine.Vector3 headPosition, float boneLength, ref global::UnityEngine.Vector3 tailPosition, float tailRadius, ref global::UnityEngine.Vector3 hitNormal)
		{
			global::UnityEngine.Vector3 point = tailPosition;
			global::UnityEngine.Matrix4x4 matrix4x = worldToPanel;
			global::UnityEngine.Vector3 localTailPosition = matrix4x.MultiplyPoint(point);
			global::UnityEngine.Vector3 vector = matrix4x.MultiplyVector(new global::UnityEngine.Vector3
			{
				x = tailRadius
			});
			SpringBone.CollisionStatus collisionStatus;
			if (!(localTailPosition.z >= (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y))))
			{
				global::UnityEngine.Vector3 localHeadPosition = matrix4x.MultiplyPoint(headPosition);
				global::UnityEngine.Vector3 vector2 = matrix4x.MultiplyVector(new global::UnityEngine.Vector3
				{
					x = boneLength
				});
				if (global::System.Math.Abs(localTailPosition.y) >= panelHeight * 0.5f + (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)))
				{
					collisionStatus = SpringBone.CollisionStatus.NoCollision;
				}
				else
				{
					if (global::System.Math.Abs(localTailPosition.x) >= panelWidth * 0.5f + (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)))
					{
						return SpringBone.CollisionStatus.NoCollision;
					}
					float z2;
					float y;
					float x2;
					if (localTailPosition.z <= 0f && localHeadPosition.z <= 0f)
					{
						if (global::System.Math.Abs(localHeadPosition.y) > panelHeight * 0.5f)
						{
							float x = localTailPosition.x;
							float num = ((!(localTailPosition.y < 0f)) ? (panelHeight * 0.5f) : (-(panelHeight * 0.5f)));
							float z = localTailPosition.z;
							collisionStatus = SpringBone.CollisionStatus.TailCollision;
							z2 = z;
							y = num;
							x2 = x;
						}
						else if (global::System.Math.Abs(localHeadPosition.x) > panelWidth * 0.5f)
						{
							float num2 = ((!(localTailPosition.x < 0f)) ? (panelWidth * 0.5f) : (-(panelWidth * 0.5f)));
							float y2 = localTailPosition.y;
							float z3 = localTailPosition.z;
							collisionStatus = SpringBone.CollisionStatus.TailCollision;
							z2 = z3;
							y = y2;
							x2 = num2;
						}
						else
						{
							float x3 = localHeadPosition.x;
							float y3 = localHeadPosition.y;
							float num3 = (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
							collisionStatus = SpringBone.CollisionStatus.HeadIsEmbedded;
							z2 = num3;
							y = y3;
							x2 = x3;
						}
					}
					else if (global::System.Math.Abs(localTailPosition.y) > panelHeight * 0.5f)
					{
						float num6;
						float num7;
						float num8;
						if ((float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + ((localTailPosition.y - ((!(localTailPosition.y < 0f)) ? (panelHeight * 0.5f) : (-(panelHeight * 0.5f)))) * (localTailPosition.y - ((!(localTailPosition.y < 0f)) ? (panelHeight * 0.5f) : (-(panelHeight * 0.5f)))) + 0f)) > 1E-05f)
						{
							float num4 = 0f / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + ((localTailPosition.y - ((!(localTailPosition.y < 0f)) ? (panelHeight * 0.5f) : (-(panelHeight * 0.5f)))) * (localTailPosition.y - ((!(localTailPosition.y < 0f)) ? (panelHeight * 0.5f) : (-(panelHeight * 0.5f)))) + 0f));
							float num5 = (localTailPosition.y - ((!(localTailPosition.y < 0f)) ? (panelHeight * 0.5f) : (-(panelHeight * 0.5f)))) / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + ((localTailPosition.y - ((!(localTailPosition.y < 0f)) ? (panelHeight * 0.5f) : (-(panelHeight * 0.5f)))) * (localTailPosition.y - ((!(localTailPosition.y < 0f)) ? (panelHeight * 0.5f) : (-(panelHeight * 0.5f)))) + 0f));
							num6 = localTailPosition.z / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + ((localTailPosition.y - ((!(localTailPosition.y < 0f)) ? (panelHeight * 0.5f) : (-(panelHeight * 0.5f)))) * (localTailPosition.y - ((!(localTailPosition.y < 0f)) ? (panelHeight * 0.5f) : (-(panelHeight * 0.5f)))) + 0f));
							num7 = num5;
							num8 = num4;
						}
						else
						{
							num8 = global::UnityEngine.Vector3.zero.x;
							num7 = global::UnityEngine.Vector3.zero.y;
							num6 = global::UnityEngine.Vector3.zero.z;
						}
						float num9 = localTailPosition.x + (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * num8;
						float num10 = ((!(localTailPosition.y < 0f)) ? (panelHeight * 0.5f) : (-(panelHeight * 0.5f))) + (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * num7;
						float num11 = (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * num6;
						y = num10;
						x2 = num9;
						z2 = num11 + 0f;
						collisionStatus = SpringBone.CollisionStatus.TailCollision;
					}
					else if (global::System.Math.Abs(localTailPosition.x) > panelWidth * 0.5f)
					{
						float num14;
						float num15;
						float num16;
						if ((float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + ((localTailPosition.x - ((!(localTailPosition.x < 0f)) ? (panelWidth * 0.5f) : (-(panelWidth * 0.5f)))) * (localTailPosition.x - ((!(localTailPosition.x < 0f)) ? (panelWidth * 0.5f) : (-(panelWidth * 0.5f)))) + 0f)) > 1E-05f)
						{
							float num12 = (localTailPosition.x - ((!(localTailPosition.x < 0f)) ? (panelWidth * 0.5f) : (-(panelWidth * 0.5f)))) / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + ((localTailPosition.x - ((!(localTailPosition.x < 0f)) ? (panelWidth * 0.5f) : (-(panelWidth * 0.5f)))) * (localTailPosition.x - ((!(localTailPosition.x < 0f)) ? (panelWidth * 0.5f) : (-(panelWidth * 0.5f)))) + 0f));
							float num13 = 0f / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + ((localTailPosition.x - ((!(localTailPosition.x < 0f)) ? (panelWidth * 0.5f) : (-(panelWidth * 0.5f)))) * (localTailPosition.x - ((!(localTailPosition.x < 0f)) ? (panelWidth * 0.5f) : (-(panelWidth * 0.5f)))) + 0f));
							num14 = localTailPosition.z / (float)global::System.Math.Sqrt(localTailPosition.z * localTailPosition.z + ((localTailPosition.x - ((!(localTailPosition.x < 0f)) ? (panelWidth * 0.5f) : (-(panelWidth * 0.5f)))) * (localTailPosition.x - ((!(localTailPosition.x < 0f)) ? (panelWidth * 0.5f) : (-(panelWidth * 0.5f)))) + 0f));
							num15 = num13;
							num16 = num12;
						}
						else
						{
							num16 = global::UnityEngine.Vector3.zero.x;
							num15 = global::UnityEngine.Vector3.zero.y;
							num14 = global::UnityEngine.Vector3.zero.z;
						}
						float num17 = ((!(localTailPosition.x < 0f)) ? (panelWidth * 0.5f) : (-(panelWidth * 0.5f))) + (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * num16;
						float num18 = localTailPosition.y + (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * num15;
						float num11 = (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * num14;
						y = num18;
						x2 = num17;
						z2 = num11 + 0f;
						collisionStatus = SpringBone.CollisionStatus.TailCollision;
					}
					else
					{
						collisionStatus = CheckForCollisionWithAlignedPlaneAndReact(localHeadPosition, (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)), ref localTailPosition, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), Axis.Z);
						if (collisionStatus == SpringBone.CollisionStatus.NoCollision)
						{
							return collisionStatus;
						}
						float x4 = localTailPosition.x;
						float y4 = localTailPosition.y;
						z2 = localTailPosition.z;
						y = y4;
						x2 = x4;
					}
					global::UnityEngine.Matrix4x4 matrix4x2 = panelToWorld;
					tailPosition = matrix4x2.MultiplyPoint(new global::UnityEngine.Vector3
					{
						x = x2,
						y = y,
						z = z2
					});
					global::UnityEngine.Vector3 vector3 = matrix4x2.MultiplyVector(new global::UnityEngine.Vector3
					{
						z = 1f
					});
					float z4;
					float y5;
					float x5;
					if ((float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) > 1E-05f)
					{
						float num19 = vector3.x / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
						float num20 = vector3.y / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
						z4 = vector3.z / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
						y5 = num20;
						x5 = num19;
					}
					else
					{
						x5 = global::UnityEngine.Vector3.zero.x;
						y5 = global::UnityEngine.Vector3.zero.y;
						z4 = global::UnityEngine.Vector3.zero.z;
					}
					hitNormal = new global::UnityEngine.Vector3
					{
						x = x5,
						y = y5,
						z = z4
					};
				}
			}
			else
			{
				collisionStatus = SpringBone.CollisionStatus.NoCollision;
			}
			return collisionStatus;
		}

		private static SpringBone.CollisionStatus CheckForCollisionWithAlignedPlaneAndReact(global::UnityEngine.Vector3 localHeadPosition, float localLength, ref global::UnityEngine.Vector3 localTailPosition, float localTailRadius, Axis upAxis)
		{
			float num;
			if (upAxis != Axis.Z)
			{
				if (upAxis != Axis.Y)
				{
					if (upAxis != Axis.X)
					{
						throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
					}
					num = localTailPosition.x;
				}
				else
				{
					num = localTailPosition.y;
				}
			}
			else
			{
				num = localTailPosition.z;
			}
			float num9;
			float num10;
			float num11;
			SpringBone.CollisionStatus result;
			if (!(num >= localTailRadius))
			{
				float num2;
				if (upAxis == Axis.X)
				{
					num2 = localHeadPosition.x;
				}
				else if (upAxis == Axis.Z)
				{
					num2 = localHeadPosition.z;
				}
				else
				{
					if (upAxis != Axis.Y)
					{
						throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
					}
					num2 = localHeadPosition.y;
				}
				if (!(num2 + localLength <= localTailRadius))
				{
					float num3;
					if (upAxis == Axis.X)
					{
						num3 = localHeadPosition.x;
					}
					else if (upAxis == Axis.Z)
					{
						num3 = localHeadPosition.z;
					}
					else
					{
						if (upAxis != Axis.Y)
						{
							throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
						}
						num3 = localHeadPosition.y;
					}
					long num4 = (sbyte)(byte)((byte)(upAxis & (Axis)0xFF) + (byte)1) * 1431655766L;
					float x = localTailPosition.x;
					float y = localTailPosition.y;
					float z = localTailPosition.z;
					float num5;
					if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)1) - (byte)((byte)((byte)(((ulong)num4 >> 32) & 0xFFL) + (byte)((ulong)num4 >> 63)) * (byte)3)) == 0)
					{
						num5 = x - localHeadPosition.x;
					}
					else if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)1) - (byte)((byte)((byte)(((ulong)num4 >> 32) & 0xFFL) + (byte)((ulong)num4 >> 63)) * (byte)3)) == 2)
					{
						num5 = z - localHeadPosition.z;
					}
					else
					{
						if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)1) - (byte)((byte)((byte)(((ulong)num4 >> 32) & 0xFFL) + (byte)((ulong)num4 >> 63)) * (byte)3)) != 1)
						{
							throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
						}
						num5 = y - localHeadPosition.y;
					}
					long num6 = (sbyte)(byte)((byte)(upAxis & (Axis)0xFF) + (byte)2) * 1431655766L;
					float num7;
					if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)2) - (byte)((byte)((byte)(((ulong)num6 >> 32) & 0xFFL) + (byte)((ulong)num6 >> 63)) * (byte)3)) == 0)
					{
						num7 = x - localHeadPosition.x;
					}
					else if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)2) - (byte)((byte)((byte)(((ulong)num6 >> 32) & 0xFFL) + (byte)((ulong)num6 >> 63)) * (byte)3)) == 2)
					{
						num7 = z - localHeadPosition.z;
					}
					else
					{
						if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)2) - (byte)((byte)((byte)(((ulong)num6 >> 32) & 0xFFL) + (byte)((ulong)num6 >> 63)) * (byte)3)) != 1)
						{
							throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
						}
						num7 = y - localHeadPosition.y;
					}
					if ((float)global::System.Math.Sqrt(num5 * num5 + num7 * num7) > 1E-07f)
					{
						long num8 = (sbyte)(byte)((byte)(upAxis & (Axis)0xFF) + (byte)1) * 1431655766L;
						if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)1) - (byte)((byte)((byte)(((ulong)num8 >> 32) & 0xFFL) + (byte)((ulong)num8 >> 63)) * (byte)3)) != 0)
						{
							if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)1) - (byte)((byte)((byte)(((ulong)num8 >> 32) & 0xFFL) + (byte)((ulong)num8 >> 63)) * (byte)3)) != 1)
							{
								if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)1) - (byte)((byte)((byte)(((ulong)num8 >> 32) & 0xFFL) + (byte)((ulong)num8 >> 63)) * (byte)3)) != 2)
								{
									throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
								}
								float x2 = localHeadPosition.x;
								float y2 = localHeadPosition.y;
								num9 = localHeadPosition.z + num5 * ((float)global::System.Math.Sqrt(localLength * localLength - (num3 - localTailRadius) * (num3 - localTailRadius)) / (float)global::System.Math.Sqrt(num5 * num5 + num7 * num7));
								num10 = y2;
								num11 = x2;
							}
							else
							{
								float x3 = localHeadPosition.x;
								float num12 = localHeadPosition.y + num5 * ((float)global::System.Math.Sqrt(localLength * localLength - (num3 - localTailRadius) * (num3 - localTailRadius)) / (float)global::System.Math.Sqrt(num5 * num5 + num7 * num7));
								num9 = localHeadPosition.z;
								num10 = num12;
								num11 = x3;
							}
						}
						else
						{
							float num13 = localHeadPosition.x + num5 * ((float)global::System.Math.Sqrt(localLength * localLength - (num3 - localTailRadius) * (num3 - localTailRadius)) / (float)global::System.Math.Sqrt(num5 * num5 + num7 * num7));
							float y3 = localHeadPosition.y;
							num9 = localHeadPosition.z;
							num10 = y3;
							num11 = num13;
						}
						long num14 = (sbyte)(byte)((byte)(upAxis & (Axis)0xFF) + (byte)2) * 1431655766L;
						if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)2) - (byte)((byte)((byte)(((ulong)num14 >> 32) & 0xFFL) + (byte)((ulong)num14 >> 63)) * (byte)3)) != 0)
						{
							if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)2) - (byte)((byte)((byte)(((ulong)num14 >> 32) & 0xFFL) + (byte)((ulong)num14 >> 63)) * (byte)3)) != 1)
							{
								if ((sbyte)(byte)((byte)((byte)(upAxis & (Axis)0xFF) + (byte)2) - (byte)((byte)((byte)(((ulong)num14 >> 32) & 0xFFL) + (byte)((ulong)num14 >> 63)) * (byte)3)) != 2)
								{
									throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
								}
								if (upAxis != Axis.X)
								{
									num9 = num7 * ((float)global::System.Math.Sqrt(localLength * localLength - (num3 - localTailRadius) * (num3 - localTailRadius)) / (float)global::System.Math.Sqrt(num5 * num5 + num7 * num7)) + num9;
									goto IL_0cec;
								}
								num9 = num7 * ((float)global::System.Math.Sqrt(localLength * localLength - (num3 - localTailRadius) * (num3 - localTailRadius)) / (float)global::System.Math.Sqrt(num5 * num5 + num7 * num7)) + num9;
								num11 = localTailRadius;
								result = SpringBone.CollisionStatus.TailCollision;
							}
							else
							{
								if (upAxis != Axis.X)
								{
									num10 = num7 * ((float)global::System.Math.Sqrt(localLength * localLength - (num3 - localTailRadius) * (num3 - localTailRadius)) / (float)global::System.Math.Sqrt(num5 * num5 + num7 * num7)) + num10;
									goto IL_0cec;
								}
								num10 = num7 * ((float)global::System.Math.Sqrt(localLength * localLength - (num3 - localTailRadius) * (num3 - localTailRadius)) / (float)global::System.Math.Sqrt(num5 * num5 + num7 * num7)) + num10;
								num11 = localTailRadius;
								result = SpringBone.CollisionStatus.TailCollision;
							}
						}
						else
						{
							if (upAxis != Axis.X)
							{
								num11 = num7 * ((float)global::System.Math.Sqrt(localLength * localLength - (num3 - localTailRadius) * (num3 - localTailRadius)) / (float)global::System.Math.Sqrt(num5 * num5 + num7 * num7)) + num11;
								goto IL_0cec;
							}
							num11 = localTailRadius;
							result = SpringBone.CollisionStatus.TailCollision;
						}
					}
					else
					{
						float x4 = localHeadPosition.x;
						float y4 = localHeadPosition.y;
						float z2 = localHeadPosition.z;
						result = SpringBone.CollisionStatus.TailCollision;
						num9 = z2;
						num10 = y4;
						num11 = x4;
					}
				}
				else
				{
					if (upAxis != Axis.X)
					{
						if (upAxis != Axis.Y)
						{
							if (upAxis != Axis.Z)
							{
								throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
							}
							float x5 = localHeadPosition.x;
							float y5 = localHeadPosition.y;
							num9 = localHeadPosition.z + localLength;
							num10 = y5;
							num11 = x5;
						}
						else
						{
							float x6 = localHeadPosition.x;
							float num15 = localHeadPosition.y + localLength;
							num9 = localHeadPosition.z;
							num10 = num15;
							num11 = x6;
						}
					}
					else
					{
						float num16 = localHeadPosition.x + localLength;
						float y6 = localHeadPosition.y;
						num9 = localHeadPosition.z;
						num10 = y6;
						num11 = num16;
					}
					result = SpringBone.CollisionStatus.HeadIsEmbedded;
				}
				localTailPosition = new global::UnityEngine.Vector3
				{
					x = num11,
					y = num10,
					z = num9
				};
				return result;
			}
			result = SpringBone.CollisionStatus.NoCollision;
			return result;
			IL_0cec:
			if (upAxis != Axis.Z)
			{
				if (upAxis != Axis.Y)
				{
					throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
				}
				num10 = localTailRadius;
				result = SpringBone.CollisionStatus.TailCollision;
			}
			else
			{
				num9 = localTailRadius;
				result = SpringBone.CollisionStatus.TailCollision;
			}
			localTailPosition = new global::UnityEngine.Vector3
			{
				x = num11,
				y = num10,
				z = num9
			};
			return result;
		}
	}
}
