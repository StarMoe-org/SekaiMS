using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatarEnterMoveHouseState : PlayerAvatarStateBase
	{
		private const float ENTER_HOUSE_ANIMATION_FADE_TIME = 0.1f;

		private const float PLAYER_HIDE_WAIT_TIME = 1.5f;

		public override PlayerActionState CurrentActionState => PlayerActionState.EnterMoveHouse;

		public PlayerAvatarEnterMoveHouseState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			ActionData.SetInterceptFlag(flag: false);
			ElapsedTime = 0f;
			nextStatus = PlayerActionState.None;
			global::Cysharp.Threading.Tasks.UniTask uniTask = playerAvatarPresenter.PlayAnimation("act_u000_hou_house_open_013_o", 0.1f);
			DisableAvatar().Forget();
		}

		public override void UpdateState()
		{
			float num = ElapsedTime;
			if (num < float.MaxValue)
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num2 = num + deltaTime;
				float num3 = float.MaxValue;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				ElapsedTime = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 < num3)) ? num3 : num4))))));
				float num7 = num + deltaTime;
				float num8 = float.MaxValue;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 < num8)) ? num8 : num9))))));
			}
			if (!(num < 2f))
			{
				ActionData.SetInterceptFlag(flag: true);
				PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
				nextStatus = PlayerActionState.Idle;
				playerAvatarPresenter.PlayerAvatarView.SetVisible(isVisible: false);
			}
		}

		private string GetAnimationName()
		{
			return "act_u000_hou_house_open_013_o";
		}

		private async global::Cysharp.Threading.Tasks.UniTask DisableAvatar()
		{
			if (!playerAvatarPresenter.AudienceAvatarInfo.IsMine && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.Edit)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.5));
				playerAvatarPresenter.PlayerAvatarView.SetVisible(isVisible: false);
			}
		}
	}
}
