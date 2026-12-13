namespace Sekai.Mysekai
{
	public class PlayerAvatarPreHouseMoveState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.PreMoveHouse;

		public PlayerAvatarPreHouseMoveState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
			ElapsedTime = 0f;
			nextStatus = PlayerActionState.None;
			playerAvatarPresenter.PlayerAvatarView.SetVisible(isVisible: true);
		}

		public override void UpdateState()
		{
		}
	}
}
