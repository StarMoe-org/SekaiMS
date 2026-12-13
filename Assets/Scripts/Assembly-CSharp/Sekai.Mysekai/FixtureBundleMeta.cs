using CP;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public class FixtureBundleMeta : global::UnityEngine.ScriptableObject
	{
		public global::CP.D2Array<bool> stackEnables;

		public float stackHeight;

		public global::CP.D2Array<bool> motionArea;

		public global::CP.D2Array<bool> cutsceneArea;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("addGrids")]
		public global::CP.D2Array<bool> AddUsingGrid;
	}
}
