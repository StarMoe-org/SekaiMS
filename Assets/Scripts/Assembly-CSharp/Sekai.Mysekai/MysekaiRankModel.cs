using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class MysekaiRankModel
	{
		public int MysekaiRank { get; private set; }

		public int MaxMysekaiRank { get; private set; }

		public int TotalExp { get; private set; }

		public int TotalExpToCurrentRank { get; private set; }

		public int TotalExpToNextRank { get; private set; }

		public int ExpToNextRank { get; private set; }

		public global::System.Collections.Generic.Dictionary<int, int> TotalExpTable { get; private set; }

		public MysekaiRankModel()
		{
			Setup(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata?.totalExp ?? 0);
		}

		public MysekaiRankModel(int totalExp)
		{
			Setup(totalExp);
		}

		private void Setup(int totalExp)
		{
			global::Sekai.ApiData.MasterMysekaiRank[] masterMysekaiRanks = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiRanks;
			TotalExpTable = masterMysekaiRanks.ToDictionary((global::Sekai.ApiData.MasterMysekaiRank x) => x.mysekaiRank, (global::Sekai.ApiData.MasterMysekaiRank x) => x.totalExp);
			MaxMysekaiRank = masterMysekaiRanks.Max((global::Sekai.ApiData.MasterMysekaiRank x) => x.mysekaiRank);
			TotalExp = totalExp;
			MysekaiRank = MysekaiUtility.GetMysekaiRank(totalExp);
			int totalExp2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRank(MysekaiRank).totalExp;
			int num = MysekaiRank;
			int val = MaxMysekaiRank;
			TotalExpToCurrentRank = totalExp2;
			int mysekaiRank = global::System.Math.Min(num + 1, val);
			int totalExp3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRank(mysekaiRank).totalExp;
			int num2 = TotalExp;
			TotalExpToNextRank = totalExp3;
			ExpToNextRank = totalExp3 - num2;
		}
	}
}
