using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Mysekai
{
	public class DeliverySiteView : MysekaiSiteView
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _playerJumpOffsetPosition;

		[global::UnityEngine.SerializeField]
		private DeliveryCollisionObjectView[] _deliveryCollisionObjects;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _itemDropStartPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Timeline.SignalReceiver _deliveryAnimationSignalReceiver;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView> _dropItemViewList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView> _unSynchronizedDropItemViewList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView> _unSynchronizedAutoGatherItemViewList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiAreaDropItemView>();

		public global::UnityEngine.Vector3 PlayerJumpOffsetPosition => _playerJumpOffsetPosition;

		public DeliveryCollisionObjectView[] DeliveryCollisionObjects => _deliveryCollisionObjects;

		public global::UnityEngine.Transform ItemDropStartPosition => _itemDropStartPosition;

		public global::UnityEngine.Timeline.SignalReceiver DeliveryAnimationSignalReceiver => _deliveryAnimationSignalReceiver;

		public DeliveryPlaceObjectView DeliveryPlaceView { get; private set; }

		public DeliveryInformationObjectView DeliveryInformationView { get; private set; }

		public void Initialize()
		{
			DeliveryCollisionObjectView deliveryCollisionObjectView = _deliveryCollisionObjects.FirstOrDefault((DeliveryCollisionObjectView obj) => obj.ObjectType == DeliveryObjectType.DeliveryPlace);
			DeliveryPlaceView = ((deliveryCollisionObjectView is null) ? null : (deliveryCollisionObjectView as DeliveryPlaceObjectView));
			DeliveryCollisionObjectView deliveryCollisionObjectView2 = _deliveryCollisionObjects.FirstOrDefault((DeliveryCollisionObjectView obj) => obj.ObjectType == DeliveryObjectType.Information);
			DeliveryInformationView = ((deliveryCollisionObjectView2 is null) ? null : (deliveryCollisionObjectView2 as DeliveryInformationObjectView));
		}

		public void AddDropItemView(MysekaiAreaDropItemView itemView)
		{
			if (!(itemView == null))
			{
				_dropItemViewList.Add(itemView);
			}
		}

		public void RemoveDropItemView(MysekaiUniqueID uniqueId)
		{
			MysekaiAreaDropItemView dropItemView = GetDropItemView(uniqueId);
			if (dropItemView != null)
			{
				bool flag = _dropItemViewList.Remove(dropItemView);
				global::UnityEngine.Object.Destroy(dropItemView.gameObject);
			}
		}

		public MysekaiAreaDropItemView GetDropItemView(MysekaiUniqueID uniqueId)
		{
			return _dropItemViewList.FirstOrDefault((MysekaiAreaDropItemView item) => item.UniqueId == uniqueId);
		}
	}
}
