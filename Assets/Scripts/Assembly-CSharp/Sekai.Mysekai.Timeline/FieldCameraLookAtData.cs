using System;
using UnityEngine;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	public class FieldCameraLookAtData
	{
		[global::UnityEngine.SerializeField]
		private bool _isUseStart;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _startLookAt;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _endLookAt;

		public bool IsUseStart => _isUseStart;

		public global::UnityEngine.Vector3 StartLookAt => _startLookAt;

		public global::UnityEngine.Vector3 EndLookAt => _endLookAt;
	}
}
