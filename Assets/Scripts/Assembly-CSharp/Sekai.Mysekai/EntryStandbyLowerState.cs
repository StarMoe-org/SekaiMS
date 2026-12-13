namespace Sekai.Mysekai
{
	public class EntryStandbyLowerState : NPCLowerStateBase
	{
		private const float SELF_RELEASE_SECONDS = 30f;

		public override bool CanInterrupt => true;

		public EntryStandbyLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
			: base(presenter, model, arrivalContext)
		{
		}

		protected override void OnEnter()
		{
		}

		protected override void OnUpdate()
		{
			if (!(_elapsedTime < 30f))
			{
				_presenter.Show();
				IsComplete = true;
			}
		}

		protected override void OnExit()
		{
		}
	}
}
