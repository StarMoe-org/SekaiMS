using System;
using CP;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HouseEntryCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private readonly FieldCameraModel _model;

		public HouseEntryCameraState(FieldCamera camera)
			: base(camera)
		{
			_model = new FieldCameraModel(camera.Model)
			{
				Distance = 5f
			};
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
			global::UnityEngine.GameObject followTarget = GetFollowTarget();
			if (!(followTarget == null))
			{
				_model.LookAt = followTarget.transform.position;
				FieldCameraModel model3 = _model;
				model3.Pitch = 25f;
				global::UnityEngine.Vector3 vector = followTarget.transform.rotation.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				float yaw;
				if (!(vector2.y + 180f - (float)global::System.Math.Floor((vector2.y + 180f) / 360f) * 360f < 0f))
				{
					float num = vector2.y + 180f - (float)global::System.Math.Floor((vector2.y + 180f) / 360f) * 360f;
					float num2 = 360f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					yaw = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					yaw = 0f;
				}
				model3.Yaw = yaw;
				FieldCameraModel model4 = _model;
				global::UnityEngine.Vector3 lookAt = model4.LookAt;
				float yaw2 = model4.Yaw;
				float pitch = model4.Pitch;
				DoTweenCameraSetting(toFov: model4.FOV, distance: model4.Distance, to: lookAt, toRotate: new global::UnityEngine.Vector2
				{
					x = pitch,
					y = yaw2
				}, duration: 0.03f);
			}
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
