using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct PlayerFixtureGimmickOccuredPayload
	{
		[global::MessagePack.KeyAttribute("fixtureUniqueId")]
		public string fixtureUniqueId;

		[global::MessagePack.KeyAttribute("userId")]
		public string userId;

		[global::MessagePack.KeyAttribute("triggerName")]
		public string triggerName;
	}
}
