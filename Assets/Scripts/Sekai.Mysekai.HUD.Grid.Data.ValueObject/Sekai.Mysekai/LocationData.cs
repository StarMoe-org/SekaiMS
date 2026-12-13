using UnityEngine;

namespace Sekai.Mysekai
{
	public struct LocationData
	{
		public global::UnityEngine.Vector3 Min;

		public global::UnityEngine.Vector3 Max;

		public global::UnityEngine.Vector3 Center
		{
			get
			{
				float x = Min.x;
				float y = Min.y;
				float x2 = Max.x;
				float y2 = Max.y;
				float z = Min.z;
				float z2 = Max.z;
				return new global::UnityEngine.Vector3
				{
					x = (x + x2) * 0.5f,
					y = (y + y2) * 0.5f,
					z = (z + z2) * 0.5f
				};
			}
		}

		public LocationData(GridPosition position, global::UnityEngine.Vector3 tileSize)
		{
			this = default;
			this.Min.x = tileSize.x * (float)position.X;
			this.Min.y = tileSize.y * (float)position.Y;
			this.Min.z = tileSize.z * (float)position.Z;
			this.Max.x = tileSize.x + tileSize.x * (float)position.X;
			this.Max.y = tileSize.y + tileSize.y * (float)position.Y;
			this.Max.z = tileSize.z + tileSize.z * (float)position.Z;
		}
	}
}
