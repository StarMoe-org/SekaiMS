using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NPCFixtureTimelineOccuredPayload
	{
		[global::MessagePack.KeyAttribute("0")]
		public string fixtureAssetBundleName;

		[global::MessagePack.KeyAttribute("1")]
		public string fixtureTimelineAssetName;

		[global::MessagePack.KeyAttribute("2")]
		public string fixtureUniqueId;

		[global::MessagePack.KeyAttribute("3")]
		public string[] characterUnitIds;

		[global::MessagePack.KeyAttribute("4")]
		public FixtureNpcActionLocateData[] characterAndLocatorNumbers;

		[global::MessagePack.KeyAttribute("5")]
		public bool isImmediatelyPlayTimeline;

		[global::MessagePack.KeyAttribute("6")]
		public string userId;
	}
}
