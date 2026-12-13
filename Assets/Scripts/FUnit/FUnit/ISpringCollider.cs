using UnityEngine;

namespace FUnit
{
	public interface ISpringCollider
	{
		SpringBone.CollisionStatus CheckForCollisionAndReact(global::UnityEngine.Vector3 headPosition, float length, ref global::UnityEngine.Vector3 tailPosition, float tailRadius, ref global::UnityEngine.Vector3 hitNormal);

		void CachePerFrameData();
	}
}
