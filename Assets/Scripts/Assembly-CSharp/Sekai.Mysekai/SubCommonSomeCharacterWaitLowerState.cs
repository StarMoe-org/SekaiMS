using UnityEngine;

namespace Sekai.Mysekai
{
	public class SubCommonSomeCharacterWaitLowerState : NPCLowerStateBase
	{
		private float _mainOffPlanElapsedTime;

		private const float MAIN_OFF_PLAN_RELEASE_GRACE_SECONDS = 1f;

		public NPCAvatarAITalkData SharedTalkData { get; }

		public override bool CanInterrupt => true;

		public override bool CanBeRecruited => false;

		public override bool IsMultiCharacterAction => true;

		public SubCommonSomeCharacterWaitLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, NPCAvatarAITalkData sharedTalkData)
			: base(presenter, model, arrivalContext)
		{
			SharedTalkData = sharedTalkData;
		}

		protected override void OnEnter()
		{
			NPCAvatarPresenter presenter = _presenter;
			_mainOffPlanElapsedTime = 0f;
			presenter.ChangeState(NPCActionStateType.Idle);
		}

		protected override void OnUpdate()
		{
			if (IsMainOnSharedPlan())
			{
				_mainOffPlanElapsedTime = 0f;
				return;
			}
			float mainOffPlanElapsedTime = _mainOffPlanElapsedTime;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_mainOffPlanElapsedTime = mainOffPlanElapsedTime + deltaTime;
			if (!(mainOffPlanElapsedTime + deltaTime < 1f))
			{
				IsComplete = true;
			}
		}

		protected override void OnExit()
		{
			_model.AIModel.ClearAITalkData();
			NPCAvatarPresenter presenter = _presenter;
			presenter.SetFreeLookIKSuppressed(isSuppressed: false);
			presenter.ActionModel?.SetSkipNextRest(skip: true);
		}

		private bool IsMainOnSharedPlan()
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = SharedTalkData;
			NPCAvatarAITalkData nPCAvatarAITalkData3;
			NPCHFSMController hFSMController;
			if (nPCAvatarAITalkData != null)
			{
				NPCAvatarPresenter mainNpcAvatarCharacter = nPCAvatarAITalkData.MainNpcAvatarCharacter;
				if (mainNpcAvatarCharacter != null)
				{
					NPCAvatarAITalkData nPCAvatarAITalkData2 = mainNpcAvatarCharacter.ActionModel?.PendingTalkData;
					nPCAvatarAITalkData3 = SharedTalkData;
					hFSMController = mainNpcAvatarCharacter.HFSMController;
					if (nPCAvatarAITalkData2 != nPCAvatarAITalkData3)
					{
						if (hFSMController != null)
						{
							goto IL_011e;
						}
					}
					else if (hFSMController != null)
					{
						if (hFSMController.CurrentPhase != HFSMPhase.Upper)
						{
							goto IL_011e;
						}
						return true;
					}
				}
			}
			return false;
			IL_011e:
			NPCLowerStateBase currentLowerState = hFSMController.CurrentLowerState;
			if (currentLowerState == null || !(currentLowerState is CommonSomeCharacterCommunicationLowerState) || (currentLowerState as CommonSomeCharacterCommunicationLowerState).ActiveTalkData != nPCAvatarAITalkData3)
			{
				return false;
			}
			return true;
		}
	}
}
