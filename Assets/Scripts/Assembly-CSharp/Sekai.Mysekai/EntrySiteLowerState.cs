using CP;

namespace Sekai.Mysekai
{
	public class EntrySiteLowerState : NPCLowerStateBase
	{
		public override bool CanInterrupt => false;

		public EntrySiteLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
			: base(presenter, model, arrivalContext)
		{
		}

		protected override void OnEnter()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.CutScene)
			{
				_presenter.Hide();
			}
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnExit()
		{
		}
	}
}
