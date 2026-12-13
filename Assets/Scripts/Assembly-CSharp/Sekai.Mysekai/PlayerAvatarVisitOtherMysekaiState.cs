using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public class PlayerAvatarVisitOtherMysekaiState : PlayerAvatarStateBase
	{
		public override PlayerActionState CurrentActionState => PlayerActionState.VisitOtherMysekai;

		public PlayerAvatarVisitOtherMysekaiState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			ElapsedTime = 0f;
			ClearNextState();
			playerAvatarPresenter.ShowWarpEffect(showsAvatar: false).Forget();
		}

		public override void UpdateState()
		{
			UpdateElapsedTime();
			if (!(ElapsedTime < 1f))
			{
				nextStatus = PlayerActionState.Idle;
			}
		}
	}
}
