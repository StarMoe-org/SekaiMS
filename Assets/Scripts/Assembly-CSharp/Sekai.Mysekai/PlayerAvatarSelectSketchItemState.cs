namespace Sekai.Mysekai
{
	public class PlayerAvatarSelectSketchItemState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.SelectSketchItem;

		public PlayerAvatarSelectSketchItemState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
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
