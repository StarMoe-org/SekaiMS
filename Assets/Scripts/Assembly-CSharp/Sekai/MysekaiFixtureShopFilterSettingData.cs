using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiFixtureShopFilterSettingData
	{
		[global::MessagePack.KeyAttribute("PossessionStateFilter")]
		public PossessionState PossessionStateFilter { get; set; }

		[global::MessagePack.KeyAttribute("CheckedCharacterIds")]
		public int[] UnCheckedCharacterIds { get; set; }

		[global::MessagePack.KeyAttribute("SortOrderByAsc")]
		public bool SortOrderByAsc { get; set; }
	}
}
