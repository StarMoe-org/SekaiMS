using System;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class GlobalCharacterSettingsData
	{
		[global::UnityEngine.HeaderAttribute("アウトライン\u3000太さ")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 20f)]
		private float outlineWidth = 1f;

		[global::UnityEngine.RangeAttribute(-10f, 10f)]
		[global::UnityEngine.HeaderAttribute("アウトライン\u3000深度オフセット [増やすと手前にズレる]")]
		[global::UnityEngine.SerializeField]
		private float outlineDepthOffset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("太さ 係数\u3000(ライト 方向)")]
		private float outlineWidthMaxRate = 1f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("太さ 係数\u3000(ライト 反対方向)")]
		[global::UnityEngine.SerializeField]
		private float outlineWidthMinRate = 1f;

		[global::UnityEngine.HeaderAttribute("アウトライン カラー")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color outlineColor;

		public float OutlineWidth => outlineWidth;

		public float OutlineDepthOffset => outlineDepthOffset;

		public float OutlineWidthMinRate => outlineWidthMinRate;

		public float OutlineWidthMaxRate => outlineWidthMaxRate;

		public global::UnityEngine.Color OutlineColor => outlineColor;

		public GlobalCharacterSettingsData()
		{
			outlineColor.r = 0f;
			outlineColor.g = 0f;
			outlineColor.b = 0f;
			outlineColor.a = 1f;
		}
	}
}
