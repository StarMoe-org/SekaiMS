using System;
using CP;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class LockAtPlayerCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private readonly FieldCameraModel _model;

		public LockAtPlayerCameraState(FieldCamera camera)
			: base(camera)
		{
			_model = new FieldCameraModel(camera.Model);
		}

		public void OnEnter()
		{
			_owner.SetLock(isLock: false);
			FieldCameraModel model = _model;
			global::UnityEngine.Vector3 lookAt = model.LookAt;
			float yaw = model.Yaw;
			float pitch = model.Pitch;
			DoTweenCameraSetting(toFov: model.FOV, distance: model.Distance, to: lookAt, toRotate: new global::UnityEngine.Vector2
			{
				x = pitch,
				y = yaw
			}, duration: 0.5f);
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
			global::UnityEngine.GameObject followTarget = GetFollowTarget();
			if (!global::CP.GameObjectUtility.IsNull(followTarget))
			{
				_owner.Model.LookAt = followTarget.transform.position;
			}
			_owner.UpdatePosition();
			FieldCamera owner = _owner;
			global::UnityEngine.Camera viewCamera = owner.ViewCamera;
			FieldCameraModel model = owner.Model;
			global::UnityEngine.Transform transform = viewCamera.transform;
			if (transform is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z = model.LookAt.z;
			float z2 = model.Offset.z;
			float x = model.LookAt.x;
			float y = model.LookAt.y;
			float x2 = model.Offset.x;
			float y2 = model.Offset.y;
			transform.LookAt(new global::UnityEngine.Vector3
			{
				x = x + x2,
				y = y + y2,
				z = z + z2
			});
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
