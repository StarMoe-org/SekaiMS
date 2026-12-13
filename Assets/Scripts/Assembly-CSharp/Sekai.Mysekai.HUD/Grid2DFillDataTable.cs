using System;
using System.Collections.Generic;

namespace Sekai.Mysekai.HUD
{
	public class Grid2DFillDataTable : IReadOnlyGridFill, global::System.IDisposable
	{
		private readonly Grid2DBound _bound;

		private GridFillState[] _fillState;

		private Grid2DTileTable _tileTable;

		private Grid2DBound _oldBound;

		public Grid2DTileTable TileTable => _tileTable;

		public Grid2DBound Bound => _bound;

		public Grid2DFillDataTable(Grid2DBound bound)
		{
			_oldBound = bound;
			_bound = bound;
			_fillState = new GridFillState[bound.TileCount.Y * bound.TileCount.X];
			_tileTable = new Grid2DTileTable(bound);
		}

		public void Dispose()
		{
			_tileTable.Dispose();
		}

		public GridFillState GetFill(Grid2DIndex index)
		{
			int num = index.ToArrayIndex(_bound.TileCount);
			return _fillState[num];
		}

		public void ResetFill()
		{
			byte y = _bound.TileCount.Y;
			if (y == 0)
			{
				return;
			}
			byte x = _bound.TileCount.X;
			Grid2DIndex grid2DIndex = default;
			int num = 0;
			while (true)
			{
				if (x != 0)
				{
					int num2 = 0;
					while (true)
					{
						grid2DIndex = new Grid2DIndex(num2, num);
						int num3 = grid2DIndex.ToArrayIndex(_bound.TileCount);
						_fillState[num3] = GridFillState.Empty;
						_tileTable.Reset(grid2DIndex);
						if (x == num2 + 1)
						{
							break;
						}
						num2++;
					}
				}
				if (num + 1 == y)
				{
					break;
				}
				num++;
			}
		}

		public void Update()
		{
			if (_bound != _oldBound)
			{
				Grid2DBound bound = _bound;
				byte x = _bound.TileCount.X;
				byte y = _bound.TileCount.Y;
				_oldBound = bound;
				_fillState = new GridFillState[y * x];
				_tileTable.Resize(_bound);
			}
		}

		public void SetFill(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.HUD.Grid2DBound> highlightBounds, GridFillState state)
		{
			foreach (Grid2DBound highlightBound in highlightBounds)
			{
				SetFill(highlightBound, state);
			}
		}

		public void SetFill(Grid2DIndex index, GridFillState value)
		{
			int num = index.ToArrayIndex(_bound.TileCount);
			GridFillState[] fillState = _fillState;
			if (fillState == null)
			{
				throw new global::System.NullReferenceException();
			}
			if ((uint)num >> 31 << 31 == 0 && num < fillState.Length)
			{
				fillState[num] = value;
				_tileTable.AddState(index, value);
			}
		}

		public void SetFill(Grid2DBound highlightBound, GridFillState state)
		{
			if (highlightBound.Min.Y > highlightBound.Max.Y)
			{
				return;
			}
			int num = highlightBound.Min.Y;
			while (true)
			{
				if (highlightBound.Min.X <= highlightBound.Max.X)
				{
					int num2 = highlightBound.Min.X;
					while (true)
					{
						Grid2DTileCount tileCount = _bound.TileCount;
						Grid2DPosition min = _bound.Min;
						if (num >= min.Y)
						{
							Grid2DPosition max = _bound.Max;
							if (num <= max.Y && num2 >= min.X && num2 <= max.X)
							{
								Grid2DPosition grid2DPosition = default;
								SetFill(new Grid2DPosition(num2, num).ToGridIndex(_bound), state);
							}
						}
						if (highlightBound.Max.X + 1 == num2 + 1)
						{
							break;
						}
						num2++;
					}
				}
				if (num == highlightBound.Max.Y)
				{
					break;
				}
				num++;
			}
		}
	}
}
