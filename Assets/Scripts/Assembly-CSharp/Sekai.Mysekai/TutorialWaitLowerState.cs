using System;

namespace Sekai.Mysekai
{
	public class TutorialWaitLowerState : NPCLowerStateBase
	{
		private bool _isActionCompleted;

		private readonly int _tutorialTalkId;

		private readonly global::System.Action _onOverwriteTalk;

		private readonly bool _restoreRotate;

		public override bool CanInterrupt => true;

		public TutorialWaitLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, int tutorialTalkId, global::System.Action onOverwriteTalk = null, bool restoreRotate = true)
			: base(presenter, model, arrivalContext)
		{
			_onOverwriteTalk = onOverwriteTalk;
			_tutorialTalkId = tutorialTalkId;
			_restoreRotate = restoreRotate;
		}

		public void NotifyTutorialComplete()
		{
			_isActionCompleted = true;
		}

		protected override void OnEnter()
		{
			int tutorialTalkId = _tutorialTalkId;
			_isActionCompleted = false;
			if (tutorialTalkId != 0)
			{
				NPCAvatarPresenter presenter = _presenter;
				NPCAvatarAITalkData talkData = NPCAvatarAITalkDataFactory.CreateTutorialWaitingTalkData(presenter, tutorialTalkId, presenter.CurrentStateType, _onOverwriteTalk, _restoreRotate);
				_model.AIModel.ForceSetAITalkData(talkData);
			}
		}

		protected override void OnUpdate()
		{
			if (_isActionCompleted)
			{
				IsComplete = true;
			}
		}

		protected override void OnExit()
		{
			_isActionCompleted = false;
		}
	}
}
