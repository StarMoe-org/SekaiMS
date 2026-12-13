using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiCollisionBox2D
	{
		public global::UnityEngine.Vector2 Center { get; internal set; }

		public global::UnityEngine.Vector2 HalfExtend { get; private set; }

		public float Rotation { get; private set; }

		public MysekaiCollisionBox2D()
		{
			Center = global::UnityEngine.Vector2.zero;
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			Rotation = 0f;
			HalfExtend = zero;
		}

		public MysekaiCollisionBox2D(global::UnityEngine.Vector2 center, global::UnityEngine.Vector2 halfExtend, float rotation)
		{
			Center = center;
			HalfExtend = halfExtend;
			Rotation = rotation;
		}

		public MysekaiCollisionBox2D(global::UnityEngine.Vector3 center, global::UnityEngine.Vector2 halfExtend, float rotation)
		{
			Center = new global::UnityEngine.Vector2
			{
				x = center.x,
				y = center.z
			};
			HalfExtend = halfExtend;
			Rotation = rotation;
		}

		private LineSegment2D GetOrientedRectangleEdge(Direction dir)
		{
			float num = HalfExtend.x;
			float num2 = HalfExtend.y;
			float num6;
			float num7;
			if (dir <= Direction.Right)
			{
				switch (dir)
				{
				case Direction.Right:
					num6 = -num2;
					num7 = num;
					break;
				case Direction.Back:
				{
					float num10 = -num2;
					float num11 = -num;
					num6 = -num2;
					num7 = num11;
					num2 = num10;
					break;
				}
				case Direction.Left:
				{
					float num8 = -num;
					float num9 = num;
					num6 = num2;
					num7 = num9;
					num = num8;
					break;
				}
				default:
				{
					float num3 = -num;
					float num4 = -num2;
					float num5 = -num;
					num6 = num2;
					num7 = num5;
					num2 = num4;
					num = num3;
					break;
				}
				}
			}
			else
			{
				num6 = num2;
				num7 = num;
			}
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(Rotation * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
			float x = Center.x;
			float y = Center.y;
			return new LineSegment2D
			{
				Point1 = 
				{
					x = x + (num * cosine - num2 * sine),
					y = y + (num * sine + num2 * cosine)
				},
				Point2 = 
				{
					x = x + (num7 * cosine - num6 * sine),
					y = y + (num7 * sine + num6 * cosine)
				}
			};
		}

		private global::UnityEngine.Vector2 GetRotateVector(global::UnityEngine.Vector2 vec)
		{
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(Rotation * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
			return new global::UnityEngine.Vector2
			{
				x = vec.x * cosine - vec.y * sine,
				y = vec.x * sine + vec.y * cosine
			};
		}

		public void SetCenter(global::UnityEngine.Vector3 center)
		{
			Center = new global::UnityEngine.Vector2
			{
				x = center.x,
				y = center.z
			};
		}

		public void SetupHalfExtend(global::UnityEngine.Vector2 halfExtend)
		{
			HalfExtend = halfExtend;
		}

		public void SetRotation(float rotation)
		{
			Rotation = rotation;
		}

		public bool IsOrientedRectangleCollide(MysekaiCollisionBox2D other)
		{
			if (!IsSeparatingAxisForOrientedRectangle(GetOrientedRectangleEdge(Direction.Left), other))
			{
				if (IsSeparatingAxisForOrientedRectangle(GetOrientedRectangleEdge(Direction.Right), other))
				{
					return false;
				}
				if (IsSeparatingAxisForOrientedRectangle(other.GetOrientedRectangleEdge(Direction.Left), this))
				{
					return false;
				}
				return !IsSeparatingAxisForOrientedRectangle(other.GetOrientedRectangleEdge(Direction.Right), this);
			}
			return false;
		}

		private bool IsSeparatingAxisForOrientedRectangle(LineSegment2D axis, MysekaiCollisionBox2D collisionBox)
		{
			LineSegment2D orientedRectangleEdge = collisionBox.GetOrientedRectangleEdge(Direction.Front);
			LineSegment2D orientedRectangleEdge2 = collisionBox.GetOrientedRectangleEdge(Direction.Back);
			(float, float) projectSegment = GetProjectSegment(axis, new global::UnityEngine.Vector2
			{
				x = axis.Point1.x - axis.Point2.x,
				y = axis.Point1.y - axis.Point2.y
			});
			(float, float) projectSegment2 = GetProjectSegment(orientedRectangleEdge, new global::UnityEngine.Vector2
			{
				x = axis.Point1.x - axis.Point2.x,
				y = axis.Point1.y - axis.Point2.y
			});
			(float, float) projectSegment3 = GetProjectSegment(orientedRectangleEdge2, new global::UnityEngine.Vector2
			{
				x = axis.Point1.x - axis.Point2.x,
				y = axis.Point1.y - axis.Point2.y
			});
			(float, float) tuple = default;
			float item = default;
			if (!(projectSegment2.Item1 < projectSegment3.Item1))
			{
				(item, _) = projectSegment3;
			}
			else
			{
				(item, _) = projectSegment2;
			}
			tuple = (item, (!(projectSegment2.Item2 > projectSegment3.Item2)) ? projectSegment3.Item2 : projectSegment2.Item2);
			return (projectSegment.Item2 < tuple.Item1) | (tuple.Item2 < projectSegment.Item1);
		}

		private bool IsOverlapping((float, float) axisRange, (float, float) rProjection)
		{
			return !(axisRange.Item2 < rProjection.Item1) && !(rProjection.Item2 < axisRange.Item1);
		}

		private (float, float) GetProjectSegment(LineSegment2D segment, global::UnityEngine.Vector2 axis)
		{
			(float, float) result = default;
			result = ((!(segment.Point1.x * axis.x + segment.Point1.y * axis.y < segment.Point2.x * axis.x + segment.Point2.y * axis.y)) ? (segment.Point2.x * axis.x + segment.Point2.y * axis.y) : (segment.Point1.x * axis.x + segment.Point1.y * axis.y), (!(segment.Point1.x * axis.x + segment.Point1.y * axis.y > segment.Point2.x * axis.x + segment.Point2.y * axis.y)) ? (segment.Point2.x * axis.x + segment.Point2.y * axis.y) : (segment.Point1.x * axis.x + segment.Point1.y * axis.y));
			return result;
		}
	}
}
