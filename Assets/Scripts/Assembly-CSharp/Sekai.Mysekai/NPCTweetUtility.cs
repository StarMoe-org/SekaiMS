using System.Diagnostics;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class NPCTweetUtility
	{
		private const int COMMON_TALK_TWEET_EXPRESSION_TARGET_UNIT_ID = 18;

		public static void InitLog()
		{
		}

		[global::System.Diagnostics.ConditionalAttribute("BUILD_PROMOTION3")]
		[global::System.Diagnostics.ConditionalAttribute("BUILD_PROMOTION2")]
		[global::System.Diagnostics.ConditionalAttribute("BUILD_PROMOTION1")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		[global::System.Diagnostics.ConditionalAttribute("BUILD_DEBUG")]
		[global::System.Diagnostics.ConditionalAttribute("BUILD_DEVELOP")]
		public static void Log(string message)
		{
		}

		public static void FlushLog()
		{
		}

		public static global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet ShowTweet(NPCAvatarPresenter presenter, NPCAvatarModel model)
		{
			model.AIModel.SetTweetType(NPCAvatarTweetStateType.InProgress);
			presenter.Stop();
			int tweetId = model.AIModel.TweetId;
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet;
			if (tweetId != 0)
			{
				masterMysekaiCharacterTalkTweet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweet(tweetId);
				if (masterMysekaiCharacterTalkTweet == null)
				{
					masterMysekaiCharacterTalkTweet = null;
				}
				else
				{
					if (CanApplyTweetExpression(presenter, masterMysekaiCharacterTalkTweet.expressionEyeName))
					{
						presenter.ChangeEyePattern(masterMysekaiCharacterTalkTweet.expressionEyeName);
					}
					if (CanApplyTweetExpression(presenter, masterMysekaiCharacterTalkTweet.expressionMouthName))
					{
						presenter.ChangeLipSyncPattern(masterMysekaiCharacterTalkTweet.expressionMouthName);
					}
					global::UnityEngine.Transform viewTransform = presenter.GetViewTransform();
					if (viewTransform is not null)
					{
						global::UnityEngine.Vector3 position = viewTransform.position;
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TweetUI, new TweetHUDEvent(MysekaiEventType.TweetUI, model.CharacterUnitId, masterMysekaiCharacterTalkTweet.text, state: true, presenter.GetViewTransform(), model.CurrentSiteType));
				}
			}
			else
			{
				masterMysekaiCharacterTalkTweet = null;
			}
			return masterMysekaiCharacterTalkTweet;
		}

		public static void HideTweet(NPCAvatarPresenter presenter, NPCAvatarModel model)
		{
			if (!presenter.IsDisposed())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TweetUI, new TweetHUDEvent(MysekaiEventType.TweetUI, model.CharacterUnitId, "", state: false, null, model.CurrentSiteType));
				presenter.HideEmoticonAsync().Forget();
				model.AIModel.SetTweetType(NPCAvatarTweetStateType.Done);
			}
		}

		private static bool CanApplyTweetExpression(NPCAvatarPresenter presenter, string patternName)
		{
			if (string.IsNullOrEmpty(patternName))
			{
				return false;
			}
			return !presenter.IsTweetExpressionLocked;
		}

		public static void PlayTweetAnimation(NPCAvatarPresenter presenter, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet master)
		{
			presenter.ChangeAnimation(master.motionName, hasExitTime: true).Forget();
			if (!string.IsNullOrEmpty(master.emoticonName))
			{
				presenter.ShowEmoticonAsync(master.emoticonName).Forget();
			}
		}

		public static int ApplyCommonSomeCharacterTweetExpression(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterTweet)
		{
			if (masterTalk == null)
			{
				return 0;
			}
			if (masterTweet == null)
			{
				return 0;
			}
			if (!string.IsNullOrEmpty(masterTweet.expressionEyeName))
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk mysekaiTalkSomeCharacterTimelineByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTalkSomeCharacterTimelineByTalkId(masterTalk.id);
				if (mysekaiTalkSomeCharacterTimelineByTalkId == null)
				{
					return 0;
				}
				if (mysekaiTalkSomeCharacterTimelineByTalkId.mainGameCharacterUnitId != 18)
				{
					return 0;
				}
				NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(mysekaiTalkSomeCharacterTimelineByTalkId.mainGameCharacterUnitId);
				if (nPCAvatarPresenter == null)
				{
					return 0;
				}
				if (NPCHFSMController.EnableFileLog)
				{
					NPCAvatarEyeData nPCAvatarEyeData = NPCAvatarEyeDataStore.FindBy(masterTweet.expressionEyeName);
					NPCAvatarEyeData nPCAvatarEyeData2 = NPCAvatarEyeDataStore.FindBy(NPCAvatarDefaultFacialDataStore.FindBy(nPCAvatarPresenter.CharacterUnitId).EyePatternName);
				}
				nPCAvatarPresenter.ChangeEyePattern(masterTweet.expressionEyeName);
				nPCAvatarPresenter.ChangeLipSyncPattern((!string.IsNullOrEmpty(masterTweet.expressionMouthName)) ? masterTweet.expressionMouthName : NPCAvatarDefaultFacialDataStore.FindBy(nPCAvatarPresenter.CharacterUnitId).MouthPatternName);
				nPCAvatarPresenter.SetTweetExpressionLocked(isLocked: true);
				return nPCAvatarPresenter.CharacterUnitId;
			}
			return 0;
		}

		public static void ResetTweetExpression(int characterUnitId)
		{
			if (characterUnitId != 0)
			{
				NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId);
				if (nPCAvatarPresenter != null && nPCAvatarPresenter.IsTweetExpressionLocked)
				{
					nPCAvatarPresenter.ResetFacial();
				}
			}
		}
	}
}
