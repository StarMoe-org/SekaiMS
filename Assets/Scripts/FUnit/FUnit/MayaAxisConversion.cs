using UnityEngine;

namespace FUnit
{
	public static class MayaAxisConversion
	{
		public static global::UnityEngine.Quaternion LookAtMayaAxes(global::UnityEngine.Vector3 mayaForward, global::UnityEngine.Vector3 mayaUp)
		{
			return global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = -mayaForward.x,
				y = mayaForward.y,
				z = mayaForward.z
			}, new global::UnityEngine.Vector3
			{
				x = -mayaUp.x,
				y = mayaUp.y,
				z = mayaUp.z
			});
		}
	}
}
