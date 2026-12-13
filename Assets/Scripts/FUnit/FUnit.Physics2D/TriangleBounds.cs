using System;
using UnityEngine;

namespace FUnit.Physics2D
{
	[global::System.SerializableAttribute]
	public struct TriangleBounds : ISceneBounds
	{
		private struct TriangleShrinker
		{
			internal global::UnityEngine.Vector2 ad;

			internal global::UnityEngine.Vector2 bd;

			internal global::UnityEngine.Vector2 cd;

			public TriangleShrinker(global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b, global::UnityEngine.Vector2 c, global::UnityEngine.Vector2 normAB)
			{
				this = default;
				global::UnityEngine.Vector2 vector = FindIncenter(a, b, c);
				this.ad.x = vector.x - a.x;
				this.ad.y = vector.y - a.y;
				this.bd.x = vector.x - b.x;
				this.bd.y = vector.y - b.y;
				this.cd.x = vector.x - c.x;
				this.cd.y = vector.y - c.y;
				if (global::System.Math.Abs(normAB.x * (vector.x - a.x) + normAB.y * (vector.y - a.y)) > 1E-06f)
				{
					this = new TriangleShrinker
					{
						ad = 
						{
							x = (vector.x - a.x) / -(normAB.x * (vector.x - a.x) + normAB.y * (vector.y - a.y)),
							y = (vector.y - a.y) / -(normAB.x * (vector.x - a.x) + normAB.y * (vector.y - a.y))
						},
						bd = 
						{
							x = (vector.x - b.x) / -(normAB.x * (vector.x - a.x) + normAB.y * (vector.y - a.y)),
							y = (vector.y - b.y) / -(normAB.x * (vector.x - a.x) + normAB.y * (vector.y - a.y))
						},
						cd = 
						{
							x = (vector.x - c.x) / -(normAB.x * (vector.x - a.x) + normAB.y * (vector.y - a.y)),
							y = (vector.y - c.y) / -(normAB.x * (vector.x - a.x) + normAB.y * (vector.y - a.y))
						}
					};
				}
				static global::UnityEngine.Vector2 FindIncenter(global::UnityEngine.Vector2 vector2, global::UnityEngine.Vector2 vector4, global::UnityEngine.Vector2 vector3)
				{
					float x;
					float y;
					if (!(global::System.Math.Abs((float)global::System.Math.Sqrt((vector2.x - vector3.x) * (vector2.x - vector3.x) + (vector2.y - vector3.y) * (vector2.y - vector3.y)) + ((float)global::System.Math.Sqrt((vector4.x - vector2.x) * (vector4.x - vector2.x) + (vector4.y - vector2.y) * (vector4.y - vector2.y)) + (float)global::System.Math.Sqrt((vector3.x - vector4.x) * (vector3.x - vector4.x) + (vector3.y - vector4.y) * (vector3.y - vector4.y)))) > 1E-06f))
					{
						x = 0f;
						y = 0f;
					}
					else
					{
						float num = (vector3.x * (float)global::System.Math.Sqrt((vector4.x - vector2.x) * (vector4.x - vector2.x) + (vector4.y - vector2.y) * (vector4.y - vector2.y)) + (vector2.x * (float)global::System.Math.Sqrt((vector3.x - vector4.x) * (vector3.x - vector4.x) + (vector3.y - vector4.y) * (vector3.y - vector4.y)) + vector4.x * (float)global::System.Math.Sqrt((vector2.x - vector3.x) * (vector2.x - vector3.x) + (vector2.y - vector3.y) * (vector2.y - vector3.y)))) / ((float)global::System.Math.Sqrt((vector2.x - vector3.x) * (vector2.x - vector3.x) + (vector2.y - vector3.y) * (vector2.y - vector3.y)) + ((float)global::System.Math.Sqrt((vector4.x - vector2.x) * (vector4.x - vector2.x) + (vector4.y - vector2.y) * (vector4.y - vector2.y)) + (float)global::System.Math.Sqrt((vector3.x - vector4.x) * (vector3.x - vector4.x) + (vector3.y - vector4.y) * (vector3.y - vector4.y))));
						y = (vector3.y * (float)global::System.Math.Sqrt((vector4.x - vector2.x) * (vector4.x - vector2.x) + (vector4.y - vector2.y) * (vector4.y - vector2.y)) + (vector2.y * (float)global::System.Math.Sqrt((vector3.x - vector4.x) * (vector3.x - vector4.x) + (vector3.y - vector4.y) * (vector3.y - vector4.y)) + vector4.y * (float)global::System.Math.Sqrt((vector2.x - vector3.x) * (vector2.x - vector3.x) + (vector2.y - vector3.y) * (vector2.y - vector3.y)))) / ((float)global::System.Math.Sqrt((vector2.x - vector3.x) * (vector2.x - vector3.x) + (vector2.y - vector3.y) * (vector2.y - vector3.y)) + ((float)global::System.Math.Sqrt((vector4.x - vector2.x) * (vector4.x - vector2.x) + (vector4.y - vector2.y) * (vector4.y - vector2.y)) + (float)global::System.Math.Sqrt((vector3.x - vector4.x) * (vector3.x - vector4.x) + (vector3.y - vector4.y) * (vector3.y - vector4.y))));
						x = num;
					}
					return new global::UnityEngine.Vector2
					{
						x = x,
						y = y
					};
				}
			}

