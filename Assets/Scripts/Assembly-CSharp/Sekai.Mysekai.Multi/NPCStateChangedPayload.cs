using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NPCStateChangedPayload
	{
		[global::MessagePack.KeyAttribute("0")]
		public int CharacterId;

		[global::MessagePack.KeyAttribute("1")]
		public int CharacterStateType;
	}
}
