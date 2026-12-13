using System;
using System.Collections.Generic;
using CP;
using Sekai.FSM;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FloorEditCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private class InitializeData
		{
			public readonly float MinDistance;

			public readonly float MaxDistance;

			public readonly float Pitch;

			public readonly float Yaw;

			public readonly float FOV;

			public readonly float Distance;

			public InitializeData(float minDistance, float maxDistance, float pitch, float yaw, float fov, float distance)
			{
				MinDistance = minDistance;
				MaxDistance = maxDistance;
				Pitch = pitch;
				Yaw = yaw;
				FOV = fov;
				Distance = distance;
			}
		}

		private const float MIN_DISTANCE = 4.8f;

		private const float MAX_DISTANCE = 17f;

		private const float YAW = 0f;

		private const float FOV = 20f;

		private const float DISTANCE = 12.14f;

		private const float AUTO_ZOOM_BASE_SIZE = 4f;

		public const float FOCUS_DURATION_TIME = 0.5f;

		private FieldCameraModel _model;

		private InitializeData _initializeData;

		private readonly global::System.Collections.Generic.List<int> RotationXValueList = new global::System.Collections.Generic.List<int> { 55, 85 };

		private Direction _direction;

		private int lookCount;

		private float backupDistance;

		public FloorEditCameraState(FieldCamera camera)
			: base(camera)
		{
			_direction = Direction.Back;
			_initializeData = new InitializeData(4.8f, 17f, RotationXValueList.FirstOrDefault(), 0f, 20f, 12.14f);
			FieldCameraModel fieldCameraModel = new FieldCameraModel(camera.Model);
			InitializeData initializeData = _initializeData;
			float minDistance = initializeData.MinDistance;
			float maxDistance = initializeData.MaxDistance;
			float pitch = initializeData.Pitch;
			float yaw = initializeData.Yaw;
			fieldCameraModel.MinDistance = minDistance;
			fieldCameraModel.MaxDistance = maxDistance;
			fieldCameraModel.Yaw = yaw;
			fieldCameraModel.Pitch = pitch;
			float fOV = initializeData.FOV;
			float distance = initializeData.Distance;
			fieldCameraModel.FOV = fOV;
			fieldCameraModel.Distance = distance;
			_model = fieldCameraModel;
		}

		public void OnEnter()
		{
			FieldCamera owner = _owner;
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
			switch (owner._stateMachine.PrevKey)
			{
			case CameraStateType.WallEdit:
				model.Yaw = model2.Yaw;
				_direction = ConvertYawToDirection();
				break;
			case CameraStateType.Normal:
			case CameraStateType.SiteEnvironmentEdit:
				model.Yaw = GetNearestFixedAngle(model2.Yaw);
				_direction = ConvertYawToDirection();
				break;
			}
			global::UnityEngine.Vector3 position = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteView.transform.position;
			FieldCameraModel model3 = _owner.Model;
			FieldCameraModel model4 = _model;
			float x = model3.LookAt.x;
			float z = model3.LookAt.z;
			model4.LookAt = new global::UnityEngine.Vector3
			{
				x = x,
				y = position.y,
				z = z
			};
			FieldCameraModel model5 = _model;
			InitializeData initializeData = _initializeData;
			float fOV = model5.FOV;
			float yaw = model5.Yaw;
			float pitch = model5.Pitch;
			DoTweenCameraSetting(model5.LookAt, distance: initializeData.Distance, toRotate: new global::UnityEngine.Vector2
			{
				x = pitch,
				y = yaw
			}, toFov: fOV, duration: 0.5f);
			backupDistance = _initializeData.Distance;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.LayoutEdit, OnLayoutAction);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.FocusOnLayoutEdit, OnFocusOnLayoutEdit);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.FocusOnTutorialLayoutEdit, OnFocusOnTutorialLayoutEdit);
			_owner.SetLock(isLock: false);
		}

		private float GetNearestFixedAngle(float angle)
		{
			float num6;
			if (!(angle - (float)global::System.Math.Floor(angle / 360f) * 360f < 0f))
			{
				float num = angle - (float)global::System.Math.Floor(angle / 360f) * 360f;
				float num2 = 360f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				num6 = 0f;
			}
			int value;
			if (num6 >= 315f)
			{
				value = 1135869952;
			}
			else
			{
				float num12;
				if (!(angle - (float)global::System.Math.Floor(angle / 360f) * 360f < 0f))
				{
					float num7 = angle - (float)global::System.Math.Floor(angle / 360f) * 360f;
					float num8 = 360f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				if (num12 < 45f)
				{
					return 0f;
				}
				float num18;
				if (!(angle - (float)global::System.Math.Floor(angle / 360f) * 360f < 0f))
				{
					float num13 = angle - (float)global::System.Math.Floor(angle / 360f) * 360f;
					float num14 = 360f;
					float num15 = num13;
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
				}
				else
				{
					num18 = 0f;
				}
				if (num18 >= 45f)
				{
					float num24;
					if (!(angle - (float)global::System.Math.Floor(angle / 360f) * 360f < 0f))
					{
						float num19 = angle - (float)global::System.Math.Floor(angle / 360f) * 360f;
						float num20 = 360f;
						float num21 = num19;
						uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
						uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
						num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 < num20)) ? num20 : num21))))));
					}
					else
					{
						num24 = 0f;
					}
					if (num24 <= 135f)
					{
						return 90f;
					}
				}
				float num30;
				if (!(angle - (float)global::System.Math.Floor(angle / 360f) * 360f < 0f))
				{
					float num25 = angle - (float)global::System.Math.Floor(angle / 360f) * 360f;
					float num26 = 360f;
					float num27 = num25;
					uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
					uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
					num30 = ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 < num26)) ? num26 : num27))))));
				}
				else
				{
					num30 = 0f;
				}
				if (num30 >= 135f)
				{
					float num36;
					if (!(angle - (float)global::System.Math.Floor(angle / 360f) * 360f < 0f))
					{
						float num31 = angle - (float)global::System.Math.Floor(angle / 360f) * 360f;
						float num32 = 360f;
						float num33 = num31;
						uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
						uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
						num36 = ((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(num33 < num32)) ? num32 : num33))))));
					}
					else
					{
						num36 = 0f;
					}
					if (num36 <= 225f)
					{
						return 180f;
					}
				}
				float num42;
				if (!(angle - (float)global::System.Math.Floor(angle / 360f) * 360f < 0f))
				{
					float num37 = angle - (float)global::System.Math.Floor(angle / 360f) * 360f;
					float num38 = 360f;
					float num39 = num37;
					uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
					uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
					num42 = ((num39 == num38) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | num41)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : ((!(num39 < num38)) ? num38 : num39))))));
				}
				else
				{
					num42 = 0f;
				}
				if (!(num42 >= 225f))
				{
					value = 0;
				}
				else
				{
					float num48;
					if (!(angle - (float)global::System.Math.Floor(angle / 360f) * 360f < 0f))
					{
						float num43 = angle - (float)global::System.Math.Floor(angle / 360f) * 360f;
						float num44 = 360f;
						float num45 = num43;
						uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
						uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
						num48 = ((num45 == num44) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | num47)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : ((!(num45 < num44)) ? num44 : num45))))));
					}
					else
					{
						num48 = 0f;
					}
					value = ((num48 <= 315f) ? 1132920832 : 0);
				}
			}
			return global::System.BitConverter.Int32BitsToSingle(value);
		}

		private void OnLayoutAction(MysekaiEventDataBase obj)
		{
			LayoutEditEventData layoutEditEventData = obj as LayoutEditEventData;
			switch (layoutEditEventData.ActionType)
			{
			case EditActionType.ChangeLookCamera:
				OnChangeLookCamera();
				break;
			case EditActionType.RotateCamera:
				OnRotateCamera();
				break;
			case EditActionType.Put:
				if (CanRestoreCameraDistance(layoutEditEventData))
				{
					RestoreCameraDistance();
				}
				break;
			}
		}

		private bool CanRestoreCameraDistance(LayoutEditEventData data)
		{
			if (!(data.UId == null))
			{
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(data.UId);
				if (global::CP.GameObjectUtility.IsNull(fixture))
				{
					return true;
				}
				return !MysekaiFixtureUtility.IsBlock(fixture.FixtureId);
			}
			return true;
		}

		private void OnFocusOnLayoutEdit(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is FocusOnLayoutEditEventData focusOnLayoutEditEventData)
			{
				SetZoomSupportIfNeeded(focusOnLayoutEditEventData);
				FieldCameraModel model = _model;
				global::UnityEngine.Vector3 focusTargetPos = focusOnLayoutEditEventData.FocusTargetPos;
				float yaw = model.Yaw;
				float pitch = model.Pitch;
				DoTweenCameraSetting(toFov: model.FOV, distance: model.Distance, onCompleted: focusOnLayoutEditEventData.OnFocusCompleted, to: focusTargetPos, toRotate: new global::UnityEngine.Vector2
				{
					x = pitch,
					y = yaw
				}, duration: 0.5f);
			}
		}

		private void SetZoomSupportIfNeeded(FocusOnLayoutEditEventData eventData)
		{
			if (eventData.IsZoomSupport)
			{
				backupDistance = _owner.Model.Distance;
				float x = eventData.FocusTargetSize.x;
				float z = eventData.FocusTargetSize.z;
				if (!(((!(x > z)) ? z : x) > 4f))
				{
					FieldCameraModel model = _model;
					float minDistance = model.MinDistance;
					float maxDistance = model.MaxDistance;
					model.Distance = ((((!(x > z)) ? z : x) * 1.5f + minDistance < minDistance) ? minDistance : ((!(((!(x > z)) ? z : x) * 1.5f + minDistance > maxDistance)) ? (((!(x > z)) ? z : x) * 1.5f + minDistance) : maxDistance));
				}
			}
			else
			{
				FieldCameraModel model2 = _owner.Model;
				_model.Distance = model2.Distance;
			}
		}

		private void RestoreCameraDistance()
		{
			FieldCameraModel model = _owner.Model;
			float distance = model.Distance;
			float num = backupDistance;
			if (!(distance >= num))
			{
				FieldCameraModel model2 = _model;
				model2.Distance = num;
				float yaw = model2.Yaw;
				float pitch = model2.Pitch;
				DoTweenCameraSetting(model.LookAt, toFov: model2.FOV, toRotate: new global::UnityEngine.Vector2
				{
					x = pitch,
					y = yaw
				}, distance: num, duration: 0.5f);
			}
		}

		private void OnFocusOnTutorialLayoutEdit(MysekaiEventDataBase eventDataBase)
		{
			FocusOnTutorialLayoutEditEventData eventData;
			if (eventDataBase != null)
			{
				eventData = eventDataBase as FocusOnTutorialLayoutEditEventData;
				FocusOnTutorialLayoutEditEventData focusOnTutorialLayoutEditEventData = eventDataBase as FocusOnTutorialLayoutEditEventData;
			}
			else
			{
				eventData = null;
			}
			FocusOnTutorialLayoutEditEventData focusOnTutorialLayoutEditEventData2 = eventData;
			if (focusOnTutorialLayoutEditEventData2 == null)
			{
				return;
			}
			FieldCameraModel model = _model;
			InitializeData initializeData = _initializeData;
			if (model.Distance == initializeData.Distance && model.Yaw == focusOnTutorialLayoutEditEventData2.CameraYaw && model.Pitch == initializeData.Pitch)
			{
				FieldCameraModel model2 = _owner.Model;
				float x = model2.LookAt.x;
				float y = model2.LookAt.y;
				float z = model2.LookAt.z;
				float x2 = focusOnTutorialLayoutEditEventData2.FocusTargetPos.x;
				float y2 = focusOnTutorialLayoutEditEventData2.FocusTargetPos.y;
				float z2 = focusOnTutorialLayoutEditEventData2.FocusTargetPos.z;
				if ((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)) < 9.9999994E-11f)
				{
					focusOnTutorialLayoutEditEventData2.OnFocusCompleted?.Invoke();
					return;
				}
			}
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::Sekai.ScreenManager.Instance);
			InitializeData initializeData2 = _initializeData;
			FieldCameraModel model3 = _model;
			float distance = (model3.Distance = initializeData2.Distance);
			FocusOnTutorialLayoutEditEventData focusOnTutorialLayoutEditEventData3 = eventData;
			float y3 = (model3.Yaw = focusOnTutorialLayoutEditEventData3.CameraYaw);
			float pitch = initializeData2.Pitch;
			float fOV = model3.FOV;
			model3.Pitch = pitch;
			DoTweenCameraSetting(focusOnTutorialLayoutEditEventData3.FocusTargetPos, onCompleted: () =>
			{
				global::Sekai.ScreenManager.Instance.EnableTapScreen(global::Sekai.ScreenManager.Instance);
				eventData.OnFocusCompleted?.Invoke();
			}, toRotate: new global::UnityEngine.Vector2
			{
				x = pitch,
				y = y3
			}, toFov: fOV, distance: distance, duration: 0.5f);
		}

		private void OnChangeLookCamera()
		{
			global::System.Collections.Generic.List<int> rotationXValueList = RotationXValueList;
			int num = lookCount;
			int count = rotationXValueList.Count;
			int num2 = num + 1;
			int num3 = num + 1;
			int num4 = count;
			int num5 = num3;
			lookCount = num2 - num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			} * count;
			FieldCameraModel model = _model;
			int num6 = num + 1;
			int num7 = num + 1;
			int num8 = count;
			int num9 = num7;
			model.Pitch = rotationXValueList[num6 - num8 switch
			{
				0 => 0, 
				-1 => -num9, 
				_ => num9 / num8, 
			} * count];
			FieldCameraModel model2 = _model;
			float yaw = model2.Yaw;
			float pitch = model2.Pitch;
			DoTweenRotate(new global::UnityEngine.Vector2
			{
				x = pitch,
				y = yaw
			}, 0.5f);
		}

		private void OnRotateCamera()
		{
			Direction direction = _direction;
			Direction direction2;
			float num;
			if (direction != Direction.Front)
			{
				if (direction != Direction.Back)
				{
					if (direction == Direction.Right)
					{
						direction2 = Direction.Front;
						num = 180f;
					}
					else
					{
						direction2 = Direction.Back;
						num = 0f;
					}
				}
				else
				{
					direction2 = Direction.Right;
					num = 90f;
				}
			}
			else
			{
				direction2 = Direction.Left;
				num = -90f;
			}
			FieldCameraModel model = _model;
			_direction = direction2;
			model.Yaw = num;
			float pitch = model.Pitch;
			DoTweenRotate(duration: SiteLayoutUtility.ROTATE_CAMERA_DURATION, rotation: new global::UnityEngine.Vector2
			{
				x = pitch,
				y = num
			});
		}

		public void OnExit()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.LayoutEdit, OnLayoutAction);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.FocusOnLayoutEdit, OnFocusOnLayoutEdit);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.FocusOnTutorialLayoutEdit, OnFocusOnTutorialLayoutEdit);
		}

		public void OnUpdate()
		{
			_owner.UpdatePosition();
			FieldCamera owner = _owner;
			global::UnityEngine.Camera viewCamera = owner.ViewCamera;
			FieldCameraModel model = owner.Model;
			viewCamera.transform.LookAt(model.LookAt);
		}

		public override void ResetCameraSetting()
		{
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
			if (!_owner.IsLock)
			{
				float num = moveLookAtRatioConfig;
				MoveLookAt(new global::UnityEngine.Vector2
				{
					x = num * -delta.x,
					y = num * -delta.y
				});
				ClampCameraLookAtToFloorBounds();
			}
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
			if (!_owner.IsLock)
			{
				AddDistance(addDistanceRatioConfig * distance * -3f);
			}
		}

		private Direction ConvertYawToDirection()
		{
			float yaw = _model.Yaw;
			int length = global::System.Enum.GetValues(typeof(Direction)).Length;
			int num;
			if (yaw == float.PositiveInfinity)
			{
				num = -23860929;
			}
			else
			{
				float num2 = yaw;
				uint num3 = (uint)((ulong)(((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num4 = yaw;
				int num5 = (int)((uint)((int)num3 + ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0)) >> 6 << 6) >> 6;
				float num6 = yaw;
				uint num7 = (uint)((ulong)(((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num8 = yaw;
				num = num5 + (int)((uint)((int)num7 + ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0)) >> 31);
			}
			int num9 = num;
			int num10 = length;
			int num11 = num9;
			int num12 = ~(num10 switch
			{
				0 => 0, 
				-1 => -num11, 
				_ => num11 / num10, 
			} * length);
			int num13;
			if (yaw == float.PositiveInfinity)
			{
				num13 = -23860929;
			}
			else
			{
				float num14 = yaw;
				uint num15 = (uint)((ulong)(((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num16 = yaw;
				int num17 = (int)((uint)((int)num15 + ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0)) >> 6 << 6) >> 6;
				float num18 = yaw;
				uint num19 = (uint)((ulong)(((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0) * -1240768329L) >> 32);
				float num20 = yaw;
				num13 = num17 + (int)((uint)((int)num19 + ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0)) >> 31);
			}
			if ((uint)(num12 + num13) <= 2u)
			{
				uint num21 = 65539u;
				int num22;
				if (yaw == float.PositiveInfinity)
				{
					num22 = -23860929;
				}
				else
				{
					float num23 = yaw;
					uint num24 = (uint)((ulong)(((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0) * -1240768329L) >> 32);
					float num25 = yaw;
					int num26 = (int)((uint)((int)num24 + ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0)) >> 6 << 6) >> 6;
					float num27 = yaw;
					uint num28 = (uint)((ulong)(((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0) * -1240768329L) >> 32);
					float num29 = yaw;
					num22 = num26 + (int)((uint)((int)num28 + ((num29 == num29) ? ((!(num29 < 2.1474836E+09f)) ? int.MaxValue : ((num29 > -2.1474836E+09f) ? ((int)num29) : int.MinValue)) : 0)) >> 31);
				}
				int num30 = num22;
				int num31 = length;
				int num32 = num30;
				int num33 = ~((((num31 switch
				{
					0 => 0, 
					-1 => -num32, 
					_ => num32 / num31, 
				}) & 0x1FFFFF) * (length & 0x1FFFFF)) & 0x1FFFFF) & 0x1FFFFF;
				int num34;
				if (yaw == float.PositiveInfinity)
				{
					num34 = -23860929;
				}
				else
				{
					float num35 = yaw;
					uint num36 = (uint)((ulong)(((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0) * -1240768329L) >> 32);
					float num37 = yaw;
					int num38 = (int)((uint)((int)num36 + ((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0)) >> 6 << 6) >> 6;
					float num39 = yaw;
					uint num40 = (uint)((ulong)(((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0) * -1240768329L) >> 32);
					float num41 = yaw;
					num34 = num38 + (int)((uint)((int)num40 + ((num41 == num41) ? ((!(num41 < 2.1474836E+09f)) ? int.MaxValue : ((num41 > -2.1474836E+09f) ? ((int)num41) : int.MinValue)) : 0)) >> 31);
				}
				return (Direction)((num21 >> (((num33 + (num34 & 0x1FFFFF)) & 0x1FFFFF) << 3)) & 0xFF);
			}
			return Direction.Back;
		}

		private Direction GetNextDirection()
		{
			Direction direction = _direction;
			if (direction <= Direction.Right)
			{
				return (Direction)((197121u >> (int)((uint)direction << 3)) & 0xFF);
			}
			return Direction.Back;
		}

		private float GetRotationY()
		{
			Direction direction = _direction;
			if ((ulong)(sbyte)direction <= 3uL)
			{
				return ((long)(sbyte)direction == 0) ? 180f : (((long)(sbyte)direction == 1) ? (-90f) : (((long)(sbyte)direction != 2) ? 90f : 0f));
			}
			return 0f;
		}
	}
}
