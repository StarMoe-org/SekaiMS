using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureLayoutData
	{
		private GridSize _GridSize;

		private GridPosition _minPosition;

		private GridPosition _maxPosition;

		public GridPosition Center { get; private set; }

		public GridSize GridSize
		{
			get
			{
				return _GridSize;
			}
			private set
			{
				_GridSize = value;
			}
		}

		public Direction Direction { get; private set; }

		public MysekaiLayoutType LayoutType { get; private set; }

		public GridPosition Min => _minPosition;

		public GridPosition Max => _maxPosition;

		public int MaxY
		{
			get
			{
				GridPosition gridPosition = Center;
				return (byte)_GridSize.Y + gridPosition.Y + -1;
			}
		}

		public bool IsPlaced => Center != GridPosition.INVALID_VALUE;

		public FixtureLayoutData(GridPosition gridPosition, global::UnityEngine.Vector3Int gridSize, Direction direction, MysekaiLayoutType layoutType)
		{
			Center = gridPosition;
			_GridSize = gridSize;
			LayoutType = layoutType;
			SetRotate(direction);
		}

		public void SetLayoutType(MysekaiLayoutType layoutType)
		{
			LayoutType = layoutType;
		}

		public void ConvertToWallLayout()
		{
			InitializeTiles();
		}

		internal void InitializeTiles()
		{
			Direction = Direction.Front;
			byte b = (byte)_GridSize.Z;
			byte b2 = (byte)_GridSize.X;
			GridSize gridSize = _GridSize;
			GridPosition gridPosition = Center;
			GridPosition gridPosition2 = Center;
			GridPosition gridPosition3 = default;
			gridPosition3 = new GridPosition((int)gridPosition.X - (int)(((uint)(b2 + -1 + (int)(((uint)(b2 + -1) >> 15) & 1)) >> 1) & 0xFFFF), gridPosition2.Y, (int)gridPosition2.Z - (int)(((uint)(b + -1 + (int)(((uint)(b + -1) >> 15) & 1)) >> 1) & 0xFFFF));
			byte b3 = (byte)_GridSize.Z;
			byte b4 = (byte)_GridSize.X;
			byte b5 = (byte)_GridSize.Y;
			_minPosition = gridPosition3;
			GridPosition gridPosition4 = default;
			_maxPosition = new GridPosition(b4 + -1, b5 + -1, b3 + -1) + _minPosition;
		}

		public GridPosition GetSquareMin()
		{
			byte b = (byte)_GridSize.Z;
			byte b2 = (byte)_GridSize.X;
			int num = (int)((uint)(b2 - b) >> 31 << 31) >> 31;
			int num2 = (int)((uint)(b - b2) >> 31 << 31) >> 31;
			GridSize gridSize = _GridSize;
			GridPosition gridPosition = Center;
			GridPosition gridPosition2 = Center;
			GridPosition result = default;
			result = new GridPosition(gridPosition.X - ((int)((uint)(b2 + -1 + (int)(((uint)(b2 + -1) >> 15) & 1)) >> 1 << 1) >> 1) - ((int)((uint)(((b - b2) & ~num2) + ((((((uint)(b - b2) >> 15) & 1) != 0 && (((uint)num2 >> 15) & 1) == 0) ? 1 : 0) & 1)) >> 1 << 1) >> 1), gridPosition2.Y, gridPosition2.Z - (((int)((uint)(b + -1 + (int)(((uint)(b + -1) >> 15) & 1)) >> 1 << 1) >> 1) + ((int)((uint)(((b2 - b) & ~num) + ((((((uint)(b2 - b) >> 15) & 1) != 0 && (((uint)num >> 15) & 1) == 0) ? 1 : 0) & 1)) >> 1 << 1) >> 1)));
			return result;
		}

		public void RotationSquareToRight()
		{
			Direction direction = Direction;
			int length = global::System.Enum.GetValues(typeof(Direction)).Length;
			Direction b = direction + (byte)1;
			Direction num = direction + 1;
			int num2 = length;
			int num3 = (int)num;
			SetRotate(b - (byte)((byte)((num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			}) & 0xFF) * (byte)(length & 0xFF)));
		}

		public void SetRotate(Direction direction)
		{
			if (BitUtility.HasAnyFlag(MysekaiLayoutType.wall, LayoutType))
			{
				Direction = direction;
				CreateWallTileData();
			}
			else
			{
				InitializeTiles();
				Direction = direction;
				RotationTile();
			}
		}

		private void RotationTile()
		{
			GridPosition squareMin = GetSquareMin();
			GridPosition minPosition = _minPosition;
			GridPosition maxPosition = _maxPosition;
			GridPosition gridPosition = SiteLayoutUtility.AdjustRotatePosition(SiteLayoutUtility.CalculateRotatedPosition(minPosition, squareMin, Direction), _GridSize, Direction);
			GridPosition gridPosition2 = SiteLayoutUtility.AdjustRotatePosition(SiteLayoutUtility.CalculateRotatedPosition(maxPosition, squareMin, Direction), _GridSize, Direction);
			sbyte x = global::System.Math.Min(gridPosition.X, gridPosition2.X);
			_minPosition.X = x;
			sbyte y = global::System.Math.Min(gridPosition.Y, gridPosition2.Y);
			_minPosition.Y = y;
			sbyte z = global::System.Math.Min(gridPosition.Z, gridPosition2.Z);
			_minPosition.Z = z;
			sbyte x2 = global::System.Math.Max(gridPosition.X, gridPosition2.X);
			_maxPosition.X = x2;
			sbyte y2 = global::System.Math.Max(gridPosition.Y, gridPosition2.Y);
			_maxPosition.Y = y2;
			sbyte z2 = global::System.Math.Max(gridPosition.Z, gridPosition2.Z);
			_maxPosition.Z = z2;
		}

		private void CreateWallTileData()
		{
			global::UnityEngine.Vector3Int currentGridSize = GetCurrentGridSize();
			MysekaiLayoutType mysekaiLayoutType = LayoutType;
			int x;
			int z;
			if (mysekaiLayoutType <= MysekaiLayoutType.wall_back)
			{
				if (mysekaiLayoutType != MysekaiLayoutType.wall_front)
				{
					if (mysekaiLayoutType != MysekaiLayoutType.wall_back)
					{
						goto IL_04ed;
					}
					GridPosition gridPosition = Center;
					GridPosition gridPosition2 = Center;
					GridPosition minPosition = default;
					minPosition = new GridPosition(gridPosition.X - ((int)((uint)((currentGridSize.x + -1 >= 0) ? (currentGridSize.x + -1) : currentGridSize.x) >> 1 << 1) >> 1), gridPosition2.Y, gridPosition2.Z + -1);
					_minPosition = minPosition;
					x = currentGridSize.x + -1;
				}
				else
				{
					GridPosition gridPosition3 = Center;
					GridPosition gridPosition4 = Center;
					GridPosition minPosition2 = default;
					minPosition2 = new GridPosition(((int)((uint)((currentGridSize.x + -1 >= 0) ? (currentGridSize.x + -1) : currentGridSize.x) >> 1 << 1) >> 1) + gridPosition3.X, gridPosition4.Y, gridPosition4.Z);
					_minPosition = minPosition2;
					x = 1 - currentGridSize.x;
				}
				z = 0;
			}
			else if (mysekaiLayoutType != MysekaiLayoutType.wall_right)
			{
				if (mysekaiLayoutType != MysekaiLayoutType.wall_left)
				{
					goto IL_04ed;
				}
				GridPosition gridPosition5 = Center;
				GridPosition gridPosition6 = Center;
				GridPosition minPosition3 = default;
				minPosition3 = new GridPosition(gridPosition5.X, gridPosition6.Y, gridPosition6.Z - ((int)((uint)((currentGridSize.z + -1 >= 0) ? (currentGridSize.z + -1) : currentGridSize.z) >> 1 << 1) >> 1));
				_minPosition = minPosition3;
				z = currentGridSize.z + -1;
				x = 0;
			}
			else
			{
				GridPosition gridPosition7 = Center;
				GridPosition gridPosition8 = Center;
				GridPosition minPosition4 = default;
				minPosition4 = new GridPosition(gridPosition7.X + -1, gridPosition8.Y, ((int)((uint)((currentGridSize.z + -1 >= 0) ? (currentGridSize.z + -1) : currentGridSize.z) >> 1 << 1) >> 1) + gridPosition8.Z);
				_minPosition = minPosition4;
				z = 1 - currentGridSize.z;
				x = 0;
			}
			GridPosition gridPosition9 = default;
			_maxPosition = new GridPosition(x, currentGridSize.y + -1, z) + _minPosition;
			IL_04ed:
			GridPosition minPosition5 = _minPosition;
			GridPosition maxPosition = _maxPosition;
			sbyte x2 = global::System.Math.Min(minPosition5.X, maxPosition.X);
			_minPosition.X = x2;
			sbyte y = global::System.Math.Min(minPosition5.Y, maxPosition.Y);
			_minPosition.Y = y;
			sbyte z2 = global::System.Math.Min(minPosition5.Z, maxPosition.Z);
			_minPosition.Z = z2;
			sbyte x3 = global::System.Math.Max(minPosition5.X, maxPosition.X);
			_maxPosition.X = x3;
			sbyte y2 = global::System.Math.Max(minPosition5.Y, maxPosition.Y);
			_maxPosition.Y = y2;
			sbyte z3 = global::System.Math.Max(minPosition5.Z, maxPosition.Z);
			_maxPosition.Z = z3;
		}

		public global::UnityEngine.Vector3Int GetCurrentGridSize()
		{
			return FieldUtility.ConvertGridSize(_GridSize, Direction);
		}

		public void SetCenter(GridPosition grid)
		{
			Direction rotate = Direction;
			Center = grid;
			SetRotate(rotate);
		}

		public global::UnityEngine.Vector3 GetFieldPosition()
		{
			GridPosition minPosition = _minPosition;
			float y = MysekaiConstants.TILE_SIZE.y;
			LocationData location = minPosition.GetLocation();
			LocationData location2 = _maxPosition.GetLocation();
			GridPosition gridPosition = Center;
			float z;
			float y2;
			float x;
			if (!BitUtility.HasAnyFlag(LayoutType, MysekaiLayoutType.wall))
			{
				float num = (location.Min.x + location2.Max.x) * 0.5f;
				float num2 = y * (float)gridPosition.Y;
				z = (location.Min.z + location2.Max.z) * 0.5f;
				y2 = num2;
				x = num;
			}
			else
			{
				global::UnityEngine.Vector3 wallNormal = WallMathUtility.GetWallNormal(LayoutType);
				float tILE_SCALE = MysekaiConstants.TILE_SCALE;
				float num3 = (location.Min.x + location2.Max.x) * 0.5f - wallNormal.x * tILE_SCALE * 0.5f;
				float num4 = y * (float)gridPosition.Y - wallNormal.y * tILE_SCALE * 0.5f;
				z = (location.Min.z + location2.Max.z) * 0.5f - wallNormal.z * tILE_SCALE * 0.5f;
				y2 = num4;
				x = num3;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y2,
				z = z
			};
		}

		private global::UnityEngine.Vector3 GetOffsetPosition()
		{
			global::UnityEngine.Vector3Int currentGridSize = GetCurrentGridSize();
			return new global::UnityEngine.Vector3
			{
				x = (float)(currentGridSize.x + -1) * 0.5f,
				z = (float)(currentGridSize.z + -1) * 0.5f
			};
		}

		public bool IsInGrid(GridPosition grid)
		{
			if (((GridPosition)_minPosition).X <= grid.X)
			{
				if (((GridPosition)_maxPosition).X < grid.X)
				{
					return false;
				}
				if (((GridPosition)_minPosition).Y > grid.Y)
				{
					return false;
				}
				if (((GridPosition)_maxPosition).Y < grid.Y)
				{
					return false;
				}
				if (((GridPosition)_minPosition).Z > grid.Z)
				{
					return false;
				}
				return ((GridPosition)_maxPosition).Z >= grid.Z;
			}
			return false;
		}
	}
}
