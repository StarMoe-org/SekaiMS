using System;
using CP;

namespace Sekai.Mysekai
{
	public sealed class MysekaiInfoRankPageViewDataModel
	{
		public readonly int FixtureHomePutLimitPutCost;

		public readonly int FixtureMyRoomPutLimitPutCost;

		public int MysekaiRank { get; }

		public MysekaiRankGaugeViewDataModel RankGaugeViewDataModel { get; private set; }

		public global::System.Action OnSelectedPhoto { get; }

		public MysekaiInfoRankPageViewDataModel(MysekaiRankGaugeViewDataModel rankGaugeViewDataModel, global::System.Action onSelectedPhoto)
		{
			MysekaiRank = rankGaugeViewDataModel.MysekaiRank;
			RankGaugeViewDataModel = rankGaugeViewDataModel;
			FixtureHomePutLimitPutCost = GetFixturePutLimitCost(global::Sekai.MysekaiSiteCategory.housing_home);
			int fixturePutLimitCost = GetFixturePutLimitCost(global::Sekai.MysekaiSiteCategory.housing_room);
			OnSelectedPhoto = onSelectedPhoto;
			FixtureMyRoomPutLimitPutCost = fixturePutLimitCost;
		}

		private int GetFixturePutLimitCost(global::Sekai.MysekaiSiteCategory targetSite)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixturePutLimitLevelFromMysekaiRankRelease(MysekaiRank, targetSite)?.putCostLimit ?? 0;
		}
	}
}
