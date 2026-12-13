using UnityEngine;

namespace FUnit
{
	public class ConstrainRotation : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Transform target;

		private void LateUpdate()
		{
			if (target != null)
			{
				transform.rotation = target.rotation;
			}
		}
	}
}
