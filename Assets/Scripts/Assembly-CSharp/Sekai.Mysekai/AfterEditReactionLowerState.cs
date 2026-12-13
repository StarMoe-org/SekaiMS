using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class AfterEditReactionLowerState : NPCLowerStateBase
	{
		private enum Phase
		{
			LookingAt,
			Tweeting,
			Done
		}

		private const float WAIT_TIME = 5f;

		private Phase _phase;

		private float _phaseTimer;

		public override bool CanInterrupt => true;

		public AfterEditReactionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
			: base(presenter, model, arrivalContext)
		{
		}

		protected override void OnEnter()
		{
			_phase = Phase.Done;
			_phaseTimer = 0f;
			int[] ids = (from talk in (from talk in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAfterEditLayoutTalks()
					select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalk(talk.mysekaiCharacterTalkTweetWithoutRelatedTalkId) into talk
					where talk != null
					select talk).Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk talk) =>
				{
					NPCAvatarModel model2 = _model;
					return talk.gameCharacterUnitId == model2.CharacterUnitId;
				})
				select talk.mysekaiCharacterTalkTweetId).ToArray();
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweets(ids).ToArray().RandomPick();
			if (masterMysekaiCharacterTalkTweet != null)
			{
				_model.AIModel.SetTweetId(masterMysekaiCharacterTalkTweet.id);
				NPCAvatarModel model = _model;
				NPCAvatarPresenter presenter = _presenter;
				model.AIModel.SetAITalkDataDirectly(NPCAvatarAITalkDataFactory.CreateAfterEditTalkData(presenter, presenter.Position));
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (player != null)
				{
					float rotateTime = MysekaiUtility.GetRotateTime(_presenter, player.GetViewTransform().position);
					_presenter.DoLookAtAsync(player.GetViewTransform().position, rotateTime).Forget();
				}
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
			case Phase.Tweeting:
				UpdateTweeting();
				break;
			case Phase.Done:
				IsComplete = true;
				break;
			}
		}

		private void UpdateLookingAt()
		{
			if (!_presenter.ActionModel.IsRotating)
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

		protected override void OnExit()
		{
			NPCTweetUtility.HideTweet(_presenter, _model);
			_model.AIModel.ClearAITalkData();
		}
	}
}
