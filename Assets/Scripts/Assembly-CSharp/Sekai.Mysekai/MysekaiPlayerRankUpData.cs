using System.Collections.Generic;
using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MysekaiPlayerRankUpData
	{
		[global::MessagePack.KeyAttribute("RankUpRewards")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> RankUpRewards = new global::System.Collections.Generic.List<global::Sekai.UserResource>();

		[global::MessagePack.KeyAttribute("BeforeRank")]
		public int BeforeRank { get; set; }

		[global::MessagePack.KeyAttribute("AfterRank")]
		public int AfterRank { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsRankUp => BeforeRank < AfterRank;

		public void Clear()
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> rankUpRewards = RankUpRewards;
			BeforeRank = 0;
			AfterRank = 0;
			int count = rankUpRewards.Count;
			rankUpRewards.Clear();
		}

		public void Initialize(int rank)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> rankUpRewards = RankUpRewards;
			BeforeRank = rank;
			AfterRank = rank;
			int count = rankUpRewards.Count;
			rankUpRewards.Clear();
		}

		public void UpdateRank(int rank)
		{
			AfterRank = rank;
		}

		public void AddRankUpReward(global::System.Collections.Generic.List<global::Sekai.UserResource> userResources)
		{
			RankUpRewards.AddRange(userResources);
		}

		public static MysekaiPlayerRankUpData LoadFromStorage()
		{
			return global::Sekai.ApplicationLocalSettings.LoadFromStorage()?.MysekaiPlayerRankUpData;
		}

		public static void SaveToStorage(MysekaiPlayerRankUpData data)
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.MysekaiPlayerRankUpData = data;
			global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}

		public static void InitializeData(int rank)
		{
			MysekaiPlayerRankUpData mysekaiPlayerRankUpData = global::Sekai.ApplicationLocalSettings.LoadFromStorage().MysekaiPlayerRankUpData;
			mysekaiPlayerRankUpData.Initialize(rank);
			SaveToStorage(mysekaiPlayerRankUpData);
		}

		public static void UpdateData(int rank, global::System.Collections.Generic.List<global::Sekai.UserResource> playerRankRewards)
		{
			MysekaiPlayerRankUpData mysekaiPlayerRankUpData = global::Sekai.ApplicationLocalSettings.LoadFromStorage().MysekaiPlayerRankUpData;
			mysekaiPlayerRankUpData.AfterRank = rank;
			mysekaiPlayerRankUpData.AddRankUpReward(playerRankRewards);
			SaveToStorage(mysekaiPlayerRankUpData);
		}

		public static void ClearData()
		{
			MysekaiPlayerRankUpData mysekaiPlayerRankUpData = global::Sekai.ApplicationLocalSettings.LoadFromStorage().MysekaiPlayerRankUpData;
			mysekaiPlayerRankUpData.Clear();
			SaveToStorage(mysekaiPlayerRankUpData);
		}
	}
}
