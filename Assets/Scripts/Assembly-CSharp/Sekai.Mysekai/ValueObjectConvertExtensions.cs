using System;
using CP;
using Sekai.ApiData;
using Sekai.Mysekai.HUD;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class ValueObjectConvertExtensions
	{
		private static LocationTable _locationTable;

		public static void Setup(LocationTable locationTable)
		{
			_locationTable = locationTable;
		}

		public static LocationData GetLocation(this GridPosition grid)
		{
			return _locationTable.Get(grid);
		}

		public static FieldPosition ToFieldPosition(this GridPosition grid)
		{
			float x = MysekaiConstants.TILE_SIZE.x;
			float y = MysekaiConstants.TILE_SIZE.y;
			float z = MysekaiConstants.TILE_SIZE.z;
			FieldPosition fieldPosition = default;
			return new FieldPosition(x * (float)grid.X, y * (float)grid.Y, z * (float)grid.Z);
		}

		public static global::UnityEngine.Vector3Int ToVector3Int(this GridPosition grid)
		{
			return new global::UnityEngine.Vector3Int(grid.X, grid.Y, grid.Z);
		}

		public static global::Sekai.Mysekai.HUD.Grid2DIndex ToGridIndex(this global::Sekai.Mysekai.HUD.Grid2DPosition gridPosition, global::Sekai.Mysekai.HUD.Grid2DBound bound)
		{
			global::Sekai.Mysekai.HUD.Grid2DIndex grid2DIndex = default;
			return new global::Sekai.Mysekai.HUD.Grid2DIndex(gridPosition.X - bound.Min.X, gridPosition.Y - bound.Min.Y);
		}

		public static GridPosition ToGrid3D(this global::Sekai.Mysekai.HUD.Grid2DPosition position, MysekaiLayoutType layoutType, GridBound bound)
		{
			return position.ToGrid3D(GetGridType(layoutType), bound);
		}

		public static GridPosition ToGrid3D(this global::Sekai.Mysekai.HUD.Grid2DPosition position, global::Sekai.Mysekai.HUD.GridType gridType, GridBound bound)
		{
			if ((uint)(gridType + -1) <= 4u)
			{
				GridPosition gridPosition;
				switch (gridType + -1)
				{
				case global::Sekai.Mysekai.HUD.GridType.Right:
				{
					sbyte x = bound.Min.X;
					sbyte z = position.X;
					gridPosition = default;
					gridPosition = new GridPosition(x, position.Y, z);
					break;
				}
				case global::Sekai.Mysekai.HUD.GridType.Back:
				{
					sbyte x = bound.Max.X;
					sbyte z = position.X;
					gridPosition = default;
					gridPosition = new GridPosition(x, position.Y, z);
					break;
				}
				case global::Sekai.Mysekai.HUD.GridType.Front:
				{
					sbyte z = bound.Max.Z;
					sbyte x = position.X;
					gridPosition = default;
					gridPosition = new GridPosition(x, position.Y, z);
					break;
				}
				case global::Sekai.Mysekai.HUD.GridType.Floor:
				{
					sbyte z = bound.Min.Z;
					sbyte x = position.X;
					gridPosition = default;
					gridPosition = new GridPosition(x, position.Y, z);
					break;
				}
				default:
					gridPosition = default;
					gridPosition = new GridPosition((int)position.X, 0, (int)position.Y);
					break;
				}
				return gridPosition;
			}
			throw new global::System.ArgumentOutOfRangeException("gridType", gridType, null);
		}

		public static global::Sekai.Mysekai.HUD.Grid2DPosition ToGridPosition(this global::Sekai.Mysekai.HUD.Grid2DIndex gridIndex, global::Sekai.Mysekai.HUD.Grid2DBound bound2d)
		{
			global::Sekai.Mysekai.HUD.Grid2DPosition grid2DPosition = default;
			return new global::Sekai.Mysekai.HUD.Grid2DPosition(bound2d.Min.X + gridIndex.X, bound2d.Min.Y + gridIndex.Y);
		}

		public static LocationData GetLocation(this global::Sekai.Mysekai.HUD.Grid2DIndex gridIndex, global::Sekai.Mysekai.HUD.GridType gridType, GridBound bound)
		{
			LocationTable locationTable = _locationTable;
			if (locationTable == null)
			{
				throw new global::System.NullReferenceException();
			}
			return locationTable.Get(gridIndex, gridType, bound);
		}

		public static int ToArrayIndex(this global::Sekai.Mysekai.HUD.Grid2DIndex gridIndex, global::Sekai.Mysekai.HUD.Grid2DTileCount tileCount)
		{
			return tileCount.X * gridIndex.Y + gridIndex.X;
		}

		public static global::Sekai.Mysekai.HUD.Grid2DPosition ToFloorGrid(this GridPosition gridPosition)
		{
			global::Sekai.Mysekai.HUD.Grid2DPosition grid2DPosition = default;
			return new global::Sekai.Mysekai.HUD.Grid2DPosition(gridPosition.X, gridPosition.Z);
		}

		public static global::Sekai.Mysekai.HUD.Grid2DPosition ToGrid2D(this GridPosition grid, global::Sekai.Mysekai.HUD.GridType gridType)
		{
			sbyte b;
			sbyte b2;
			if ((uint)(gridType + -2) >= 2u)
			{
				if ((uint)(gridType + -4) < 2u)
				{
					b = grid.Z;
					b2 = grid.Y;
				}
				else
				{
					if (gridType != global::Sekai.Mysekai.HUD.GridType.Floor)
					{
						throw new global::System.ArgumentOutOfRangeException("gridType", gridType, null);
					}
					sbyte x = grid.X;
					b2 = grid.Z;
					b = x;
				}
			}
			else
			{
				b = grid.X;
				b2 = grid.Y;
			}
			global::Sekai.Mysekai.HUD.Grid2DPosition grid2DPosition = default;
			return new global::Sekai.Mysekai.HUD.Grid2DPosition(b, b2);
		}

		public static global::Sekai.Mysekai.HUD.Grid2DBound ToGrid2D(this GridBound gridBound, MysekaiLayoutType layoutType)
		{
			if ((byte)((byte)((uint)layoutType >> (1 & 7)) & (byte)1) << 1 == 0)
			{
				if ((byte)((byte)((uint)layoutType >> (2 & 7)) & (byte)1) << 2 == 0)
				{
					if ((byte)((byte)((uint)layoutType >> (4 & 7)) & (byte)1) << 4 == 0)
					{
						if ((byte)((byte)((uint)layoutType >> (5 & 7)) & (byte)1) << 5 == 0)
						{
							if ((byte)((uint)layoutType >> (7 & 7)) << 7 == 0)
							{
								if ((byte)((byte)((uint)layoutType >> (6 & 7)) & (byte)1) << 6 == 0)
								{
									global::CP.LogUtility.OnError($"不正なMysekaiLayoutTypeを使ってGrid2DBoundを生成しようとしました {layoutType}");
									return default;
								}
								return gridBound.ToGrid2D(global::Sekai.Mysekai.HUD.GridType.Right);
							}
							return gridBound.ToGrid2D(global::Sekai.Mysekai.HUD.GridType.Left);
						}
						return gridBound.ToGrid2D(global::Sekai.Mysekai.HUD.GridType.Back);
					}
					return gridBound.ToGrid2D(global::Sekai.Mysekai.HUD.GridType.Front);
				}
				return gridBound.ToGrid2D(global::Sekai.Mysekai.HUD.GridType.Floor);
			}
			return gridBound.ToGrid2D(global::Sekai.Mysekai.HUD.GridType.Floor);
		}

		public static global::Sekai.Mysekai.HUD.Grid2DBound ToGrid2D(this GridBound gridBound, global::Sekai.Mysekai.HUD.GridType gridType)
		{
			global::Sekai.Mysekai.HUD.Grid2DPosition min = gridBound.Min.ToGrid2D(gridType);
			global::Sekai.Mysekai.HUD.Grid2DPosition max = gridBound.Max.ToGrid2D(gridType);
			global::Sekai.Mysekai.HUD.Grid2DBound grid2DBound = default;
			return new global::Sekai.Mysekai.HUD.Grid2DBound(min, max);
		}

		public static GridBound ToGrid3D(this global::Sekai.Mysekai.HUD.Grid2DBound gridBound, global::Sekai.Mysekai.HUD.GridType gridType, GridBound bound)
		{
			global::UnityEngine.Vector3Int vector3Int = gridBound.Min.ToGrid3D(gridType, bound).ToVector3Int();
			global::UnityEngine.Vector3Int vector3Int2 = gridBound.Max.ToGrid3D(gridType, bound).ToVector3Int();
			int x = global::System.Math.Min(vector3Int.x, vector3Int2.x);
			int y = global::System.Math.Min(vector3Int.y, vector3Int2.y);
			int z = global::System.Math.Min(vector3Int.z, vector3Int2.z);
			int x2 = global::System.Math.Max(vector3Int.x, vector3Int2.x);
			int y2 = global::System.Math.Max(vector3Int.y, vector3Int2.y);
			int z2 = global::System.Math.Max(vector3Int.z, vector3Int2.z);
			GridPosition gridPosition = default;
			gridPosition = new GridPosition(new global::UnityEngine.Vector3Int(x, y, z));
			GridPosition gridPosition2 = default;
			gridPosition2 = new GridPosition(new global::UnityEngine.Vector3Int(x2, y2, z2));
			GridBound gridBound2 = default;
			return new GridBound(gridPosition, gridPosition2);
		}

		public static global::Sekai.Mysekai.HUD.Grid2DPosition ToWallGridPosition(this GridPosition grid, MysekaiLayoutType layoutType)
		{
			global::Sekai.Mysekai.HUD.Grid2DPosition grid2DPosition;
			if (BitUtility.HasAnyFlag(layoutType, MysekaiLayoutType.wall_front | MysekaiLayoutType.wall_back))
			{
				int x = grid.X;
				grid2DPosition = default;
				grid2DPosition = new global::Sekai.Mysekai.HUD.Grid2DPosition(x, grid.Y);
			}
			else if (BitUtility.HasAnyFlag(layoutType, MysekaiLayoutType.wall_right | MysekaiLayoutType.wall_left))
			{
				int x = 0 - grid.Z;
				grid2DPosition = default;
				grid2DPosition = new global::Sekai.Mysekai.HUD.Grid2DPosition(x, grid.Y);
			}
			else
			{
				grid2DPosition = default;
			}
			return grid2DPosition;
		}

		public static global::Sekai.Mysekai.HUD.Grid2DPosition ToWallGridPosition(this FieldPosition position, MysekaiLayoutType layoutType)
		{
			return ((FieldPosition)position).ToGridPosition().ToWallGridPosition(layoutType);
		}

		public static FieldPosition ToFieldPosition(this global::Sekai.Mysekai.HUD.Grid2DPosition grid, int areaId, MysekaiLayoutType layoutType, int level)
		{
			global::UnityEngine.Vector3Int siteGridCount = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(areaId, MysekaiLayoutType.floor, level).SiteGridCount;
			GridBound gridBound = default;
			return ToGrid3D(bound: new GridBound(siteGridCount), position: grid, gridType: GetGridType(layoutType)).ToFieldPosition();
		}

		private static global::Sekai.Mysekai.HUD.GridType GetGridType(MysekaiLayoutType layoutType)
		{
			if (BitUtility.HasFlag(layoutType, MysekaiLayoutType.wall_back))
			{
				return global::Sekai.Mysekai.HUD.GridType.Back;
			}
			if (BitUtility.HasFlag(layoutType, MysekaiLayoutType.wall_front))
			{
				return global::Sekai.Mysekai.HUD.GridType.Front;
			}
			if (BitUtility.HasFlag(layoutType, MysekaiLayoutType.wall_left))
			{
				return global::Sekai.Mysekai.HUD.GridType.Left;
			}
			if (BitUtility.HasFlag(layoutType, MysekaiLayoutType.wall_right))
			{
				return global::Sekai.Mysekai.HUD.GridType.Right;
			}
			return BitUtility.HasFlag(layoutType, MysekaiLayoutType.floor) ? global::Sekai.Mysekai.HUD.GridType.Floor : global::Sekai.Mysekai.HUD.GridType.None;
		}

		public static global::Sekai.ApiData.UserMysekaiFixturePosition ToUserMysekaiFixturePosition(this GridPosition position)
		{
			global::Sekai.ApiData.UserMysekaiFixturePosition userMysekaiFixturePosition = new global::Sekai.ApiData.UserMysekaiFixturePosition();
			userMysekaiFixturePosition.x = position.X;
			userMysekaiFixturePosition.y = position.Y;
			userMysekaiFixturePosition.z = position.Z;
			return userMysekaiFixturePosition;
		}

		public static GridPosition ToGridPosition(this global::UnityEngine.Vector3 position)
		{
			FieldPosition fieldPosition = default;
			return new FieldPosition(position.x, position.y, position.z).ToGridPosition();
		}

		public static FieldPosition ToFieldPosition(this global::UnityEngine.Vector3 position)
		{
			FieldPosition fieldPosition = default;
			return new FieldPosition(position.x, position.y, position.z);
		}
	}
}
