using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public struct Grid2DPosition
	{
		public sbyte X;

		public sbyte Y;

		public Grid2DPosition(int x, int y)
		{
			this.X = (sbyte)(byte)(x & 0xFF);
			this.Y = (sbyte)(byte)(y & 0xFF);
		}

		public Grid2DPosition(global::UnityEngine.Vector2Int pos)
		{
			this.X = (sbyte)(byte)(pos.x & 0xFF);
			this.Y = (sbyte)(byte)(pos.y & 0xFF);
		}

		public override string ToString()
		{
			return $"({X},{Y})";
		}

		public static Grid2DPosition operator +(Grid2DPosition p1, Grid2DPosition p2)
		{
			return new Grid2DPosition
			{
				X = (sbyte)((byte)p2.X + (byte)p1.X),
				Y = (sbyte)((byte)p2.Y + (byte)p1.Y)
			};
		}

		public static bool operator ==(Grid2DPosition a, Grid2DPosition b)
		{
			return b.X == a.X && b.Y == a.Y;
		}

		public static bool operator !=(Grid2DPosition a, Grid2DPosition b)
		{
			return b.X != a.X || b.Y != a.Y;
		}

		public global::UnityEngine.Vector2Int ToVector()
		{
			return new global::UnityEngine.Vector2Int((int)(X & 0xFFFFFFFFL), (int)(Y & 0xFFFFFFFFL));
		}
	}
}
