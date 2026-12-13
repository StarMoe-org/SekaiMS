using System;
using CP;
using ReSekai.Decompiler;
using Sekai.FSM;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class WallEditCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private Wall _target;

		private FieldCameraModel _model;

		public WallEditCameraState(FieldCamera camera)
			: base(camera)
		{
			FieldCameraModel fieldCameraModel = new FieldCameraModel(camera.Model)
			{
				MinDistance = 8f,
				MaxDistance = 8f,
				Yaw = 0f,
				Pitch = 0f
			};
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			fieldCameraModel.FOV = 20f;
			fieldCameraModel.Distance = 8f;
			fieldCameraModel.LookAt = zero;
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
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeTargetWall, OnChangeTargetWall);
		}

		private float GetRotationY()
		{
			MysekaiLayoutType wallType = _target.WallType;
			return global::System.BitConverter.Int32BitsToSingle((wallType > MysekaiLayoutType.wall_back) ? ((wallType == MysekaiLayoutType.wall_right) ? 1119092736 : ((wallType == MysekaiLayoutType.wall_left) ? 1132920832 : 0)) : ((wallType == MysekaiLayoutType.wall_front) ? 1127481344 : ((wallType == MysekaiLayoutType.wall_back) ? ((_owner.Model.Yaw > 180f) ? 1135869952 : 0) : 0)));
		}

		public void OnExit()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.LayoutEdit, OnChangeTargetWall);
		}

		public void OnUpdate()
		{
			_owner.UpdatePosition();
			FieldCamera owner = _owner;
			global::UnityEngine.Camera viewCamera = owner.ViewCamera;
			FieldCameraModel model = owner.Model;
			viewCamera.transform.LookAt(model.LookAt);
		}

		private void OnChangeTargetWall(MysekaiEventDataBase dataBase)
		{
			ChangeTargetWallEventData eventData;
			if (dataBase != null)
			{
				eventData = dataBase as ChangeTargetWallEventData;
				if (dataBase is ChangeTargetWallEventData)
				{
					ChangeTargetWallEventData changeTargetWallEventData = dataBase as ChangeTargetWallEventData;
				}
			}
			else
			{
				eventData = null;
			}
			ChangeTargetWallEventData changeTargetWallEventData2 = eventData;
			if (changeTargetWallEventData2 != null)
			{
				_target = changeTargetWallEventData2.NextTarget;
				_model.Yaw = GetRotationY();
				global::UnityEngine.Vector3 wallCenter = GetWallCenter();
				global::UnityEngine.Vector3 position = _target.transform.position;
				int width = global::UnityEngine.Screen.width;
				int height = global::UnityEngine.Screen.height;
				GridData gridData = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().GetGridDataAll().FirstOrDefault((GridData gridData2) =>
				{
					Wall nextTarget = eventData.NextTarget;
					return gridData2.LayoutType == nextTarget.WallType;
				});
				int x = gridData.TileCount.x;
				FieldCameraModel model = _model;
				int y = gridData.TileCount.y;
				float distance = model.Distance;
				float x2 = MysekaiConstants.TILE_SIZE.x;
				float y2 = MysekaiConstants.TILE_SIZE.y;
				float num = global::ReSekai.Decompiler.NativeImports.atanf(x2 * (float)x / (distance + distance));
				float num2 = global::ReSekai.Decompiler.NativeImports.atanf(y2 * (float)y / (distance + distance));
				float yaw = model.Yaw;
				float pitch = model.Pitch;
				DoTweenCameraSetting(new global::UnityEngine.Vector3
				{
					x = position.x,
					y = wallCenter.y,
					z = position.z
				}, new global::UnityEngine.Vector2
				{
					x = pitch,
					y = yaw
				}, (!((num + num) * 57.29578f / ((float)width / (float)height) > (num2 + num2) * 57.29578f)) ? ((num2 + num2) * 57.29578f) : ((num + num) * 57.29578f / ((float)width / (float)height)), distance, 0.5f);
			}
		}

		private global::UnityEngine.Vector3 GetWallCenter()
		{
			global::UnityEngine.MeshCollider component = _target.GetComponent<global::UnityEngine.MeshCollider>();
			float x;
			float y;
			float z;
			if (global::CP.GameObjectUtility.IsNull(component))
			{
				global::CP.LogUtility.LogError("壁にColliderが設定されていません");
				x = 0f;
				y = 1f;
				z = 0f;
			}
			else
			{
				global::UnityEngine.Bounds bounds = component.bounds;
				float x2 = bounds.center.x;
				float y2 = bounds.center.y;
				z = bounds.center.z;
				y = y2;
				x = x2;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public override void ResetCameraSetting()
		{
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
			if (!_owner.IsLock)
			{
				float num = moveLookAtRatioConfig;
				float x = global::UnityEngine.Vector2.right.x;
				float y = global::UnityEngine.Vector2.right.y;
				MoveLookAt(new global::UnityEngine.Vector2
				{
					x = x * -delta.x * num,
					y = y * -delta.y * num
				});
				ClampCameraLookAtToFloorBounds();
			}
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
		}
	}
}
