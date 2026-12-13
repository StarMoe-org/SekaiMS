using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatarEmoteState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.Emote;

		public PlayerAvatarEmoteState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			ActionData.SetInterceptFlag(flag: false);
			ElapsedTime = 0f;
			nextStatus = PlayerActionState.None;
		}

		public override void UpdateState()
		{
			ElapsedTime += global::UnityEngine.Time.deltaTime;
		}
	}
}
