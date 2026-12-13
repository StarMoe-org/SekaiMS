using CP;
using JetBrains.Annotations;
using Sekai.Api;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class SiteEnvironmentUtility
	{
		public static bool HasTodayEnvironment()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhenomenas != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhenomenas.Any((global::Sekai.ApiData.UserMysekaiPhenomena x) => x.mysekaiPhenomenaId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId);
			}
			return false;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public static global::Sekai.ApiData.MasterMysekaiPhenomena GetSiteEnvironment(int siteId)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteId);
			if (masterMysekaiSite != null)
			{
				global::Sekai.MysekaiSiteCategory siteCategory = masterMysekaiSite.SiteCategory;
				int num;
				global::Sekai.MasterDataManager instance;
				if ((uint)siteCategory < 2u)
				{
					num = GetFixedHomesitePhenomenaId();
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					if (num == 0)
					{
						num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId;
					}
				}
				else
				{
					if (siteCategory != global::Sekai.MysekaiSiteCategory.harvest)
					{
						return null;
					}
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId;
				}
				return instance.GetMysekaiPhenomena(num);
			}
			return null;
		}

		public static int GetSiteEnvironmentId(int siteId)
		{
			return GetSiteEnvironment(siteId)?.id ?? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId;
		}

		public static int GetFixedHomesitePhenomenaId()
		{
			return SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.MysekaiSiteType.home_site).id)?.mysekaiPhenomenaId ?? 0;
		}

		public static void ExecuteReleaseAPI(int mysekaiSiteId)
		{
			global::Sekai.Api.PostUserMysekaiReleaseApi caller = new global::Sekai.Api.PostUserMysekaiReleaseApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, mysekaiSiteId);
			global::Sekai.APICoreParam aPICoreParam = global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser> apiCore) =>
			{
				if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete && apiCore.Response != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
				}
			}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay, showLoadingIndicator: true, enableExecutingTap: true);
		}

		public static SiteEnvironmentEffector EmitEffect(global::UnityEngine.GameObject prefab, global::UnityEngine.Transform targetTransform, SiteEnvironmentEffector.RotationType rotationType = SiteEnvironmentEffector.RotationType.Normal)
		{
			SiteEnvironmentEffector siteEnvironmentEffector;
			if (prefab == null)
			{
				siteEnvironmentEffector = null;
			}
			else
			{
				global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(prefab, targetTransform);
				siteEnvironmentEffector = gameObject.GetComponent<SiteEnvironmentEffector>();
				if (siteEnvironmentEffector == null)
				{
					siteEnvironmentEffector = gameObject.AddComponent<SiteEnvironmentEffector>();
					siteEnvironmentEffector.Setup(rotationType);
				}
				else
				{
					siteEnvironmentEffector.Setup();
				}
				siteEnvironmentEffector.Play();
			}
			return siteEnvironmentEffector;
		}

		public static void StopEffect(SiteEnvironmentEffector effector, bool immediate = false)
		{
			if (!(effector == null))
			{
				effector.Stop(immediate);
			}
		}

		public static string GetPhenomenaAssetBundleName(int phenomenaId)
		{
			if (global::Sekai.ClientConfig.Mysekai.DeliveryPhenomenaId == phenomenaId)
			{
				return global::Sekai.ClientConfig.Mysekai.DeliveryPhenomenaAssetBundleName;
			}
			global::Sekai.ApiData.MasterMysekaiPhenomena mysekaiPhenomena = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(phenomenaId);
			if (mysekaiPhenomena == null)
			{
				mysekaiPhenomena = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(1);
				if (mysekaiPhenomena != null)
				{
					return mysekaiPhenomena.assetbundleName;
				}
				return "";
			}
			return mysekaiPhenomena.assetbundleName;
		}
	}
}
