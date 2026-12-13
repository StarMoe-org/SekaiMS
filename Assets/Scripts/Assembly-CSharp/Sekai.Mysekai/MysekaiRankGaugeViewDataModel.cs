namespace Sekai.Mysekai
{
	public sealed class MysekaiRankGaugeViewDataModel
	{
		public int MysekaiRank { get; }

		public int MaxMysekaiRank { get; }

		public int TotalExp { get; }

		public int TotalExpToCurrentRank { get; }

		public int TotalExpToNextRank { get; }

		public MysekaiRankGaugeViewDataModel(MysekaiRankModel mysekaiRankModel)
		{
			int mysekaiRank = mysekaiRankModel.MysekaiRank;
			int maxMysekaiRank = mysekaiRankModel.MaxMysekaiRank;
			int totalExp = mysekaiRankModel.TotalExp;
			int totalExpToCurrentRank = mysekaiRankModel.TotalExpToCurrentRank;
			MysekaiRank = mysekaiRank;
			MaxMysekaiRank = maxMysekaiRank;
			TotalExp = totalExp;
			TotalExpToCurrentRank = totalExpToCurrentRank;
			TotalExpToNextRank = mysekaiRankModel.TotalExpToNextRank;
		}
	}
}
