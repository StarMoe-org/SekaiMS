using System;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class GlobalCloudSettings
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("雲テクスチャ")]
		private global::UnityEngine.Texture2D cloudShadowTexture;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("雲 不透明度")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float cloudShadowOpacity;

		[global::UnityEngine.RangeAttribute(0.05f, 1f)]
		[global::UnityEngine.HeaderAttribute("雲 テクスチャ 大きさ")]
		[global::UnityEngine.SerializeField]
		private float cloudShadowTextureSize = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("雲 UVスクロール")]
		private global::UnityEngine.Vector2 cloudScrollVelocity = default;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("雲 移動スピード")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float cloudScrollSpeed = 1f;

		public global::UnityEngine.Texture2D CloudShadowTexture => cloudShadowTexture;

		public float CloudShadowTextureSize => cloudShadowTextureSize;

		public float CloudShadowOpacity => cloudShadowOpacity;

		public global::UnityEngine.Vector2 CloudScrollVelocity => cloudScrollVelocity;

		public float CloudScrollSpeed => cloudScrollSpeed;
	}
}
