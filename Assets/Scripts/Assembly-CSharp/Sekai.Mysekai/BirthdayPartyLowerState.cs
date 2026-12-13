namespace Sekai.Mysekai
{
	public class BirthdayPartyLowerState : NPCLowerStateBase
	{
		private readonly NPCAvatarPresenter _targetCharacter;

		public override bool CanInterrupt => true;

		public BirthdayPartyLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, NPCAvatarPresenter targetCharacter)
			: base(presenter, model, arrivalContext)
		{
			_targetCharacter = targetCharacter;
		}

		protected override void OnEnter()
		{
			NPCAvatarModel model = _model;
			NPCAvatarPresenter targetCharacter = _targetCharacter;
			model.AIModel.SetAITalkDataDirectly(NPCAvatarAITalkData.CreateBirthdayTalkData(targetCharacter));
			_presenter.ChangeState(NPCActionStateType.Idle);
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnExit()
		{
			_model.AIModel.ClearAITalkData();
		}
	}
}
