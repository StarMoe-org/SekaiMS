using UnityEngine;

namespace Sekai.Mysekai
{
	public struct GridSize
	{
		private byte _x;

		private byte _y;

		private byte _z;

		public int X => _x;

		public int Y => _y;

		public int Z => _z;

		public GridSize(byte x, byte y, byte z)
		{
			this._x = x;
			this._y = y;
			this._z = z;
		}

		public static implicit operator global::UnityEngine.Vector3Int(GridSize grid)
		{
			return new global::UnityEngine.Vector3Int(grid._x, grid._y, grid._z);
		}

		public static implicit operator GridSize(global::UnityEngine.Vector3Int vec)
		{
			return new GridSize
			{
				_x = (byte)(vec.x & 0xFF),
				_y = (byte)(vec.y & 0xFF),
				_z = (byte)(vec.z & 0xFF)
			};
		}
	}
}
