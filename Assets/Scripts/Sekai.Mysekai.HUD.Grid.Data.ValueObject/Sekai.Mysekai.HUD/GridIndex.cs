using System;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	[global::System.SerializableAttribute]
	public struct GridIndex
	{
		public byte X;

		public byte Y;

		public byte Z;

		public GridIndex(int xIndex, int yIndex, int zIndex)
		{
			this.X = (byte)(xIndex & 0xFF);
			this.Y = (byte)(yIndex & 0xFF);
			this.Z = (byte)(zIndex & 0xFF);
		}

		public GridIndex(global::UnityEngine.Vector3Int index)
		{
			this.X = (byte)(index.x & 0xFF);
			this.Y = (byte)(index.y & 0xFF);
			this.Z = (byte)(index.z & 0xFF);
		}
	}
}
