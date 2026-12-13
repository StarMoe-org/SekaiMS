using System;
using UnityEngine;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	public class FieldCameraRollingData
	{
		[global::UnityEngine.SerializeField]
		private bool _isUseStart;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _startRolling;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _endRolling;

		public bool IsUseStart => _isUseStart;

		public global::UnityEngine.Vector3 StartRolling => _startRolling;

		public global::UnityEngine.Vector3 EndRolling => _endRolling;
	}
}
