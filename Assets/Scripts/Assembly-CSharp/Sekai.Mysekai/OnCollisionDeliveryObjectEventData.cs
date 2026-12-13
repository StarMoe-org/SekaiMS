namespace Sekai.Mysekai
{
	public class OnCollisionDeliveryObjectEventData : MysekaiEventDataBase
	{
		public enum CollisionType
		{
			Enter,
			Exit
		}

		public readonly CollisionType OnCollisionType;

		public readonly DeliveryObjectType DeliveryObjectType;

		private OnCollisionDeliveryObjectEventData(CollisionType collisionType, DeliveryObjectType deliveryObjectType)
			: base(MysekaiEventType.OnCollisionDeliveryObject)
		{
			OnCollisionType = collisionType;
			DeliveryObjectType = deliveryObjectType;
		}

		public static OnCollisionDeliveryObjectEventData CreateEnterEvent(DeliveryObjectType deliveryObjectType)
		{
			return new OnCollisionDeliveryObjectEventData(CollisionType.Enter, deliveryObjectType);
		}

		public static OnCollisionDeliveryObjectEventData CreateExitEvent(DeliveryObjectType deliveryObjectType)
		{
			return new OnCollisionDeliveryObjectEventData(CollisionType.Exit, deliveryObjectType);
		}
	}
}
