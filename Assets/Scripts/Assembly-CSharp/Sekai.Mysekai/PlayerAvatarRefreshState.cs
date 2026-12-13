using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatarRefreshState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.Refresh;

		public PlayerAvatarRefreshState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
			ElapsedTime = 0f;
			nextStatus = PlayerActionState.None;
			global::Cysharp.Threading.Tasks.UniTask uniTask = playerAvatarPresenter.PlayAnimation("c_000_other_house1_003");
			ActionData.SetInterceptFlag(flag: false);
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
			if (!playerAvatarPresenter.PlayerAvatarView.IsAnimation)
			{
				ActionData.SetInterceptFlag(flag: true);
				nextStatus = PlayerActionState.Idle;
			}
		}
	}
}
