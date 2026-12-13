using UnityEngine;

namespace Sekai.Mysekai
{
	public class RoadTargetData
	{
		public readonly int FixtureID;

		public readonly int ColorID;

		public readonly global::UnityEngine.Vector3Int GridSize;

		public RoadTargetData(int fixtureId, int colorId, global::UnityEngine.Vector3Int gridSize)
		{
			FixtureID = fixtureId;
			ColorID = colorId;
			GridSize = gridSize;
		}
	}
}
