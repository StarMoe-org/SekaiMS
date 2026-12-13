namespace Sekai.Mysekai.HUD
{
	public struct Grid2DBound
	{
		public Grid2DTileCount TileCount;

		public Grid2DPosition Min;

		public Grid2DPosition Max;

		public Grid2DBound(Grid2DPosition min, Grid2DPosition max)
		{
			Min = min;
			Max = max;
			Grid2DTileCount grid2DTileCount = default;
			TileCount = new Grid2DTileCount(min, max);
		}

		public Grid2DBound(Grid2DPosition center, Grid2DTileCount tileCount)
		{
			this = default;
			this.TileCount = tileCount;
			this.Min.X = (sbyte)((byte)(sbyte)((byte)((((byte)(tileCount.X & (byte)1) == 0) ? 1 : 0) & 1) - (byte)((uint)tileCount.X >> (1 & 7))) + (byte)center.X);
			this.Min.Y = (sbyte)((byte)center.Y + (byte)(sbyte)((byte)((((byte)(tileCount.Y & (byte)1) == 0) ? 1 : 0) & 1) + (byte)(((uint)((0 - tileCount.Y < 0) ? (0 - tileCount.Y + 1) : (0 - tileCount.Y)) >> 1) & 0xFF)));
			this.Max.X = (sbyte)((byte)((uint)tileCount.X >> (1 & 7)) + (byte)center.X);
			this.Max.Y = (sbyte)((byte)center.Y + (byte)((uint)tileCount.Y >> (1 & 7)));
		}

		public static bool operator ==(Grid2DBound a, Grid2DBound b)
		{
			return (ulong)(uint)(((byte)b.Min.X | ((byte)b.Min.Y << 8) | ((byte)b.Max.X << 16) | ((byte)b.Max.Y << 24)) ^ ((byte)a.Min.X | ((byte)a.Min.Y << 8) | ((byte)a.Max.X << 16) | ((byte)a.Max.Y << 24))) << 16 == 0L;
		}

		public static bool operator !=(Grid2DBound a, Grid2DBound b)
		{
			return (ulong)(uint)(((byte)b.Min.X | ((byte)b.Min.Y << 8) | ((byte)b.Max.X << 16) | ((byte)b.Max.Y << 24)) ^ ((byte)a.Min.X | ((byte)a.Min.Y << 8) | ((byte)a.Max.X << 16) | ((byte)a.Max.Y << 24))) << 16 != 0L;
		}

		public bool IsOutSide(Grid2DPosition position)
		{
			sbyte x = Min.X;
			if (position.X >= x)
			{
				sbyte y = Min.Y;
				if (position.Y < y)
				{
					return true;
				}
				sbyte x2 = Max.X;
				if (position.X > x2)
				{
					return true;
				}
				sbyte y2 = Max.Y;
				return position.Y > y2;
			}
			return true;
		}
	}
}
