using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class BulkHarvestTargetSettingViewModel
	{
		public readonly struct SiteTab
		{
			public global::Sekai.ApiData.MasterMysekaiSite MasterMysekaiSite { get; }

			public SiteTab(global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite)
			{
				MasterMysekaiSite = masterMysekaiSite;
			}
		}

		public const int INVALID_SITE_ID = -1;

		private static readonly global::Sekai.MysekaiSiteType[] SITE_TAB_ORDER = new global::Sekai.MysekaiSiteType[4]
		{
			global::Sekai.MysekaiSiteType.grassland,
			global::Sekai.MysekaiSiteType.flower_garden,
			global::Sekai.MysekaiSiteType.shore,
			global::Sekai.MysekaiSiteType.memorial_place
		};

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab> _siteTabs = new global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab>();

		private readonly global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup>> _siteTargetGroups = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup>>();

		private readonly global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget>>> _siteGroupTargets = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget>>>();

		private readonly global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.IReadOnlyList<int>> _siteTargetIds = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.IReadOnlyList<int>>();

		private readonly global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<int>> _initialCheckedTargetIds = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<int>>();

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab> SiteTabs => _siteTabs;

		public BulkHarvestTargetSettingViewModel()
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> bulkHarvestCheckedTargetIds = global::Sekai.ApplicationLocalSettings.LoadFromStorage().MysekaiOptionSettingData.BulkHarvestCheckedTargetIds;
			foreach (global::Sekai.ApiData.MasterMysekaiSite item in from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSites(global::Sekai.MysekaiSiteCategory.harvest)
				orderby GetSiteTabOrder(x.SiteType), x.id
				select x)
			{
				if (!SiteMapUtility.IsReleasedMysekaiSite(item.SiteType))
				{
					continue;
				}
				_siteTabs.Add(new SiteTab(item));
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup> orderedTargetGroups = BulkHarvestMasterUtility.GetOrderedTargetGroups(item.id);
				_siteTargetGroups[item.id] = orderedTargetGroups;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget>> dictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget>>();
				foreach (global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup item2 in orderedTargetGroups)
				{
					int id = item2.id;
					dictionary[id] = BulkHarvestMasterUtility.GetOrderedTargets(item.id, id);
				}
				_siteGroupTargets[item.id] = dictionary;
				global::System.Collections.Generic.List<int> orderedTargetIds = BulkHarvestMasterUtility.GetOrderedTargetIds(item.id);
				_siteTargetIds[item.id] = orderedTargetIds;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<int>> initialCheckedTargetIds = _initialCheckedTargetIds;
				int id2 = item.id;
				initialCheckedTargetIds[id2] = ((!bulkHarvestCheckedTargetIds.TryGetValue(id2, out var value)) ? new global::System.Collections.Generic.HashSet<int>(orderedTargetIds) : new global::System.Collections.Generic.HashSet<int>(value));
			}
		}

		private static int GetSiteTabOrder(global::Sekai.MysekaiSiteType siteType)
		{
			int num = global::System.Array.IndexOf(SITE_TAB_ORDER, siteType);
			if ((uint)num >> 31 << 31 != 0)
			{
				num = SITE_TAB_ORDER.Length;
			}
			return num;
		}

		public int ResolveInitialTabIndex(int preferredSiteId)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.BulkHarvestTargetSettingViewModel.SiteTab> siteTabs = _siteTabs;
			int num = 0;
			while (true)
			{
				int count = siteTabs.Count;
				if (num < count)
				{
					if (siteTabs[num].MasterMysekaiSite.id == preferredSiteId)
					{
						break;
					}
					siteTabs = _siteTabs;
					num++;
					continue;
				}
				num = ((count < 1) ? (-1) : 0);
				break;
			}
			return num;
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup> GetTargetGroups(int siteId)
		{
			if (_siteTargetGroups.TryGetValue(siteId, out var value))
			{
				return value;
			}
			return global::System.Array.Empty<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTargetGroup>();
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget> GetTargets(int siteId, int targetGroupId)
		{
			if (_siteGroupTargets.TryGetValue(siteId, out var value))
			{
				if (!value.TryGetValue(targetGroupId, out var value2))
				{
					return global::System.Array.Empty<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget>();
				}
				return value2;
			}
			return global::System.Array.Empty<global::Sekai.ApiData.MasterMysekaiSiteBulkHarvestTarget>();
		}

		public bool IsChecked(int siteId, int targetId)
		{
			if (_initialCheckedTargetIds.TryGetValue(siteId, out var value))
			{
				return value.Contains(targetId);
			}
			return false;
		}

		public global::System.Collections.Generic.List<int> SaveCheckedTargetIds(global::System.Collections.Generic.IReadOnlyDictionary<int, global::System.Collections.Generic.List<int>> checkedTargetIdsBySite)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<int>>> enumerator = checkedTargetIdsBySite.GetEnumerator();
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = null;
			global::Sekai.ApplicationLocalSettings data = default;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					data = null;
					data = applicationLocalSettings;
					if (!enumerator.MoveNext())
					{
						break;
					}
					data = applicationLocalSettings;
					global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<int>> current = enumerator.Current;
					global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<int>> initialCheckedTargetIds = _initialCheckedTargetIds;
					data = applicationLocalSettings;
					data = applicationLocalSettings;
					if (initialCheckedTargetIds.TryGetValue(current.Key, out var value))
					{
						data = applicationLocalSettings;
						data = applicationLocalSettings;
						if (value.SetEquals(current.Value))
						{
							continue;
						}
					}
					if (applicationLocalSettings == null)
					{
						data = null;
						applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
					}
					global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.IReadOnlyList<int>> siteTargetIds = _siteTargetIds;
					data = applicationLocalSettings;
					data = applicationLocalSettings;
					if (siteTargetIds.TryGetValue(current.Key, out var value2))
					{
						data = applicationLocalSettings;
						data = applicationLocalSettings;
						int count = current.Value.Count;
						data = applicationLocalSettings;
						if (count == value2.Count)
						{
							data = null;
							global::Sekai.MysekaiOptionSettingData mysekaiOptionSettingData = applicationLocalSettings.MysekaiOptionSettingData;
							data = applicationLocalSettings;
							global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> bulkHarvestCheckedTargetIds = mysekaiOptionSettingData.BulkHarvestCheckedTargetIds;
							data = applicationLocalSettings;
							data = applicationLocalSettings;
							if (bulkHarvestCheckedTargetIds.Remove(current.Key))
							{
								data = applicationLocalSettings;
								data = applicationLocalSettings;
								list.Add(current.Key);
							}
							continue;
						}
					}
					data = null;
					global::Sekai.MysekaiOptionSettingData mysekaiOptionSettingData2 = applicationLocalSettings.MysekaiOptionSettingData;
					data = applicationLocalSettings;
					global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> bulkHarvestCheckedTargetIds2 = mysekaiOptionSettingData2.BulkHarvestCheckedTargetIds;
					data = applicationLocalSettings;
					data = applicationLocalSettings;
					global::System.Collections.Generic.List<int> value3 = new global::System.Collections.Generic.List<int>(current.Value);
					data = applicationLocalSettings;
					data = applicationLocalSettings;
					bulkHarvestCheckedTargetIds2[current.Key] = value3;
					data = applicationLocalSettings;
					data = applicationLocalSettings;
					list.Add(current.Key);
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator == null)
				{
					goto IL_0382;
				}
				enumerator.Dispose();
				goto IL_0382;
			}
			if (enumerator != null)
			{
				ex2 = null;
				data = applicationLocalSettings;
				enumerator.Dispose();
			}
			else
			{
				ex2 = null;
				data = applicationLocalSettings;
			}
			IL_0382:
			if (ex2 == null)
			{
				if (list.Count > 0)
				{
					global::Sekai.ApplicationLocalSettings.SaveToStorage(data);
				}
				return list;
			}
			throw ex2;
		}
	}
}
