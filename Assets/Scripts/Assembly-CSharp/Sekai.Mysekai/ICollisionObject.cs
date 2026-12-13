using UnityEngine;

namespace Sekai.Mysekai
{
	public interface ICollisionObject
	{
		float Radius { get; }

		MysekaiCollisionType CollisionType { get; }

		MysekaiUniqueID UniqueId { get; }

		global::UnityEngine.Vector3 Position { get; }

		void OnPlayerCollisionEnter();

		void OnPlayerCollisionExit();
	}
}
