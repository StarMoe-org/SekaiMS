using System;
using System.Collections.Generic;
using CP;
using DG.Tweening;
using Sekai.FSM;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class NormalCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private const float DEFAULT_DOTWEEN_CAMERA_TIME = 1f;

		private readonly FieldCameraModel _model;

		private readonly global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.CameraTransferData> _cameraTransferData;

		private readonly float _minPitchAtMaxZoomFrom = 8f;

		private readonly float _minPitchAtMaxZoomTo = 24f;

		private readonly float _gesturedMinDistance = 4.5f;

		private bool _isResetAnimation;

		private float _doTweenCameraTime = 1f;

		private float _ditherValue = 1f;

		public DG.Tweening.Tween _fadeInPlayerAction;

		private bool isTransferCameraSetting = true;

		private bool _isCompleteCameraTween;

		public NormalCameraState(FieldCamera camera)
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
			model2.Offset = model.Offset;
			_cameraTransferData = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.CameraTransferData>();
		}

		public void OnEnter()
		{
			FieldCamera owner = _owner;
			_isCompleteCameraTween = true;
			owner.SetLock(isLock: false);
			FieldCameraModel model = _model;
			FieldCameraModel model2 = owner.Model;
			if (model2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float minDistance = model.MinDistance;
			float maxDistance = model.MaxDistance;
			model2.MinDistance = minDistance;
			model2.MaxDistance = maxDistance;
			float minPitch = model.MinPitch;
			float maxPitch = model.MaxPitch;
			model2.MinPitch = minPitch;
			model2.MaxPitch = maxPitch;
			model2.Offset = model.Offset;
			if (IsInheritCameraSetting())
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.CameraTransferData> cameraTransferData = _cameraTransferData;
				int currentSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId();
				FieldCamera owner2 = _owner;
				CameraSetting setting = owner2.Setting;
				FieldCameraModel model3 = owner2.Model;
				CameraTransferData preCameraData = cameraTransferData.GetValueOrDefault(currentSiteId, new CameraTransferData(setting.initPitch, model3.Yaw, model3.FOV, model3.Distance));
				FieldCameraModel model4 = _owner.Model;
				CameraTransferData cameraTransferData2 = preCameraData;
				global::UnityEngine.Vector3 lookAt = model4.LookAt;
				float pitch = cameraTransferData2.Pitch;
				float yaw = cameraTransferData2.Yaw;
				DoTweenCameraSetting(toFov: cameraTransferData2.FOV, distance: cameraTransferData2.Distance, onCompleted: () =>
				{
					NormalCameraState normalCameraState = this;
					CameraTransferData cameraTransferData3 = preCameraData;
					normalCameraState._model.Distance = cameraTransferData3.Distance;
				}, to: lookAt, toRotate: new global::UnityEngine.Vector2
				{
					x = pitch,
					y = yaw
				}, duration: 0.5f);
			}
			else if (MysekaiTutorialManager.IsTutorial)
			{
				SetupTutorialCameraSettingIfNeeded();
			}
			else
			{
				TransferCameraSettings();
			}
			FadeInPlayerIfNeeded();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.HideObstacleListIfNeeded(global::Sekai.Mysekai.Site.SiteObjectManager.HideMode.None);
		}

		private bool IsInheritCameraSetting()
		{
			if (_owner._stateMachine.PrevKey == CameraStateType.BulkHarvest)
			{
				return false;
			}
			if ((uint)global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteCategory <= 1u)
			{
				global::Sekai.MysekaiSiteType prevSiteType = global::Sekai.Mysekai.Site.SiteManager.Instance.PrevSiteType;
				return (uint)prevSiteType > 3u && (uint)(prevSiteType + -4) < 5u;
			}
			return _owner._stateMachine.PrevKey != CameraStateType.LearnSiteEnvironment;
		}

		public void OnExit()
		{
			if (_isCompleteCameraTween)
			{
				FieldCameraModel model = _owner.Model;
				FieldCameraModel model2 = _model;
				if (model2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				model2.LookAt = model.LookAt;
				FieldCameraModel model3 = _owner.Model;
				FieldCameraModel model4 = _model;
				model4.Distance = model3.Distance;
				float yaw = model3.Yaw;
				float pitch = model3.Pitch;
				model4.Yaw = yaw;
				model4.Pitch = pitch;
			}
			DG.Tweening.Tween fadeInPlayerAction = _fadeInPlayerAction;
			_isResetAnimation = false;
			if (fadeInPlayerAction != null)
			{
				fadeInPlayerAction.Kill();
				_fadeInPlayerAction = null;
			}
			GetFollowPlayer()?.SetDitherValue(1f);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.CameraTransferData> cameraTransferData = _cameraTransferData;
			int currentSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId();
			FieldCameraModel model5 = _owner.Model;
			cameraTransferData[currentSiteId] = new CameraTransferData(yaw: model5.Yaw, pitch: model5.Pitch, fov: model5.FOV, distance: model5.Distance);
		}

		public void OnUpdate()
		{
			PlayerAvatarPresenter followPlayer = GetFollowPlayer();
			if (!global::CP.GameObjectUtility.IsNull(followPlayer))
			{
				float num;
				if (!_isCompleteCameraTween)
				{
					num = 0.1f;
				}
				else
				{
					DG.Tweening.Tween currentAction = _owner.Model.CurrentAction;
					num = ((currentAction == null) ? (global::UnityEngine.Time.deltaTime / (1f / 60f) * 0.1f) : ((!currentAction.IsPlaying()) ? (global::UnityEngine.Time.deltaTime / (1f / 60f) * 0.1f) : 0.1f));
				}
				FieldCameraModel model = _owner.Model;
				if (followPlayer == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = model.LookAt.x;
				float y = model.LookAt.y;
				float z = model.LookAt.z;
				global::UnityEngine.Vector3 position = followPlayer.GetViewTransform().transform.position;
				global::UnityEngine.Vector3 lookAt = default;
				float num2 = position.x - x;
				float num8;
				if (!(num < 0f))
				{
					float num3 = num;
					float num4 = 1f;
					float num5 = num3;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0f;
				}
				lookAt.x = x + num2 * num8;
				float num9 = position.y - y;
				float num15;
				if (!(num < 0f))
				{
					float num10 = num;
					float num11 = 1f;
					float num12 = num10;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
				}
				else
				{
					num15 = 0f;
				}
				lookAt.y = y + num9 * num15;
				float num21;
				if (!(num < 0f))
				{
					float num16 = num;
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
				lookAt.z = z + num21 * (position.z - z);
				model.LookAt = lookAt;
			}
			FieldCameraModel model2 = _owner.Model;
			float minDistance = model2.MinDistance;
			float maxDistance = model2.MaxDistance;
			float num22;
			if (minDistance == maxDistance)
			{
				num22 = 0f;
			}
			else
			{
				float distance = model2.Distance;
				if ((distance - minDistance) / (maxDistance - minDistance) < 0f)
				{
					num22 = 0f;
				}
				else
				{
					float num23 = (distance - minDistance) / (maxDistance - minDistance);
					float num24 = 1f;
					float num25 = num23;
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					num22 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 < num24)) ? num24 : num25))))));
				}
			}
			float x2 = model2.LookAtBounds.center.x;
			float z2 = model2.LookAtBounds.center.z;
			float x3 = model2.LookAtBounds.extents.x;
			float z3 = model2.LookAtBounds.extents.z;
			float x4 = model2.MaxLookAtBounds.center.x;
			float z4 = model2.MaxLookAtBounds.center.z;
			float x5 = model2.MaxLookAtBounds.extents.x;
			float z5 = model2.MaxLookAtBounds.extents.z;
			float x6 = model2.LookAt.x;
			float z6 = model2.LookAt.z;
			global::UnityEngine.Vector3 lookAt2 = model2.LookAt;
			float num28 = x4 - x5;
			float num29 = num22;
			float num30 = 0f;
			float num31 = num29;
			uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
			uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
			float x7;
			if (!(x6 < num28 + ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 & num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 > num30)) ? num30 : num31)))))) * (x2 - x3 - (x4 - x5))))
			{
				float num34 = x4 + x5;
				float num35 = num22;
				float num36 = 0f;
				float num37 = num35;
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
				uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				if (x6 > num34 + ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 & num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 > num36)) ? num36 : num37)))))) * (x2 + x3 - (x4 + x5)))
				{
					float num40 = x4 + x5;
					float num41 = num22;
					float num42 = 0f;
					float num43 = num41;
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
					uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
					x7 = num40 + ((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 & num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(num43 > num42)) ? num42 : num43)))))) * (x2 + x3 - (x4 + x5));
				}
				else
				{
					x7 = x6;
				}
			}
			else
			{
				float num46 = x4 - x5;
				float num47 = num22;
				float num48 = 0f;
				float num49 = num47;
				uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
				uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
				x7 = num46 + ((num49 == num48) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 & num51)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : ((!(num49 > num48)) ? num48 : num49)))))) * (x2 - x3 - (x4 - x5));
			}
			lookAt2.x = x7;
			model2.LookAt = lookAt2;
			global::UnityEngine.Vector3 lookAt3 = model2.LookAt;
			float num52 = z4 - z5;
			float num53 = num22;
			float num54 = 0f;
			float num55 = num53;
			uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
			uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
			float z7;
			if (!(z6 < num52 + ((num55 == num54) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 & num57)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : ((!(num55 > num54)) ? num54 : num55)))))) * (z2 - z3 - (z4 - z5))))
			{
				float num58 = z4 + z5;
				float num59 = num22;
				float num60 = 0f;
				float num61 = num59;
				uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
				uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
				if (z6 > num58 + ((num61 == num60) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 & num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : ((!(num61 > num60)) ? num60 : num61)))))) * (z2 + z3 - (z4 + z5)))
				{
					float num64 = z4 + z5;
					float num65 = num22;
					float num66 = 0f;
					float num67 = num65;
					uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
					uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
					z7 = num64 + ((num67 == num66) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 & num69)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : ((!(num67 > num66)) ? num66 : num67)))))) * (z2 + z3 - (z4 + z5));
				}
				else
				{
					z7 = z6;
				}
			}
			else
			{
				float num70 = z4 - z5;
				float num71 = num22;
				float num72 = 0f;
				float num73 = num71;
				uint num74 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
				uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num72);
				z7 = num70 + ((num73 == num72) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 & num75)) : (((num74 & 0x7FFFFFFF) > 2139095040 && (num74 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : ((!(num73 > num72)) ? num72 : num73)))))) * (z2 - z3 - (z4 - z5));
			}
			lookAt3.z = z7;
			model2.LookAt = lookAt3;
			_owner.UpdatePosition();
			UpdateHouseDither();
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.IsInHarvestSite())
			{
				UpdateCameraCollision(_owner.Model.MinDistance);
			}
			FieldCamera owner = _owner;
			global::UnityEngine.Camera viewCamera = owner.ViewCamera;
			FieldCameraModel model3 = owner.Model;
			global::UnityEngine.Transform transform = viewCamera.transform;
			if (transform is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z8 = model3.LookAt.z;
			float z9 = model3.Offset.z;
			float x8 = model3.LookAt.x;
			float y2 = model3.LookAt.y;
			float x9 = model3.Offset.x;
			float y3 = model3.Offset.y;
			transform.LookAt(new global::UnityEngine.Vector3
			{
				x = x8 + x9,
				y = y2 + y3,
				z = z8 + z9
			});
		}

		private global::UnityEngine.Vector2 GetInterpolatedTrackingRange(float minAtMinZoom, float minAtMaxZoom, float maxAtMinZoom, float maxAtMaxZoom, float t)
		{
			global::UnityEngine.Vector2 result = default;
			float num = minAtMinZoom - minAtMaxZoom;
			float num5;
			if (!(t < 0f))
			{
				float num2 = 1f;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num5 = ((t == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(t < num2)) ? num2 : t))))));
			}
			else
			{
				num5 = 0f;
			}
			result.x = num * num5 + minAtMaxZoom;
			float num6 = maxAtMinZoom - maxAtMaxZoom;
			float num10;
			if (!(t < 0f))
			{
				float num7 = 1f;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				num10 = ((t == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(t < num7)) ? num7 : t))))));
			}
			else
			{
				num10 = 0f;
			}
			result.y = num6 * num10 + maxAtMaxZoom;
			return result;
		}

		private PlayerAvatarPresenter GetFollowPlayer()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				return (!global::CP.GameObjectUtility.IsNull(player)) ? player : null;
			}
			return null;
		}

		private global::UnityEngine.GameObject GetFollowTarget()
		{
			return GetFollowPlayer()?.GetViewTransform().gameObject;
		}

		private void SetupTutorialCameraSettingIfNeeded()
		{
			if (_owner._stateMachine.PrevKey == CameraStateType.CutScene)
			{
				global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
				CameraSetting setting = _owner.Setting;
				FieldCameraModel model = _model;
				global::Sekai.MysekaiSiteType currentSiteType = instance.CurrentSiteType;
				float initPitch = setting.initPitch;
				model.Yaw = ((currentSiteType != global::Sekai.MysekaiSiteType.first_floor) ? 0f : 180f);
				model.Pitch = initPitch;
				float fov = setting.fov;
				global::UnityEngine.Vector3 lookAt = model.LookAt;
				model.FOV = fov;
				DoTweenCameraSetting(distance: model.Distance = setting.distance, to: lookAt, toRotate: new global::UnityEngine.Vector2
				{
					x = initPitch,
					y = ((currentSiteType != global::Sekai.MysekaiSiteType.first_floor) ? 0f : 180f)
				}, toFov: fov, duration: 1f);
			}
			else
			{
				TransferCameraSettings();
			}
		}

		private void TransferCameraSettings()
		{
			FieldCamera owner = _owner;
			isTransferCameraSetting = true;
			_doTweenCameraTime = 1f;
			CameraStateType prevKey = owner._stateMachine.PrevKey;
			if ((uint)(prevKey + -2) <= 19u)
			{
				switch (prevKey + -2)
				{
				case CameraStateType.FPS:
				case CameraStateType.LearnSiteEnvironment:
				{
					FieldCameraModel model6 = _model;
					FieldCameraModel model7 = owner.Model;
					if (model7 == null)
					{
						throw new global::System.NullReferenceException();
					}
					model7.LookAt = model6.LookAt;
					FieldCamera owner2 = _owner;
					FieldCameraModel model8 = _model;
					FieldCameraModel model9 = owner2.Model;
					model9.Distance = model8.Distance;
					float yaw2 = model8.Yaw;
					float pitch2 = model8.Pitch;
					model9.Yaw = yaw2;
					model9.Pitch = pitch2;
					break;
				}
				case CameraStateType.TripodCamera:
				{
					FieldCameraModel model17 = owner.Model;
					FieldCameraModel model18 = _model;
					if (model18 == null)
					{
						throw new global::System.NullReferenceException();
					}
					model18.LookAt = model17.LookAt;
					FieldCameraModel model19 = _model;
					_doTweenCameraTime = 0.3f;
					model19.Distance = 8f;
					break;
				}
				case CameraStateType.HarvestTone:
				{
					_model.LookAt = GetFollowTarget().transform.position;
					FieldCameraModel model10 = _owner.Model;
					_model.Yaw = model10.Yaw;
					_doTweenCameraTime = 0.1f;
					break;
				}
				case CameraStateType.CutScene:
				{
					FieldCameraModel model13 = _model;
					FieldCameraModel model14 = owner.Model;
					if (model14 == null)
					{
						throw new global::System.NullReferenceException();
					}
					model14.LookAt = model13.LookAt;
					FieldCamera owner3 = _owner;
					FieldCameraModel model15 = _model;
					FieldCameraModel model16 = owner3.Model;
					model16.Distance = model15.Distance;
					float yaw3 = model15.Yaw;
					float pitch3 = model15.Pitch;
					model16.Yaw = yaw3;
					model16.Pitch = pitch3;
					return;
				}
				case CameraStateType.SiteMoveAction:
				{
					FieldCameraModel model11 = owner.Model;
					FieldCameraModel model12 = _model;
					model12.Yaw = model11.Yaw;
					model12.LookAt = model11.LookAt;
					break;
				}
				case CameraStateType.Talk:
				{
					_doTweenCameraTime = 0.6f;
					FieldCameraModel model4 = owner.Model;
					FieldCameraModel model5 = _model;
					if (model5 == null)
					{
						throw new global::System.NullReferenceException();
					}
					model5.LookAt = model4.LookAt;
					break;
				}
				case CameraStateType.WallEdit:
				case CameraStateType.ScreenshotCaptureFPS:
				{
					FieldCameraModel model2 = owner.Model;
					FieldCameraModel model3 = _model;
					model3.Distance = model2.Distance;
					float yaw = model2.Yaw;
					float pitch = model2.Pitch;
					model3.Yaw = yaw;
					model3.Pitch = pitch;
					return;
				}
				default:
				{
					FieldCameraModel model = owner.Model;
					_model.Yaw = model.Yaw;
					break;
				}
				case CameraStateType.FloorEdit:
				case CameraStateType.LookAtPlayer:
				case CameraStateType.PreSiteMoveAction:
				case CameraStateType.HouseEntry:
				case CameraStateType.SiteEnvironmentEdit:
				case CameraStateType.SomeCharacterTalk:
				case CameraStateType.ZoomPlayer:
				case CameraStateType.PhotoShot:
				case CameraStateType.ScreenshotCapture:
					break;
				}
			}
			if (isTransferCameraSetting)
			{
				FieldCameraModel model20 = _model;
				_isCompleteCameraTween = false;
				global::UnityEngine.Vector3 lookAt = model20.LookAt;
				float yaw4 = model20.Yaw;
				float pitch4 = model20.Pitch;
				DoTweenCameraSetting(toFov: model20.FOV, distance: model20.Distance, duration: _doTweenCameraTime, onCompleted: () =>
				{
					_isCompleteCameraTween = true;
				}, to: lookAt, toRotate: new global::UnityEngine.Vector2
				{
					x = pitch4,
					y = yaw4
				});
			}
		}

		public override void ResetCameraSetting()
		{
			FieldCamera owner = _owner;
			CameraSetting setting = owner.Setting;
			FieldCameraModel model = _model;
			float minPitch = setting.minPitch;
			float maxPitch = setting.maxPitch;
			model.MinPitch = minPitch;
			model.MaxPitch = maxPitch;
			_isResetAnimation = true;
			FieldCameraModel model2 = owner.Model;
			global::UnityEngine.Vector3 lookAt = model2.LookAt;
			float initPitch = setting.initPitch;
			float yaw = model2.Yaw;
			DoTweenCameraSetting(toFov: model2.FOV, distance: setting.distance, onCompleted: () =>
			{
				CameraSetting setting2 = _owner.Setting;
				_model.Distance = setting2.distance;
				_isResetAnimation = false;
			}, to: lookAt, toRotate: new global::UnityEngine.Vector2
			{
				x = initPitch,
				y = yaw
			}, duration: 0.25f);
		}

		private void FadeInPlayerIfNeeded()
		{
			if (_owner._stateMachine.PrevKey == CameraStateType.FPS)
			{
				_ditherValue = 0f;
				GetFollowPlayer()?.SetDitherValue(_ditherValue);
				_fadeInPlayerAction = global::DG.Tweening.DOTween.To(() => _ditherValue, (float x) =>
				{
					_ditherValue = x;
					GetFollowPlayer()?.SetDitherValue(_ditherValue);
				}, 1f, 0.2f);
			}
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
			if (_isResetAnimation)
			{
				return;
			}
			_owner.UpdateAngle(delta.x, delta.y);
			FieldCameraModel model = _owner.Model;
			float minPitchAtMaxZoomFrom = _minPitchAtMaxZoomFrom;
			float minPitchAtMaxZoomTo = _minPitchAtMaxZoomTo;
			float num;
			if (minPitchAtMaxZoomFrom == minPitchAtMaxZoomTo)
			{
				num = 0f;
			}
			else
			{
				float pitch = model.Pitch;
				if ((pitch - minPitchAtMaxZoomFrom) / (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) < 0f)
				{
					num = 0f;
				}
				else
				{
					float num2 = (pitch - minPitchAtMaxZoomFrom) / (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom);
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
			}
			FieldCameraModel model2 = _model;
			float gesturedMinDistance = _gesturedMinDistance;
			float maxDistance = model.MaxDistance;
			float distance = model2.Distance;
			float num7 = num;
			float num8 = 0f;
			float num9 = num7;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			float distance2;
			if (gesturedMinDistance + ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9)))))) * (maxDistance - gesturedMinDistance) < distance)
			{
				float num12 = num;
				float num13 = 0f;
				float num14 = num12;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				distance2 = gesturedMinDistance + ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 > num13)) ? num13 : num14)))))) * (maxDistance - gesturedMinDistance);
			}
			else
			{
				distance2 = distance;
			}
			model.Distance = distance2;
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
			if (_isResetAnimation)
			{
				return;
			}
			float num = addDistanceRatioConfig;
			if (CanSwitchToFpsMode(GetFollowPlayer(), num * -distance))
			{
				_owner.ChangeState(CameraStateType.FPS);
				return;
			}
			FieldCameraModel model = _owner.Model;
			float distance2 = model.Distance;
			float minDistance = model.MinDistance;
			float maxDistance = model.MaxDistance;
			_model.Distance = ((num * -distance + distance2 < minDistance) ? minDistance : ((!(num * -distance + distance2 > maxDistance)) ? (num * -distance + distance2) : maxDistance));
			model.Distance = ((num * -distance + distance2 < minDistance) ? minDistance : ((!(num * -distance + distance2 > maxDistance)) ? (num * -distance + distance2) : maxDistance));
			float gesturedMinDistance = _gesturedMinDistance;
			float num2;
			if (gesturedMinDistance == maxDistance)
			{
				num2 = 0f;
			}
			else if ((((num * -distance + distance2 < minDistance) ? minDistance : ((!(num * -distance + distance2 > maxDistance)) ? (num * -distance + distance2) : maxDistance)) - gesturedMinDistance) / (maxDistance - gesturedMinDistance) < 0f)
			{
				num2 = 0f;
			}
			else
			{
				float num3 = (((num * -distance + distance2 < minDistance) ? minDistance : ((!(num * -distance + distance2 > maxDistance)) ? (num * -distance + distance2) : maxDistance)) - gesturedMinDistance) / (maxDistance - gesturedMinDistance);
				float num4 = 1f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num2 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			float minPitchAtMaxZoomFrom = _minPitchAtMaxZoomFrom;
			float minPitchAtMaxZoomTo = _minPitchAtMaxZoomTo;
			float[] array = new float[3];
			int num8 = array.Length;
			float num9 = moveLookAtRatioConfig;
			float num10 = num2;
			float num11 = 0f;
			float num12 = num10;
			uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
			array[0] = minPitchAtMaxZoomFrom + ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 > num11)) ? num11 : num12)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9;
			float num15 = (array[1] = _minPitchAtMaxZoomFrom);
			FieldCameraModel model2 = _model;
			array[2] = model2.MinPitch;
			float num21;
			if (num8 < 2)
			{
				float num16 = num2;
				float num17 = 0f;
				float num18 = num16;
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				num21 = minPitchAtMaxZoomFrom + ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 & num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 > num17)) ? num17 : num18)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9;
			}
			else if ((long)(uint)num8 == 2L)
			{
				float num22 = num2;
				float num23 = 0f;
				float num24 = num22;
				uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
				float num27;
				if (num15 > minPitchAtMaxZoomFrom + ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 > num23)) ? num23 : num24)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9)
				{
					num27 = num15;
				}
				else
				{
					float num28 = num2;
					float num29 = 0f;
					float num30 = num28;
					uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
					num27 = minPitchAtMaxZoomFrom + ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 & num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 > num29)) ? num29 : num30)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9;
				}
				num21 = num27;
			}
			else
			{
				long num33 = (uint)num8 + -2L;
				float num34 = num2;
				float num35 = 0f;
				float num36 = num34;
				uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
				float num39;
				if (num15 > minPitchAtMaxZoomFrom + ((num36 == num35) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 & num38)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : ((!(num36 > num35)) ? num35 : num36)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9)
				{
					num39 = num15;
				}
				else
				{
					float num40 = num2;
					float num41 = 0f;
					float num42 = num40;
					uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
					num39 = minPitchAtMaxZoomFrom + ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 & num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : ((!(num42 > num41)) ? num41 : num42)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9;
				}
				float num45 = num39;
				long num46 = num33;
				long num47 = 0L;
				float num48;
				while (true)
				{
					num48 = array[(nint)(num47 + 2L)];
					if (num46 == 1L)
					{
						break;
					}
					long num49 = num47 + 1L;
					long num50 = num46 + -1L;
					num45 = ((!(num48 > num45)) ? num45 : num48);
					num46 = num50;
					num47 = num49;
				}
				num21 = ((!(num48 > num45)) ? num45 : num48);
			}
			FieldCameraModel model3 = _owner.Model;
			float pitch = model3.Pitch;
			float maxPitch = model2.MaxPitch;
			model3.Pitch = ((pitch < num21) ? num21 : ((!(pitch > maxPitch)) ? pitch : maxPitch));
		}

		private bool CanSwitchToFpsMode(PlayerAvatarPresenter player, float value)
		{
			if (player.CurrentState != PlayerActionState.UseTimelineFixture)
			{
				if (player.CurrentState == PlayerActionState.Harvest)
				{
					return false;
				}
				FieldCameraModel model = _owner.Model;
				if (!(global::System.Math.Abs(model.Distance - model.MinDistance) < float.Epsilon))
				{
					return false;
				}
				return value < 0f;
			}
			return false;
		}
	}
}
