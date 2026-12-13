using System;
using Cysharp.Threading.Tasks;
using Sekai.Avatar;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatarDrawMotionState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.Draw;

		public PlayerAvatarDrawMotionState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			ElapsedTime = 0f;
			nextStatus = PlayerActionState.None;
			global::Cysharp.Threading.Tasks.UniTask uniTask = playerAvatarPresenter.PlayAnimation("mov_u000_site_canvas_o", 0f);
			playerAvatarPresenter.PlayerAvatarView.SetVisible(isVisible: true);
			if (!(ActionData.LookAtObject == null))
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
		}

		private string GetAnimationName()
		{
			return "mov_u000_site_canvas_o";
		}

		public override void Dispose()
		{
			playerAvatarPresenter.ChangeAnimation(global::Sekai.Avatar.AvatarConfig.MysekaiIdleMotion, 0f);
			playerAvatarPresenter.PlayerAvatarView.ClearAvatarItem();
		}
	}
}
