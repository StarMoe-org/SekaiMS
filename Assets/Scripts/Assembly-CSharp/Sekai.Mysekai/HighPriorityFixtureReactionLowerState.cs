using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HighPriorityFixtureReactionLowerState : NPCLowerStateBase
	{
		private enum Phase
		{
			LookingAt,
			Waiting,
			Done
		}

		private const float WAIT_TIME = 1f;

		private const float ROTATE_TIME = 1f;

		private Phase _phase;

		private float _phaseTimer;

		private bool _isHandedOffToMove;

		private readonly global::Sekai.ApiData.MasterMysekaiCharacterTalk _talk;

		private readonly FixtureController _targetFixture;

		private readonly global::UnityEngine.Vector3? _actionPointPos;

		public override bool BlocksPhotoShotCapture => true;

		public override bool CanBeRecruited => false;

		public override bool CanInterrupt => true;

		public HighPriorityFixtureReactionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, global::Sekai.ApiData.MasterMysekaiCharacterTalk talk = null, FixtureController targetFixture = null, global::UnityEngine.Vector3? actionPointPos = null)
			: base(presenter, model, arrivalContext)
		{
			_talk = talk;
			_targetFixture = targetFixture;
			_actionPointPos = actionPointPos;
		}

		protected override void OnEnter()
		{
			FixtureController targetFixture = _targetFixture;
			_phase = Phase.Done;
			_phaseTimer = 0f;
			_isHandedOffToMove = false;
			if (targetFixture != null && _talk != null)
			{
				_presenter.ChangeState(NPCActionStateType.Idle);
				_presenter.ShowEmoticonAsync("fx_emote_010").Forget();
				_presenter.DoLookAtAsync(targetFixture.GlobalPosition, 1f).Forget();
				_phase = Phase.LookingAt;
			}
		}

		protected override void OnUpdate()
		{
			switch (_phase)
			{
			case Phase.LookingAt:
				UpdateLookingAt();
				break;
			case Phase.Waiting:
				UpdateWaiting();
				break;
			case Phase.Done:
				IsComplete = true;
				break;
			}
		}

		protected override void OnExit()
		{
			if (!_isHandedOffToMove)
			{
				_presenter.HideEmoticonAsync().Forget();
				_targetFixture?.Unreserve(_presenter);
				NPCActionModel actionModel = _presenter.ActionModel;
				if (actionModel != null)
				{
					NPCAvatarAITalkData nPCAvatarAITalkData = actionModel.ConsumePendingTalkData();
				}
				_presenter.ActionModel?.DissolvePendingRecruitedSubCharacters("優先反応中断");
			}
		}

		private void UpdateLookingAt()
		{
			if (!_presenter.ActionModel.IsRotating)
			{
				_phase = Phase.Waiting;
				_phaseTimer = 0f;
			}
		}

		private void UpdateWaiting()
		{
			float phaseTimer = _phaseTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_phaseTimer = phaseTimer + deltaTime;
			if (!(phaseTimer + deltaTime < 1f))
			{
				_presenter.HideEmoticonAsync().Forget();
				NPCAvatarPresenter presenter = _presenter;
				NPCMultiFixtureRecruitUtility.TryRecruitForPendingTalk(presenter, presenter.ActionModel?.PendingTalkData);
				FixtureController fixtureController = _targetFixture;
				NPCAvatarPresenter presenter2 = _presenter;
				NPCAvatarModel model = _model;
				_isHandedOffToMove = true;
				if (fixtureController == null)
				{
					fixtureController = _arrivalContext?.TargetFixture;
				}
				MoveToFixtureUpperState moveToFixtureUpperState = new MoveToFixtureUpperState(presenter2, model, fixtureController, _actionPointPos);
				moveToFixtureUpperState.CanBeRecruited = false;
				_presenter.HFSMController.ForceInterruptWithUpperState(moveToFixtureUpperState);
			}
		}
	}
}
