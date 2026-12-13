using System;
using CP;
using Sekai.FSM;
using Sekai.Mysekai.Site;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class PhotoShotCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private const float MIN_DISTANCE = 1f;

		private const float INITIALIZE_DISTANCE = 2f;

		private const float INITIALIZE_HEIGHT = 0.5f;

		private const float INITIALIZE_FOV = 45f;

		private const float MAX_DISTANCE = 5f;

		private readonly global::UnityEngine.Vector2 INITIALIZE_OFFSET = default;

		private readonly float MIN_PITCH = -15f;

		private readonly float MAX_PITCH = 75f;

		private readonly float MIN_FOV = 30f;

		private readonly float MAX_FOV = 60f;

		private readonly FieldCameraModel _model;

		public PhotoShotCameraState(FieldCamera camera)
			: base(camera)
		{
			FieldCameraModel fieldCameraModel = new FieldCameraModel(camera.Model)
			{
				Pitch = 0f,
				Distance = 2f,
				MinDistance = 1f,
				MaxDistance = 5f,
				Yaw = 0f
			};
			float mIN_PITCH = MIN_PITCH;
			float mAX_PITCH = MAX_PITCH;
			fieldCameraModel.MinPitch = mIN_PITCH;
			fieldCameraModel.MaxPitch = mAX_PITCH;
			global::UnityEngine.Vector2 iNITIALIZE_OFFSET = INITIALIZE_OFFSET;
			fieldCameraModel._Offset.z = 0f;
			fieldCameraModel.FOV = 45f;
			fieldCameraModel._Offset.x = iNITIALIZE_OFFSET.x;
			fieldCameraModel._Offset.y = iNITIALIZE_OFFSET.y;
			_model = fieldCameraModel;
		}

		public void OnEnter()
		{
			_owner.SetLock(isLock: false);
			PlayerAvatarPresenter focusTarget = GetFocusTarget();
			focusTarget.SetVisible(isVisible: false);
			PlayerAvatarView playerAvatarView = focusTarget.PlayerAvatarView;
			FieldCameraModel model = _model;
			global::UnityEngine.Vector3 vector = playerAvatarView.transform.rotation.eulerAngles;
			model.Yaw = vector.y;
			global::UnityEngine.Vector3 forward = focusTarget.PlayerAvatarView.transform.forward;
			FieldCameraModel model2 = _model;
			global::UnityEngine.Vector3 position = focusTarget.Position;
			model2.LookAt = new global::UnityEngine.Vector3
			{
				x = forward.x + position.x + 0f,
				y = position.y + 0f + 0.5f,
				z = forward.z + position.z + 0f
			};
			FieldCameraModel model3 = _owner.Model;
			if (model3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			model3.Offset = global::UnityEngine.Vector3.zero;
			FieldCamera owner = _owner;
			FieldCameraModel model4 = _model;
			FieldCameraModel model5 = owner.Model;
			if (model5 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float minDistance = model4.MinDistance;
			float maxDistance = model4.MaxDistance;
			model5.MinDistance = minDistance;
			model5.MaxDistance = maxDistance;
			float minPitch = model4.MinPitch;
			float maxPitch = model4.MaxPitch;
			model5.MinPitch = minPitch;
			model5.MaxPitch = maxPitch;
			model5.FOV = model4.FOV;
			owner.UpdateFOV();
			_owner.ViewCamera.nearClipPlane = MysekaiPhotoShotUtility.CameraNearClipPlane;
			_model.Distance = 2f;
			global::UnityEngine.Vector3 position2 = focusTarget.Position;
			global::UnityEngine.Vector3 position3 = focusTarget.Position;
			FieldCameraModel model6 = _model;
			FieldCamera owner2 = _owner;
			FieldCameraModel model7 = owner2.Model;
			if (global::UnityEngine.AI.NavMesh.Raycast(targetPosition: owner2.GetPosition(yaw: model6.Yaw, pitch: model6.Pitch, lookAt: model6.LookAt, distance: model6.Distance, offset: model7.Offset), sourcePosition: new global::UnityEngine.Vector3
			{
				x = position2.x,
				y = 0.5f,
				z = position3.z
			}, hit: out var hit, areaMask: -1))
			{
				FieldCameraModel model8 = _model;
				global::UnityEngine.Vector3 position4 = ((global::UnityEngine.AI.NavMeshHit)hit).position;
				model8.Distance = (float)global::System.Math.Sqrt((position3.z - position4.z) * (position3.z - position4.z) + ((position2.x - position4.x) * (position2.x - position4.x) + (0.5f - position4.y) * (0.5f - position4.y)));
			}
			FieldCamera owner3 = _owner;
			CameraStateType prevKey = owner3._stateMachine.PrevKey;
			FieldCameraModel model9 = _model;
			FieldCameraModel model10 = owner3.Model;
			float yaw = model9.Yaw;
			float pitch = model9.Pitch;
			DoTweenCameraSetting(model9.LookAt, toFov: model10.FOV, distance: model9.Distance, toRotate: new global::UnityEngine.Vector2
			{
				x = pitch,
				y = yaw
			}, duration: (prevKey != CameraStateType.TripodCamera) ? 0f : 0.2f);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.HideObstacleListIfNeeded(global::Sekai.Mysekai.Site.SiteObjectManager.HideMode.PhotoMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.HideObstacleListIfNeeded();
			ResetHouseDither(forceReset: true);
		}

		public void OnExit()
		{
			GetFocusTarget()?.SetVisible(isVisible: true);
			_owner.ResetNearClipPlane();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.ShowAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ShowAll();
		}

		public void OnUpdate()
		{
			_owner.UpdatePositionFixedY(GetCameraPosY());
			_owner.UpdateLookAt();
		}

		private float GetCameraPosY()
		{
			return MysekaiUtility.GetPlayerPos().y + 0.5f;
		}

		private PlayerAvatarPresenter GetFocusTarget()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				return (!global::CP.GameObjectUtility.IsNull(player)) ? player : null;
			}
			return null;
		}

		public override void ResetCameraSetting()
		{
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
			if (!_owner.IsLock)
			{
				FieldCameraModel model = _model;
				float pitch = model.Pitch;
				float rotSensitivity = model.RotSensitivity;
				float yaw = model.Yaw;
				float minPitch = model.MinPitch;
				float maxPitch = model.MaxPitch;
				float yaw2;
				if (!(yaw + delta.x * rotSensitivity - (float)global::System.Math.Floor((yaw + delta.x * rotSensitivity) / 360f) * 360f < 0f))
				{
					float num = yaw + delta.x * rotSensitivity - (float)global::System.Math.Floor((yaw + delta.x * rotSensitivity) / 360f) * 360f;
					float num2 = 360f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					yaw2 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					yaw2 = 0f;
				}
				model.Yaw = yaw2;
				model.Pitch = ((pitch - delta.y * rotSensitivity < minPitch) ? minPitch : ((!(pitch - delta.y * rotSensitivity > maxPitch)) ? (pitch - delta.y * rotSensitivity) : maxPitch));
				global::UnityEngine.Vector3 euler = new global::UnityEngine.Vector3
				{
					x = ((pitch - delta.y * rotSensitivity < minPitch) ? minPitch : ((!(pitch - delta.y * rotSensitivity > maxPitch)) ? (pitch - delta.y * rotSensitivity) : maxPitch)) * ((float)3.141592653589793 / 180f)
				};
				float num11;
				if (!(yaw + delta.x * rotSensitivity - (float)global::System.Math.Floor((yaw + delta.x * rotSensitivity) / 360f) * 360f < 0f))
				{
					float num6 = yaw + delta.x * rotSensitivity - (float)global::System.Math.Floor((yaw + delta.x * rotSensitivity) / 360f) * 360f;
					float num7 = 360f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
				}
				else
				{
					num11 = 0f;
				}
				euler.y = num11 * ((float)3.141592653589793 / 180f);
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(euler * 57.29578f);
				_owner.UpdateRotation(quaternion);
				global::UnityEngine.Transform transform = _owner.ViewCamera.transform;
				global::UnityEngine.Vector3 forward = transform.forward;
				FieldCameraModel model2 = _model;
				FieldCamera owner = _owner;
				float distance = model2.Distance;
				FieldCameraModel model3 = owner.Model;
				global::UnityEngine.Vector3 position = transform.position;
				model3.LookAt = new global::UnityEngine.Vector3
				{
					x = forward.x * distance + position.x,
					y = forward.y * distance + position.y,
					z = forward.z * distance + position.z
				};
				global::UnityEngine.Vector3 eulerAngles = transform.eulerAngles;
				SetRotate(new global::UnityEngine.Vector2
				{
					x = eulerAngles.x,
					y = eulerAngles.y
				});
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.HideObstacleListIfNeeded(global::Sekai.Mysekai.Site.SiteObjectManager.HideMode.PhotoMode);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.HideObstacleListIfNeeded();
			}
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
