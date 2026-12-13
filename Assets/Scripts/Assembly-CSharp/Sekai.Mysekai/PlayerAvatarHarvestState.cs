namespace Sekai.Mysekai
{
	public class PlayerAvatarHarvestState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.Harvest;

		public PlayerAvatarHarvestState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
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
