using System;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class MysekaiGraphicsConfigTreeData
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture2D _rareOverlayTexture;

		public global::UnityEngine.Texture2D RareOverlayTexture => _rareOverlayTexture;
	}
}
