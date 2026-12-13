using UnityEngine;

namespace FUnit
{
	public struct Circle3
	{
		public global::UnityEngine.Vector3 origin;

		public global::UnityEngine.Vector3 upVector;

		public float radius;

		public Circle3(global::UnityEngine.Vector3 origin, global::UnityEngine.Vector3 upVector, float radius)
		{
			this.origin = origin;
			this.upVector = upVector;
			this.radius = radius;
		}
	}
}
