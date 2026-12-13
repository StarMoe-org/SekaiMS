using Sekai.Mysekai;

namespace Sekai
{
	public sealed class ScreenLayerMysekaiInfoBootData : ScreenLayer.BootArgBase
	{
		public global::Sekai.Mysekai.MysekaiInfoRankPageViewDataModel RankPageViewDataModel { get; }

		public ScreenLayerMysekaiInfoBootData(global::Sekai.Mysekai.MysekaiInfoRankPageViewDataModel rankPageViewDataModel)
		{
			RankPageViewDataModel = rankPageViewDataModel;
		}
	}
}
