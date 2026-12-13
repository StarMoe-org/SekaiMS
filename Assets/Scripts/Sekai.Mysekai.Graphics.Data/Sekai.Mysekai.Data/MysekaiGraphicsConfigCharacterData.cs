using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::UnityEngine.CreateAssetMenuAttribute]
	public class MysekaiGraphicsConfigCharacterData : global::UnityEngine.ScriptableObject
	{
		[field: global::UnityEngine.HeaderAttribute("球面法線 影 エッジ")]
		[field: global::UnityEngine.RangeAttribute(-1f, 1f)]
		[field: global::UnityEngine.SerializeField]
		public float FaceSphereShadowEdge { get; private set; }

		[field: global::UnityEngine.SerializeField]
		[field: global::UnityEngine.HeaderAttribute("球面法線 影 エッジ滑らかさ")]
		[field: global::UnityEngine.RangeAttribute(0f, 1f)]
		public float FaceSphereShadowSmoothness { get; private set; } = 1f;
	}
}
