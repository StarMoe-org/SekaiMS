using System;
using CP;
using Sekai.Avatar;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatarLockOnState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.LockOn;

		public PlayerAvatarLockOnState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			PlayerStateActionData actionData = ActionData;
			ElapsedTime = 0f;
			actionData.SetInterceptFlag(flag: false);
			nextStatus = PlayerActionState.None;
			LookAt();
			playerAvatarPresenter.ChangeAnimation(global::Sekai.Avatar.AvatarConfig.ClapMotion);
		}

		public override void UpdateState()
		{
			LookAt();
			if (CanChangeState())
			{
				PlayerStateActionData actionData = ActionData;
				nextStatus = PlayerActionState.Idle;
				actionData.SetInterceptFlag(flag: true);
			}
		}

		private void LookAt()
		{
			global::UnityEngine.Vector3 position = ActionData.LookAtObject.transform.position;
			global::UnityEngine.Vector3 position2 = playerAvatarPresenter.PlayerAvatarView.transform.position;
			global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = position.x - position2.x,
				y = position.y - position2.y,
				z = position.z - position2.z
			});
			playerAvatarPresenter.PlayerAvatarView.transform.rotation = rotation;
		}

		private bool CanChangeState()
		{
			global::UnityEngine.GameObject lookAtObject = ActionData.LookAtObject;
			if (global::CP.GameObjectUtility.IsNull(lookAtObject))
			{
				return true;
			}
			global::UnityEngine.Vector3 position = playerAvatarPresenter.PlayerAvatarView.transform.position;
			global::UnityEngine.Vector3 position2 = lookAtObject.transform.position;
			return (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 3f;
		}
	}
}
