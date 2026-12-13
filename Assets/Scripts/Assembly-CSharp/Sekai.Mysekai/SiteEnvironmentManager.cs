using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SiteEnvironmentManager : MysekaiSingletonMonoBehaviour<SiteEnvironmentManager>
	{
		private bool _isSetup;

		private SiteEnvironmentViewManager _viewManager;

		public int CurrentPhenomenaId { get; private set; }

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void SetSiteExtension(EnvironmentSiteExtensionData data)
		{
			if (_isSetup)
			{
				_viewManager.SetSiteExtension(data);
			}
			else
			{
				global::CP.LogUtility.LogError("Setupが呼ばれる前にSetSiteExtensionが実行されました。スキップします");
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void ResetSiteExtension()
		{
			if (_isSetup)
			{
				_viewManager.SetSiteExtension(EnvironmentSiteExtensionData.Default);
			}
			else
			{
				global::CP.LogUtility.LogError("Setupが呼ばれる前にResetSiteExtensionが実行されました。スキップします");
			}
		}

		public void Setup(SiteEnvironmentViewController viewController, SiteEnvironmentViewManager manager, global::UnityEngine.Camera camera)
		{
			_viewManager = manager;
			SiteEnvironmentBuilder.SetupSiteEnvironment(viewController, manager, camera);
			_isSetup = true;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask CreateEnvironmentAsync(MysekaiSiteView siteView, string siteName, int phenomenaId)
		{
			if (_isSetup)
			{
				SiteEnvironmentViewManager viewManager = _viewManager;
				CurrentPhenomenaId = phenomenaId;
				await viewManager.CreateEnvironmentAsync(siteView, siteName, phenomenaId);
			}
			else
			{
				global::CP.LogUtility.LogError("Setupが呼ばれる前にCreateEnvironmentAsyncが実行されました。スキップします");
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask CrossFade(EnvironmentCrossFieldParam environmentCrossFieldParam)
		{
			if (_isSetup)
			{
				int nextPhenomenaId = environmentCrossFieldParam.NextPhenomenaId;
				SiteEnvironmentViewManager viewManager = _viewManager;
				CurrentPhenomenaId = nextPhenomenaId;
				await viewManager.CrossFade(environmentCrossFieldParam);
				if (CurrentPhenomenaId == environmentCrossFieldParam.NextPhenomenaId && environmentCrossFieldParam.PrevSiteId == environmentCrossFieldParam.NextSiteId)
				{
					return;
				}
				global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSites().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSite x) => x.id == environmentCrossFieldParam.NextSiteId);
				if (masterMysekaiSite != null)
				{
					if (MysekaiUtility.IsPlaySitePhenomenaSound(masterMysekaiSite.SiteType))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiPhenomenaSEManager>.Instance.PlaySitePhenomenaSE(CurrentPhenomenaId, environmentCrossFieldParam.NextSiteId);
					}
					else
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiPhenomenaSEManager>.Instance.StopSitePhenomenaSE();
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"{environmentCrossFieldParam.PrevSiteId}のサイトが取得できませんでした。");
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Setupが呼ばれる前にCrossFadeが実行されました。スキップします");
			}
		}
	}
}
