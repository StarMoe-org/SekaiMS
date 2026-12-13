using System;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class GlobalFixtureSettingsData
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 50f)]
		[global::UnityEngine.HeaderAttribute("アウトライン\u3000太さ")]
		private float _outlineWidth;

		[global::UnityEngine.RangeAttribute(-10f, 10f)]
		[global::UnityEngine.HeaderAttribute("アウトライン\u3000深度オフセット [増やすと手前にズレる]")]
		[global::UnityEngine.SerializeField]
		private float _outlineDepthOffset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("太さ 係数\u3000(ライト 方向)")]
		private float _outlineWidthMaxRate = 1f;

		[global::UnityEngine.HeaderAttribute("太さ 係数\u3000(ライト 反対方向)")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float _outlineWidthMinRate = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("アウトライン カラー")]
		private global::UnityEngine.Color _outlineColor;

		public float OutlineWidth => _outlineWidth;

		public float OutlineDepthOffset => _outlineDepthOffset;

		public float OutlineWidthMinRate => _outlineWidthMinRate;

		public float OutlineWidthMaxRate => _outlineWidthMaxRate;

		public global::UnityEngine.Color OutlineColor => _outlineColor;

		public GlobalFixtureSettingsData()
		{
			_outlineColor.r = 0f;
			_outlineColor.g = 0f;
			_outlineColor.b = 0f;
			_outlineColor.a = 1f;
		}
	}
}
