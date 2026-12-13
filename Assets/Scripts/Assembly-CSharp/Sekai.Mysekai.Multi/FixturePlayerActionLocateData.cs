using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct FixturePlayerActionLocateData
	{
		[global::MessagePack.KeyAttribute("0")]
		public int index;

		[global::MessagePack.KeyAttribute("2")]
		public int slotId;

		[global::MessagePack.KeyAttribute("3")]
		public string assetName;
	}
}
