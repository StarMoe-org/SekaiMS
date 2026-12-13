using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatarExitDeliverySiteState : PlayerAvatarStateBase
	{
		private const float ANIMATION_TIME = 1f;

		public override PlayerActionState CurrentActionState => PlayerActionState.ExitDeliverySite;

		public PlayerAvatarExitDeliverySiteState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			ActionData.SetInterceptFlag(flag: false);
			PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
			ElapsedTime = 0f;
			nextStatus = PlayerActionState.None;
			playerAvatarPresenter.DisplaySiteWarpEffectIfRequired(showsAvatar: true).Forget();
		}

		public override void UpdateState()
		{
			float elapsedTime = ElapsedTime;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			ElapsedTime = elapsedTime + deltaTime;
			if (!(elapsedTime + deltaTime < 1f))
			{
				PlayerStateActionData actionData = ActionData;
				if (!actionData.CanIntercept)
				{
					actionData.SetInterceptFlag(flag: true);
				}
			}
		}
	}
}
