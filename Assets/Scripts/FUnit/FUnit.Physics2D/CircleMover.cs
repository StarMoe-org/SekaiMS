using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Physics2D
{
	[global::System.SerializableAttribute]
	public class CircleMover
	{
		public global::UnityEngine.Vector2 position;

		[global::UnityEngine.TooltipAttribute("表示される半径")]
		public float radius;

		[global::UnityEngine.TooltipAttribute("radiusに対しての当たり判定の倍率")]
		[global::UnityEngine.RangeAttribute(0f, 2f)]
		public float collisionRatio = 0.85f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("抗力")]
		public float dragCoefficient = 0.3f;

		[global::UnityEngine.TooltipAttribute("バウンド力")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float bounce;

		[global::UnityEngine.TooltipAttribute("オブジェクト同士の摩擦")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float friction;

		private const float Padding = 0.0001f;

		private global::UnityEngine.Vector2 velocity;

		private global::UnityEngine.Vector2 acceleration;

		private global::UnityEngine.Vector2 smoothedPosition;

		private bool isSmoothedPositionInitialized;

		public global::UnityEngine.Vector2 SmoothedPosition => smoothedPosition;

		public CircleMover(global::UnityEngine.Vector2 origin, float radius = 0.1f, float bounce = 0.8f, float friction = 0.2f)
		{
			position = origin;
			velocity = global::UnityEngine.Vector2.zero;
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			this.radius = radius;
			this.bounce = bounce;
			this.friction = friction;
			acceleration = zero;
		}

		public void Move(float deltaTime, global::UnityEngine.Vector2 newAcceleration, ISceneBounds worldBounds, global::UnityEngine.Vector2 boundsVelocity, global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover> otherMovers)
		{
			global::UnityEngine.Vector2 vector = velocity;
			float num = radius;
			float num2 = collisionRatio;
			global::UnityEngine.Vector2 vector2 = position;
			global::UnityEngine.Vector2 vector3 = acceleration;
			velocity = new global::UnityEngine.Vector2
			{
				x = boundsVelocity.x * 0.2f + vector.x,
				y = boundsVelocity.y * 0.2f + vector.y
			};
			float x = vector2.x;
			float num3 = boundsVelocity.x * 0.2f + vector.x;
			float x2 = vector3.x;
			float y = vector2.y;
			float num4 = boundsVelocity.y * 0.2f + vector.y;
			float y2 = vector3.y;
			float x3 = newAcceleration.x;
			float y3 = newAcceleration.y;
			global::UnityEngine.Vector2 vector4 = newAcceleration;
			int num5 = 0;
			float num6 = y3;
			float num7 = x3;
			float num8 = y2;
			float num9 = num4;
			float num10 = y;
			float num11 = x2;
			float num12 = deltaTime;
			float num13 = num3;
			float num14 = x;
			while (true)
			{
				global::UnityEngine.Vector2 newPosition = new global::UnityEngine.Vector2
				{
					x = num14 + num13 * num12 + num11 * (num12 * num12 * 0.5f),
					y = num10 + num9 * num12 + num8 * (num12 * num12 * 0.5f)
				};
				global::UnityEngine.Vector2 hitNormal = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				bool flag = worldBounds.PerformEmbeddedCheck(new global::UnityEngine.Vector2
				{
					x = num14 + num13 * num12 + num11 * (num12 * num12 * 0.5f),
					y = num10 + num9 * num12 + num8 * (num12 * num12 * 0.5f)
				}, num2 * num, ref newPosition, ref hitNormal);
				global::UnityEngine.Vector2 startPosition = position;
				float stopT = 1f;
				bool flag2 = CheckForMoverCollision(this, otherMovers, startPosition, ref newPosition, ref hitNormal, ref stopT);
				bool flag3 = worldBounds.PerformMovementCollisionCheck(position, num2 * num, ref newPosition, ref stopT, ref hitNormal);
				global::UnityEngine.Vector2 vector5 = velocity;
				global::UnityEngine.Vector2 vector6 = acceleration;
				float num15 = dragCoefficient;
				global::UnityEngine.Vector2 hitNormal2 = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				float num16;
				float num17;
				global::UnityEngine.Vector2 vector9;
				if (worldBounds.PerformEmbeddedCheck(newPosition, num2 * num, ref newPosition, ref hitNormal2) && !(flag || flag2 || flag3))
				{
					float x4 = hitNormal2.x;
					num16 = hitNormal2.y;
					num17 = x4;
				}
				else
				{
					if (!flag && !flag2 && !flag3)
					{
						global::UnityEngine.Vector2 vector7 = position;
						global::UnityEngine.Vector2 vector8 = new global::UnityEngine.Vector2
						{
							x = (newPosition.x - vector7.x) / num12,
							y = (newPosition.y - vector7.y) / num12
						};
						float num18 = (newPosition.x - vector7.x) / num12;
						num9 = (newPosition.y - vector7.y) / num12;
						num13 = num18;
						vector9 = vector8;
						goto IL_102d;
					}
					float x5 = hitNormal.x;
					float y4 = hitNormal.y;
					hitNormal2 = hitNormal;
					num16 = y4;
					num17 = x5;
				}
				float num19;
				float num20;
				if (!((float)global::System.Math.Sqrt(num7 * num7 + num6 * num6) > 1E-05f))
				{
					num19 = 0f;
					num20 = 0f;
				}
				else if (!((vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) * num17 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f)) * num16 < 0f))
				{
					num19 = 0f;
					num20 = 0f;
				}
				else
				{
					float num21 = bounce;
					if (!(global::System.Math.Abs((num7 / (float)global::System.Math.Sqrt(num7 * num7 + num6 * num6) * (vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) + num6 / (float)global::System.Math.Sqrt(num7 * num7 + num6 * num6) * (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f))) * num21 * ((num7 / (float)global::System.Math.Sqrt(num7 * num7 + num6 * num6) * (vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) + num6 / (float)global::System.Math.Sqrt(num7 * num7 + num6 * num6) * (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f))) * num21 * 0.5f) / (float)global::System.Math.Sqrt(num7 * num7 + num6 * num6)) > 0.005f))
					{
						num19 = 0f;
						num20 = 0f;
					}
					else
					{
						float num22 = num17 * ((vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) * num17 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f)) * num16) * -num21;
						num20 = num16 * ((vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) * num17 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f)) * num16) * -num21;
						num19 = num22;
					}
				}
				float num23 = friction;
				if (!(num7 * hitNormal2.x + num6 * hitNormal2.y < 0f))
				{
					global::UnityEngine.Vector2 vector10 = new global::UnityEngine.Vector2
					{
						x = num19 + (vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f) - num17 * ((vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) * num17 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f)) * num16)) * (1f - num23),
						y = num20 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f) - num16 * ((vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) * num17 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f)) * num16)) * (1f - num23)
					};
					float num24 = num19 + (vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f) - num17 * ((vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) * num17 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f)) * num16)) * (1f - num23);
					num9 = num20 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f) - num16 * ((vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) * num17 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f)) * num16)) * (1f - num23);
					num13 = num24;
					vector9 = vector10;
				}
				else
				{
					global::UnityEngine.Vector2 vector11 = new global::UnityEngine.Vector2
					{
						x = num19 + (vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f) - num17 * ((vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) * num17 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f)) * num16)) * (1f - num23),
						y = num20 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f) - num16 * ((vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) * num17 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f)) * num16)) * (1f - num23)
					};
					global::UnityEngine.Vector2 vector12 = new global::UnityEngine.Vector2
					{
						x = num7 - hitNormal2.x * (num7 * hitNormal2.x + num6 * hitNormal2.y),
						y = num6 - hitNormal2.y * (num7 * hitNormal2.x + num6 * hitNormal2.y)
					};
					float num25 = num19 + (vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f) - num17 * ((vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) * num17 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f)) * num16)) * (1f - num23);
					float num26 = num7 - hitNormal2.x * (num7 * hitNormal2.x + num6 * hitNormal2.y);
					float num27 = num20 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f) - num16 * ((vector5.x + (num7 + vector6.x) * (num12 * (num15 * stopT) * 0.5f)) * num17 + (vector5.y + (num6 + vector6.y) * (num12 * (num15 * stopT) * 0.5f)) * num16)) * (1f - num23);
					num6 -= hitNormal2.y * (num7 * hitNormal2.x + num6 * hitNormal2.y);
					num9 = num27;
					num7 = num26;
					num13 = num25;
					vector4 = vector12;
					vector9 = vector11;
				}
				IL_102d:
				velocity = vector9;
				acceleration = vector4;
				position = newPosition;
				if (num12 * (1f - stopT) < 1E-06f || num5 + 1 == 10)
				{
					break;
				}
				float x6 = newPosition.x;
				float num28 = num12 * (1f - stopT);
				float num29 = num7;
				float y5 = newPosition.y;
				float num30 = num6;
				num5++;
				num8 = num30;
				num10 = y5;
				num11 = num29;
				num12 = num28;
				num14 = x6;
			}
		}

		public void ResetSmoothedPosition()
		{
			smoothedPosition = position;
		}

		public void UpdateSmoothedPosition(ISceneBounds bounds, float smoothingWeight = 0.5f)
		{
			if (isSmoothedPositionInitialized)
			{
				global::UnityEngine.Vector2 vector = position;
				global::UnityEngine.Vector2 vector2 = smoothedPosition;
				smoothedPosition = new global::UnityEngine.Vector2
				{
					x = vector.x * smoothingWeight + vector2.x * (1f - smoothingWeight),
					y = vector.y * smoothingWeight + vector2.y * (1f - smoothingWeight)
				};
				bounds.ConstrainCircleToBounds(radius: radius, origin: new global::UnityEngine.Vector2
				{
					x = vector.x * smoothingWeight + vector2.x * (1f - smoothingWeight),
					y = vector.y * smoothingWeight + vector2.y * (1f - smoothingWeight)
				});
			}
			else
			{
				global::UnityEngine.Vector2 vector3 = position;
				isSmoothedPositionInitialized = true;
				smoothedPosition = vector3;
			}
		}

		private static bool CheckForMoverOverlap(CircleMover sourceMover, global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover> allMovers, global::UnityEngine.Vector2 startPosition, ref global::UnityEngine.Vector2 newPosition, ref global::UnityEngine.Vector2 hitNormal)
		{
			float num = sourceMover.radius;
			float num2 = sourceMover.collisionRatio;
			global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover>.Enumerator enumerator = allMovers.GetEnumerator();
			bool result = false;
			try
			{
				while (enumerator.MoveNext())
				{
					CircleMover current = enumerator.Current;
					if (current == sourceMover)
					{
						continue;
					}
					float num3 = current.radius;
					float num4 = current.collisionRatio;
					global::UnityEngine.Vector2 vector = current.position;
					if ((startPosition.x - vector.x) * (startPosition.x - vector.x) + (startPosition.y - vector.y) * (startPosition.y - vector.y) <= (num * num2 + num3 * num4) * (num * num2 + num3 * num4))
					{
						float num6;
						float num7;
						global::UnityEngine.Vector2 vector3;
						if ((float)global::System.Math.Sqrt((startPosition.x - vector.x) * (startPosition.x - vector.x) + (startPosition.y - vector.y) * (startPosition.y - vector.y)) > 1E-05f)
						{
							global::UnityEngine.Vector2 vector2 = new global::UnityEngine.Vector2
							{
								x = (startPosition.x - vector.x) / (float)global::System.Math.Sqrt((startPosition.x - vector.x) * (startPosition.x - vector.x) + (startPosition.y - vector.y) * (startPosition.y - vector.y)),
								y = (startPosition.y - vector.y) / (float)global::System.Math.Sqrt((startPosition.x - vector.x) * (startPosition.x - vector.x) + (startPosition.y - vector.y) * (startPosition.y - vector.y))
							};
							float num5 = (startPosition.x - vector.x) / (float)global::System.Math.Sqrt((startPosition.x - vector.x) * (startPosition.x - vector.x) + (startPosition.y - vector.y) * (startPosition.y - vector.y));
							num6 = (startPosition.y - vector.y) / (float)global::System.Math.Sqrt((startPosition.x - vector.x) * (startPosition.x - vector.x) + (startPosition.y - vector.y) * (startPosition.y - vector.y));
							num7 = num5;
							vector3 = vector2;
						}
						else
						{
							vector3 = global::UnityEngine.Vector2.zero;
							float x = vector3.x;
							num6 = vector3.y;
							num7 = x;
						}
						hitNormal = vector3;
						global::UnityEngine.Vector2 vector4 = current.position;
						newPosition = new global::UnityEngine.Vector2
						{
							x = num7 * (num * num2 + num3 * num4 + 0.0001f) + vector4.x,
							y = num6 * (num * num2 + num3 * num4 + 0.0001f) + vector4.y
						};
						result = true;
					}
				}
				return result;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static bool CheckForMoverCollision(CircleMover sourceMover, global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover> movers, global::UnityEngine.Vector2 startPosition, ref global::UnityEngine.Vector2 newPosition, ref global::UnityEngine.Vector2 hitNormal, ref float stopT)
		{
			global::UnityEngine.Vector2 vector = newPosition;
			bool result;
			if (!((float)global::System.Math.Sqrt((vector.x - startPosition.x) * (vector.x - startPosition.x) + (vector.y - startPosition.y) * (vector.y - startPosition.y)) < 1E-05f))
			{
				float num;
				float num2;
				global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover>.Enumerator enumerator;
				if (CheckForMoverOverlap(sourceMover, movers, startPosition, ref newPosition, ref hitNormal))
				{
					global::UnityEngine.Vector2 vector2 = hitNormal;
					if ((vector.x - startPosition.x) * vector2.x + (vector.y - startPosition.y) * vector2.y < 0f)
					{
						stopT = 0f;
						result = true;
						return result;
					}
					num = sourceMover.radius;
					num2 = sourceMover.collisionRatio;
					enumerator = movers.GetEnumerator();
					result = false;
				}
				else
				{
					num = sourceMover.radius;
					num2 = sourceMover.collisionRatio;
					enumerator = movers.GetEnumerator();
					result = false;
				}
				try
				{
					while (enumerator.MoveNext())
					{
						CircleMover current = enumerator.Current;
						if (current == sourceMover)
						{
							continue;
						}
						float num3 = current.radius;
						float num4 = current.collisionRatio;
						if (!PhysicsUtilities.RayIntersectsCircle(circleOrigin: current.position, rayStart: startPosition, rayDir: new global::UnityEngine.Vector2
						{
							x = (vector.x - startPosition.x) / (float)global::System.Math.Sqrt((vector.x - startPosition.x) * (vector.x - startPosition.x) + (vector.y - startPosition.y) * (vector.y - startPosition.y)),
							y = (vector.y - startPosition.y) / (float)global::System.Math.Sqrt((vector.x - startPosition.x) * (vector.x - startPosition.x) + (vector.y - startPosition.y) * (vector.y - startPosition.y))
						}, rayLength: (float)global::System.Math.Sqrt((vector.x - startPosition.x) * (vector.x - startPosition.x) + (vector.y - startPosition.y) * (vector.y - startPosition.y)), radius: num * num2 + num3 * num4, hitT: out var hitT))
						{
							continue;
						}
						float num5 = stopT;
						if (hitT < num5)
						{
							global::UnityEngine.Vector2 vector3 = newPosition;
							global::UnityEngine.Vector2 vector4 = current.position;
							if ((vector.x - startPosition.x) * (vector3.x - vector4.x) + (vector.y - startPosition.y) * (vector3.y - vector4.y) < 0f)
							{
								newPosition = new global::UnityEngine.Vector2
								{
									x = startPosition.x + (vector.x - startPosition.x) * hitT,
									y = startPosition.y + (vector.y - startPosition.y) * hitT
								};
								stopT = hitT;
								hitNormal = ((!((float)global::System.Math.Sqrt((vector3.x - vector4.x) * (vector3.x - vector4.x) + (vector3.y - vector4.y) * (vector3.y - vector4.y)) > 1E-05f)) ? global::UnityEngine.Vector2.zero : new global::UnityEngine.Vector2
								{
									x = (vector3.x - vector4.x) / (float)global::System.Math.Sqrt((vector3.x - vector4.x) * (vector3.x - vector4.x) + (vector3.y - vector4.y) * (vector3.y - vector4.y)),
									y = (vector3.y - vector4.y) / (float)global::System.Math.Sqrt((vector3.x - vector4.x) * (vector3.x - vector4.x) + (vector3.y - vector4.y) * (vector3.y - vector4.y))
								});
								result = true;
							}
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			else
			{
				result = false;
			}
			return result;
		}
	}
}
