using UnityEngine;

namespace Sekai.Mysekai
{
	public class FenceTargetData
	{
		public readonly int FixtureID;

		public readonly int ColorID;

		public readonly global::UnityEngine.Vector3Int GridSize;

		public FenceTargetData(int fixtureId, int colorId, global::UnityEngine.Vector3Int gridSize)
		{
			FixtureID = fixtureId;
			ColorID = colorId;
			GridSize = gridSize;
		}
	}
}
