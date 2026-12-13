using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public class CameraParam : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeReference]
		public global::UnityEngine.AnimationCurve _distance;

		[global::UnityEngine.SerializeReference]
		public global::UnityEngine.AnimationCurve _yaw;

		[global::UnityEngine.SerializeReference]
		public global::UnityEngine.AnimationCurve _pitch;

		[global::UnityEngine.SerializeReference]
		public global::UnityEngine.AnimationCurve _movePathSpeed;

		[global::UnityEngine.SerializeReference]
		public global::UnityEngine.AnimationCurve _movePathHigh;

		[global::UnityEngine.SerializeReference]
		public global::UnityEngine.AnimationCurve _moveCameraXPath;

		[global::UnityEngine.SerializeReference]
		public global::UnityEngine.AnimationCurve _moveCameraZPath;
	}
}
