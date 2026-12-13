using System;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class OverrideLightAngleData
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("使用する?")]
		private bool _isActive;

		[global::UnityEngine.HeaderAttribute("[ライト] Directional Light ヨコの向き (0 ~ 360)")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-360f, 360f)]
		private float _angleXZ;

		[global::UnityEngine.HeaderAttribute("[ライト] Directional Light タテの向き (90: 真上, 0: 水平)")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 90f)]
		private float _angleY = 55f;

		public bool IsActive => _isActive;

		public float AngleXZ => _angleXZ;

		public float AngleY => _angleY;
	}
}
