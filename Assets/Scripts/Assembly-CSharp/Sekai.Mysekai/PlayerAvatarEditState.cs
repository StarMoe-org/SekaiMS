namespace Sekai.Mysekai
{
	public class PlayerAvatarEditState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.Edit;

		public PlayerAvatarEditState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			nextStatus = PlayerActionState.None;
		}

		public override void UpdateState()
		{
		}
	}
}
