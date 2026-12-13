namespace Sekai.Mysekai
{
	public class RestUpperState : NPCUpperStateBase
	{
		public override bool CanInterrupt => true;

		public RestUpperState(NPCAvatarPresenter presenter, NPCAvatarModel model)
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
			return new NPCUpperStateResult(NPCUpperStateType.Rest, _presenter.Position);
		}
	}
}
