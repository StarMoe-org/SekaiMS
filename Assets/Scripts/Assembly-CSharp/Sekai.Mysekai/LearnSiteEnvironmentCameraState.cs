using System;
using CP;
using DG.Tweening;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class LearnSiteEnvironmentCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private enum CameraMode
		{
			Normal,
			Hero
		}

		private enum PlayerRoot
		{
			Step,
			Root,
			Head
		}

		public LearnSiteEnvironmentCameraState(FieldCamera camera)
			: base(camera)
		{
		}

		public void OnEnter()
		{
			FieldCameraModel model = _owner.Model;
			model.MinPitch = 0f;
			model.MaxPitch = 360f;
			global::UnityEngine.GameObject followTarget = GetFollowTarget(PlayerRoot.Root);
			if (!(followTarget == null))
			{
				global::UnityEngine.Vector3 position = followTarget.transform.position;
				global::UnityEngine.Vector3 vector = followTarget.transform.rotation.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				float fOV = _owner.Model.FOV;
				global::UnityEngine.Vector2 toRotate = new global::UnityEngine.Vector2
				{
					x = -1f
				};
				float y;
				if (!(vector2.y - (float)global::System.Math.Floor(vector2.y / 360f) * 360f < 0f))
				{
					float num = vector2.y - (float)global::System.Math.Floor(vector2.y / 360f) * 360f;
					float num2 = 360f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					y = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					y = 0f;
				}
				toRotate.y = y;
				DoTweenCameraSetting(position, toRotate, fOV, 3.5f, 1.3f, global::DG.Tweening.Ease.OutQuad);
			}
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
			global::UnityEngine.GameObject followTarget = GetFollowTarget(PlayerRoot.Head);
			_owner.Model.LookAt = followTarget.transform.position;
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

		private global::UnityEngine.GameObject GetFollowTarget(PlayerRoot root)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (global::CP.GameObjectUtility.IsNull(player))
				{
					return null;
				}
				return (root switch
				{
					PlayerRoot.Head => (global::UnityEngine.Component)player.PlayerAvatarView.GetAvatarHead(), 
					PlayerRoot.Step => player.PlayerAvatarView.Step, 
					_ => player.PlayerAvatarView.transform, 
				}).gameObject;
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
