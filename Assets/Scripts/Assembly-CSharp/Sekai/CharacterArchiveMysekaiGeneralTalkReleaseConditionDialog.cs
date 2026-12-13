using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Mysekai;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class CharacterArchiveMysekaiGeneralTalkReleaseConditionDialog : SubWindowDialog
	{
		public sealed class ViewData
		{
			[global::JetBrains.Annotations.CanBeNullAttribute]
			public readonly string TweetText;

			public readonly string ReleaseConditionText;

			public ViewData([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk)
			{
				TweetText = string.Format(arg0: masterMysekaiCharacterTalk.GetMasterMysekaiCharacterTalkTweet()?.text, format: WordingManager.Get("WORD_MYSEKAI_TALK_RELEASE_CONDITION_TWEET_FORMAT"));
				ReleaseConditionText = new global::Sekai.Mysekai.MysekaiTalkReleaseConditionBuilder().CreateReleaseConditionText(masterMysekaiCharacterTalk, 0);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _tweetText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _releaseConditionText;

		public void Setup(ViewData viewData)
		{
			_tweetText.SetText(viewData.TweetText);
			_releaseConditionText.SetText(viewData.ReleaseConditionText);
		}
	}
}
