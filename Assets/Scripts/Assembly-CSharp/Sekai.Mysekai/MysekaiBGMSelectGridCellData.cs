namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectGridCellData : MysekaiBGMSelectListCellDataBase
	{
		public bool ShouldShowJacketTitle { get; }

		public MysekaiBGMSelectGridCellData(MysekaiBGMSelectListCellCommonData commonData)
			: base(commonData)
		{
			ShouldShowJacketTitle = commonData.MusicTrackType == global::Sekai.MysekaiMusicTrackType.music_sound_track;
		}
	}
}
