using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct FixtureNpcActionLocateData
	{
		[global::MessagePack.KeyAttribute("0")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("1")]
		public int index;

		[global::MessagePack.KeyAttribute("2")]
		public int slotId;
	}
}
