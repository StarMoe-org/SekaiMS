using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public class CameraSetting : global::UnityEngine.ScriptableObject
	{
		public global::UnityEngine.Vector3 offset = new global::UnityEngine.Vector3
		{
			y = 1f
		};

		public float distance;

		public float minDistance = 1.7f;

		public float maxDistance = 5f;

		public float initYaw;

		public float initPitch;

		public float minPitch;

		public float maxPitch;

		public float rotSensitivity;

		public float fov = 50f;
	}
}
