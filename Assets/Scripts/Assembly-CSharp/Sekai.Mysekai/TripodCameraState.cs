using System;
using CP;
using Sekai.FSM;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class TripodCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private const float MIN_DISTANCE = 1f;

		private const float INITIALIZE_DISTANCE = 2.5f;

		private const float INITIALIZE_HEIGHT = 0.5f;

		private const float MAX_DISTANCE = 5f;

		private readonly global::UnityEngine.Vector2 INITIALIZE_OFFSET = default;

		private readonly float MIN_PITCH = -15f;

		private readonly float MAX_PITCH = 75f;

		private readonly float MIN_FOV = 30f;

		private readonly float MAX_FOV = 60f;

		private readonly FieldCameraModel _model;

		private global::UnityEngine.Vector3 startLookAt;

		public TripodCameraState(FieldCamera camera)
			: base(camera)
		{
			FieldCameraModel fieldCameraModel = new FieldCameraModel(camera.Model)
			{
				Pitch = 0f,
				Distance = 2.5f,
				MinDistance = 1f,
				MaxDistance = 5f,
				Yaw = 0f
			};
			float mIN_PITCH = MIN_PITCH;
			float mAX_PITCH = MAX_PITCH;
			fieldCameraModel.MinPitch = mIN_PITCH;
			fieldCameraModel.MaxPitch = mAX_PITCH;
			global::UnityEngine.Vector2 iNITIALIZE_OFFSET = INITIALIZE_OFFSET;
			fieldCameraModel.Offset = new global::UnityEngine.Vector3
			{
				x = iNITIALIZE_OFFSET.x,
				y = iNITIALIZE_OFFSET.y
			};
			_model = fieldCameraModel;
		}

		public void OnEnter()
		{
			FieldCamera owner = _owner;
			owner.SetLock(isLock: false);
			FieldCameraModel model = owner.Model;
			if (model == null)
			{
				throw new global::System.NullReferenceException();
			}
			model.Offset = global::UnityEngine.Vector3.zero;
			FieldCameraModel model2 = _owner.Model;
			FieldCameraModel model3 = _model;
			if (model3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float yaw = model2.Yaw;
			float pitch = model2.Pitch;
			model3.Yaw = yaw;
			model3.Pitch = pitch;
			model3.Distance = model2.Distance;
			model3.LookAt = model2.LookAt;
			_owner.UpdatePositionFixedY(GetCameraPosY());
			_owner.UpdateLookAt();
			_owner.SetNearClipPlane(MysekaiPhotoShotUtility.CameraNearClipPlane);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.HideObstacleListIfNeeded(global::Sekai.Mysekai.Site.SiteObjectManager.HideMode.PhotoMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.HideObstacleListIfNeeded();
		}

		private float GetCameraPosY()
		{
			return MysekaiUtility.GetPlayerPos().y + 0.5f;
		}

		public void OnExit()
		{
			_owner.ResetNearClipPlane();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.ShowAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ShowAll();
		}

		public void OnUpdate()
		{
		}

		public override void ResetCameraSetting()
		{
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
			float fieldOfView = _owner.ViewCamera.fieldOfView;
			global::UnityEngine.Camera viewCamera = _owner.ViewCamera;
			float num = addDistanceRatioConfig;
			float mIN_FOV = MIN_FOV;
			float mAX_FOV = MAX_FOV;
			viewCamera.fieldOfView = ((fieldOfView + num * distance * -5f < mIN_FOV) ? mIN_FOV : ((!(fieldOfView + num * distance * -5f > mAX_FOV)) ? (fieldOfView + num * distance * -5f) : mAX_FOV));
		}
	}
}
