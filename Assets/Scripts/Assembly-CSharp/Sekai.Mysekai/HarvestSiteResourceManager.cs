using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class HarvestSiteResourceManager : MysekaiSingletonMonoBehaviour<HarvestSiteResourceManager>
	{
		private readonly global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.HarvestSiteResource> _siteResources = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.HarvestSiteResource>();

		private readonly global::Sekai.MysekaiSiteType[] SiteTypes = new global::Sekai.MysekaiSiteType[4]
		{
			global::Sekai.MysekaiSiteType.grassland,
			global::Sekai.MysekaiSiteType.shore,
			global::Sekai.MysekaiSiteType.flower_garden,
			global::Sekai.MysekaiSiteType.memorial_place
		};

		public HarvestSiteResource GetSiteResource(int siteId)
		{
			if (_siteResources.ContainsKey(siteId))
			{
				return _siteResources[siteId];
			}
			return null;
		}

		public async global::Cysharp.Threading.Tasks.UniTask Preload(global::System.Threading.CancellationToken ct)
		{
			global::Cysharp.Threading.Tasks.UniTask[] array = new global::Cysharp.Threading.Tasks.UniTask[SiteTypes.Length];
			global::Sekai.MysekaiSiteType[] siteTypes = SiteTypes;
			for (long num = 0L; num < siteTypes.Length; num++)
			{
				global::Sekai.MysekaiSiteType type = siteTypes[(nint)num];
				if (ct.IsCancellationRequested)
				{
					break;
				}
				global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(type);
				if (masterMysekaiSite == null)
				{
					return;
				}
				int id = masterMysekaiSite.id;
				HarvestSiteResource harvestSiteResource = new HarvestSiteResource(id);
				array[(nint)num] = harvestSiteResource.Load(ct);
				_siteResources.Add(id, harvestSiteResource);
				siteTypes = SiteTypes;
			}
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(array);
		}

		public bool IsLoad(int siteId)
		{
			return _siteResources.ContainsKey(siteId);
		}

		public async global::Cysharp.Threading.Tasks.UniTask TryLoad(int siteId, global::System.Threading.CancellationToken ct)
		{
			if (!IsLoad(siteId))
			{
				HarvestSiteResource harvestSiteResource = new HarvestSiteResource(siteId);
				_siteResources.Add(siteId, harvestSiteResource);
				await harvestSiteResource.Load(ct);
			}
		}
	}
}
