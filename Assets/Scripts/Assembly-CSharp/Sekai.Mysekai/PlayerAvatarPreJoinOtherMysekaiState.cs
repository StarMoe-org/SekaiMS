namespace Sekai.Mysekai
{
	public class PlayerAvatarPreJoinOtherMysekaiState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.PreJoinOtherMysekai;

		public PlayerAvatarPreJoinOtherMysekaiState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
			ElapsedTime = 0f;
			nextStatus = PlayerActionState.None;
			playerAvatarPresenter.PlayerAvatarView.SetVisible(isVisible: false);
		}

		public override void UpdateState()
		{
		}
	}
}