			public void ShrinkTriangle(global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b, global::UnityEngine.Vector2 c, float radius, out global::UnityEngine.Vector2 newA, out global::UnityEngine.Vector2 newB, out global::UnityEngine.Vector2 newC)
			{
				global::UnityEngine.Vector2 vector = ad;
				newA = new global::UnityEngine.Vector2
				{
					x = a.x + vector.x * radius,
					y = a.y + vector.y * radius
				};
				global::UnityEngine.Vector2 vector2 = bd;
				newB = new global::UnityEngine.Vector2
				{
					x = b.x + vector2.x * radius,
					y = b.y + vector2.y * radius
				};
				global::UnityEngine.Vector2 vector3 = cd;
				newC = new global::UnityEngine.Vector2
				{
					x = c.x + vector3.x * radius,
					y = c.y + vector3.y * radius
				};
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 pointA;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 pointB;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 pointC;

		private TriangleShrinker shrinker;

		private global::UnityEngine.Vector2[] workPoints;

		private global::UnityEngine.Vector2[] workPointsToOrigin;

		private global::UnityEngine.Vector2[] normals;

		public readonly global::UnityEngine.Vector2 PointA => pointA;

		public readonly global::UnityEngine.Vector2 PointB => pointB;

		public readonly global::UnityEngine.Vector2 PointC => pointC;

		public void SetPoints(global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b, global::UnityEngine.Vector2 c)
		{
			pointA = a;
			pointB = b;
			pointC = c;
			RecacheData();
		}

		public void RecacheData()
		{
			global::UnityEngine.Vector2 vector = FindEdgeNormal(pointA, pointB, pointC);
			global::UnityEngine.Vector2 vector2 = FindEdgeNormal(pointB, pointC, pointA);
			global::UnityEngine.Vector2 vector3 = FindEdgeNormal(pointC, pointA, pointB);
			global::UnityEngine.Vector2 a = pointA;
			global::UnityEngine.Vector2 b = pointB;
			global::UnityEngine.Vector2 c = pointC;
			TriangleShrinker triangleShrinker = default;
			triangleShrinker = new TriangleShrinker(a, b, c, vector);
			global::UnityEngine.Vector2[] array = workPoints;
			shrinker = triangleShrinker;
			if (array == null || array.Length != 3)
			{
				workPoints = new global::UnityEngine.Vector2[3];
				workPointsToOrigin = new global::UnityEngine.Vector2[3];
				normals = new global::UnityEngine.Vector2[3];
			}
			normals[0] = vector;
			normals[1] = vector2;
			normals[2] = vector3;
			static global::UnityEngine.Vector2 FindEdgeNormal(global::UnityEngine.Vector2 start, global::UnityEngine.Vector2 end, global::UnityEngine.Vector2 opposite)
			{
				float num2;
				float num3;
				if ((float)global::System.Math.Sqrt((end.y - start.y) * (end.y - start.y) + (end.x - start.x) * (end.x - start.x)) > 1E-05f)
				{
					float num = (end.y - start.y) / (float)global::System.Math.Sqrt((end.y - start.y) * (end.y - start.y) + (end.x - start.x) * (end.x - start.x));
					num2 = -(end.x - start.x) / (float)global::System.Math.Sqrt((end.y - start.y) * (end.y - start.y) + (end.x - start.x) * (end.x - start.x));
					num3 = num;
				}
				else
				{
					num3 = global::UnityEngine.Vector2.zero.x;
					num2 = global::UnityEngine.Vector2.zero.y;
				}
				return new global::UnityEngine.Vector2
				{
					x = global::System.BitConverter.Int32BitsToSingle((int)(((!((opposite.x - start.x) * num3 + (opposite.y - start.y) * num2 > 0f)) ? ((uint)global::System.BitConverter.SingleToInt32Bits(num3) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(num2) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(-num3) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(-num2) << 32))) & 0xFFFFFFFFL)),
					y = global::System.BitConverter.Int32BitsToSingle((int)(((!((opposite.x - start.x) * num3 + (opposite.y - start.y) * num2 > 0f)) ? ((uint)global::System.BitConverter.SingleToInt32Bits(num3) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(num2) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(-num3) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(-num2) << 32))) >> 32))
				};
			}
		}

