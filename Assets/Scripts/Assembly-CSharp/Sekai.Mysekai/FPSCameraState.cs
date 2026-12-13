using System;
using CP;
using Sekai.FSM;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FPSCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private const float FPS_DISTANCE = 0.15f;

		private readonly float MIN_PITCH = -8f;

		private readonly float INDOOR_MIN_PITCH = -17f;

		private readonly float MAX_PITCH = 75f;

		private readonly global::UnityEngine.Vector3 CAMERA_HEIGHT_OFFSET;

		private readonly FieldCameraModel _model;

		public FPSCameraState(FieldCamera camera)
			: base(camera)
		{
			CAMERA_HEIGHT_OFFSET.x = 0f;
			CAMERA_HEIGHT_OFFSET.y = 0.1f;
			CAMERA_HEIGHT_OFFSET.z = 0f;
			_model = new FieldCameraModel(camera.Model)
			{
				Pitch = 0f,
				Distance = 0.15f,
				MinDistance = 0.15f,
				MaxDistance = 0.15f,
				Yaw = 0f,
				MinPitch = MIN_PITCH,
				MaxPitch = MAX_PITCH,
				Offset = _owner.Model.Offset
			};
		}

		public void OnEnter()
		{
			_owner.SetLock(isLock: false);
			PlayerAvatarPresenter focusTarget = GetFocusTarget();
			focusTarget.SetVisible(isVisible: false);
			global::UnityEngine.Transform transform = _owner.ViewCamera.transform;
			_model.Yaw = transform.eulerAngles.y;
			global::UnityEngine.Vector3 position = focusTarget.Position;
			FieldCameraModel model = _owner.Model;
			if (model == null)
			{
				throw new global::System.NullReferenceException();
			}
			float x = CAMERA_HEIGHT_OFFSET.x;
			float y = CAMERA_HEIGHT_OFFSET.y;
			float z = CAMERA_HEIGHT_OFFSET.z;
			model.LookAt = new global::UnityEngine.Vector3
			{
				x = position.x + x,
				y = position.y + y,
				z = position.z + z
			};
			SetupMinPitch();
			FieldCamera owner = _owner;
			FieldCameraModel model2 = _model;
			FieldCameraModel model3 = owner.Model;
			if (model3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float minDistance = model2.MinDistance;
			float maxDistance = model2.MaxDistance;
			float z2 = model3.LookAt.z;
			float fOV = model3.FOV;
			model3.MinDistance = minDistance;
			model3.MaxDistance = maxDistance;
			float minPitch = model2.MinPitch;
			float maxPitch = model2.MaxPitch;
			float x2 = model3.LookAt.x;
			float y2 = model3.LookAt.y;
			model3.MinPitch = minPitch;
			model3.MaxPitch = maxPitch;
			float yaw = model2.Yaw;
			float pitch = model2.Pitch;
			DoTweenCameraSetting(distance: model2.Distance, to: new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			}, toRotate: new global::UnityEngine.Vector2
			{
				x = pitch,
				y = yaw
			}, toFov: fOV, duration: 0.2f);
			SetActiveUI(active: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.ShowAll();
			ResetHouseDither(forceReset: true);
		}

		public void OnExit()
		{
			GetFocusTarget()?.SetVisible(isVisible: true);
			SetActiveUI(active: true);
		}

		public void OnUpdate()
		{
			PlayerAvatarPresenter focusTarget = GetFocusTarget();
			global::UnityEngine.Vector3 position = focusTarget.Position;
			FieldCameraModel model = _owner.Model;
			if (model == null)
			{
				throw new global::System.NullReferenceException();
			}
			float x = CAMERA_HEIGHT_OFFSET.x;
			float y = CAMERA_HEIGHT_OFFSET.y;
			float z = CAMERA_HEIGHT_OFFSET.z;
			model.LookAt = new global::UnityEngine.Vector3
			{
				x = position.x + x,
				y = position.y + y,
				z = position.z + z
			};
			_owner.UpdatePosition();
			FieldCameraModel model2 = _owner.Model;
			float yaw = model2.Yaw;
			float pitch = model2.Pitch;
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(pitch, yaw, 0f);
			_owner.UpdateRotation(quaternion);
			focusTarget.PlayerAvatarView.transform.rotation = global::UnityEngine.Quaternion.LookRotation(_owner.Forward);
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

		private void SetupMinPitch()
		{
			global::Sekai.MysekaiSiteType currentSiteType = global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType;
			_model.MinPitch = (((uint)(currentSiteType + -1) > 2u) ? MIN_PITCH : INDOOR_MIN_PITCH);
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
				global::UnityEngine.Vector2 rotate = new global::UnityEngine.Vector2
				{
					x = ((pitch - delta.y * rotSensitivity < minPitch) ? minPitch : ((!(pitch - delta.y * rotSensitivity > maxPitch)) ? (pitch - delta.y * rotSensitivity) : maxPitch))
				};
				float y;
				if (!(yaw + delta.x * rotSensitivity - (float)global::System.Math.Floor((yaw + delta.x * rotSensitivity) / 360f) * 360f < 0f))
				{
					float num6 = yaw + delta.x * rotSensitivity - (float)global::System.Math.Floor((yaw + delta.x * rotSensitivity) / 360f) * 360f;
					float num7 = 360f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					y = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
				}
				else
				{
					y = 0f;
				}
				rotate.y = y;
				SetRotate(rotate);
			}
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
			if (addDistanceRatioConfig * -distance > 0f)
			{
				_owner.ChangeState(CameraStateType.Normal);
			}
		}

		private void SetActiveUI(bool active)
		{
			if (!active)
			{
				MysekaiUtility.SetScreenShotMode(OnUIScreenShotModeEventData.SituationType.Fps);
			}
			else
			{
				MysekaiUtility.ResetScreenShotMode();
			}
		}
	}
}
