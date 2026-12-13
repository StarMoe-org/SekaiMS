using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public struct GridPosition
	{
		public static readonly GridPosition INVALID_VALUE = new GridPosition
		{
			IsInvalid = true
		};

		public static readonly GridPosition Zero;

		public static readonly GridPosition One;

		public static readonly GridPosition Up;

		public static readonly GridPosition Down;

		public static readonly GridPosition Left;

		public static readonly GridPosition Right;

		public static readonly GridPosition Forward;

		public static readonly GridPosition Back;

		public bool IsInvalid { get; private set; }

		public sbyte X { get; set; }

		public sbyte Y { get; set; }

		public sbyte Z { get; set; }

		public float Magnitude
		{
			get
			{
				sbyte b = X;
				sbyte b2 = Y;
				sbyte b3 = Z;
				return (float)global::System.Math.Sqrt((float)b * (float)b + (float)b2 * (float)b2 + (float)b3 * (float)b3);
			}
		}

		public GridPosition(int x, int y, int z)
		{
			this = default;
			this.X = (sbyte)(byte)(x & 0xFF);
			this.Y = (sbyte)(byte)(y & 0xFF);
			this.Z = (sbyte)(byte)(z & 0xFF);
		}

		public GridPosition(global::UnityEngine.Vector3Int tileIndex)
		{
			this = default;
			this.X = (sbyte)(byte)(tileIndex.x & 0xFF);
			this.Y = (sbyte)(byte)(tileIndex.y & 0xFF);
			this.Z = (sbyte)(byte)(tileIndex.z & 0xFF);
		}

		public GridPosition(GridPosition origin)
		{
			this = default;
			this.X = origin.X;
			this.Y = origin.Y;
			this.Z = origin.Z;
		}

		public GridPosition(sbyte x, int y, sbyte z)
		{
			this = default;
			this.X = x;
			this.Y = (sbyte)(byte)(y & 0xFF);
			this.Z = z;
		}

		public GridPosition(sbyte x, sbyte y, sbyte z)
		{
			this = default;
			this.X = x;
			this.Y = y;
			this.Z = z;
		}

		public override int GetHashCode()
		{
			sbyte item = Z;
			sbyte item2 = Y;
			sbyte item3 = X;
			(sbyte, sbyte, sbyte) tuple = default;
			return (item3, item2, item).GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is GridPosition)
			{
				GridPosition gridPosition = (GridPosition)obj;
				return this == gridPosition;
			}
			return false;
		}

		public static GridPosition operator +(GridPosition a, GridPosition b)
		{
			GridPosition gridPosition = default;
			return new GridPosition(b.X + a.X, b.Y + a.Y, b.Z + a.Z);
		}

		public static GridPosition operator -(GridPosition a, GridPosition b)
		{
			GridPosition gridPosition = default;
			return new GridPosition(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
		}

		public static bool operator ==(GridPosition a, GridPosition b)
		{
			if ((byte)a.X == (byte)b.X && (byte)a.Y == (byte)b.Y && (byte)a.Z == (byte)b.Z)
			{
				return !a.IsInvalid ^ b.IsInvalid;
			}
			return false;
		}

		public static bool operator !=(GridPosition a, GridPosition b)
		{
			return !(a == b);
		}

		static GridPosition()
		{
			global::UnityEngine.Vector3Int zero = global::UnityEngine.Vector3Int.zero;
			GridPosition gridPosition = default;
			Zero = new GridPosition(zero);
			global::UnityEngine.Vector3Int one = global::UnityEngine.Vector3Int.one;
			GridPosition gridPosition2 = default;
			One = new GridPosition(one);
			global::UnityEngine.Vector3Int up = global::UnityEngine.Vector3Int.up;
			GridPosition gridPosition3 = default;
			Up = new GridPosition(up);
			global::UnityEngine.Vector3Int down = global::UnityEngine.Vector3Int.down;
			GridPosition gridPosition4 = default;
			Down = new GridPosition(down);
			global::UnityEngine.Vector3Int left = global::UnityEngine.Vector3Int.left;
			GridPosition gridPosition5 = default;
			Left = new GridPosition(left);
			global::UnityEngine.Vector3Int right = global::UnityEngine.Vector3Int.right;
			GridPosition gridPosition6 = default;
			Right = new GridPosition(right);
			global::UnityEngine.Vector3Int forward = global::UnityEngine.Vector3Int.forward;
			GridPosition gridPosition7 = default;
			Forward = new GridPosition(forward);
			global::UnityEngine.Vector3Int back = global::UnityEngine.Vector3Int.back;
			GridPosition gridPosition8 = default;
			Back = new GridPosition(back);
		}
	}
}
