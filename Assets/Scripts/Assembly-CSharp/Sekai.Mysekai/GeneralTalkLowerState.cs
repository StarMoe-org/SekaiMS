using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class GeneralTalkLowerState : NPCLowerStateBase
	{
		private enum Phase
		{
			WaitingNoTalk,
			LookingAt,
			Tweeting,
			Done
		}

		private const float TWEET_WAIT_TIME = 5f;

		private const float NO_TALK_WAIT_TIME = 2f;

		private Phase _phase;

		private float _phaseTimer;

		private readonly global::Sekai.ApiData.MasterMysekaiCharacterTalk _preLotteriedTalk;

		public override bool CanInterrupt => true;

		public GeneralTalkLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, global::Sekai.ApiData.MasterMysekaiCharacterTalk preLotteriedTalk = null)
			: base(presenter, model, arrivalContext)
		{
			_preLotteriedTalk = preLotteriedTalk;
		}

		protected override void OnEnter()
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalk preLotteriedTalk = _preLotteriedTalk;
			_phase = Phase.Done;
			_phaseTimer = 0f;
			if (preLotteriedTalk == null)
			{
				int id = MysekaiTalkUtility.LotteryGeneralTalkId(_presenter);
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(id);
				if (masterMysekaiCharacterTalk == null)
				{
					_phase = Phase.WaitingNoTalk;
					return;
				}
				if (_preLotteriedTalk == null)
				{
					_model.AIModel.SetTweetId(0);
					_model.AIModel.SetTweetId(masterMysekaiCharacterTalk);
					NPCAvatarAITalkData nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateGeneralTalkData(_model.AIModel, masterMysekaiCharacterTalk, _presenter);
					if (nPCAvatarAITalkData != null)
					{
						_model.AIModel.SetAITalkDataDirectly(nPCAvatarAITalkData);
					}
				}
			}
			NPCUpperStateResult arrivalContext = _arrivalContext;
			if (arrivalContext != null)
			{
				NPCAvatarPresenter targetNPC = arrivalContext.TargetNPC;
				if (targetNPC == null)
				{
					StartTweeting();
					return;
				}
				float rotateTime = MysekaiUtility.GetRotateTime(_presenter, targetNPC.Position);
				NPCAvatarPresenter targetNPC2 = _arrivalContext.TargetNPC;
				_presenter.DoLookAtAsync(targetNPC2.Position, rotateTime).Forget();
				_phase = Phase.LookingAt;
			}
			else
			{
				StartTweeting();
			}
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
				return;
			case Phase.Tweeting:
				UpdateTweeting();
				return;
			case Phase.LookingAt:
				UpdateLookingAt();
				return;
			}
			float phaseTimer = _phaseTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_phaseTimer = phaseTimer + deltaTime;
			if (!(phaseTimer + deltaTime < 2f))
			{
				_phase = Phase.Done;
			}
		}

		protected override void OnExit()
		{
			NPCTweetUtility.HideTweet(_presenter, _model);
			_model.AIModel.ClearAITalkData();
		}

		private void UpdateWaitingNoTalk()
		{
			float phaseTimer = _phaseTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_phaseTimer = phaseTimer + deltaTime;
			if (!(phaseTimer + deltaTime < 2f))
			{
				_phase = Phase.Done;
			}
		}

		private void UpdateLookingAt()
		{
			if (!_presenter.ActionModel.IsRotating)
			{
				StartTweeting();
			}
		}

		private void StartTweeting()
		{
			Phase phase;
			if (_model.AIModel.TweetId != 0)
			{
				_presenter.ChangeStateTypeOnly(NPCActionStateType.Tweet);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = NPCTweetUtility.ShowTweet(_presenter, _model);
				if (masterMysekaiCharacterTalkTweet != null)
				{
					NPCTweetUtility.PlayTweetAnimation(_presenter, masterMysekaiCharacterTalkTweet);
				}
				_phaseTimer = 0f;
				phase = Phase.Tweeting;
			}
			else
			{
				phase = Phase.Done;
			}
			_phase = phase;
		}

		private void UpdateTweeting()
		{
			float phaseTimer = _phaseTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_phaseTimer = phaseTimer + deltaTime;
			if (!(phaseTimer + deltaTime < 5f))
			{
				NPCTweetUtility.HideTweet(_presenter, _model);
				_phase = Phase.Done;
			}
		}
	}
}
