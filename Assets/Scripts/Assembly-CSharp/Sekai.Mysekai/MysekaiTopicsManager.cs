using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public class MysekaiTopicsManager : MysekaiSingletonMonoBehaviour<MysekaiTopicsManager>
	{
		private readonly global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.MysekaiTopicEnum> _topics = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.MysekaiTopicEnum>();

		private const int MIN_MYSEKAI_RANK_RELEASE = 2;

		public override void OnInitialize()
		{
			LoadLocalData();
			base.OnInitialize();
		}

		private void LoadLocalData()
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			_topics.Clear();
			global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.MysekaiTopicEnum> mysekaiTopics = applicationLocalSettings.MysekaiTopics;
			if (mysekaiTopics == null)
			{
				return;
			}
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Mysekai.MysekaiTopicEnum> item in mysekaiTopics)
			{
				_topics.Add(item.Key, item.Value);
			}
		}

		private void UpdateLocalData(global::Sekai.ApplicationLocalSettings data)
		{
			_topics.Clear();
			if (data == null || data.MysekaiTopics.IsNullOrEmpty())
			{
				return;
			}
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Mysekai.MysekaiTopicEnum> mysekaiTopic in data.MysekaiTopics)
			{
				_topics.Add(mysekaiTopic.Key, mysekaiTopic.Value);
			}
		}

		public void AddTopic(MysekaiTopicEnum topic)
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			if (!applicationLocalSettings.MysekaiTopics.ContainsKey(topic.ToString()))
			{
				applicationLocalSettings.MysekaiTopics.Add(topic.ToString(), topic);
				applicationLocalSettings.SaveToStorage();
				UpdateLocalData(applicationLocalSettings);
			}
		}

		public void AddTopicIfNeeded(global::Sekai.ApiData.UserMysekaiResponse mysekaiResponse)
		{
			if (mysekaiResponse != null && mysekaiResponse.isRefreshed)
			{
				global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
				if (!applicationLocalSettings.MysekaiTopics.ContainsKey(MysekaiTopicEnum.StaminaRefresh.ToString()))
				{
					applicationLocalSettings.MysekaiTopics.Add(MysekaiTopicEnum.StaminaRefresh.ToString(), MysekaiTopicEnum.StaminaRefresh);
					applicationLocalSettings.SaveToStorage();
					UpdateLocalData(applicationLocalSettings);
				}
			}
		}

		public void AddTopicIfNeeded(global::Sekai.ApiData.UserMysekaiGamedata prev, global::Sekai.ApiData.UserMysekaiGamedata current)
		{
			if (prev != null && current != null)
			{
				int mysekaiRank = prev.mysekaiRank;
				int mysekaiRank2 = current.mysekaiRank;
				if (mysekaiRank < mysekaiRank2)
				{
					AddSiteExpansionTopicIfNeeded(mysekaiRank, mysekaiRank2);
					AddHarvestSiteReleasedTopicIfNeeded(prev.mysekaiRank, current.mysekaiRank);
				}
			}
		}

		public bool HasTopic(MysekaiTopicEnum topic)
		{
			return _topics.ContainsKey(topic.ToString());
		}

		public void RemoveTopic(MysekaiTopicEnum topic)
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			bool flag = applicationLocalSettings.MysekaiTopics.Remove(topic.ToString());
			applicationLocalSettings.SaveToStorage();
			UpdateLocalData(applicationLocalSettings);
		}

		public void RemoveSiteExpansionTopic()
		{
			int mysekaiRank = MysekaiUtility.GetMysekaiRank();
			global::Sekai.MysekaiSiteType[] array = new global::Sekai.MysekaiSiteType[4]
			{
				global::Sekai.MysekaiSiteType.home_site,
				global::Sekai.MysekaiSiteType.first_floor,
				global::Sekai.MysekaiSiteType.second_floor,
				global::Sekai.MysekaiSiteType.third_floor
			};
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::Sekai.MysekaiSiteType siteId = array[(nint)num];
					if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.GetUnlockMasterMysekaiSiteLevel(mysekaiRank, (int)siteId) != null)
					{
						return;
					}
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			bool flag = applicationLocalSettings.MysekaiTopics.Remove(MysekaiTopicEnum.SiteExpansion.ToString());
			applicationLocalSettings.SaveToStorage();
			UpdateLocalData(applicationLocalSettings);
		}

		public global::Sekai.ApiData.MasterMysekaiSiteLevel GetUnlockMasterMysekaiSiteLevel(int currentMysekaiRank, int siteId)
		{
			global::Sekai.ApiData.MasterMysekaiRankRelease unlockedMasterMysekaiRankRelease = MysekaiRankUtility.GetUnlockedMasterMysekaiRankRelease(currentMysekaiRank, siteId);
			if (unlockedMasterMysekaiRankRelease != null)
			{
				global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
				if (!applicationLocalSettings.UnlockedMasterSiteLevelIds.IsNullOrEmpty())
				{
					if (!applicationLocalSettings.UnlockedMasterSiteLevelIds.Contains(unlockedMasterMysekaiRankRelease.externalId))
					{
						return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(unlockedMasterMysekaiRankRelease.externalId);
					}
					return null;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(unlockedMasterMysekaiRankRelease.externalId);
			}
			return null;
		}

		public void SaveUnlockSiteLevel(int masterSiteLevelId)
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			if (!applicationLocalSettings.UnlockedMasterSiteLevelIds.Contains(masterSiteLevelId))
			{
				applicationLocalSettings.UnlockedMasterSiteLevelIds.Add(masterSiteLevelId);
				applicationLocalSettings.SaveToStorage();
				UpdateLocalData(applicationLocalSettings);
			}
		}

		public void ClearUnlockSiteLevel()
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.UnlockedMasterSiteLevelIds.Clear();
			applicationLocalSettings.SaveToStorage();
		}

		private void AddSiteExpansionTopicIfNeeded(int prevMysekaiRank, int currentMysekaiRank)
		{
			if (currentMysekaiRank < 2)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiRankRelease> list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRankReleases(prevMysekaiRank, currentMysekaiRank).ToList();
			if (list.IsNullOrEmpty())
			{
				return;
			}
			int num = list.RemoveAll((global::Sekai.ApiData.MasterMysekaiRankRelease master) => master.MysekaiRankReleaseType != global::Sekai.MysekaiRankReleaseType.mysekai_site_level);
			if (!list.IsNullOrEmpty())
			{
				global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
				if (!applicationLocalSettings.MysekaiTopics.ContainsKey(MysekaiTopicEnum.SiteExpansion.ToString()))
				{
					applicationLocalSettings.MysekaiTopics.Add(MysekaiTopicEnum.SiteExpansion.ToString(), MysekaiTopicEnum.SiteExpansion);
					applicationLocalSettings.SaveToStorage();
					UpdateLocalData(applicationLocalSettings);
				}
			}
		}

		private void AddHarvestSiteReleasedTopicIfNeeded(int prevMysekaiRank, int currentMysekaiRank)
		{
			if (currentMysekaiRank >= 2)
			{
				global::Sekai.ApiData.MasterMysekaiRankRelease[] masterMysekaiRankReleases = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRankReleases(prevMysekaiRank, currentMysekaiRank);
				if (!masterMysekaiRankReleases.IsNullOrEmpty() && masterMysekaiRankReleases.Any((global::Sekai.ApiData.MasterMysekaiRankRelease x) =>
				{
					if (x.MysekaiRankReleaseType != global::Sekai.MysekaiRankReleaseType.mysekai_site_level)
					{
						return false;
					}
					global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(x.externalId);
					return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(masterMysekaiSiteLevel.mysekaiSiteId).SiteCategory == global::Sekai.MysekaiSiteCategory.harvest;
				}))
				{
					AddHarvestSiteReleasedTopics();
				}
			}
		}

		public void AddHarvestSiteReleasedTopics()
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			if (!applicationLocalSettings.MysekaiTopics.ContainsKey(MysekaiTopicEnum.HarvestSiteMapReleased.ToString()))
			{
				applicationLocalSettings.MysekaiTopics.Add(MysekaiTopicEnum.HarvestSiteMapReleased.ToString(), MysekaiTopicEnum.HarvestSiteMapReleased);
			}
			if (!applicationLocalSettings.MysekaiTopics.ContainsKey(MysekaiTopicEnum.HarvestSiteDialogReleased.ToString()))
			{
				applicationLocalSettings.MysekaiTopics.Add(MysekaiTopicEnum.HarvestSiteDialogReleased.ToString(), MysekaiTopicEnum.HarvestSiteDialogReleased);
			}
			applicationLocalSettings.SaveToStorage();
			UpdateLocalData(applicationLocalSettings);
		}

		public int GetSiteUnlockedLevel(int siteId)
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			if (applicationLocalSettings != null)
			{
				global::System.Collections.Generic.List<int> unlockedMasterSiteLevelIds = applicationLocalSettings.UnlockedMasterSiteLevelIds;
				if (unlockedMasterSiteLevelIds == null)
				{
					return 1;
				}
				global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiSiteLevel> enumerable = unlockedMasterSiteLevelIds.Select((int v) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(v));
				if (enumerable == null)
				{
					return 1;
				}
				global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiSiteLevel> enumerable2 = enumerable.Where((global::Sekai.ApiData.MasterMysekaiSiteLevel v) => v.mysekaiSiteId == siteId);
				if (enumerable2 == null)
				{
					return 1;
				}
				global::System.Collections.Generic.IEnumerable<int?> enumerable3 = enumerable2.Select((global::System.Func<global::Sekai.ApiData.MasterMysekaiSiteLevel, int?>)((global::Sekai.ApiData.MasterMysekaiSiteLevel v) =>
				{
					int level = v.level;
					int? num3 = null;
					return level;
				}));
				if (enumerable3 == null)
				{
					return 1;
				}
				int? num = null;
				global::System.Collections.Generic.IEnumerable<int?> enumerable4 = enumerable3.DefaultIfEmpty(1);
				if (enumerable4 == null)
				{
					return 1;
				}
				int? num2 = enumerable4.Max();
				return (!num2.HasValue) ? 1 : num2.GetValueOrDefault();
			}
			return 1;
		}
	}
}
