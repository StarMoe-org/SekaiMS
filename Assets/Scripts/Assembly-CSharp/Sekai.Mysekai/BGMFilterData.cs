using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class BGMFilterData
	{
		[global::MessagePack.KeyAttribute("UnCheckedCharacterIds")]
		public int[] UnCheckedCharacterIds { get; set; }

		[global::MessagePack.KeyAttribute("MusicSelectMusicFilterType")]
		public global::Sekai.MusicSelectMusicFilterType MusicSelectMusicFilterType { get; set; }

		[global::MessagePack.KeyAttribute("VirtualSingerOutSide")]
		public bool VirtualSingerOutSide { get; set; } = true;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsFiltered
		{
			get
			{
				int[] array = UnCheckedCharacterIds;
				if (array == null || array.Length <= 0)
				{
					if (MusicSelectMusicFilterType != global::Sekai.MusicSelectMusicFilterType.None)
					{
						return true;
					}
					return !VirtualSingerOutSide;
				}
				return true;
			}
		}

		public static BGMFilterData LoadFromStorage()
		{
			return global::Sekai.ApplicationLocalSettings.LoadFromStorage().MysekaiBGMFilterData;
		}

		public static void SaveToStorage(BGMFilterData filteredData)
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.MysekaiBGMFilterData = filteredData;
			global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}
	}
}
