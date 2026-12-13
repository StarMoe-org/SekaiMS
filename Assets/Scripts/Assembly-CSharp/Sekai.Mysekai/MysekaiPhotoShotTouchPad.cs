using CP;
using Sekai.Mysekai.Event;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Mysekai
{
	public class MysekaiPhotoShotTouchPad : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler
	{
		[global::UnityEngine.SerializeField]
		private global::CP.ClickDetector _clickDetector;

		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (isActiveAndEnabled)
			{
				global::Sekai.Mysekai.Event.OnDragTouchPadEventData onDragTouchPadEventData = new global::Sekai.Mysekai.Event.OnDragTouchPadEventData(new TouchData(eventData.pointerId, eventData.pressPosition));
				onDragTouchPadEventData.TouchData.Delta = eventData.delta;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.PhotoShotTouchPad, onDragTouchPadEventData);
			}
		}

		public void Enable(bool enable)
		{
			_clickDetector.enabled = enable;
			enabled = enable;
		}
	}
}
