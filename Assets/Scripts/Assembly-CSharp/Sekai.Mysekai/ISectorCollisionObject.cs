using UnityEngine;

namespace Sekai.Mysekai
{
	public interface ISectorCollisionObject : ICollisionObject
	{
		global::UnityEngine.Quaternion Rotation { get; }

		float Angle { get; }
	}
}
