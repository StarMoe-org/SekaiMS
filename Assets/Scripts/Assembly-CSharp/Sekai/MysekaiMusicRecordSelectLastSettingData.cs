using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiMusicRecordSelectLastSettingData
	{
		[global::MessagePack.KeyAttribute("CategoryTabType")]
		public CategoryTabType CategoryTabType { get; set; }

		[global::MessagePack.KeyAttribute("MusicSelectViewMode")]
		public MusicListViewMode MusicSelectViewMode { get; set; }

		public MysekaiMusicRecordSelectLastSettingData()
		{
			CategoryTabType = CategoryTabType.ALL;
			MusicSelectViewMode = MusicListViewMode.List;
		}
	}
}
