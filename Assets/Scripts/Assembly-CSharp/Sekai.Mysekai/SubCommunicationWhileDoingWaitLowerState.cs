namespace Sekai.Mysekai
{
	public class SubCommunicationWhileDoingWaitLowerState : NPCLowerStateBase
	{
		private readonly NPCLowerStateBase _mainCharacterState;

		public override bool CanInterrupt => true;

		public override bool CanBeRecruited => false;

		public override bool IsMultiCharacterAction => true;

		public SubCommunicationWhileDoingWaitLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, NPCLowerStateBase mainCharacterState)
			: base(presenter, model, arrivalContext)
		{
			_mainCharacterState = mainCharacterState;
		}

		protected override void OnEnter()
		{
			_presenter.ChangeState(NPCActionStateType.Idle);
		}

		protected override void OnUpdate()
		{
			NPCLowerStateBase mainCharacterState = _mainCharacterState;
			if (mainCharacterState != null)
			{
				if (mainCharacterState.IsComplete)
				{
					IsComplete = true;
				}
			}
			else
			{
				IsComplete = true;
			}
		}

		protected override void OnExit()
		{
			_model.AIModel.ClearAITalkData();
			_presenter.ActionModel?.SetSkipNextRest(skip: true);
		}
	}
}
