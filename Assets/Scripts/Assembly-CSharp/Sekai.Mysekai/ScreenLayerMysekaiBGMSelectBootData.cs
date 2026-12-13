namespace Sekai.Mysekai
{
	public sealed class ScreenLayerMysekaiBGMSelectBootData : global::Sekai.ScreenLayer.BootArgBase
	{
		public int MysekaiSiteId { get; }

		public int MusicPlayFixtureId { get; }

		public int MusicPlayFixtureColorId { get; }

		public ScreenLayerMysekaiBGMSelectBootData(int mysekaiSiteId, int musicPlayFixtureId, int musicPlayFixtureColorId)
		{
			MysekaiSiteId = mysekaiSiteId;
			MusicPlayFixtureId = musicPlayFixtureId;
			MusicPlayFixtureColorId = musicPlayFixtureColorId;
		}
	}
}
