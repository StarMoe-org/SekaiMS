namespace Sekai.Mysekai
{
	public class PlayerAvatarDeliveryState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.Delivery;

		public PlayerAvatarDeliveryState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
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
