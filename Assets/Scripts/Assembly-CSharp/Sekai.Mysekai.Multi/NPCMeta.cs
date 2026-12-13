using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NPCMeta
	{
		[global::MessagePack.KeyAttribute("CharacterUnitID")]
		public int characterUnitId;

		[global::MessagePack.KeyAttribute("CategoryID")]
		public int categoryId;

		[global::MessagePack.KeyAttribute("VisitCount")]
		public int visitCount;
	}
}
