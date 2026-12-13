using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NPCFixtureTimelineCancelPayload
	{
		[global::MessagePack.KeyAttribute("userId")]
		public string userId;

		[global::MessagePack.KeyAttribute("TargetCharacterUnitId")]
		public int TargetCharacterUnitId;
	}
}
