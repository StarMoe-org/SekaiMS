using System;
using System.Threading;
using CP;
using CP.Easing;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class HarvestToneCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private readonly FieldCameraModel _model;

		private bool _isAnimating;

		private float _startDistance;

		private bool _isReversing;

		private float _pauseStartTime;

		private float _startPitch;

		private float _elapsedTime;

		private const float CAMERA_ANIMATION_TIME = 4.5f;

		private global::System.Threading.CancellationTokenSource _cameraAnimationCancellationTokenSource;

		private FieldCameraModel _preCameraModel;

		private global::DG.Tweening.Sequence _cameraSequence;

		private const float END_DISTANCE = 1.7f;

		private const float END_PITCH = 8f;

		private const float REVERSE_ANIMATION_TIME = 0.89f;

		private ScreenLayerMysekaiHUD _screenLayerMysekai;

		public HarvestToneCameraState(FieldCamera camera)
			: base(camera)
		{
			_model = new FieldCameraModel(camera.Model);
			FieldCameraModel model = _owner.Model;
			FieldCameraModel model2 = _model;
			if (model2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float minPitch = model.MinPitch;
			float maxPitch = model.MaxPitch;
			model2.MinPitch = minPitch;
			model2.MaxPitch = maxPitch;
		}

		public void OnEnter()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cameraAnimationCancellationTokenSource);
			_owner.SetLock(isLock: true);
			_preCameraModel = new FieldCameraModel(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.Model);
			InheritPreCameraModel();
			FieldCameraModel model = _owner.Model;
			_startDistance = model.Distance;
			float pitch = model.Pitch;
			_elapsedTime = 0f;
			_startPitch = pitch;
			_isAnimating = true;
			_screenLayerMysekai = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			_screenLayerMysekai.HarvestPlayerHeadUpDisplay.Hide();
		}

		private void InheritPreCameraModel()
		{
			FieldCamera owner = _owner;
			FieldCameraModel preCameraModel = _preCameraModel;
			FieldCameraModel model = owner.Model;
			if (model == null)
			{
				throw new global::System.NullReferenceException();
			}
			float minPitch = preCameraModel.MinPitch;
			float maxPitch = preCameraModel.MaxPitch;
			model.MinPitch = minPitch;
			model.MaxPitch = maxPitch;
			float yaw = preCameraModel.Yaw;
			float pitch = preCameraModel.Pitch;
			model.Yaw = yaw;
			model.Pitch = pitch;
			model.Offset = preCameraModel.Offset;
			FieldCamera owner2 = _owner;
			FieldCameraModel preCameraModel2 = _preCameraModel;
			FieldCameraModel model2 = owner2.Model;
			if (model2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			model2.LookAt = preCameraModel2.LookAt;
			FieldCamera owner3 = _owner;
			FieldCameraModel preCameraModel3 = _preCameraModel;
			FieldCameraModel model3 = owner3.Model;
			if (model3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float fOV = preCameraModel3.FOV;
			float distance = preCameraModel3.Distance;
			model3.FOV = fOV;
			model3.Distance = distance;
		}

		public void OnExit()
		{
			_screenLayerMysekai.HarvestPlayerHeadUpDisplay.Show();
		}

		public void OnUpdate()
		{
			if (!_isAnimating)
			{
				return;
			}
			global::UnityEngine.GameObject followTarget = GetFollowTarget();
			if (!global::CP.GameObjectUtility.IsNull(followTarget))
			{
				FieldCameraModel model = _owner.Model;
				if (followTarget is null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = model.LookAt.x;
				float y = model.LookAt.y;
				float z = model.LookAt.z;
				global::UnityEngine.Vector3 position = followTarget.transform.position;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				global::UnityEngine.Vector3 lookAt = default;
				float num = position.x - x;
				float num7;
				if (!(deltaTime * 5f < 0f))
				{
					float num2 = deltaTime * 5f;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				lookAt.x = x + num * num7;
				float num8 = position.y - y;
				float num14;
				if (!(deltaTime * 5f < 0f))
				{
					float num9 = deltaTime * 5f;
					float num10 = 1f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = 0f;
				}
				lookAt.y = y + num8 * num14;
				float num15 = position.z - z;
				float num21;
				if (!(deltaTime * 5f < 0f))
				{
					float num16 = deltaTime * 5f;
					float num17 = 1f;
					float num18 = num16;
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
				}
				else
				{
					num21 = 0f;
				}
				lookAt.z = z + num15 * num21;
				model.LookAt = lookAt;
			}
			float elapsedTime = _elapsedTime;
			float deltaTime2 = global::UnityEngine.Time.deltaTime;
			bool isReversing = _isReversing;
			_elapsedTime = elapsedTime + deltaTime2;
			float t;
			if (!((elapsedTime + deltaTime2) / (isReversing ? 0.89f : 4.5f) >= 1f))
			{
				t = ((!isReversing) ? ((elapsedTime + deltaTime2) / (isReversing ? 0.89f : 4.5f)) : (1f - (elapsedTime + deltaTime2) / (isReversing ? 0.89f : 4.5f)));
			}
			else
			{
				if (isReversing)
				{
					FieldCamera owner = _owner;
					_isAnimating = false;
					_isReversing = false;
					owner.SetLock(isLock: false);
					return;
				}
				_elapsedTime = 0f;
				_isReversing = true;
				t = 1f - 0f;
			}
			float num22 = global::CP.Easing.Quint.EaseInOutQuad(t);
			FieldCamera owner2 = _owner;
			FieldCameraModel model2 = owner2.Model;
			float startDistance = _startDistance;
			float num27;
			if (!(num22 < 0f))
			{
				float num23 = 1f;
				float num24 = num22;
				uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
				num27 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 < num23)) ? num23 : num24))))));
			}
			else
			{
				num27 = 0f;
			}
			model2.Distance = startDistance + num27 * (1.7f - startDistance);
			float startPitch = _startPitch;
			float num32;
			if (!(num22 < 0f))
			{
				float num28 = 1f;
				float num29 = num22;
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				num32 = ((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 < num28)) ? num28 : num29))))));
			}
			else
			{
				num32 = 0f;
			}
			model2.Pitch = startPitch + num32 * (8f - startPitch);
			owner2.UpdatePosition();
			global::UnityEngine.Transform transform = _owner.ViewCamera.transform;
			FieldCameraModel model3 = _owner.Model;
			FieldCameraModel model4 = _model;
			if (transform is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z2 = model3.LookAt.z;
			float z3 = model4.Offset.z;
			float x2 = model3.LookAt.x;
			float y2 = model3.LookAt.y;
			float x3 = model4.Offset.x;
			float y3 = model4.Offset.y;
			transform.LookAt(new global::UnityEngine.Vector3
			{
				x = x2 + x3,
				y = y2 + y3,
				z = z2 + z3
			});
		}

		private void OnFinishToneCameraAnimation()
		{
			_owner.SetLock(isLock: false);
		}

		private global::UnityEngine.GameObject GetFollowTarget()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (global::CP.GameObjectUtility.IsNull(player))
				{
					return null;
				}
				return player.GetViewTransform().gameObject;
			}
			return null;
		}

		public override void ResetCameraSetting()
		{
			CameraSetting setting = _owner.Setting;
			FieldCameraModel model = _model;
			float minPitch = setting.minPitch;
			float maxPitch = setting.maxPitch;
			model.MinPitch = minPitch;
			model.MaxPitch = maxPitch;
			FieldCameraModel preCameraModel = _preCameraModel;
			global::UnityEngine.Vector3 lookAt = preCameraModel.LookAt;
			float yaw = preCameraModel.Yaw;
			float pitch = preCameraModel.Pitch;
			DoTweenCameraSetting(toFov: preCameraModel.FOV, distance: preCameraModel.Distance, onCompleted: () =>
			{
				CameraSetting setting2 = _owner.Setting;
				_model.Distance = setting2.distance;
			}, to: lookAt, toRotate: new global::UnityEngine.Vector2
			{
				x = pitch,
				y = yaw
			}, duration: 0.5f);
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
		}
	}
}
