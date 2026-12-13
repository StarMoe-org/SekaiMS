using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public static class GridBoundExtensions
	{
		public static global::Sekai.Mysekai.GridBound MoveY(this global::Sekai.Mysekai.GridBound box, int value)
		{
			global::Sekai.Mysekai.GridPosition gridPosition = default;
			gridPosition = new global::Sekai.Mysekai.GridPosition(0, value, 0);
			global::Sekai.Mysekai.GridPosition min = box.Min + gridPosition;
			global::Sekai.Mysekai.GridPosition gridPosition2 = default;
			gridPosition2 = new global::Sekai.Mysekai.GridPosition(0, value, 0);
			global::Sekai.Mysekai.GridPosition max = box.Max + gridPosition2;
			global::Sekai.Mysekai.GridBound gridBound = default;
			return new global::Sekai.Mysekai.GridBound(min, max);
		}

		public static global::Sekai.Mysekai.GridBound ExtendMax(this global::Sekai.Mysekai.GridBound box, global::UnityEngine.Vector3Int maxExtend)
		{
			global::Sekai.Mysekai.GridPosition gridPosition = default;
			gridPosition = new global::Sekai.Mysekai.GridPosition(maxExtend);
			global::Sekai.Mysekai.GridPosition max = box.Max + gridPosition;
			global::Sekai.Mysekai.GridBound gridBound = default;
			return new global::Sekai.Mysekai.GridBound(box.Min, max);
		}

		public static global::Sekai.Mysekai.GridPosition AddX(this global::Sekai.Mysekai.GridPosition pos, int value)
		{
			global::Sekai.Mysekai.GridPosition gridPosition = default;
			return new global::Sekai.Mysekai.GridPosition(value + pos.X, pos.Y, pos.Z);
		}

		public static global::Sekai.Mysekai.GridPosition AddY(this global::Sekai.Mysekai.GridPosition pos, int value)
		{
			global::Sekai.Mysekai.GridPosition gridPosition = default;
			return new global::Sekai.Mysekai.GridPosition((int)pos.X, value + pos.Y, (int)pos.Z);
		}

		public static global::Sekai.Mysekai.GridPosition AddZ(this global::Sekai.Mysekai.GridPosition pos, int value)
		{
			global::Sekai.Mysekai.GridPosition gridPosition = default;
			return new global::Sekai.Mysekai.GridPosition(pos.X, pos.Y, value + pos.Z);
		}
	}
}
