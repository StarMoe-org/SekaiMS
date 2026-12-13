using UnityEngine;

namespace Sekai.Mysekai
{
	public class IdleLowerState : NPCLowerStateBase
	{
		private const float DEFAULT_IDLE_DURATION_MIN = 5f;

		private const float DEFAULT_IDLE_DURATION_MAX = 8f;

		private readonly float _idleDuration;

		public override bool CanInterrupt => true;

		public IdleLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
			: base(presenter, model, arrivalContext)
		{
			float idleDuration = global::UnityEngine.Random.Range(5f, 8f);
			_idleDuration = idleDuration;
		}

		public IdleLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, float idleDuration)
			: base(presenter, model, arrivalContext)
		{
			_idleDuration = idleDuration;
		}

		protected override void OnEnter()
		{
			_presenter.Stop();
			_presenter.ChangeStateTypeOnly(NPCActionStateType.Idle);
		}

		protected override void OnUpdate()
		{
			if (_elapsedTime >= _idleDuration)
			{
				IsComplete = true;
			}
		}

		protected override void OnExit()
		{
		}
	}
}
