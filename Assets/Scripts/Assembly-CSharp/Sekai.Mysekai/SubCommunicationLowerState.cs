namespace Sekai.Mysekai
{
	public class SubCommunicationLowerState : NPCLowerStateBase, ISomeCharacterCommunicationLowerState
	{
		public override bool CanInterrupt => true;

		public override bool IsMultiCharacterAction => true;

		public SubCommunicationLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
			: base(presenter, model, arrivalContext)
		{
		}

		protected override void OnEnter()
		{
			_presenter.ChangeStateTypeOnly(NPCActionStateType.SomeCharacterCommunication);
			_presenter.ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType.InProgress);
			_presenter.Stop();
			_presenter.PlaySomeCharacterCommunication();
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnExit()
		{
			_presenter.ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType.Done);
			_presenter.EndSomeCharacterCommunication();
		}
	}
}
