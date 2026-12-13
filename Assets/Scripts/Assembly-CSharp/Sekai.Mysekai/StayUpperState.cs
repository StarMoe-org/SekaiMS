namespace Sekai.Mysekai
{
	public class StayUpperState : NPCUpperStateBase
	{
		public override bool CanInterrupt => true;

		public StayUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model)
			: base(presenter, model)
		{
		}

		protected override void OnEnter()
		{
		}

		protected override void OnUpdate()
		{
			IsComplete = true;
		}

		protected override void OnExit()
		{
		}

		public override NPCUpperStateResult GetResult()
		{
			return new NPCUpperStateResult(NPCUpperStateType.Stay, _presenter.Position);
		}
	}
}
