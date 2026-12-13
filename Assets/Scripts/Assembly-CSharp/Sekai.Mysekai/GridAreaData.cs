using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class GridAreaData
	{
		private bool _isOverlap;

		private GridPosition _min;

		private GridPosition _max;

		public readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.GridAreaCell> EnableTileList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridAreaCell>();

		public bool IsOverlap => _isOverlap;

		public bool HasEnableTile => EnableTileList.Count > 0;

		public GridAreaData()
		{
			EnableTileList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridAreaCell>();
		}

		public GridAreaData(GridAreaData source)
		{
			_isOverlap = source._isOverlap;
			_min = source._min;
			_max = source._max;
			EnableTileList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridAreaCell>();
			foreach (GridAreaCell enableTile in source.EnableTileList)
			{
				GridAreaCell gridAreaCell = new GridAreaCell();
				gridAreaCell.SetPosition(enableTile.TilePosition);
				EnableTileList.Add(gridAreaCell);
			}
		}

		public void Setup(global::CP.D2Array<bool> metaData)
		{
			int rowCount = metaData.RowCount;
			int columnCount = metaData.ColumnCount;
			GridPosition min = default;
			min = new GridPosition(0 - ((int)((uint)((columnCount + -1 >= 0) ? (columnCount + -1) : columnCount) >> 1 << 1) >> 1), 0, 0 - ((int)((uint)((rowCount + -1 >= 0) ? (rowCount + -1) : rowCount) >> 1 << 1) >> 1));
			_min = min;
			GridPosition gridPosition = default;
			_max = new GridPosition(columnCount + -1, 0, rowCount + -1) + _min;
			if (rowCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (columnCount >= 1)
				{
					int num2 = 0;
					while (true)
					{
						if (metaData[num, num2])
						{
							GridPosition min2 = _min;
							GridPosition gridPosition2 = default;
							GridPosition position = min2 + new GridPosition(num2, 0, num);
							GridAreaCell gridAreaCell = new GridAreaCell();
							global::System.Collections.Generic.List<global::Sekai.Mysekai.GridAreaCell> enableTileList = EnableTileList;
							gridAreaCell.SetPosition(position);
							enableTileList.Add(gridAreaCell);
						}
						if (columnCount == num2 + 1)
						{
							break;
						}
						num2++;
					}
				}
				if (num + 1 == rowCount)
				{
					break;
				}
				num++;
			}
		}

		public void Rotate(Direction direction, bool isCenterZero = true)
		{
			sbyte x = ((GridPosition)_max).X;
			sbyte x2 = ((GridPosition)_min).X;
			sbyte z = ((GridPosition)_max).Z;
			sbyte z2 = ((GridPosition)_min).Z;
			GridPosition squareMin = GetSquareMin(new global::UnityEngine.Vector3Int(x - x2 + 1, 0, z - z2 + 1));
			foreach (GridAreaCell enableTile in EnableTileList)
			{
				enableTile.SetPosition((!isCenterZero) ? SiteLayoutUtility.AdjustRotatePosition(SiteLayoutUtility.CalculateRotatedPosition(enableTile.TilePosition, squareMin, direction), new global::UnityEngine.Vector3Int(x - x2 + 1, 0, z - z2 + 1), direction) : SiteLayoutUtility.CalculateRotatedPosition(enableTile.TilePosition, GridPosition.Zero, direction));
			}
			GridPosition gridPosition = SiteLayoutUtility.AdjustRotatePosition(SiteLayoutUtility.CalculateRotatedPosition(_min, squareMin, direction), new global::UnityEngine.Vector3Int(x - x2 + 1, 0, z - z2 + 1), direction);
			GridPosition gridPosition2 = SiteLayoutUtility.AdjustRotatePosition(SiteLayoutUtility.CalculateRotatedPosition(_max, squareMin, direction), new global::UnityEngine.Vector3Int(x - x2 + 1, 0, z - z2 + 1), direction);
			sbyte x3 = global::System.Math.Min(gridPosition.X, gridPosition2.X);
			_min.X = x3;
			sbyte z3 = global::System.Math.Min(gridPosition.Z, gridPosition2.Z);
			_min.Z = z3;
			sbyte x4 = global::System.Math.Max(gridPosition.X, gridPosition2.X);
			_max.X = x4;
			sbyte z4 = global::System.Math.Max(gridPosition.Z, gridPosition2.Z);
			_max.Z = z4;
		}

		private GridPosition GetSquareMin(global::UnityEngine.Vector3Int size)
		{
			GridPosition result = default;
			result = new GridPosition(0 - (((int)((uint)((size.x + -1 >= 0) ? (size.x + -1) : size.x) >> 1 << 1) >> 1) + (int)(((uint)(size.z - size.x) >> 1) & (~((uint)((int)((uint)(size.z - size.x) >> 31 << 31) >> 31) >> 1) & 0x7FFFFFFF) & 0x7FFFFFFF)), 0, 0 - (((int)((uint)((size.z + -1 >= 0) ? (size.z + -1) : size.z) >> 1 << 1) >> 1) + (int)(((uint)(size.x - size.z) >> 1) & (~((uint)((int)((uint)(size.x - size.z) >> 31 << 31) >> 31) >> 1) & 0x7FFFFFFF) & 0x7FFFFFFF)));
			return result;
		}

		public bool GetInnerState(FixtureLayoutData layoutData, GridData targetGridData)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridAreaCell> enableTileList = EnableTileList;
			if (enableTileList.Count >= 1)
			{
				sbyte b = enableTileList.Min((GridAreaCell gridAreaCell) => gridAreaCell.TilePosition.X);
				sbyte b2 = EnableTileList.Max((GridAreaCell gridAreaCell) => gridAreaCell.TilePosition.X);
				sbyte b3 = EnableTileList.Min((GridAreaCell gridAreaCell) => gridAreaCell.TilePosition.Z);
				sbyte b4 = EnableTileList.Max((GridAreaCell gridAreaCell) => gridAreaCell.TilePosition.Z);
				GridPosition gridPosition = default;
				GridPosition gridPosition2 = new GridPosition((int)b, 0, (int)b3) + layoutData.Center;
				GridPosition gridPosition3 = default;
				GridPosition gridPosition4 = new GridPosition((int)b2, 0, (int)b4) + layoutData.Center;
				if (targetGridData.GridBound.Min.X <= gridPosition2.X)
				{
					sbyte z = targetGridData.GridBound.Min.Z;
					sbyte x = targetGridData.GridBound.Max.X;
					sbyte z2 = targetGridData.GridBound.Max.Z;
					if (x < gridPosition4.X)
					{
						return false;
					}
					if (z > gridPosition2.Z)
					{
						return false;
					}
					return z2 >= gridPosition4.Z;
				}
				return false;
			}
			return true;
		}

		public void SetOverlapState(bool isOverlap)
		{
			_isOverlap = isOverlap;
		}
	}
}
