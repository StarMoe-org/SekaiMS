using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct PlayerFixtureTimelineOccuredPayload
	{
		[global::MessagePack.KeyAttribute("fixtureAssetBundleName")]
		public string fixtureAssetBundleName;

		[global::MessagePack.KeyAttribute("fixtureUniqueId")]
		public string fixtureUniqueId;

		[global::MessagePack.KeyAttribute("userId")]
		public string userId;

		[global::MessagePack.KeyAttribute("locateData")]
		public FixturePlayerActionLocateData locateData;

		[global::MessagePack.KeyAttribute("isEnd")]
		public bool isEnd;
	}
}
