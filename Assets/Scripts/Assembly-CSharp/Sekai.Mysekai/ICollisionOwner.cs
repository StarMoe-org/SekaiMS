using UnityEngine;

namespace Sekai.Mysekai
{
	public interface ICollisionOwner
	{
		global::UnityEngine.Transform Transform { get; }

		float Radius { get; }

		MysekaiCollisionBox2D AdditionalCollisionBox { get; }

		void OnEnterCollision(ICollisionObject mysekaiCollisionObject);

		void OnExitCollision(ICollisionObject mysekaiCollisionObject);
	}
}
