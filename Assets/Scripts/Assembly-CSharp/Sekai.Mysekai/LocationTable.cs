using Sekai.Mysekai.HUD;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class LocationTable
	{
		private readonly global::UnityEngine.Vector3 _tileSize;

		public LocationTable(global::UnityEngine.Vector3 tileSize)
		{
			_tileSize = tileSize;
		}

		public LocationData Get(GridPosition gridPosition)
		{
			global::UnityEngine.Vector3 tileSize = _tileSize;
			LocationData locationData = default;
			return new LocationData(gridPosition, tileSize);
		}

		public LocationData Get(global::Sekai.Mysekai.HUD.Grid2DIndex gridIndex, global::Sekai.Mysekai.HUD.GridType gridType, GridBound bound)
		{
			GridPosition position = gridIndex.ToGridPosition(bound.ToGrid2D(gridType)).ToGrid3D(gridType, bound);
			global::UnityEngine.Vector3 tileSize = _tileSize;
			LocationData locationData = default;
			return new LocationData(position, tileSize);
		}
	}
}
