using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public struct Grid2DTileCount
	{
		public byte X;

		public byte Y;

		public Grid2DTileCount(global::UnityEngine.Vector2Int count)
		{
			this.X = (byte)(count.x & 0xFF);
			this.Y = (byte)(count.y & 0xFF);
		}

		public Grid2DTileCount(Grid2DPosition min, Grid2DPosition max)
		{
			X = (byte)((byte)(((max.X - min.X < 0) ? (-(max.X - min.X)) : (max.X - min.X)) & 0xFF) + (byte)1);
			Y = (byte)((byte)(((max.Y - min.Y < 0) ? (-(max.Y - min.Y)) : (max.Y - min.Y)) & 0xFF) + (byte)1);
		}

		public readonly global::UnityEngine.Vector2Int ToVector()
		{
			return new global::UnityEngine.Vector2Int(X, Y);
		}

		public static bool operator ==(Grid2DTileCount a, Grid2DTileCount b)
		{
			return b.X == a.X && b.Y == a.Y;
		}

		public static bool operator !=(Grid2DTileCount a, Grid2DTileCount b)
		{
			return b.X != a.X || b.Y != a.Y;
		}
	}
}
