using CP;

namespace Sekai.Mysekai
{
	public class CutSceneLowerState : NPCLowerStateBase
	{
		public override bool CanInterrupt => false;

		public CutSceneLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
			: base(presenter, model, arrivalContext)
		{
		}

		protected override void OnEnter()
		{
			_presenter.ChangeStateTypeOnly(NPCActionStateType.CutScene);
		}

		protected override void OnUpdate()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.CutScene)
			{
				IsComplete = true;
			}
		}

		protected override void OnExit()
		{
		}
	}
}
