using UnityEngine;

namespace FUnit.Physics2D
{
	public interface ISceneBounds
	{
		bool PerformEmbeddedCheck(global::UnityEngine.Vector2 startPosition, float radius, ref global::UnityEngine.Vector2 newPosition, ref global::UnityEngine.Vector2 hitNormal);

		bool PerformMovementCollisionCheck(global::UnityEngine.Vector2 previousPosition, float collisionRadius, ref global::UnityEngine.Vector2 newPosition, ref float stopT, ref global::UnityEngine.Vector2 hitNormal);

		global::UnityEngine.Vector2 ConstrainCircleToBounds(global::UnityEngine.Vector2 origin, float radius);
	}
}
