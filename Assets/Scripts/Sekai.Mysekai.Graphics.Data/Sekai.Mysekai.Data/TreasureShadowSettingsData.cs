using System;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class TreasureShadowSettingsData
	{
		[global::UnityEngine.HeaderAttribute("宝箱(紙飛行機)の影 エッジの滑らかさ")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.MinAttribute(0.001f)]
		private float _edgeSmoothness = 1.5f;

		public float EdgeSmoothness => _edgeSmoothness;
	}
}
