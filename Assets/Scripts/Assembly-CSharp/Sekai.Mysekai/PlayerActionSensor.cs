using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerActionSensor : ICollisionObject
	{
		private global::UnityEngine.Transform _attachPoint;

		public MysekaiUniqueID UniqueId { get; }

		public float Radius { get; }

		public MysekaiCollisionType CollisionType { get; }

		public MysekaiPlayerActionType PlayerActionType { get; private set; }

		public global::UnityEngine.Vector3 Position
		{
			get
			{
				if (global::CP.GameObjectUtility.IsNull(_attachPoint))
				{
					return global::UnityEngine.Vector3.zero;
				}
				return _attachPoint.position;
			}
		}

		public global::UnityEngine.Vector3 Dir => _attachPoint.forward;

		public PlayerActionSensor(MysekaiUniqueID uid, float radius, global::UnityEngine.Transform point)
		{
			UniqueId = uid;
			_attachPoint = point;
			Radius = radius;
			CollisionType = MysekaiCollisionType.Gimmick;
		}

		public PlayerActionSensor(float radius, global::UnityEngine.Transform point)
		{
			_attachPoint = point;
			Radius = radius;
			CollisionType = MysekaiCollisionType.Gimmick;
		}

		public void SetSensorType(MysekaiPlayerActionType type)
		{
			PlayerActionType = type;
		}

		public void OnPlayerCollisionEnter()
		{
		}

		public void OnPlayerCollisionExit()
		{
		}
	}
}
