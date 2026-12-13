using System;
using UnityEngine;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	public class FieldCameraDistanceData
	{
		[global::UnityEngine.SerializeField]
		private bool _isUseStart;

		[global::UnityEngine.SerializeField]
		private float _startDistance;

		[global::UnityEngine.SerializeField]
		private float _endDistance;

		public bool IsUseStart => _isUseStart;

		public float StartDistance => _startDistance;

		public float EndDistance => _endDistance;
	}
}
