using UnityEngine;

namespace FUnit
{
	public class AlignPositionToObject : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Transform target;

		private void LateUpdate()
		{
			if (!(target == null))
			{
				transform.position = target.position;
			}
		}
	}
}
