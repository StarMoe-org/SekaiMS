namespace FUnit.Legacy
{
	public class SetAnimationTimeAction : global::FUnit.GameAction
	{
		private readonly global::FUnit.CharaAnimationPlayer animationPlayer;

		private readonly float playTime;

		public SetAnimationTimeAction(global::FUnit.CharaAnimationPlayer animationPlayer, float time)
		{
			this.animationPlayer = animationPlayer;
			playTime = time;
		}

		public override void Activate()
		{
			animationPlayer.SetAnimationTime(playTime);
		}
	}
}
