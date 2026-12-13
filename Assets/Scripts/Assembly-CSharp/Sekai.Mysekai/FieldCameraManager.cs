using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Data;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sekai.Mysekai
{
	public class FieldCameraManager : MysekaiSingletonMonoBehaviour<FieldCameraManager>
	{
		private FieldCamera _camera;

		private FieldCameraEffectController _fieldCameraEffectController;

		public FieldCamera FieldCamera => _camera;

		public FieldCameraEffectController FieldCameraEffectController => _fieldCameraEffectController;

		public global::UnityEngine.Camera View => _camera.ViewCamera;

		public global::UnityEngine.Transform Parent { get; private set; }

		public async global::Cysharp.Threading.Tasks.UniTask<bool> SetupFieldCamera()
		{
			global::UnityEngine.GameObject gameObject = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetMysekaiFieldCameraAssetBundleName(), global::Sekai.AssetBundleNames.GetMysekaiFieldCameraAssetName(), disposeAssetBundle: true);
			bool flag = gameObject == null;
			if (!flag)
			{
				_camera = UnityEngine.Object.Instantiate(gameObject).GetComponent<FieldCamera>();
				_fieldCameraEffectController = _camera.GetComponent<FieldCameraEffectController>();
				_camera.Setup();
				_camera.ViewCamera.GetUniversalAdditionalCameraData().SetRenderer(0);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.Gesture, OnReceiveGesture);
				FieldCamera camera = _camera;
				_fieldCameraEffectController.Setup(camera.transform);
			}
			return !flag;
		}

		public void RegisterParent(global::UnityEngine.Transform parent)
		{
			Parent = parent;
		}

		public void SetRenderer(global::Sekai.Mysekai.Data.MysekaiRendererType rendererType)
		{
			if (rendererType != global::Sekai.Mysekai.Data.MysekaiRendererType.Site && rendererType != global::Sekai.Mysekai.Data.MysekaiRendererType.Indoor)
			{
				throw new global::System.ArgumentOutOfRangeException($"想定外のレンダラータイプです : {rendererType}");
			}
			_camera.ViewCamera.GetUniversalAdditionalCameraData().SetRenderer((int)rendererType);
		}

		public void SetNearClipPlane(float nearClipPlane)
		{
			_camera.ViewCamera.nearClipPlane = nearClipPlane;
		}

		public void ResetNearClipPlane()
		{
			_camera.ResetNearClipPlane();
		}

		public void SetFarClipPlane(float farClipPlane)
		{
			_camera.ViewCamera.farClipPlane = farClipPlane;
		}

		public void ResetFarClipPlane()
		{
			_camera.ResetFarClipPlane();
		}

		public override bool IsDontDestroy()
		{
			return false;
		}

		private void OnReceiveGesture(MysekaiEventDataBase data)
		{
			GestureEventData gestureEventData = data as GestureEventData;
			switch (gestureEventData.Gesture)
			{
			case GestureType.DRAG:
				OnReceiveDragGesture(gestureEventData);
				break;
			case GestureType.DUO_DRAG:
				OnReceiveDuoDragGesture(gestureEventData);
				break;
			case GestureType.PINCH:
				OnReceivePinchGesture(gestureEventData);
				break;
			}
		}

		private void OnReceiveDragGesture(GestureEventData eventData)
		{
			if (eventData.State == InputState.UPDATE)
			{
				_camera.OnDrag(delta: eventData.DeltaVector2, pos: eventData.Position);
			}
		}

		private void OnReceiveDuoDragGesture(GestureEventData eventData)
		{
			if (eventData.State == InputState.UPDATE)
			{
				_camera.OnDuoDrag(delta: eventData.DeltaVector2, pos: eventData.Position);
			}
		}

		private void OnReceivePinchGesture(GestureEventData eventData)
		{
			if (eventData.State == InputState.UPDATE)
			{
				_camera.OnPinch(eventData.DeltaFloat);
			}
		}

		public void ResetParent()
		{
			_camera.ViewCamera.transform.SetParent(Parent, worldPositionStays: false);
		}

		public void ResetAll()
		{
			ResetParent();
			_camera.ResetNearClipPlane();
			_camera.ResetFarClipPlane();
		}
	}
}
