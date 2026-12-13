using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class FieldUtility
	{
		private static readonly global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.Direction, (double cos, double sin)> PrecomputedTrigValues;

		private static int CalcAdjustSizeX(global::UnityEngine.Vector3Int size)
		{
			if (size.x == size.z)
			{
				return global::System.Math.Min(size.x, 2);
			}
			return (((size.x & 1) | (int)((uint)size.x >> 31 << 31)) == 1) ? 1 : 2;
		}

		private static int CalcAdjustSizeZ(global::UnityEngine.Vector3Int size)
		{
			if (size.x == size.z)
			{
				return global::System.Math.Min(size.x, 2);
			}
			return (((size.z & 1) | (int)((uint)size.z >> 31 << 31)) == 1) ? 1 : 2;
		}

		public static FieldPosition ConvertGridToField(GridPosition pos, global::UnityEngine.Vector3Int size, Direction dir)
		{
			return ConvertGridToField(pos, ConvertGridSize(size, dir));
		}

		public static FieldPosition ConvertGridToField(GridPosition pos, global::UnityEngine.Vector3Int size)
		{
			FieldPosition fieldPosition = pos.ToFieldPosition();
			int num = CalcAdjustSizeX(size);
			int num2 = CalcAdjustSizeZ(size);
			float z = MysekaiConstants.TILE_SIZE.z;
			float x = MysekaiConstants.TILE_SIZE.x;
			FieldPosition fieldPosition2 = default;
			return new FieldPosition(fieldPosition.X - x * 0.5f * (float)num, fieldPosition.Y, fieldPosition.Z + z * 0.5f * (float)num2);
		}

		public static GridPosition ConvertFieldToGrid(FieldPosition pos, global::UnityEngine.Vector3Int size)
		{
			int num = CalcAdjustSizeX(size);
			int num2 = CalcAdjustSizeZ(size);
			float z = MysekaiConstants.TILE_SIZE.z;
			float x = MysekaiConstants.TILE_SIZE.x;
			FieldPosition fieldPosition = default;
			return new FieldPosition(pos.X + x * 0.5f * (float)num, pos.Y, pos.Z - z * 0.5f * (float)num2).ToGridPosition();
		}

		public static GridBound ConvertGridToGridBound(GridPosition axis, global::UnityEngine.Vector3Int size)
		{
			FieldPosition fieldPosition = ConvertGridToField(axis, size);
			float x = MysekaiConstants.TILE_SIZE.x;
			float z = MysekaiConstants.TILE_SIZE.z;
			FieldPosition fieldPosition2 = default;
			GridPosition position = new FieldPosition(fieldPosition.X - x * (float)size.x * 0.5f, fieldPosition.Y, fieldPosition.Z - z * (float)size.z * 0.5f).ToGridPosition();
			GridBound gridBound = default;
			return new GridBound(position, size);
		}

		public static global::UnityEngine.Vector3Int GridSizeToVector3Int(global::Sekai.ApiData.MasterMysekaiFixture.MasterGridSize gridSize)
		{
			return new global::UnityEngine.Vector3Int(z: gridSize.depth, y: gridSize.height, x: gridSize.width);
		}

		public static global::UnityEngine.Vector3Int ConvertGridSize(global::UnityEngine.Vector3Int size, Direction dir)
		{
			if (dir <= Direction.Right)
			{
				switch (dir)
				{
				default:
					return size;
				case Direction.Front:
					return size;
				case Direction.Back:
					return size;
				case Direction.Left:
				case Direction.Right:
					return new global::UnityEngine.Vector3Int(size.z, size.y, size.x);
				}
			}
			throw new global::System.InvalidOperationException();
		}

		public static Direction ConvertAngleToDirection(global::UnityEngine.Vector3 rotation)
		{
			int num;
			if ((float)global::System.Math.Ceiling(rotation.y / 90f) == float.PositiveInfinity)
			{
				num = 0;
			}
			else
			{
				float num2 = (float)global::System.Math.Ceiling(rotation.y / 90f);
				num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			return (Direction)(num & 0xFF);
		}

		public static Direction ConvertAngleToDirection(float rotY)
		{
			int num;
			if ((float)global::System.Math.Ceiling(rotY) == float.PositiveInfinity)
			{
				num = 63;
			}
			else
			{
				float num2 = (float)global::System.Math.Ceiling(rotY);
				uint num3 = (uint)((ulong)(((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num4 = (float)global::System.Math.Ceiling(rotY);
				int num5 = (int)((uint)((int)num3 + ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0)) >> 6 << 6) >> 6;
				float num6 = (float)global::System.Math.Ceiling(rotY);
				uint num7 = (uint)((ulong)(((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num8 = (float)global::System.Math.Ceiling(rotY);
				num = num5 + (int)((uint)((int)num7 + ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0)) >> 31);
			}
			return (Direction)(num & 0xFF);
		}

		public static GridPosition ConvertPositionToWallPosition(MysekaiLayoutType wallType, GridPosition position)
		{
			GridPosition result;
			if (wallType <= MysekaiLayoutType.wall_back)
			{
				if (wallType != MysekaiLayoutType.wall_front)
				{
					if (wallType != MysekaiLayoutType.wall_back)
					{
						result = position;
					}
					else
					{
						int x = position.X;
						result = default;
						result = new GridPosition(x, position.Y, 0);
					}
				}
				else
				{
					int x = (sbyte)((byte)position.X ^ (byte)0xFF);
					result = default;
					result = new GridPosition(x, position.Y, 0);
				}
			}
			else if (wallType != MysekaiLayoutType.wall_right)
			{
				if (wallType != MysekaiLayoutType.wall_left)
				{
					result = position;
				}
				else
				{
					int x = position.Z;
					result = default;
					result = new GridPosition(x, position.Y, 0);
				}
			}
			else
			{
				int x = (sbyte)((byte)position.Z ^ (byte)0xFF);
				result = default;
				result = new GridPosition(x, position.Y, 0);
			}
			return result;
		}

		public static GridPosition ConvertWallPositionToPosition(MysekaiLayoutType wallType, GridPosition wallPosition, int siteId)
		{
			global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(siteId, MysekaiLayoutType.floor, MysekaiUtility.GetMysekaiRank());
			GridPosition result;
			if (masterMysekaiSiteLayout == null)
			{
				result = wallPosition;
			}
			else
			{
				int width = masterMysekaiSiteLayout.width;
				int depth = masterMysekaiSiteLayout.depth;
				if (wallType <= MysekaiLayoutType.wall_back)
				{
					if (wallType != MysekaiLayoutType.wall_front)
					{
						if (wallType != MysekaiLayoutType.wall_back)
						{
							return wallPosition;
						}
						int num = (depth & 1) | (int)((uint)depth >> 31 << 31);
						sbyte num2 = wallPosition.X;
						int z = ((num == 1) ? (((int)((uint)((depth < 0) ? (depth + 1) : depth) >> 1 << 1) >> 1) + 1) : ((int)((uint)((depth < 0) ? (depth + 1) : depth) >> 1 << 1) >> 1));
						int x = num2;
						result = default;
						result = new GridPosition(x, wallPosition.Y, z);
					}
					else
					{
						int num3 = (depth & 1) | (int)((uint)depth >> 31 << 31);
						sbyte num4 = (sbyte)((byte)wallPosition.X ^ (byte)0xFF);
						int z = 0 - ((num3 == 1) ? (((int)((uint)((depth < 0) ? (depth + 1) : depth) >> 1 << 1) >> 1) + 1) : ((int)((uint)((depth < 0) ? (depth + 1) : depth) >> 1 << 1) >> 1));
						int x = num4;
						result = default;
						result = new GridPosition(x, wallPosition.Y, z);
					}
				}
				else if (wallType != MysekaiLayoutType.wall_right)
				{
					if (wallType != MysekaiLayoutType.wall_left)
					{
						return wallPosition;
					}
					int num5 = 0 - ((((width & 1) | (int)((uint)width >> 31 << 31)) == 1) ? (((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1) + 1) : ((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1));
					int z = wallPosition.X;
					int x = num5;
					result = default;
					result = new GridPosition(x, wallPosition.Y, z);
				}
				else
				{
					int num6 = ((((width & 1) | (int)((uint)width >> 31 << 31)) == 1) ? (((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1) + 1) : ((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1));
					int z = (sbyte)((byte)wallPosition.X ^ (byte)0xFF);
					int x = num6;
					result = default;
					result = new GridPosition(x, wallPosition.Y, z);
				}
			}
			return result;
		}

		public static GridPosition AdjustWallPosition(MysekaiLayoutType wallType, GridPosition position, int siteId)
		{
			global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(siteId, MysekaiLayoutType.floor, MysekaiUtility.GetMysekaiRank());
			GridPosition result;
			if (masterMysekaiSiteLayout == null)
			{
				result = position;
			}
			else
			{
				int width = masterMysekaiSiteLayout.width;
				int depth = masterMysekaiSiteLayout.depth;
				if (wallType <= MysekaiLayoutType.wall_back)
				{
					if (wallType != MysekaiLayoutType.wall_front)
					{
						if (wallType != MysekaiLayoutType.wall_back)
						{
							return position;
						}
						int num = (depth & 1) | (int)((uint)depth >> 31 << 31);
						sbyte num2 = position.X;
						int z = ((num == 1) ? (((int)((uint)((depth < 0) ? (depth + 1) : depth) >> 1 << 1) >> 1) + 1) : ((int)((uint)((depth < 0) ? (depth + 1) : depth) >> 1 << 1) >> 1));
						int x = num2;
						result = default;
						result = new GridPosition(x, position.Y, z);
					}
					else
					{
						int num3 = (depth & 1) | (int)((uint)depth >> 31 << 31);
						sbyte num4 = position.X;
						int z = 0 - ((num3 == 1) ? (((int)((uint)((depth < 0) ? (depth + 1) : depth) >> 1 << 1) >> 1) + 1) : ((int)((uint)((depth < 0) ? (depth + 1) : depth) >> 1 << 1) >> 1));
						int x = num4;
						result = default;
						result = new GridPosition(x, position.Y, z);
					}
				}
				else if (wallType != MysekaiLayoutType.wall_right)
				{
					if (wallType != MysekaiLayoutType.wall_left)
					{
						return position;
					}
					int num5 = 0 - ((((width & 1) | (int)((uint)width >> 31 << 31)) == 1) ? (((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1) + 1) : ((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1));
					int z = position.Z;
					int x = num5;
					result = default;
					result = new GridPosition(x, position.Y, z);
				}
				else
				{
					int num6 = ((((width & 1) | (int)((uint)width >> 31 << 31)) == 1) ? (((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1) + 1) : ((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1));
					int z = position.Z;
					int x = num6;
					result = default;
					result = new GridPosition(x, position.Y, z);
				}
			}
			return result;
		}

		public static GridBound CreateGridBound(GridPosition from, GridPosition to)
		{
			GridPosition iNVALID_VALUE = GridPosition.INVALID_VALUE;
			GridBound result;
			if (!(from == iNVALID_VALUE))
			{
				GridPosition iNVALID_VALUE2 = GridPosition.INVALID_VALUE;
				if (to == iNVALID_VALUE2)
				{
					result = GridBound.Zero;
				}
				else
				{
					GridPosition min = default;
					min = new GridPosition((int)((from.X >= to.X) ? to.X : from.X), (int)((from.Y >= to.Y) ? to.Y : from.Y), (int)((from.Z >= to.Z) ? to.Z : from.Z));
					GridPosition max = default;
					max = new GridPosition((int)((from.X <= to.X) ? to.X : from.X), (int)((from.Y <= to.Y) ? to.Y : from.Y), (int)((from.Z <= to.Z) ? to.Z : from.Z));
					result = default;
					result = new GridBound(min, max);
				}
			}
			else
			{
				result = GridBound.Zero;
			}
			return result;
		}

		public static global::UnityEngine.Vector3Int RotateVector3Int(global::UnityEngine.Vector3Int position, Direction direction)
		{
			if (PrecomputedTrigValues.TryGetValue(direction, out (double, double) value))
			{
				double num3;
				if (!(value.Item1 * (double)position.x - value.Item2 * (double)position.z >= 0.0))
				{
					if (((value.Item1 * (double)position.x - value.Item2 * (double)position.z != global::System.Math.Truncate(value.Item1 * (double)position.x - value.Item2 * (double)position.z)) ? (value.Item1 * (double)position.x - value.Item2 * (double)position.z - global::System.Math.Truncate(value.Item1 * (double)position.x - value.Item2 * (double)position.z)) : ((value.Item1 * (double)position.x - value.Item2 * (double)position.z == 0.0) ? (value.Item1 * (double)position.x - value.Item2 * (double)position.z) : ((!(value.Item1 * (double)position.x - value.Item2 * (double)position.z < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num = -1.0;
						double num2 = global::System.Math.Truncate(value.Item1 * (double)position.x - value.Item2 * (double)position.z);
						num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(value.Item1 * (double)position.x - value.Item2 * (double)position.z) + num) : global::System.Math.Truncate(value.Item1 * (double)position.x - value.Item2 * (double)position.z));
					}
					else
					{
						num3 = global::System.Math.Ceiling(value.Item1 * (double)position.x - value.Item2 * (double)position.z + -0.5);
					}
				}
				else if (((value.Item1 * (double)position.x - value.Item2 * (double)position.z != global::System.Math.Truncate(value.Item1 * (double)position.x - value.Item2 * (double)position.z)) ? (value.Item1 * (double)position.x - value.Item2 * (double)position.z - global::System.Math.Truncate(value.Item1 * (double)position.x - value.Item2 * (double)position.z)) : ((value.Item1 * (double)position.x - value.Item2 * (double)position.z == 0.0) ? (value.Item1 * (double)position.x - value.Item2 * (double)position.z) : ((!(value.Item1 * (double)position.x - value.Item2 * (double)position.z < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num = 1.0;
					double num4 = global::System.Math.Truncate(value.Item1 * (double)position.x - value.Item2 * (double)position.z);
					num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(value.Item1 * (double)position.x - value.Item2 * (double)position.z) + num) : global::System.Math.Truncate(value.Item1 * (double)position.x - value.Item2 * (double)position.z));
				}
				else
				{
					num3 = global::System.Math.Floor(value.Item1 * (double)position.x - value.Item2 * (double)position.z + 0.5);
				}
				double num7;
				if (!(value.Item2 * (double)position.x + value.Item1 * (double)position.z >= 0.0))
				{
					if (((value.Item2 * (double)position.x + value.Item1 * (double)position.z != global::System.Math.Truncate(value.Item2 * (double)position.x + value.Item1 * (double)position.z)) ? (value.Item2 * (double)position.x + value.Item1 * (double)position.z - global::System.Math.Truncate(value.Item2 * (double)position.x + value.Item1 * (double)position.z)) : ((value.Item2 * (double)position.x + value.Item1 * (double)position.z == 0.0) ? (value.Item2 * (double)position.x + value.Item1 * (double)position.z) : ((!(value.Item2 * (double)position.x + value.Item1 * (double)position.z < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num5 = -1.0;
						double num6 = global::System.Math.Truncate(value.Item2 * (double)position.x + value.Item1 * (double)position.z);
						num7 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(value.Item2 * (double)position.x + value.Item1 * (double)position.z) + num5) : global::System.Math.Truncate(value.Item2 * (double)position.x + value.Item1 * (double)position.z));
					}
					else
					{
						num7 = global::System.Math.Ceiling(value.Item2 * (double)position.x + value.Item1 * (double)position.z + -0.5);
					}
				}
				else if (((value.Item2 * (double)position.x + value.Item1 * (double)position.z != global::System.Math.Truncate(value.Item2 * (double)position.x + value.Item1 * (double)position.z)) ? (value.Item2 * (double)position.x + value.Item1 * (double)position.z - global::System.Math.Truncate(value.Item2 * (double)position.x + value.Item1 * (double)position.z)) : ((value.Item2 * (double)position.x + value.Item1 * (double)position.z == 0.0) ? (value.Item2 * (double)position.x + value.Item1 * (double)position.z) : ((!(value.Item2 * (double)position.x + value.Item1 * (double)position.z < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num5 = 1.0;
					double num8 = global::System.Math.Truncate(value.Item2 * (double)position.x + value.Item1 * (double)position.z);
					num7 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(value.Item2 * (double)position.x + value.Item1 * (double)position.z) + num5) : global::System.Math.Truncate(value.Item2 * (double)position.x + value.Item1 * (double)position.z));
				}
				else
				{
					num7 = global::System.Math.Floor(value.Item2 * (double)position.x + value.Item1 * (double)position.z + 0.5);
				}
				long num9;
				if (num3 == double.PositiveInfinity)
				{
					num9 = 2147483648L;
				}
				else
				{
					double num10 = num3;
					num9 = (uint)((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
				}
				uint x = (uint)(num9 & 0xFFFFFFFFL);
				long num11;
				if (num3 == double.PositiveInfinity)
				{
					num11 = 2147483648L;
				}
				else
				{
					double num12 = num3;
					num11 = (uint)((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0);
				}
				int y = (int)((ulong)num11 >> 32) | position.y;
				long num13;
				if (num7 == double.PositiveInfinity)
				{
					num13 = 2147483648L;
				}
				else
				{
					double num14 = num7;
					num13 = (uint)((num14 == num14) ? ((!(num14 < 2147483648.0)) ? int.MaxValue : ((num14 > -2147483648.0) ? ((int)num14) : int.MinValue)) : 0);
				}
				return new global::UnityEngine.Vector3Int((int)x, y, (int)(num13 & 0xFFFFFFFFL));
			}
			throw new global::System.InvalidOperationException("Invalid direction");
		}

		static FieldUtility()
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.Direction, (double, double)> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.Direction, (double, double)>();
			(double, double) tuple = default;
			dictionary.Add(Direction.Front, (1.0, 0.0));
			(double, double) tuple2 = default;
			dictionary.Add(Direction.Back, (-1.0, 1.2246467991473532E-16));
			(double, double) tuple3 = default;
			dictionary.Add(Direction.Right, (6.123233995736766E-17, 1.0));
			(double, double) tuple4 = default;
			dictionary.Add(Direction.Left, (6.123233995736766E-17, -1.0));
			PrecomputedTrigValues = dictionary;
		}
	}
}
