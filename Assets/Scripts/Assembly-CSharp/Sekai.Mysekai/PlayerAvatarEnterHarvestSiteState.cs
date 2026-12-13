using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public class PlayerAvatarEnterHarvestSiteState : PlayerAvatarStateBase
	{
		private const float ANIMATION_TIME = 1f;

		public override PlayerActionState CurrentActionState => PlayerActionState.EnterHarvestSite;

		public PlayerAvatarEnterHarvestSiteState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
			ElapsedTime = 0f;
			playerAvatarPresenter.DisplaySiteWarpEffectIfRequired(showsAvatar: false).Forget();
		}

		public override void UpdateState()
		{
		}
	}
}
