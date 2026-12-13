using System;
using CP;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatarSwitchGimmickState : PlayerAvatarStateBase
	{
		private bool _isSEPlayed;

		public override PlayerActionState CurrentActionState => PlayerActionState.SwitchGimmick;

		public PlayerAvatarSwitchGimmickState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			ActionData.SetInterceptFlag(flag: false);
			PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
			_isSEPlayed = false;
			ElapsedTime = 0f;
			nextStatus = PlayerActionState.None;
			playerAvatarPresenter.PlayerAvatarView.SetNavMeshAgentActive(isActive: false);
			base.playerAvatarPresenter.PlayAnimation("c_000_mov_fixture_action_01_01");
		}

		public override void UpdateState()
		{
			float elapsedTime = ElapsedTime;
			if (elapsedTime < float.MaxValue)
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num = elapsedTime + deltaTime;
				float num2 = float.MaxValue;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				ElapsedTime = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			LookAt();
			float elapsedTime2;
			if (!_isSEPlayed)
			{
				elapsedTime2 = ElapsedTime;
				if (elapsedTime2 >= 0.5f)
				{
					PlayGimmickFixtureSE();
					_isSEPlayed = true;
					elapsedTime2 = ElapsedTime;
				}
			}
			else
			{
				elapsedTime2 = ElapsedTime;
			}
			if (!(elapsedTime2 < 1f))
			{
				PlayerStateActionData actionData = ActionData;
				nextStatus = PlayerActionState.Idle;
				actionData.SetInterceptFlag(flag: true);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None);
			}
		}

		private void LookAt()
		{
			global::UnityEngine.Vector3 position = ActionData.LookAtObject.transform.position;
			global::UnityEngine.Vector3 position2 = playerAvatarPresenter.PlayerAvatarView.transform.position;
			global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = position.x - position2.x,
				z = position.z - position2.z
			});
			playerAvatarPresenter.PlayerAvatarView.transform.rotation = rotation;
		}

		private void PlayGimmickFixtureSE()
		{
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(ActionData.TargetUID);
			if (fixture != null && fixture.FixtureHandleType == global::Sekai.MysekaiFixtureHandleType.light)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Play3DSE("se_turn_on", global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.Model.Listener, fixture.GlobalPosition);
			}
		}
	}
}
