using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class GreetingLowerState : NPCLowerStateBase
	{
		private enum Phase
		{
			Greeting,
			Done
		}

		private const float GREETING_DURATION = 5f;

		private const float TWEET_DURATION = 3f;

		private const float IK_TIME = 3f;

		private const float GREETING_DISTANCE = 5f;

		private Phase _phase;

		private float _phaseTimer;

		private bool _isShowTweet;

		public override bool CanInterrupt => true;

		public GreetingLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
			: base(presenter, model, arrivalContext)
		{
		}

		protected override void OnEnter()
		{
			NPCAvatarPresenter presenter = _presenter;
			_phase = Phase.Done;
			_phaseTimer = 0f;
			_isShowTweet = false;
			presenter.Stop();
			_presenter.ChangeStateTypeOnly(NPCActionStateType.Greeting);
			int num = SelectGreetingTweetId();
			if (num == 0)
			{
				return;
			}
			_model.AIModel.SetTweetId(num);
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweet(num);
			if (masterMysekaiCharacterTalkTweet != null)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (player != null)
				{
					_presenter.SetIKTarget(player.GetViewTransform());
					_presenter.DoLookAtAsync(player.GetViewTransform().position, 1f).Forget();
				}
				SetExpressions(masterMysekaiCharacterTalkTweet);
				EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
				NPCAvatarModel model = _model;
				instance.Publish(MysekaiEventType.TweetUI, new TweetHUDEvent(targetTransform: _presenter.GetViewTransform(), type: MysekaiEventType.TweetUI, characterUnitId: model.CharacterUnitId, content: masterMysekaiCharacterTalkTweet.text, state: true, siteType: _model.CurrentSiteType));
				NPCAvatarPresenter presenter2 = _presenter;
				_isShowTweet = true;
				presenter2.ChangeAnimation(masterMysekaiCharacterTalkTweet.motionName, hasExitTime: true).Forget();
				if (!string.IsNullOrEmpty(masterMysekaiCharacterTalkTweet.emoticonName))
				{
					_presenter.ShowEmoticonAsync(masterMysekaiCharacterTalkTweet.emoticonName).Forget();
				}
				_model.AIModel.SetTweetType(NPCAvatarTweetStateType.InProgress);
				_phase = Phase.Greeting;
			}
			else
			{
				global::CP.LogUtility.LogError(global::CP.LogReportType.Error, $"つぶやきが取得できません。MasterMysekaiCharacterTalkTweetId:{num}");
			}
		}

		protected override void OnUpdate()
		{
			Phase phase = _phase;
			switch (phase)
			{
			case Phase.Greeting:
				UpdateGreeting();
				break;
			case Phase.Done:
				IsComplete = (phase & (Phase)0xFF) != 0;
				break;
			}
		}

		protected override void OnExit()
		{
			if (_isShowTweet)
			{
				EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
				NPCAvatarModel model = _model;
				instance.Publish(MysekaiEventType.TweetUI, new TweetHUDEvent(MysekaiEventType.TweetUI, model.CharacterUnitId, "", state: false, null, model.CurrentSiteType));
				_isShowTweet = false;
			}
			_presenter.ResetFacial();
			_presenter.HideEmoticonAsync().Forget();
			_presenter.SetIKTarget(null);
			_model.AIModel.SetTweetType(NPCAvatarTweetStateType.Done);
			_model.AIModel.SetGreeting(isGreeting: false);
			_model.SetCompleteFirstTalk();
		}

		private void UpdateGreeting()
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			NPCAvatarPresenter presenter;
			global::UnityEngine.Transform iKTarget;
			if (player != null)
			{
				if (!(_phaseTimer < 3f))
				{
					presenter = _presenter;
					iKTarget = null;
				}
				else
				{
					presenter = _presenter;
					iKTarget = player.GetViewTransform();
				}
			}
			else
			{
				presenter = _presenter;
				iKTarget = null;
			}
			presenter.SetIKTarget(iKTarget);
			if (_phaseTimer > 3f && _isShowTweet)
			{
				EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
				NPCAvatarModel model = _model;
				instance.Publish(MysekaiEventType.TweetUI, new TweetHUDEvent(MysekaiEventType.TweetUI, model.CharacterUnitId, "", state: false, null, model.CurrentSiteType));
				_isShowTweet = false;
			}
			if (player != null)
			{
				global::UnityEngine.Vector3 position = _presenter.Position;
				global::UnityEngine.Vector3 position2 = player.PlayerAvatarView.Transform.position;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 5f)
				{
					_phase = Phase.Done;
					return;
				}
			}
			float phaseTimer = _phaseTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_phaseTimer = phaseTimer + deltaTime;
			if (phaseTimer + deltaTime >= 5f)
			{
				_phase = Phase.Done;
			}
		}

		private int SelectGreetingTweetId()
		{
			int visitCount = _model.VisitCount;
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting> allMysekaiGreeting = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMysekaiGreeting();
			if (allMysekaiGreeting == null)
			{
				return 0;
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting masterMysekaiCharacterTalkTweetGreeting = allMysekaiGreeting.Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting g) => IsMatchCharacter(g)).Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting g) =>
			{
				return this.IsMatchCondition(g, visitCount);
			}).RandomPick();
			if (masterMysekaiCharacterTalkTweetGreeting == null)
			{
				return 0;
			}
			int mysekaiCharacterTalkTweetWithoutRelatedTalkId = masterMysekaiCharacterTalkTweetGreeting.mysekaiCharacterTalkTweetWithoutRelatedTalkId;
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalk(mysekaiCharacterTalkTweetWithoutRelatedTalkId)?.mysekaiCharacterTalkTweetId ?? 0;
		}

		private bool IsMatchCharacter(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting greeting)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk masterMysekaiCharacterTalkTweetWithoutRelatedTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalk(greeting.mysekaiCharacterTalkTweetWithoutRelatedTalkId);
			if (masterMysekaiCharacterTalkTweetWithoutRelatedTalk == null)
			{
				return false;
			}
			NPCAvatarModel model = _model;
			return masterMysekaiCharacterTalkTweetWithoutRelatedTalk.gameCharacterUnitId == model.CharacterUnitId;
		}

		private bool IsMatchCondition(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting greeting, int visitCount)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition masterMysekaiGreetingConditon = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiGreetingConditon(greeting.mysekaiCharacterTalkTweetGreetingConditionId);
			if (masterMysekaiGreetingConditon == null)
			{
				return false;
			}
			string mysekaiCharacterTalkTweetGreetingConditionType = masterMysekaiGreetingConditon.mysekaiCharacterTalkTweetGreetingConditionType;
			if (mysekaiCharacterTalkTweetGreetingConditionType == "mysekai_character_visit_count")
			{
				int mysekaiCharacterTalkTweetGreetingConditionValue = masterMysekaiGreetingConditon.mysekaiCharacterTalkTweetGreetingConditionValue1;
				int mysekaiCharacterTalkTweetGreetingConditionValue2 = masterMysekaiGreetingConditon.mysekaiCharacterTalkTweetGreetingConditionValue2;
				if (mysekaiCharacterTalkTweetGreetingConditionValue2 == 0)
				{
					return mysekaiCharacterTalkTweetGreetingConditionValue <= visitCount;
				}
				return mysekaiCharacterTalkTweetGreetingConditionValue2 > visitCount && mysekaiCharacterTalkTweetGreetingConditionValue <= visitCount;
			}
			if (mysekaiCharacterTalkTweetGreetingConditionType == "mysekai_phenomena_time_period")
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId == masterMysekaiGreetingConditon.mysekaiCharacterTalkTweetGreetingConditionValue1;
			}
			return false;
		}

		private void SetExpressions(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterTweet)
		{
			if (!string.IsNullOrEmpty(masterTweet.expressionEyeName))
			{
				_presenter.ChangeEyePattern(masterTweet.expressionEyeName);
			}
			if (!string.IsNullOrEmpty(masterTweet.expressionMouthName))
			{
				_presenter.ChangeLipSyncPattern(masterTweet.expressionMouthName);
			}
		}
	}
}
