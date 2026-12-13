using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public class PlayerAvatarEnterDeliverySiteState : PlayerAvatarStateBase
	{
		private const float ANIMATION_TIME = 1f;

		public override PlayerActionState CurrentActionState => PlayerActionState.EnterDeliverySite;

		public PlayerAvatarEnterDeliverySiteState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
			ElapsedTime = 0f;
			nextStatus = PlayerActionState.None;
			playerAvatarPresenter.DisplaySiteWarpEffectIfRequired(showsAvatar: true).Forget();
		}

		public override void UpdateState()
		{
		}
	}
}
