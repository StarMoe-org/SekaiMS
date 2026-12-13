using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SingleFixtureActionLowerState : NPCLowerStateBase
	{
		private enum Phase
		{
			LookingAt,
			Tweeting,
			WaitingTalkEnd,
			ApproachingActionPoint,
			PlayingTimeline,
			Done
		}

		private readonly global::Sekai.ApiData.MasterMysekaiCharacterTalk _masterTalk;

		private readonly NPCAvatarAITalkData _preTalkData;

		private Phase _phase;

		private float _phaseTimer;

		private NPCAvatarAITalkData _talkData;

		private readonly NPCActionPointApproach _approach;

		private bool _isTimelineCompleted;

		private global::System.Threading.CancellationTokenSource _cts;

		private bool _isPlayingTimeline;

		public override bool BlocksPhotoShotCapture => true;

		public override bool CanBeRecruited => false;

		public override bool CanInterrupt => !_isPlayingTimeline;

		public SingleFixtureActionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk = null, NPCAvatarAITalkData talkData = null)
			: base(presenter, model, arrivalContext)
		{
			_masterTalk = masterTalk;
			_preTalkData = talkData;
			_approach = new NPCActionPointApproach(presenter);
		}

		protected override void OnEnter()
		{
			_talkData = null;
			_phase = Phase.Done;
			_phaseTimer = 0f;
			_isPlayingTimeline = false;
			_isTimelineCompleted = false;
			NPCUpperStateResult arrivalContext = _arrivalContext;
			_presenter.TargetFixture = arrivalContext?.TargetFixture;
			NPCUpperStateResult arrivalContext2 = _arrivalContext;
			_presenter.LastActionFixture = arrivalContext2?.TargetFixture;
			NPCUpperStateResult arrivalContext3 = _arrivalContext;
			if (arrivalContext3 == null)
			{
				return;
			}
			FixtureController targetFixture = arrivalContext3.TargetFixture;
			if (targetFixture != null && _masterTalk != null)
			{
				_talkData = _preTalkData;
				NPCAvatarAITalkData talkData = _talkData;
				if (talkData == null || talkData.TargetFixture != targetFixture)
				{
					NPCAvatarModel model = _model;
					_talkData = NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(model.AIModel, _masterTalk.id, _presenter, targetFixture);
				}
				if (_talkData != null)
				{
					_model.AIModel.SetTweetId(_masterTalk);
					_model.AIModel.SetAITalkDataDirectly(_talkData);
					NPCAvatarModel model2 = _model;
					global::UnityEngine.Vector3 vector = NPCActionPointApproach.GetFixtureLookTarget(_presenter, targetFixture, _talkData, model2.CharacterUnitId);
					float rotateTime = MysekaiUtility.GetRotateTime(_presenter, vector);
					_presenter.DoLookAtAsync(vector, rotateTime).Forget();
					_phase = Phase.LookingAt;
				}
			}
		}

		protected override void OnUpdate()
		{
			Phase phase = _phase;
			if ((uint)phase > 5u)
			{
				return;
			}
			switch (phase)
			{
			case Phase.Done:
				IsComplete = true;
				break;
			case Phase.PlayingTimeline:
				UpdatePlayingTimeline();
				break;
			case Phase.ApproachingActionPoint:
				if (_approach.Update())
				{
					StartPlayingTimeline();
				}
				break;
			case Phase.WaitingTalkEnd:
				UpdateWaitingTalkEnd();
				break;
			case Phase.Tweeting:
				UpdateTweeting();
				break;
			default:
				UpdateLookingAt();
				break;
			}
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
			NPCTweetUtility.HideTweet(_presenter, _model);
			NPCUpperStateResult arrivalContext = _arrivalContext;
			if (arrivalContext != null)
			{
				FixtureController targetFixture = arrivalContext.TargetFixture;
				if (targetFixture != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ReleaseUsingFixture(_model.CharacterUnitId, targetFixture);
				}
			}
			NPCAvatarAIModel aIModel = _model.AIModel;
			aIModel.SetTweetId(0);
			aIModel.ClearAITalkData();
			_presenter.TargetFixture = null;
		}

		private void UpdateLookingAt()
		{
			if (_presenter.ActionModel.IsRotating)
			{
				return;
			}
			if (_model.AIModel.TweetId != 0)
			{
				_presenter.ChangeStateTypeOnly(NPCActionStateType.Tweet);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = NPCTweetUtility.ShowTweet(_presenter, _model);
				if (masterMysekaiCharacterTalkTweet != null)
				{
					NPCTweetUtility.PlayTweetAnimation(_presenter, masterMysekaiCharacterTalkTweet);
				}
				_phase = Phase.Tweeting;
				_phaseTimer = 0f;
			}
			else
			{
				ProceedAfterTweet();
			}
		}

		private void UpdateTweeting()
		{
			float phaseTimer = _phaseTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_phaseTimer = phaseTimer + deltaTime;
			if (!(phaseTimer + deltaTime < 5f))
			{
				NPCTweetUtility.HideTweet(_presenter, _model);
				_phase = Phase.WaitingTalkEnd;
			}
		}

		private void UpdateWaitingTalkEnd()
		{
			if (!_model.AIModel.IsTalking)
			{
				ProceedAfterTweet();
			}
		}

		private void ProceedAfterTweet()
		{
			Phase phase;
			if (_talkData.HasFixutureTimeline)
			{
				NPCUpperStateResult arrivalContext = _arrivalContext;
				_isPlayingTimeline = true;
				FixtureController fixture = arrivalContext?.TargetFixture;
				NPCAvatarModel model = _model;
				_approach.Start(fixture, _preTalkData, model.CharacterUnitId);
				phase = Phase.ApproachingActionPoint;
			}
			else
			{
				phase = Phase.Done;
			}
			_phase = phase;
		}

		private void StartPlayingTimeline()
		{
			NPCUpperStateResult arrivalContext = _arrivalContext;
			NPCAvatarPresenter presenter = _presenter;
			FixtureController targetFixture = arrivalContext.TargetFixture;
			presenter.ChangeStateTypeOnly(NPCActionStateType.FixtureAction);
			targetFixture.SetNPCOnlyTalkUsingFlag(isUsing: true, _model.CharacterUnitId, NPCAvatarAITalkType.SingleCharacterFixture);
			_cts = new global::System.Threading.CancellationTokenSource();
			PlayTimelineBridgeAsync().Forget();
			_phase = Phase.PlayingTimeline;
		}

		private void UpdatePlayingTimeline()
		{
			if (_isTimelineCompleted)
			{
				_model.AIModel.ClearAITalkData();
				_isPlayingTimeline = false;
				_phase = Phase.Done;
			}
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
