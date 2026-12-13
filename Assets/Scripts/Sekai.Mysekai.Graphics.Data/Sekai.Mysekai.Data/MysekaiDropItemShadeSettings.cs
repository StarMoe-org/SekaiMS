using System;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class MysekaiDropItemShadeSettings
	{
		[field: global::UnityEngine.RangeAttribute(0f, 1f)]
		[field: global::UnityEngine.HeaderAttribute("環境ライトの影響度")]
		[field: global::UnityEngine.SerializeField]
		public float PhenomenaLightIntensity { get; private set; }

		[field: global::UnityEngine.SerializeField]
		[field: global::UnityEngine.RangeAttribute(0f, 1f)]
		[field: global::UnityEngine.HeaderAttribute("陰影 強度")]
		public float NormalShadingIntensity { get; private set; }

		[field: global::UnityEngine.SerializeField]
		[field: global::UnityEngine.RangeAttribute(0f, 1f)]
		[field: global::UnityEngine.HeaderAttribute("陰影 しきい値")]
		public float NormalShadingEdgeThreshold { get; private set; } = 0.65f;

		[field: global::UnityEngine.HeaderAttribute("陰影 なめらかさ")]
		[field: global::UnityEngine.RangeAttribute(0.001f, 0.2f)]
		[field: global::UnityEngine.SerializeField]
		public float NormalShadingEdgeSmoothness { get; private set; } = 0.04f;
	}
}