		public bool PerformEmbeddedCheck(global::UnityEngine.Vector2 startPosition, float radius, ref global::UnityEngine.Vector2 newPosition, ref global::UnityEngine.Vector2 hitNormal)
		{
			bool flag = ForceCircleInside(startPosition, radius, out newPosition);
			if (flag)
			{
				float x = newPosition.x;
				float y = newPosition.y;
				float y2;
				float x2;
				if ((float)global::System.Math.Sqrt((x - startPosition.x) * (x - startPosition.x) + (y - startPosition.y) * (y - startPosition.y)) > 1E-05f)
				{
					float num = (x - startPosition.x) / (float)global::System.Math.Sqrt((x - startPosition.x) * (x - startPosition.x) + (y - startPosition.y) * (y - startPosition.y));
					y2 = (y - startPosition.y) / (float)global::System.Math.Sqrt((x - startPosition.x) * (x - startPosition.x) + (y - startPosition.y) * (y - startPosition.y));
					x2 = num;
				}
				else
				{
					x2 = global::UnityEngine.Vector2.zero.x;
					y2 = global::UnityEngine.Vector2.zero.y;
				}
				hitNormal = new global::UnityEngine.Vector2
				{
					x = x2,
					y = y2
				};
			}
			return flag;
		}

		public bool PerformMovementCollisionCheck(global::UnityEngine.Vector2 previousPosition, float collisionRadius, ref global::UnityEngine.Vector2 newPosition, ref float stopT, ref global::UnityEngine.Vector2 hitNormal)
		{
			global::UnityEngine.Vector2[] array = workPoints;
			if (array == null)
			{
				RecacheData();
				array = workPoints;
			}
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Vector2 vector = pointC;
			global::UnityEngine.Vector2 ad = shrinker.ad;
			global::UnityEngine.Vector2 vector2 = pointA;
			global::UnityEngine.Vector2 vector3 = pointB;
			global::UnityEngine.Vector2 bd = shrinker.bd;
			global::UnityEngine.Vector2 cd = shrinker.cd;
			float x = newPosition.x;
			float y = newPosition.y;
			array[0] = new global::UnityEngine.Vector2
			{
				x = vector2.x + ad.x * collisionRadius,
				y = vector2.y + ad.y * collisionRadius
			};
			workPoints[1] = new global::UnityEngine.Vector2
			{
				x = vector3.x + bd.x * collisionRadius,
				y = vector3.y + bd.y * collisionRadius
			};
			workPoints[2] = new global::UnityEngine.Vector2
			{
				x = vector.x + cd.x * collisionRadius,
				y = vector.y + cd.y * collisionRadius
			};
			global::UnityEngine.Vector2[] array2 = workPointsToOrigin;
			if (array2.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[0] = new global::UnityEngine.Vector2
			{
				x = previousPosition.x - (vector2.x + ad.x * collisionRadius),
				y = previousPosition.y - (vector2.y + ad.y * collisionRadius)
			};
			workPointsToOrigin[1] = new global::UnityEngine.Vector2
			{
				x = previousPosition.x - (vector3.x + bd.x * collisionRadius),
				y = previousPosition.y - (vector3.y + bd.y * collisionRadius)
			};
			workPointsToOrigin[2] = new global::UnityEngine.Vector2
			{
				x = previousPosition.x - (vector.x + cd.x * collisionRadius),
				y = previousPosition.y - (vector.y + cd.y * collisionRadius)
			};
			global::UnityEngine.Vector2[] array3 = workPointsToOrigin;
			int num = array3.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Vector2[] array4 = normals;
			int num2 = array4.Length;
			if (num2 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (1u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (1u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (2u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (2u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float x2 = array3[0].x;
			float y2 = array3[0].y;
			float x3 = array4[0].x;
			float y3 = array4[0].y;
			float x4 = array3[1].x;
			float y4 = array3[1].y;
			float x5 = array4[1].x;
			float y5 = array4[1].y;
			global::UnityEngine.Vector2 vector4 = array3[2];
			global::UnityEngine.Vector2 vector5 = array4[2];
			if (!(((vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5))) ? (vector4.x * vector5.x + vector4.y * vector5.y) : ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5))) <= 1E-05f))
			{
				if ((uint)((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2) >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array5 = workPoints;
				int num3 = array5.Length;
				if ((uint)((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2) + 1 - (int)((ulong)((long)(uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2) + 1) * 2863311531L) >> 33) * 3) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2) + 1 - (int)((ulong)((long)(uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2) + 1) * 2863311531L) >> 33) * 3) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x6 = array4[(!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2].x;
				float y6 = array4[(!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2].y;
				global::UnityEngine.Vector2 vector6 = (newPosition = ClampToSegment(a: array5[(!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2], b: array5[(byte)((byte)((byte)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2) & 0xFF) + (byte)1) - (byte)((byte)(((ulong)((long)(uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2) + 1) * 2863311531L) >> 33) & 0xFFL) * (byte)3))], aO: array3[(!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2], bO: array3[(byte)((byte)((byte)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2) & 0xFF) + (byte)1) - (byte)((byte)(((ulong)((long)(uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5)))) ? (((x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3) ? 1 : 0) & 1) : 2) + 1) * 2863311531L) >> 33) & 0xFFL) * (byte)3))], p: new global::UnityEngine.Vector2
				{
					x = previousPosition.x - ((vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5))) ? (vector4.x * vector5.x + vector4.y * vector5.y) : ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5))) * x6,
					y = previousPosition.y - ((vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5))) ? (vector4.x * vector5.x + vector4.y * vector5.y) : ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5))) * y6
				}));
				float y7;
				float x7;
				if ((float)global::System.Math.Sqrt((vector6.x - previousPosition.x) * (vector6.x - previousPosition.x) + (vector6.y - previousPosition.y) * (vector6.y - previousPosition.y)) > 1E-05f)
				{
					float num4 = (vector6.x - previousPosition.x) / (float)global::System.Math.Sqrt((vector6.x - previousPosition.x) * (vector6.x - previousPosition.x) + (vector6.y - previousPosition.y) * (vector6.y - previousPosition.y));
					y7 = (vector6.y - previousPosition.y) / (float)global::System.Math.Sqrt((vector6.x - previousPosition.x) * (vector6.x - previousPosition.x) + (vector6.y - previousPosition.y) * (vector6.y - previousPosition.y));
					x7 = num4;
				}
				else
				{
					x7 = global::UnityEngine.Vector2.zero.x;
					y7 = global::UnityEngine.Vector2.zero.y;
				}
				hitNormal = new global::UnityEngine.Vector2
				{
					x = x7,
					y = y7
				};
				if ((float)global::System.Math.Sqrt((x - previousPosition.x) * (x - previousPosition.x) + (y - previousPosition.y) * (y - previousPosition.y)) > 1E-05f)
				{
				}
				stopT = 1f;
			}
			return !(((vector4.x * vector5.x + vector4.y * vector5.y > ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5))) ? (vector4.x * vector5.x + vector4.y * vector5.y) : ((!(x4 * x5 + y4 * y5 > x2 * x3 + y2 * y3)) ? (x2 * x3 + y2 * y3) : (x4 * x5 + y4 * y5))) <= 1E-05f);
		}

		public global::UnityEngine.Vector2 ConstrainCircleToBounds(global::UnityEngine.Vector2 origin, float radius)
		{
			bool flag = ForceCircleInside(origin, radius, out var newOrigin);
			return newOrigin;
		}

		public bool ForceCircleInside(global::UnityEngine.Vector2 origin, float radius, out global::UnityEngine.Vector2 newOrigin)
		{
			global::UnityEngine.Vector2[] array = workPoints;
			if (array == null)
			{
				RecacheData();
				array = workPoints;
			}
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Vector2 vector = pointC;
			global::UnityEngine.Vector2 ad = shrinker.ad;
			global::UnityEngine.Vector2 vector2 = pointA;
			global::UnityEngine.Vector2 vector3 = pointB;
			global::UnityEngine.Vector2 bd = shrinker.bd;
			global::UnityEngine.Vector2 cd = shrinker.cd;
			array[0] = new global::UnityEngine.Vector2
			{
				x = vector2.x + ad.x * radius,
				y = vector2.y + ad.y * radius
			};
			workPoints[1] = new global::UnityEngine.Vector2
			{
				x = vector3.x + bd.x * radius,
				y = vector3.y + bd.y * radius
			};
			workPoints[2] = new global::UnityEngine.Vector2
			{
				x = vector.x + cd.x * radius,
				y = vector.y + cd.y * radius
			};
			global::UnityEngine.Vector2[] array2 = workPointsToOrigin;
			if (array2.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[0] = new global::UnityEngine.Vector2
			{
				x = origin.x - (vector2.x + ad.x * radius),
				y = origin.y - (vector2.y + ad.y * radius)
			};
			workPointsToOrigin[1] = new global::UnityEngine.Vector2
			{
				x = origin.x - (vector3.x + bd.x * radius),
				y = origin.y - (vector3.y + bd.y * radius)
			};
			workPointsToOrigin[2] = new global::UnityEngine.Vector2
			{
				x = origin.x - (vector.x + cd.x * radius),
				y = origin.y - (vector.y + cd.y * radius)
			};
			global::UnityEngine.Vector2[] array3 = workPointsToOrigin;
			int num = array3.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Vector2[] array4 = normals;
			int num2 = array4.Length;
			if (num2 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (1u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (1u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (2u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (2u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float x = array3[0].x;
			float y = array3[0].y;
			float x2 = array4[0].x;
			float y2 = array4[0].y;
			float x3 = array3[1].x;
			float y3 = array3[1].y;
			float x4 = array4[1].x;
			float y4 = array4[1].y;
			global::UnityEngine.Vector2 vector4 = array3[2];
			global::UnityEngine.Vector2 vector5 = array4[2];
			global::UnityEngine.Vector2 vector6;
			if (((vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4))) ? (vector4.x * vector5.x + vector4.y * vector5.y) : ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4))) <= 0f)
			{
				vector6 = origin;
			}
			else
			{
				if ((uint)((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2) >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2[] array5 = workPoints;
				int num3 = array5.Length;
				if ((uint)((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2) + 1 - (int)((ulong)((long)(uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2) + 1) * 2863311531L) >> 33) * 3) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2) + 1 - (int)((ulong)((long)(uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2) + 1) * 2863311531L) >> 33) * 3) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x5 = array4[(!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2].x;
				float y5 = array4[(!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2].y;
				vector6 = ClampToSegment(a: array5[(!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2], b: array5[(byte)((byte)((byte)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2) & 0xFF) + (byte)1) - (byte)((byte)(((ulong)((long)(uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2) + 1) * 2863311531L) >> 33) & 0xFFL) * (byte)3))], aO: array3[(!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2], bO: array3[(byte)((byte)((byte)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2) & 0xFF) + (byte)1) - (byte)((byte)(((ulong)((long)(uint)(((!(vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4)))) ? (((x3 * x4 + y3 * y4 > x * x2 + y * y2) ? 1 : 0) & 1) : 2) + 1) * 2863311531L) >> 33) & 0xFFL) * (byte)3))], p: new global::UnityEngine.Vector2
				{
					x = origin.x - ((vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4))) ? (vector4.x * vector5.x + vector4.y * vector5.y) : ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4))) * x5,
					y = origin.y - ((vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4))) ? (vector4.x * vector5.x + vector4.y * vector5.y) : ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4))) * y5
				});
			}
			newOrigin = vector6;
			return !(((vector4.x * vector5.x + vector4.y * vector5.y > ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4))) ? (vector4.x * vector5.x + vector4.y * vector5.y) : ((!(x3 * x4 + y3 * y4 > x * x2 + y * y2)) ? (x * x2 + y * y2) : (x3 * x4 + y3 * y4))) <= 0f);
		}

		private static global::UnityEngine.Vector2 ClampToSegment(global::UnityEngine.Vector2 p, global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b, global::UnityEngine.Vector2 aO, global::UnityEngine.Vector2 bO)
		{
			float y;
			float x2;
			if (aO.x * (b.x - a.x) + aO.y * (b.y - a.y) < 0f)
			{
				float x = a.x;
				y = a.y;
				x2 = x;
			}
			else
			{
				float num = ((!((b.x - a.x) * bO.x + (b.y - a.y) * bO.y > 0f)) ? p.x : b.x);
				y = ((!((b.x - a.x) * bO.x + (b.y - a.y) * bO.y > 0f)) ? p.y : b.y);
				x2 = num;
			}
			return new global::UnityEngine.Vector2
			{
				x = x2,
				y = y
			};
		}
	}
}
