using System;
using Sekai.Avatar;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatarSwingState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.Swing;

		public PlayerAvatarSwingState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			PlayerStateActionData actionData = ActionData;
			ElapsedTime = 0f;
			actionData.SetInterceptFlag(flag: false);
			PlayerStateActionData actionData2 = ActionData;
			nextStatus = PlayerActionState.None;
			global::UnityEngine.Vector3 position = actionData2.LookAtObject.transform.position;
			global::UnityEngine.Vector3 position2 = playerAvatarPresenter.PlayerAvatarView.transform.position;
			global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = position.x - position2.x,
				y = position.y - position2.y,
				z = position.z - position2.z
			});
			playerAvatarPresenter.PlayerAvatarView.transform.rotation = rotation;
			playerAvatarPresenter.ChangeAnimation(global::Sekai.Avatar.AvatarConfig.ClapMotion);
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
			if (num > 0.5f)
			{
				PlayerStateActionData actionData = ActionData;
				nextStatus = PlayerActionState.Idle;
				actionData.SetInterceptFlag(flag: true);
			}
		}
	}
}
