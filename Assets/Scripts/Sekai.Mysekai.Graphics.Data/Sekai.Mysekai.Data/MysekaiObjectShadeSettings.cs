using System;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class MysekaiObjectShadeSettings
	{
		[field: global::UnityEngine.SerializeField]
		[field: global::UnityEngine.HeaderAttribute("陰影 しきい値")]
		[field: global::UnityEngine.RangeAttribute(0f, 1f)]
		public float EdgeThreshold { get; private set; } = 0.65f;

		[field: global::UnityEngine.RangeAttribute(0.001f, 0.2f)]
		[field: global::UnityEngine.SerializeField]
		[field: global::UnityEngine.HeaderAttribute("陰影 なめらかさ")]
		public float EdgeSmoothness { get; private set; } = 0.04f;

		[field: global::UnityEngine.RangeAttribute(-1f, 1f)]
		[field: global::UnityEngine.SerializeField]
		[field: global::UnityEngine.HeaderAttribute("ShadowMask\u3000エッジ1")]
		public float ShadowMaskEdge1 { get; private set; }

		[field: global::UnityEngine.HeaderAttribute("ShadowMask\u3000エッジ2")]
		[field: global::UnityEngine.RangeAttribute(-1f, 1f)]
		[field: global::UnityEngine.SerializeField]
		public float ShadowMaskEdge2 { get; private set; } = 0.8f;

		[field: global::UnityEngine.SerializeField]
		[field: global::UnityEngine.HeaderAttribute("ShadowMask\u3000デバッグ表示")]
		public bool DebugShadowMask { get; private set; }
	}
}
