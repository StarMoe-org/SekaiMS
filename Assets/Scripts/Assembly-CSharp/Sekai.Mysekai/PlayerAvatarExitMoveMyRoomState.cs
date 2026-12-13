using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatarExitMoveMyRoomState : PlayerAvatarStateBase
	{
		private const float EXIT_ANIMATION_FADE_TIME = 0f;

		private const float EXIT_ANIMATION_TIME = 1.45f;

		public override PlayerActionState CurrentActionState => PlayerActionState.ExitMoveMyRoom;

		public PlayerAvatarExitMoveMyRoomState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			ActionData.SetInterceptFlag(flag: false);
			ElapsedTime = 0f;
			nextStatus = PlayerActionState.None;
			global::Cysharp.Threading.Tasks.UniTask uniTask = playerAvatarPresenter.PlayAnimation("act_u000_hou_house_open_023_o", 0f);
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
			if (!(num < 1.45f))
			{
				playerAvatarPresenter.PlayerAvatarView.SetVisible(isVisible: false);
				ActionData.SetInterceptFlag(flag: true);
				nextStatus = PlayerActionState.Idle;
			}
		}

		private string GetAnimationName()
		{
			return "act_u000_hou_house_open_023_o";
		}

		private async global::Cysharp.Threading.Tasks.UniTask DisableAvatar()
		{
			if (!playerAvatarPresenter.AudienceAvatarInfo.IsMine && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.Edit)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.4500000476837158));
				playerAvatarPresenter.PlayerAvatarView.SetVisible(isVisible: false);
			}
		}
	}
}
