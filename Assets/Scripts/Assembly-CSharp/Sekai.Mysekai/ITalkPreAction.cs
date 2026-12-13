namespace Sekai.Mysekai
{
	public interface ITalkPreAction
	{
		int Id { get; }

		int MysekaiCharacterTalkTweetId { get; }

		int MysekaiCharacterTalkFixtureTimelineGroupId { get; }

		bool IsWaitWithCommunication { get; }
	}
}
