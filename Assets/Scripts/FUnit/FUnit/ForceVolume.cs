using UnityEngine;

namespace FUnit
{
	public class ForceVolume : ForceProvider
	{
		public float strength = 0.01f;

		private global::UnityEngine.Transform cachedTransform;

		private global::UnityEngine.Vector3 forward;

		public override bool IsActiveThisFrame()
		{
			if (isActiveAndEnabled)
			{
				return strength > 0.0001f;
			}
			return false;
		}

		public override global::UnityEngine.Vector3 GetForceOnBone(SpringBone springBone)
		{
			float num = strength;
			float x = forward.x;
			float y = forward.y;
			float z = forward.z;
			return new global::UnityEngine.Vector3
			{
				x = num * x,
				y = num * y,
				z = num * z
			};
		}

		private void Awake()
		{
			cachedTransform = transform;
		}

		private void LateUpdate()
		{
			forward = cachedTransform.forward;
		}
	}
}
