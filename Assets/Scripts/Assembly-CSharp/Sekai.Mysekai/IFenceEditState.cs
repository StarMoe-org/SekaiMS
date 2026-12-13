using UnityEngine;

namespace Sekai.Mysekai
{
	public interface IFenceEditState
	{
		void OnTap(GestureEventData eventData, global::UnityEngine.Ray ray);

		void OnLongTap(GestureEventData eventData, global::UnityEngine.Ray ray);

		void OnDragStart(global::UnityEngine.Ray ray);

		void OnDrag(global::UnityEngine.Ray ray);

		void OnDragEnd(global::UnityEngine.Ray ray);

		void OnPushLayoutCheckButton();

		void OnClickDecideButton();

		void OnClickCancelButton();

		void OnClickCameraRotationButton();

		void OnReceivePinchInOutEventData(GestureEventData data);

		void OnReceiveDuoDragEventData(GestureEventData data);

		void OnReceiveDuoTapEventData(GestureEventData data);
	}
}
