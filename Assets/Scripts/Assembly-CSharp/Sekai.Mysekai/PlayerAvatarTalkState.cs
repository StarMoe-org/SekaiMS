using Sekai.Avatar;

namespace Sekai.Mysekai
{
	public class PlayerAvatarTalkState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.Talk;

		public PlayerAvatarTalkState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			nextStatus = PlayerActionState.None;
			playerAvatarPresenter.ChangeAnimation(global::Sekai.Avatar.AvatarConfig.MysekaiIdleMotion);
		}

		public override void UpdateState()
		{
		}
	}
}
