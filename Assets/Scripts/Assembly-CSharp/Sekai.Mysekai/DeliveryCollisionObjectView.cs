using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DeliveryCollisionObjectView : global::UnityEngine.MonoBehaviour, ICollisionObject
	{
		[global::UnityEngine.SerializeField]
		private float _radius = 1f;

		[global::UnityEngine.SerializeField]
		private DeliveryObjectType _objectType;

		public float Radius => _radius;

		public DeliveryObjectType ObjectType => _objectType;

		public global::UnityEngine.Vector3 Position => transform.position;

		public MysekaiCollisionType CollisionType => MysekaiCollisionType.Delivery;

		public MysekaiUniqueID UniqueId { get; private set; }

		private void Awake()
		{
			UniqueId = new MysekaiUniqueID(global::System.Guid.NewGuid().ToString());
		}

		public void OnPlayerCollisionEnter()
		{
		}

		public void OnPlayerCollisionExit()
		{
		}
	}
}
