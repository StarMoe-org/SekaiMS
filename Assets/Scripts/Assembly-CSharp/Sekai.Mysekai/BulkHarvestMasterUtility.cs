using System.Collections.Generic;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public static class BulkHarvestMasterUtility
	{
		public const int INVALID_TARGET_ID = 0;

		[global::JetBrains.Annotations.NotNullAttribute]
		public static global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup> GetOrderedTargetGroups(int mysekaiSiteId)
		{
			global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[] masterMysekaiSiteBulkHarvestTargetGroups = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteBulkHarvestTargetGroups();
			if (masterMysekaiSiteBulkHarvestTargetGroups != null)
			{
				global::System.Collections.Generic.HashSet<int> groupIds = new global::System.Collections.Generic.HashSet<int>();
				foreach (global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget siteTarget in GetSiteTargets(mysekaiSiteId))
				{
					bool flag = groupIds.Add(siteTarget.mysekaiSiteBulkHarvestTargetGroupId);
				}
				return (from x in masterMysekaiSiteBulkHarvestTargetGroups
					where groupIds.Contains(x.id)
					orderby x.seq
					select x).ToList();
			}
			return new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup>();
		}

		[global::JetBrains.Annotations.NotNullAttribute]
		public static global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget> GetOrderedTargets(int mysekaiSiteId, int targetGroupId)
		{
			return (from x in GetSiteTargets(mysekaiSiteId)
				where x.mysekaiSiteBulkHarvestTargetGroupId == targetGroupId
				orderby x.seq
				select x).ToList();
		}

		[global::JetBrains.Annotations.NotNullAttribute]
		public static global::System.Collections.Generic.List<int> GetOrderedTargetIds(int mysekaiSiteId)
		{
			global::System.Collections.Generic.Dictionary<int, int> groupSeqs = new global::System.Collections.Generic.Dictionary<int, int>();
			foreach (global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup orderedTargetGroup in GetOrderedTargetGroups(mysekaiSiteId))
			{
				groupSeqs[orderedTargetGroup.id] = orderedTargetGroup.seq;
			}
			return (from x in GetSiteTargets(mysekaiSiteId)
				where groupSeqs.ContainsKey(x.mysekaiSiteBulkHarvestTargetGroupId)
				orderby groupSeqs[x.mysekaiSiteBulkHarvestTargetGroupId], x.seq
				select x.id).ToList();
		}

		public static int GetTargetIdByHarvestFixtureId(int mysekaiSiteHarvestFixtureId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteHarvestFixture(mysekaiSiteHarvestFixtureId)?.mysekaiSiteBulkHarvestTargetId ?? 0;
		}

		public static int? GetRequiredToolId(int targetId)
		{
			global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget target = GetTarget(targetId);
			int? result;
			if (target != null)
			{
				global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup[] masterMysekaiSiteBulkHarvestTargetGroups = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteBulkHarvestTargetGroups();
				if (masterMysekaiSiteBulkHarvestTargetGroups == null)
				{
					result = null;
				}
				else
				{
					global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup masterMysekaiSiteBulkHarvestTargetGroup = masterMysekaiSiteBulkHarvestTargetGroups.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup x) =>
					{
						global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget masterMysekaiSiteBulkHarvestTarget = target;
						return x.id == masterMysekaiSiteBulkHarvestTarget.mysekaiSiteBulkHarvestTargetGroupId;
					});
					if (masterMysekaiSiteBulkHarvestTargetGroup == null)
					{
						result = null;
					}
					else
					{
						int requiredToolId = masterMysekaiSiteBulkHarvestTargetGroup.requiredToolId;
						if (requiredToolId <= 0)
						{
							result = null;
						}
						else
						{
							result = null;
							result = requiredToolId;
						}
					}
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private static global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest> GetMasterMysekaiSiteBulkHarvests(int mysekaiSiteId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteBulkHarvests()?.Where((global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest x) => x.mysekaiSiteId == mysekaiSiteId);
		}

		[global::JetBrains.Annotations.NotNullAttribute]
		private static global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget> GetSiteTargets(int mysekaiSiteId)
		{
			global::System.Collections.Generic.HashSet<int> siteTargetIds = GetSiteTargetIds(mysekaiSiteId);
			if (siteTargetIds.Count != 0)
			{
				global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget[] masterMysekaiSiteBulkHarvestTargets = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteBulkHarvestTargets();
				if (masterMysekaiSiteBulkHarvestTargets == null)
				{
					return new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget>();
				}
				return masterMysekaiSiteBulkHarvestTargets.Where((global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget x) => siteTargetIds.Contains(x.id)).ToList();
			}
			return new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget>();
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private static global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget GetTarget(int targetId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteBulkHarvestTargets()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget x) => x.id == targetId);
		}

		[global::JetBrains.Annotations.NotNullAttribute]
		private static global::System.Collections.Generic.HashSet<int> GetSiteTargetIds(int mysekaiSiteId)
		{
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest> masterMysekaiSiteBulkHarvests = GetMasterMysekaiSiteBulkHarvests(mysekaiSiteId);
			if (masterMysekaiSiteBulkHarvests != null)
			{
				foreach (global::Sekai.ApiData.MasterMysekaiSiteBulkHarvest item in masterMysekaiSiteBulkHarvests)
				{
					int mysekaiSiteBulkHarvestTargetId = item.mysekaiSiteBulkHarvestTargetId;
					if (mysekaiSiteBulkHarvestTargetId != 0)
					{
						bool flag = hashSet.Add(mysekaiSiteBulkHarvestTargetId);
					}
				}
				return hashSet;
			}
			return hashSet;
		}
	}
}
