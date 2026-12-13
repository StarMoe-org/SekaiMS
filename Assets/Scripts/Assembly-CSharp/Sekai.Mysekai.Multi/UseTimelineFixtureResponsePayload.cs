using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct UseTimelineFixtureResponsePayload
	{
		[global::MessagePack.KeyAttribute("userId")]
		public string userId;

		[global::MessagePack.KeyAttribute("fixtureUid")]
		public string fixtureUid;

		[global::MessagePack.KeyAttribute("slotId")]
		public int slotId;
	}
}
