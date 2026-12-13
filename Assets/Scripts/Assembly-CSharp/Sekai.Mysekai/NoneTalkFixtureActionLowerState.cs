using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class NoneTalkFixtureActionLowerState : NPCLowerStateBase
	{
		private enum Phase
		{
			ApproachingActionPoint,
			LookingAt,
			PlayingTimeline,
			Done
		}

		private readonly NPCAvatarAITalkData _preTalkData;

		private Phase _phase;

		private bool _isTimelineCompleted;

		private global::System.Threading.CancellationTokenSource _cts;

		private readonly NPCActionPointApproach _approach;

		private bool _isPlayingTimeline;

		public override bool BlocksPhotoShotCapture => true;

		public override bool CanBeRecruited => false;

		public override bool CanInterrupt => !_isPlayingTimeline;

		public NoneTalkFixtureActionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, NPCAvatarAITalkData talkData = null)
			: base(presenter, model, arrivalContext)
		{
			_preTalkData = talkData;
			_approach = new NPCActionPointApproach(presenter);
		}

		protected override void OnEnter()
		{
			NPCUpperStateResult arrivalContext = _arrivalContext;
			_phase = Phase.Done;
			_isTimelineCompleted = false;
			_isPlayingTimeline = false;
			if (arrivalContext == null)
			{
				return;
			}
			FixtureController targetFixture = arrivalContext.TargetFixture;
			if (targetFixture == null)
			{
				return;
			}
			NPCAvatarAITalkData preTalkData = _preTalkData;
			if (preTalkData == null)
			{
				return;
			}
			int num = preTalkData.FixtureNpcActionLocateDataList.FindIndex((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => _model.CharacterUnitId == data.gameCharacterUnitId);
			if ((uint)num >> 31 << 31 == 0)
			{
				global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = preTalkData.FixtureNpcActionLocateDataList[num];
				if ((uint)fixtureNpcActionLocateData.index >> 31 << 31 == 0 && targetFixture.ActionPoints.Count > fixtureNpcActionLocateData.index)
				{
					targetFixture.SetActionPointUsingState(_model.CharacterUnitId, fixtureNpcActionLocateData.index, isUsing: true);
				}
			}
			_model.AIModel.SetAITalkDataDirectly(preTalkData);
			NPCAvatarModel model = _model;
			targetFixture.SetNPCOnlyTalkUsingFlag(type: preTalkData.NpcAvatarAITalkType, isUsing: true, talkCharacterCharacterUnitId: model.CharacterUnitId);
			if (preTalkData.IsImmediatelyPlayTimeline)
			{
				StartPlayingTimeline();
				return;
			}
			NPCAvatarModel model2 = _model;
			_isPlayingTimeline = true;
			_approach.Start(targetFixture, _preTalkData, model2.CharacterUnitId);
			_phase = Phase.ApproachingActionPoint;
		}

		protected override void OnUpdate()
		{
			Phase phase = _phase;
			if ((uint)phase > 3u)
			{
				return;
			}
			switch (phase)
			{
			case Phase.Done:
				IsComplete = true;
				break;
			case Phase.PlayingTimeline:
				if (_isTimelineCompleted)
				{
					_isPlayingTimeline = false;
					_phase = Phase.Done;
				}
				break;
			case Phase.LookingAt:
				if (!_presenter.ActionModel.IsRotating)
				{
					StartPlayingTimeline();
				}
				break;
			default:
				if (_approach.Update())
				{
					StartLookingAt();
				}
				break;
			}
		}

		private void StartLookingAt()
		{
			FixtureController fixture = _arrivalContext?.TargetFixture;
			NPCAvatarModel model = _model;
			global::UnityEngine.Vector3 vector = NPCActionPointApproach.GetFixtureLookTarget(_presenter, fixture, _preTalkData, model.CharacterUnitId);
			float rotateTime = MysekaiUtility.GetRotateTime(_presenter, vector);
			_presenter.DoLookAtAsync(vector, rotateTime).Forget();
			_phase = Phase.LookingAt;
		}

		private void StartPlayingTimeline()
		{
			NPCAvatarPresenter presenter = _presenter;
			_isPlayingTimeline = true;
			presenter.ChangeStateTypeOnly(NPCActionStateType.FixtureAction);
			_cts = new global::System.Threading.CancellationTokenSource();
			PlayTimelineBridgeAsync().Forget();
			_phase = Phase.PlayingTimeline;
		}

		protected override void OnExit()
		{
			NPCActionPointApproach approach = _approach;
			_isPlayingTimeline = false;
			approach.Cancel();
			global::System.Threading.CancellationTokenSource cts = _cts;
			if (cts != null)
			{
				cts.Cancel();
				_cts?.Dispose();
			}
			_cts = null;
			NPCUpperStateResult arrivalContext = _arrivalContext;
			if (arrivalContext != null)
			{
				FixtureController targetFixture = arrivalContext.TargetFixture;
				if (targetFixture == null)
				{
					_model.AIModel.ClearAITalkData();
					return;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ReleaseUsingFixture(_model.CharacterUnitId, targetFixture);
			}
			_model.AIModel.ClearAITalkData();
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid PlayTimelineBridgeAsync()
		{
			try
			{
				await NPCFixtureTimelineUtility.PlaySingleFixtureTimelineAsync(_presenter, _model, _cts.Token).SuppressCancellationThrow();
			}
			finally
			{
				_isTimelineCompleted = true;
			}
		}
	}
}
