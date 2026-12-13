using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public class MysekaiPhenomenaSEManager : MysekaiSingletonMonoBehaviour<MysekaiPhenomenaSEManager>
	{
		private uint playingSoundSeId;

		public void PlaySitePhenomenaSE(int phenomenaId, int nextSiteId)
		{
			global::Sekai.ApiData.MasterMysekaiPhenomena mysekaiPhenomena = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(phenomenaId);
			if (mysekaiPhenomena != null)
			{
				string siteSEName = GetSiteSEName(nextSiteId, mysekaiPhenomena.id);
				bool flag = string.IsNullOrEmpty(siteSEName);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(playingSoundSeId);
				if (!flag)
				{
					playingSoundSeId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE(siteSEName, 1f, 0f, 7);
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"MasterMysekaiPhenomenaが取得できませんでした。phenomenaId:{phenomenaId}");
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(playingSoundSeId);
			}
		}

		public void StopSitePhenomenaSE()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(playingSoundSeId);
		}

		private string GetSiteSEName(int siteId, int phenomenaId)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound> mysekaiSiteMysekaiPhenomenaSound = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiSiteMysekaiPhenomenaSound(siteId);
			if (mysekaiSiteMysekaiPhenomenaSound.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError($"MasterMysekaiSiteMysekaiPhenomenaSoundが取得できませんでした。siteId:{siteId}");
				return string.Empty;
			}
			return mysekaiSiteMysekaiPhenomenaSound.FirstOrDefault((!mysekaiSiteMysekaiPhenomenaSound.Any((global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound x) => x.mysekaiPhenomenaId == phenomenaId)) ? ((global::System.Func<global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound, bool>)((global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound x) => x.MysekaiPhenomenaSoundConditionType == global::Sekai.MysekaiPhenomenaSoundConditionType.other)) : ((global::System.Func<global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound, bool>)((global::Sekai.ApiData.MasterMysekaiSiteMysekaiPhenomenaSound x) => x.mysekaiPhenomenaId == phenomenaId)))?.cue;
		}
	}
}
