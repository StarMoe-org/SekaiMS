using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public struct FieldPosition
	{
		public float X { get; set; }

		public float Y { get; set; }

		public float Z { get; set; }

		public float Magnitude
		{
			get
			{
				float num = X;
				float num2 = Y;
				float num3 = Z;
				return (float)global::System.Math.Sqrt(num * num + num2 * num2 + num3 * num3);
			}
		}

		public FieldPosition(float x, float y, float z)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
		}

		public FieldPosition(global::UnityEngine.Vector3 pos)
		{
			this.X = pos.x;
			this.Y = pos.y;
			this.Z = pos.z;
		}

		public static FieldPosition FromRaycastHit(global::UnityEngine.RaycastHit hit, global::UnityEngine.Vector3 ownerPosition)
		{
			global::UnityEngine.Vector3 point = ((global::UnityEngine.RaycastHit)hit).point;
			return new FieldPosition
			{
				X = point.x - ownerPosition.x,
				Y = point.y - ownerPosition.y,
				Z = point.z - ownerPosition.z
			};
		}

		public GridPosition ToGridPosition()
		{
			float num = X;
			float num2 = Y;
			float num3 = Z;
			float x = MysekaiConstants.TILE_SIZE.x;
			float y = MysekaiConstants.TILE_SIZE.y;
			float z = MysekaiConstants.TILE_SIZE.z;
			GridPosition result = default;
			int x2;
			if ((float)global::System.Math.Floor(num / x) == float.PositiveInfinity)
			{
				x2 = int.MinValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Floor(num / x);
				x2 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			float num5 = 0f;
			float num6 = num2;
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			int y2;
			if ((float)global::System.Math.Floor(((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : ((!(num6 > num5)) ? num5 : num6)))))) / y) == float.PositiveInfinity)
			{
				y2 = int.MinValue;
			}
			else
			{
				float num9 = 0f;
				float num10 = num2;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				float num13 = (float)global::System.Math.Floor(((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10)))))) / y);
				y2 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
			}
			int z2;
			if ((float)global::System.Math.Floor(num3 / z) == float.PositiveInfinity)
			{
				z2 = int.MinValue;
			}
			else
			{
				float num14 = (float)global::System.Math.Floor(num3 / z);
				z2 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
			}
			result = new GridPosition(x2, y2, z2);
			return result;
		}

		public global::UnityEngine.Vector3 ToVector3()
		{
			float x = X;
			float y = Y;
			float z = Z;
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public override int GetHashCode()
		{
			float item = X;
			float item2 = Y;
			float item3 = Z;
			(float, float, float) tuple = default;
			return (item, item2, item3).GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is FieldPosition)
			{
				FieldPosition fieldPosition = (FieldPosition)obj;
				return this == fieldPosition;
			}
			return false;
		}

		public static FieldPosition operator +(FieldPosition a, FieldPosition b)
		{
			return new FieldPosition
			{
				X = a.X + b.X,
				Y = a.Y + b.Y,
				Z = a.Z + b.Z
			};
		}

		public static FieldPosition operator -(FieldPosition a, FieldPosition b)
		{
			return new FieldPosition
			{
				X = a.X - b.X,
				Y = a.Y - b.Y,
				Z = a.Z - b.Z
			};
		}

		public static bool operator ==(FieldPosition a, FieldPosition b)
		{
			if (global::System.Math.Abs(a.X - b.X) < float.Epsilon && global::System.Math.Abs(a.Y - b.Y) < float.Epsilon)
			{
				return global::System.Math.Abs(a.Z - b.Z) < float.Epsilon;
			}
			return false;
		}

		public static bool operator !=(FieldPosition a, FieldPosition b)
		{
			return !(a == b);
		}
	}
}
