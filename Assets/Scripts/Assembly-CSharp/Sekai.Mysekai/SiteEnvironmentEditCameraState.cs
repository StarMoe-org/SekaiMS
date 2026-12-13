using System;
using System.Collections.Generic;
using CP;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SiteEnvironmentEditCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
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

		private FieldCameraModel _model;

		private InitializeData _initializeData;

		private readonly global::System.Collections.Generic.List<int> RotationXValueList = new global::System.Collections.Generic.List<int> { -5, 40 };

		private Direction _direction;

		private int lookCount;

		public SiteEnvironmentEditCameraState(FieldCamera camera)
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
			CameraStateType prevState = owner.PrevState;
			FieldCameraModel model3 = _model;
			FieldCamera owner2 = _owner;
			if (prevState == CameraStateType.FloorEdit)
			{
				model3.Yaw = owner2.Model.Yaw;
			}
			FieldCameraModel model4 = owner2.Model;
			float x = model4.LookAt.x;
			float z = model4.LookAt.z;
			model3.LookAt = new global::UnityEngine.Vector3
			{
				x = x,
				y = 1.5f,
				z = z
			};
			FieldCameraModel model5 = _model;
			global::UnityEngine.Vector3 lookAt = model5.LookAt;
			float yaw = model5.Yaw;
			float pitch = model5.Pitch;
			DoTweenCameraSetting(toFov: model5.FOV, distance: model5.Distance, to: lookAt, toRotate: new global::UnityEngine.Vector2
			{
				x = pitch,
				y = yaw
			}, duration: 0.5f);
			_owner.SetLock(isLock: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.LayoutEdit, OnLayoutAction);
		}

		private void OnLayoutAction(MysekaiEventDataBase obj)
		{
			LayoutEditEventData layoutEditEventData = obj as LayoutEditEventData;
			EditActionType actionType = layoutEditEventData.ActionType;
			if (actionType == EditActionType.ChangeLookCamera)
			{
				OnChangeLookCamera();
				actionType = layoutEditEventData.ActionType;
			}
			if (actionType == EditActionType.RotateCamera)
			{
				OnRotateCamera();
			}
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
			float pitch = model.Pitch;
			model.Yaw = num;
			DoTweenRotate(new global::UnityEngine.Vector2
			{
				x = pitch,
				y = num
			}, 0.5f);
		}

		public void OnExit()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.LayoutEdit, OnLayoutAction);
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
