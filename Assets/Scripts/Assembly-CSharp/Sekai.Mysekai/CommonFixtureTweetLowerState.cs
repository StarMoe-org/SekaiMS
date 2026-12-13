using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CommonFixtureTweetLowerState : NPCLowerStateBase
	{
		private enum Phase
		{
			LookingAt,
			Tweeting,
			WaitingTalkEnd,
			PostTweetWaiting,
			Done
		}

		private const float TWEET_WAIT_TIME = 5f;

		private Phase _phase;

		private float _phaseTimer;

		private readonly global::Sekai.ApiData.MasterMysekaiCharacterTalk _preLotteriedTalk;

		public override bool BlocksPhotoShotCapture => true;

		public override bool CanBeRecruited => false;

		public override bool CanInterrupt => true;

		public CommonFixtureTweetLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, global::Sekai.ApiData.MasterMysekaiCharacterTalk preLotteriedTalk = null)
			: base(presenter, model, arrivalContext)
		{
			_preLotteriedTalk = preLotteriedTalk;
		}

		protected override void OnEnter()
		{
			NPCUpperStateResult arrivalContext = _arrivalContext;
			_phase = Phase.Done;
			_phaseTimer = 0f;
			if (arrivalContext == null)
			{
				return;
			}
			FixtureController targetFixture = arrivalContext.TargetFixture;
			if (targetFixture == null)
			{
				return;
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalk preLotteriedTalk = _preLotteriedTalk;
			NPCAvatarAITalkData nPCAvatarAITalkData = ((preLotteriedTalk == null) ? CreateLotteriedCommonFixtureTalkData() : NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(_model.AIModel, preLotteriedTalk.id, _presenter, targetFixture));
			if (nPCAvatarAITalkData != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalk preLotteriedTalk2 = _preLotteriedTalk;
				if (preLotteriedTalk2 != null)
				{
					_model.AIModel.SetTweetId(preLotteriedTalk2);
				}
				_model.AIModel.SetAITalkDataDirectly(nPCAvatarAITalkData);
				float rotateTime = MysekaiUtility.GetRotateTime(_presenter, targetFixture.GlobalPosition);
				_presenter.DoLookAtAsync(targetFixture.GlobalPosition, rotateTime).Forget();
				_phase = Phase.LookingAt;
			}
		}

		private NPCAvatarAITalkData CreateLotteriedCommonFixtureTalkData()
		{
			(bool, NPCAvatarAITalkData) tuple = NPCAvatarAITalkDataFactory.CreateCommonFixtureActionAITalkData(_model.AIModel, _presenter);
			if (!tuple.Item1)
			{
				return null;
			}
			return tuple.Item2;
		}

		protected override void OnUpdate()
		{
			Phase phase = _phase;
			if ((uint)phase > 4u)
			{
				return;
			}
			switch (phase)
			{
			case Phase.Done:
				IsComplete = true;
				break;
			case Phase.PostTweetWaiting:
			{
				float phaseTimer = _phaseTimer;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				_phaseTimer = phaseTimer + deltaTime;
				if (!(phaseTimer + deltaTime < 5f))
				{
					_phase = Phase.Done;
				}
				break;
			}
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
			NPCTweetUtility.HideTweet(_presenter, _model);
			_model.AIModel.ClearAITalkData();
		}

		private void UpdateLookingAt()
		{
			if (_presenter.ActionModel.IsRotating)
			{
				return;
			}
			Phase phase;
			if (_model.AIModel.TweetId != 0)
			{
				_presenter.ChangeStateTypeOnly(NPCActionStateType.Tweet);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = NPCTweetUtility.ShowTweet(_presenter, _model);
				if (masterMysekaiCharacterTalkTweet != null)
				{
					NPCTweetUtility.PlayTweetAnimation(_presenter, masterMysekaiCharacterTalkTweet);
				}
				phase = Phase.Tweeting;
			}
			else
			{
				phase = Phase.PostTweetWaiting;
			}
			_phase = phase;
			_phaseTimer = 0f;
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
				_phase = Phase.PostTweetWaiting;
				_phaseTimer = 0f;
			}
		}

		private void UpdatePostTweetWaiting()
		{
			float phaseTimer = _phaseTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_phaseTimer = phaseTimer + deltaTime;
			if (!(phaseTimer + deltaTime < 5f))
			{
				_phase = Phase.Done;
			}
		}
	}
}
