namespace Sekai.Mysekai
{
	public interface INPCAvatarAIModel
	{
		int CharacterUnitId { get; }

		global::Sekai.MysekaiSiteType CurrentSiteType { get; }

		int DefaultTutorialTalkId { get; }

		void SetTweetId(int tweetId);
	}
}
