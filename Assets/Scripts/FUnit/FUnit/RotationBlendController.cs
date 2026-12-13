using UnityEngine;

namespace FUnit
{
	public class RotationBlendController : ConstraintBase
	{
		public global::UnityEngine.Transform target1;

		public global::UnityEngine.Transform target2;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float weight = 0.5f;

		private global::UnityEngine.Vector3 initialPosition;

		private global::UnityEngine.Quaternion initialRotation;

		public override void UpdateConstraint()
		{
			if (!(target1 == null) && !(target2 == null))
			{
				global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.Lerp(target1.rotation, target2.rotation, weight);
				global::UnityEngine.Transform transform = base.transform;
				transform.rotation = rotation;
				global::UnityEngine.Quaternion localRotation = transform.localRotation;
				float x = initialRotation.x;
				float y = initialRotation.y;
				float z = initialRotation.z;
				float w = initialRotation.w;
				transform.localRotation = new global::UnityEngine.Quaternion
				{
					x = localRotation.y * z + (localRotation.w * x + localRotation.x * w) - localRotation.z * y,
					y = localRotation.z * x + (localRotation.w * y + localRotation.y * w) - localRotation.x * z,
					z = localRotation.x * y + (localRotation.w * z + localRotation.z * w) - localRotation.y * x,
					w = localRotation.w * w - localRotation.x * x - localRotation.y * y - localRotation.z * z
				};
				transform.localScale = global::UnityEngine.Vector3.one;
				transform.localPosition = initialPosition;
			}
		}

		private void Start()
		{
			global::UnityEngine.Transform transform = base.transform;
			initialPosition = transform.localPosition;
			initialRotation = transform.localRotation;
		}
	}
}
