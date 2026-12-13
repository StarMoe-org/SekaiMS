using System;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HeadUpDisplayBase : global::UnityEngine.MonoBehaviour
	{
		protected global::UnityEngine.Camera fieldCamera;

		protected global::UnityEngine.Camera uiCamera;

		protected global::UnityEngine.Vector3 _offset = global::UnityEngine.Vector3.zero;

		protected global::UnityEngine.Transform _transform;

		protected global::UnityEngine.Vector3 _screenPoint;

		public MysekaiUniqueID UId { get; protected set; }

		protected void Setup(global::UnityEngine.Camera camera = null)
		{
			fieldCamera = ((!(camera != null)) ? global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.View : camera);
			uiCamera = global::Sekai.ScreenManager.Instance.GetUICamera();
			_transform = transform;
		}

		public virtual void Clear()
		{
			UId = null;
			fieldCamera = null;
			uiCamera = null;
		}

		public virtual void Show()
		{
			gameObject.SetActive(value: true);
		}

		public virtual void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public virtual void UpdatePosition(global::UnityEngine.Vector3 followTargetPosition)
		{
			if (!global::CP.GameObjectUtility.IsNull(fieldCamera) && !global::CP.GameObjectUtility.IsNull(uiCamera))
			{
				global::UnityEngine.Transform parent = GetComponent<global::UnityEngine.RectTransform>().parent;
				global::UnityEngine.Camera camera = fieldCamera;
				float y = _offset.y;
				float z = _offset.z;
				float x = _offset.x;
				global::UnityEngine.Vector3 vector = (_screenPoint = camera.WorldToScreenPoint(new global::UnityEngine.Vector3
				{
					x = followTargetPosition.x + x,
					y = followTargetPosition.y + y,
					z = followTargetPosition.z + z
				}));
				global::UnityEngine.Camera cam = uiCamera;
				if (parent is not null && !(parent is global::UnityEngine.RectTransform))
				{
					throw new global::System.InvalidCastException();
				}
				bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(parent as global::UnityEngine.RectTransform, new global::UnityEngine.Vector2
				{
					x = vector.x,
					y = vector.y
				}, cam, out var localPoint);
				_transform.localPosition = new global::UnityEngine.Vector3
				{
					x = localPoint.x,
					y = localPoint.y
				};
			}
		}

		protected bool IsBehindCamera(global::UnityEngine.Vector3 followTargetPosition)
		{
			global::UnityEngine.Camera viewCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera;
			global::UnityEngine.Vector3 position = viewCamera.transform.position;
			global::UnityEngine.Vector3 forward = viewCamera.transform.forward;
			return (followTargetPosition.z - position.z) * forward.z + ((followTargetPosition.x - position.x) * forward.x + (followTargetPosition.y - position.y) * forward.y) < 0f;
		}
	}
}
