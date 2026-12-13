using System;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	[global::System.SerializableAttribute]
	public struct Grid2DIndex
	{
		public byte X;

		public byte Y;

		public Grid2DIndex(int xIndex, int yIndex)
		{
			this.X = (byte)(xIndex & 0xFF);
			this.Y = (byte)(yIndex & 0xFF);
		}

		public Grid2DIndex(global::UnityEngine.Vector2Int index)
		{
			this.X = (byte)(index.x & 0xFF);
			this.Y = (byte)(index.y & 0xFF);
		}

		public global::UnityEngine.Vector2Int ToVector2()
		{
			return new global::UnityEngine.Vector2Int(X, Y);
		}

		public static Grid2DIndex operator +(Grid2DIndex p1, Grid2DIndex p2)
		{
			return new Grid2DIndex
			{
				X = (byte)(p2.X + p1.X),
				Y = (byte)(p2.Y + p1.Y)
			};
		}

		public static bool operator ==(Grid2DIndex p1, Grid2DIndex p2)
		{
			return p2.X == p1.X && p2.Y == p1.Y;
		}

		public static bool operator !=(Grid2DIndex p1, Grid2DIndex p2)
		{
			return p2.X != p1.X || p2.Y != p1.Y;
		}
	}
}
