using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Mysekai
{
	public struct GridBound
	{
		public static readonly GridBound Zero;

		public readonly GridPosition Min;

		public readonly GridPosition Max;

		public readonly global::UnityEngine.Vector3Int TileCount;

		public GridBound(global::UnityEngine.Vector3Int tileCount)
		{
			Min = GridPosition.Zero;
			GridPosition zero = GridPosition.Zero;
			GridPosition gridPosition = default;
			Max = zero + new GridPosition(tileCount.x + -1, tileCount.y + -1, tileCount.z + -1);
			TileCount = tileCount;
		}

		public GridBound(GridPosition position, global::UnityEngine.Vector3Int tileCount)
		{
			Min = position;
			GridPosition gridPosition = default;
			Max = position + new GridPosition(tileCount.x + -1, tileCount.y + -1, tileCount.z + -1);
			TileCount = tileCount;
		}

		public GridBound(GridPosition min, GridPosition max)
		{
			Min = min;
			Max = max;
			TileCount = new global::UnityEngine.Vector3Int(max.X - min.X + 1, max.Y - min.Y + 1, max.Z - min.Z + 1);
		}

		public bool IntersectsXZ(global::UnityEngine.Vector2Int point)
		{
			sbyte x = Max.X;
			if (point.x <= x)
			{
				sbyte x2 = Min.X;
				if (point.x < x2)
				{
					return false;
				}
				sbyte z = Max.Z;
				if (point.y > z)
				{
					return false;
				}
				sbyte z2 = Min.Z;
				return point.y >= z2;
			}
			return false;
		}

		public static GridBound Merge(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.GridBound> highlightBounds)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.GridBound> enumerator = highlightBounds.GetEnumerator();
			global::UnityEngine.Vector3Int vector3Int = new global::UnityEngine.Vector3Int(int.MaxValue, int.MaxValue, int.MaxValue);
			global::UnityEngine.Vector3Int tileIndex = new global::UnityEngine.Vector3Int(int.MinValue, int.MinValue, int.MinValue);
			global::UnityEngine.Vector3Int tileIndex2 = vector3Int;
			int num = int.MinValue;
			int num2 = int.MinValue;
			int num3 = int.MinValue;
			int num4 = int.MaxValue;
			int num5 = int.MaxValue;
			int num6 = int.MaxValue;
			try
			{
				while (true)
				{
					global::UnityEngine.Vector3Int vector3Int2 = new global::UnityEngine.Vector3Int(int.MaxValue, int.MaxValue, int.MaxValue);
					global::UnityEngine.Vector3Int vector3Int3 = new global::UnityEngine.Vector3Int(int.MinValue, int.MinValue, int.MinValue);
					if (!enumerator.MoveNext())
					{
						break;
					}
					GridBound current = enumerator.Current;
					num6 = global::System.Math.Min(num6, current.Min.X);
					vector3Int2 = new global::UnityEngine.Vector3Int(num6, num5, num4);
					num5 = global::System.Math.Min(num5, current.Min.Y);
					vector3Int2 = new global::UnityEngine.Vector3Int(num6, num5, num4);
					num4 = global::System.Math.Min(num4, current.Min.Z);
					vector3Int2 = new global::UnityEngine.Vector3Int(num6, num5, num4);
					num3 = global::System.Math.Max(num3, current.Max.X);
					vector3Int2 = new global::UnityEngine.Vector3Int(num6, num5, num4);
					vector3Int3 = new global::UnityEngine.Vector3Int(num3, num2, num);
					num2 = global::System.Math.Max(num2, current.Max.Y);
					vector3Int2 = new global::UnityEngine.Vector3Int(num6, num5, num4);
					vector3Int3 = new global::UnityEngine.Vector3Int(num3, num2, num);
					num = global::System.Math.Max(num, current.Max.Z);
					global::UnityEngine.Vector3Int vector3Int4 = new global::UnityEngine.Vector3Int(num6, num5, num4);
					tileIndex = new global::UnityEngine.Vector3Int(num3, num2, num);
					tileIndex2 = vector3Int4;
				}
			}
			finally
			{
				enumerator?.Dispose();
			}
			GridPosition gridPosition = default;
			gridPosition = new GridPosition(tileIndex2);
			GridPosition gridPosition2 = default;
			gridPosition2 = new GridPosition(tileIndex);
			GridBound gridBound = default;
			return new GridBound(gridPosition, gridPosition2);
		}

		public bool IntersectsXY(global::UnityEngine.Vector2Int point)
		{
			sbyte x = Max.X;
			if (point.x <= x)
			{
				sbyte x2 = Min.X;
				if (point.x < x2)
				{
					return false;
				}
				sbyte y = Max.Y;
				if (point.y > y)
				{
					return false;
				}
				sbyte y2 = Min.Y;
				return point.y >= y2;
			}
			return false;
		}

		public GridPosition GetCenter()
		{
			sbyte x = Min.X;
			sbyte x2 = Max.X;
			sbyte y = Min.Y;
			sbyte y2 = Max.Y;
			sbyte z = Min.Z;
			sbyte z2 = Max.Z;
			GridPosition gridPosition = default;
			return new GridPosition((int)((uint)(x2 + x + (int)(((uint)(x2 + x) >> 15) & 1)) >> 1 << 1) >> 1, (int)((uint)(y2 + y + (int)(((uint)(y2 + y) >> 15) & 1)) >> 1 << 1) >> 1, (int)((uint)(z2 + z + (int)(((uint)(z2 + z) >> 15) & 1)) >> 1 << 1) >> 1);
		}

		public GridBound Clone()
		{
			GridPosition min = Min;
			GridPosition max = Max;
			GridBound gridBound = default;
			return new GridBound(min, max);
		}

		static GridBound()
		{
			GridPosition zero = GridPosition.Zero;
			global::UnityEngine.Vector3Int zero2 = global::UnityEngine.Vector3Int.zero;
			GridBound gridBound = default;
			Zero = new GridBound(zero, zero2);
		}
	}
}
