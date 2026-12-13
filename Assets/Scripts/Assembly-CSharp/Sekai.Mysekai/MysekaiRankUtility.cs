using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiRankUtility
	{
		private const int MIN_MYSEKAI_RANK_RELEASE = 1;

		public static async global::Cysharp.Threading.Tasks.UniTask OpenMysekaiRankDialogIfNeededAsync(int beforeTotalExp, int afterTotalExp, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			MysekaiRankModel mysekaiRankModel = new MysekaiRankModel(beforeTotalExp);
			MysekaiRankModel mysekaiRankModel2 = new MysekaiRankModel(afterTotalExp);
			int mysekaiRank = mysekaiRankModel.MysekaiRank;
			int beforeRank = mysekaiRank;
			int mysekaiRank2 = mysekaiRankModel2.MysekaiRank;
			int afterRank = mysekaiRank2;
			if (mysekaiRank != mysekaiRank2)
			{
				await OpenMysekaiRankUpDialogAsync(mysekaiRank, mysekaiRank2, ct);
				await OpenMysekaiRankReleaseDialogAsync(beforeRank, afterRank, ct);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask OpenMysekaiRankUpDialogAsync(int beforeRank, int afterRank, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			bool isFinished = false;
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiRankUpDialog>(null, () =>
			{
				isFinished = true;
			}, allowCloseExternal: true, global::Sekai.DialogType.MysekaiRankUpDialog).Setup(new MysekaiRankUpDialog.RankUpData(beforeRank, afterRank));
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
		}

		public static async global::Cysharp.Threading.Tasks.UniTask OpenMysekaiRankReleaseDialogAsync(int beforeRank, int afterRank, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await MysekaiUtility.PlaySiteMapOpenDirectionIfNeeded(ct);
			int num = beforeRank;
			while (true)
			{
				int i = num + 1;
				if (num + 1 > afterRank)
				{
					break;
				}
				await OpenMysekaiRankReleaseDialogAsync(num + 1, ct);
				num = i;
			}
		}

		public static global::Sekai.ApiData.MasterMysekaiSite GetSiteExpandUnlock(int beforeRank, int afterRank)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite;
			if (beforeRank + 1 <= afterRank)
			{
				int num = afterRank;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiRankRelease[] masterMysekaiRankReleases = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRankReleases(num);
					if (!(masterMysekaiRankReleases.Length < 1))
					{
						long num2 = 0L;
						int num3 = 0;
						while (true)
						{
							global::Sekai.ApiData.MasterMysekaiRankRelease masterMysekaiRankRelease = masterMysekaiRankReleases[(nint)num2];
							if (masterMysekaiRankRelease.MysekaiRankReleaseType == global::Sekai.MysekaiRankReleaseType.mysekai_site_level)
							{
								global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(masterMysekaiRankRelease.externalId);
								if (masterMysekaiSiteLevel != null)
								{
									masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(masterMysekaiSiteLevel.mysekaiSiteId);
									if (masterMysekaiSite != null)
									{
										break;
									}
								}
							}
							if (num3 + 1 >= masterMysekaiRankReleases.Length)
							{
								goto IL_01a2;
							}
							num2 = (uint)(num3 + 1);
							num3++;
						}
						break;
					}
					IL_01a2:
					if (num + -1 >= beforeRank + 1)
					{
						num += -1;
						continue;
					}
					masterMysekaiSite = null;
					break;
				}
			}
			else
			{
				masterMysekaiSite = null;
			}
			return masterMysekaiSite;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask OpenCurrentMysekaiSiteLevelReleaseDialogAsync(int siteId, int currentRank, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.MasterMysekaiRankRelease unlockedMasterMysekaiRankRelease = GetUnlockedMasterMysekaiRankRelease(currentRank, siteId);
			if (unlockedMasterMysekaiRankRelease != null)
			{
				await OpenMysekaiSiteLevelReleaseDialogAsync(unlockedMasterMysekaiRankRelease.externalId, ct);
			}
		}

		public static global::Sekai.ApiData.MasterMysekaiRankRelease GetUnlockedMasterMysekaiRankRelease(int currentMysekaiRank, int siteId)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiRankRelease> list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRankReleases(1, currentMysekaiRank).ToList();
			if (!list.IsNullOrEmpty())
			{
				int num = list.RemoveAll((global::Sekai.ApiData.MasterMysekaiRankRelease master) => master.MysekaiRankReleaseType != global::Sekai.MysekaiRankReleaseType.mysekai_site_level);
				if (list.IsNullOrEmpty())
				{
					return null;
				}
				int num2 = list.RemoveAll((global::Sekai.ApiData.MasterMysekaiRankRelease master) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(master.externalId).mysekaiSiteId != siteId);
				if (list.IsNullOrEmpty())
				{
					return null;
				}
				int maxLevel = list.Max((global::Sekai.ApiData.MasterMysekaiRankRelease x) => x.mysekaiRank);
				return list.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiRankRelease x) => x.mysekaiRank == maxLevel);
			}
			return null;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask OpenMysekaiRankReleaseDialogAsync(int rank, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.MasterMysekaiRankRelease[] masterMysekaiRankReleases = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRankReleases(rank);
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				global::Sekai.ApiData.MasterMysekaiRankRelease[] array = masterMysekaiRankReleases;
				if (num2 >= array.Length)
				{
					break;
				}
				global::Sekai.ApiData.MasterMysekaiRankRelease masterMysekaiRankRelease = array[(nint)num3];
				if (masterMysekaiRankRelease.MysekaiRankReleaseType != global::Sekai.MysekaiRankReleaseType.mysekai_site_level)
				{
					await OpenMysekaiRankReleaseDialogAsync(masterMysekaiRankRelease, ct);
					num2 = num;
				}
				num = num2 + 1;
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask OpenMysekaiRankReleaseDialogAsync(global::Sekai.ApiData.MasterMysekaiRankRelease masterMysekaiRankRelease, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			switch (masterMysekaiRankRelease.MysekaiRankReleaseType)
			{
			case global::Sekai.MysekaiRankReleaseType.mysekai_fixture_put_limit:
				await OpenMysekaiFixturePutLimitReleaseDialogAsync(masterMysekaiRankRelease, ct);
				break;
			case global::Sekai.MysekaiRankReleaseType.mysekai_site_level:
				await OpenMysekaiSiteLevelReleaseDialogAsync(masterMysekaiRankRelease.externalId, ct);
				break;
			}
		}

		public static bool IsReleaseSite(int mysekaiSiteLevelId)
		{
			global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(mysekaiSiteLevelId);
			if (masterMysekaiSiteLevel != null)
			{
				global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel2 = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiSiteLevels(masterMysekaiSiteLevel.mysekaiSiteId)
					orderby x.level
					select x).FirstOrDefault();
				int num2;
				bool flag;
				if (masterMysekaiSiteLevel2 != null)
				{
					int id = masterMysekaiSiteLevel2.id;
					int? num = null;
					num = id;
					bool hasValue = num.HasValue;
					num2 = num.GetValueOrDefault();
					flag = hasValue;
				}
				else
				{
					flag = false;
					num2 = 0;
				}
				return flag && num2 == mysekaiSiteLevelId;
			}
			global::CP.LogUtility.LogError($"masterMysekaiSiteLevel is null. id: {mysekaiSiteLevelId}");
			return false;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask OpenMysekaiSiteLevelReleaseDialogAsync(int mysekaiSiteLevelId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(mysekaiSiteLevelId);
			if (masterMysekaiSiteLevel != null)
			{
				global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(masterMysekaiSiteLevel.mysekaiSiteId);
				if (masterMysekaiSite != null)
				{
					switch (masterMysekaiSite.SiteCategory)
					{
					case global::Sekai.MysekaiSiteCategory.housing_home:
						await OpenMysekaiRankReleaseDialogAsync(masterMysekaiSiteLevel, global::Sekai.MysekaiReleaseConditionType.home_site_size_expand, ct);
						break;
					case global::Sekai.MysekaiSiteCategory.housing_room:
						if (IsReleaseSite(mysekaiSiteLevelId))
						{
							string empty = string.Empty;
							await OpenMysekaiRankReleaseDialogAsync(global::Sekai.MysekaiReleaseConditionType.myroom_site_release_new_floor, empty, empty, ct);
						}
						else
						{
							await OpenMysekaiRankReleaseDialogAsync(masterMysekaiSiteLevel, global::Sekai.MysekaiReleaseConditionType.myroom_site_size_expand, ct);
						}
						break;
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"masterMysekaiSite is null. id: {masterMysekaiSiteLevel.mysekaiSiteId}");
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"masterMysekaiSiteLevel is null. id: {mysekaiSiteLevelId}");
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask OpenMysekaiFixturePutLimitReleaseDialogAsync(global::Sekai.ApiData.MasterMysekaiRankRelease rankRelease, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel masterMysekaiFixturePutLimitLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixturePutLimitLevel(rankRelease.externalId);
			if (masterMysekaiFixturePutLimitLevel != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel masterMysekaiFixturePutLimitLevelFromMysekaiRankRelease = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixturePutLimitLevelFromMysekaiRankRelease(rankRelease.mysekaiRank + -1, masterMysekaiFixturePutLimitLevel.SiteCategory);
				if (masterMysekaiFixturePutLimitLevelFromMysekaiRankRelease != null)
				{
					await OpenMysekaiRankReleaseDialogAsync((masterMysekaiFixturePutLimitLevel.SiteCategory != global::Sekai.MysekaiSiteCategory.housing_room) ? "item_fixture_joint_release_put_limit" : "item_fixture_release_put_limit", global::Sekai.WordingManager.Get((masterMysekaiFixturePutLimitLevel.SiteCategory != global::Sekai.MysekaiSiteCategory.housing_room) ? "MSG_MYSEKAI_FIXTURE_HOME_LAYOUT_COST_UP" : "MSG_MYSEKAI_FIXTURE_MYROOM_LAYOUT_COST_UP"), masterMysekaiFixturePutLimitLevelFromMysekaiRankRelease.putCostLimit.ToString(), masterMysekaiFixturePutLimitLevel.putCostLimit.ToString(), ct);
				}
				else
				{
					global::CP.LogUtility.LogError($"MysekaiFixturePutLimitLevelが存在しません. mysekaiRank:{rankRelease.mysekaiRank + -1}");
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"MysekaiFixturePutLimitLevelが存在しません. id:{rankRelease.externalId}");
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask OpenMysekaiRankReleaseDialogAsync(global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel, global::Sekai.MysekaiReleaseConditionType releaseConditionType, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await OpenMysekaiRankReleaseDialogAsync(releaseConditionType, GetSiteLayoutSizeFormat(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetPrevMasterMysekaiSiteLevel(masterMysekaiSiteLevel.id)?.id ?? 0, MysekaiLayoutType.floor), GetSiteLayoutSizeFormat(masterMysekaiSiteLevel.id, MysekaiLayoutType.floor), ct);
		}

		private static string GetSiteLayoutSizeFormat(int siteLevelId, MysekaiLayoutType layoutType)
		{
			global::Sekai.ApiData.MasterMysekaiSiteLayout masterMysekaiSiteLayout = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLayout(siteLevelId, layoutType);
			if (masterMysekaiSiteLayout != null)
			{
				object[] array = new object[2] { masterMysekaiSiteLayout.width, null };
				object obj = masterMysekaiSiteLayout.depth;
				if (obj != null)
				{
					array[1] = obj;
					return global::Sekai.WordingManager.GetFormat("FORMAT_MYSEKAI_SITE_LAYOUT_SIZE", array);
				}
				array[1] = obj;
				return global::Sekai.WordingManager.GetFormat("FORMAT_MYSEKAI_SITE_LAYOUT_SIZE", array);
			}
			global::CP.LogUtility.LogError("masterMysekaiSiteLayout is null. " + (int)siteLevelId + " " + layoutType);
			return string.Empty;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask OpenMysekaiRankReleaseDialogAsync(global::Sekai.MysekaiReleaseConditionType conditionType, string before, string after, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.MasterMysekaiReleaseConditionIcon masterMysekaiReleaseConditionIcon = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiReleaseConditionIcon(conditionType);
			if (masterMysekaiReleaseConditionIcon != null)
			{
				await OpenMysekaiRankReleaseDialogAsync(masterMysekaiReleaseConditionIcon.assetbundleName, GetMysekaiRankReleaseMessage(conditionType), before, after, ct);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask OpenMysekaiRankReleaseDialogAsync(string iconName, string description, string before, string after, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			bool isFinished = false;
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiPlayerStatusUpdateDialog>(null, () =>
			{
				isFinished = true;
			}, allowCloseExternal: true, global::Sekai.DialogType.MysekaiPlayerStatusUpdateDialog).Setup(new MysekaiPlayerStatusUpdateDialog.ViewData(global::Sekai.AssetBundleNames.GetMysekaiPlayerStatusThumbnail(iconName), iconName, description, before, after));
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
		}

		public static async global::Cysharp.Threading.Tasks.UniTask OpenMysekaiNewHarvestReleaseDialogAsync(int siteId, global::System.Threading.CancellationToken cancellationToken)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteId);
			if (masterMysekaiSite != null)
			{
				string name = masterMysekaiSite.name;
				string format = global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_OPEN_SITE_MESSAGE", name);
				bool isFishished = false;
				global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiNewHarvestSiteOpenDialog>(null, () =>
				{
					isFishished = true;
				}, allowCloseExternal: true, global::Sekai.DialogType.MysekaiNewHarvestSiteOpenDialog).Setup(new MysekaiNewHarvestSiteOpenDialog.ViewData("mysekai/site/sitemap/texture", $"img_harvest_site_{siteId}", format));
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFishished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken).SuppressCancellationThrow();
			}
			else
			{
				global::CP.LogUtility.LogError($"masterMysekaiSite is null. id: {siteId}");
			}
		}

		public static global::Sekai.UIPartsThumbnail CreateMysekaiRankReleaseThumbnail(global::Sekai.MysekaiReleaseConditionType conditionType, global::UnityEngine.Transform parent)
		{
			string assetbundleName = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiReleaseConditionIcon(conditionType).assetbundleName;
			return CreateMysekaiRankThumbnail(global::Sekai.AssetBundleNames.GetMysekaiPlayerStatusThumbnail(assetbundleName), assetbundleName, parent);
		}

		public static global::Sekai.UIPartsThumbnail CreateMysekaiRankThumbnail(string assetbundleName, string fileName, global::UnityEngine.Transform parent)
		{
			global::Sekai.UIPartsItemThumbnail uIPartsItemThumbnail = global::CP.GameObjectUtility.Instantiate<global::Sekai.UIPartsItemThumbnail>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/UIPartsItemThumbnail"), parent);
			uIPartsItemThumbnail.Setup(assetbundleName, fileName);
			uIPartsItemThumbnail.Interactable = false;
			return uIPartsItemThumbnail;
		}

		public static global::System.Collections.Generic.Dictionary<int, global::Sekai.MysekaiReleaseConditionType[]> CreateMysekaiRankReleaseDataList()
		{
			try
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiRanks.ToDictionary((global::Sekai.ApiData.MasterMysekaiRank x) => x.id, GetMysekaiReleaseConditionTypes);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return null;
			}
		}

		public static global::Sekai.MysekaiReleaseConditionType[] GetMysekaiReleaseConditionTypes(global::Sekai.ApiData.MasterMysekaiRank masterMysekaiRank)
		{
			try
			{
				return global::System.Linq.Enumerable.Select(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRankReleases(masterMysekaiRank.id), GetMysekaiReleaseConditionType).ToArray();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return null;
			}
		}

		private static global::Sekai.MysekaiReleaseConditionType GetMysekaiReleaseConditionType(global::Sekai.ApiData.MasterMysekaiRankRelease masterMysekaiRankRelease)
		{
			global::Sekai.MysekaiRankReleaseType mysekaiRankReleaseType = masterMysekaiRankRelease.MysekaiRankReleaseType;
			if (mysekaiRankReleaseType != global::Sekai.MysekaiRankReleaseType.mysekai_fixture_put_limit)
			{
				object actualValue;
				string paramName;
				if (mysekaiRankReleaseType == global::Sekai.MysekaiRankReleaseType.mysekai_site_level)
				{
					global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(masterMysekaiRankRelease.externalId);
					global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(masterMysekaiSiteLevel.mysekaiSiteId);
					global::Sekai.MysekaiSiteCategory siteCategory = masterMysekaiSite.SiteCategory;
					if ((uint)siteCategory <= 3u)
					{
						switch (siteCategory)
						{
						case global::Sekai.MysekaiSiteCategory.harvest:
							return global::Sekai.MysekaiReleaseConditionType.harvest_site_release_new_site;
						case global::Sekai.MysekaiSiteCategory.delivery:
							break;
						case global::Sekai.MysekaiSiteCategory.housing_room:
							return (!IsReleaseSite(masterMysekaiSiteLevel.id)) ? global::Sekai.MysekaiReleaseConditionType.myroom_site_size_expand : global::Sekai.MysekaiReleaseConditionType.myroom_site_release_new_floor;
						default:
							return global::Sekai.MysekaiReleaseConditionType.home_site_size_expand;
						}
						global::CP.LogUtility.LogError("納品サイトでのマイセカイランク解放は未実装です。");
						actualValue = masterMysekaiSite.SiteCategory;
						paramName = "SiteCategory";
					}
					else
					{
						actualValue = masterMysekaiSite.SiteCategory;
						paramName = "SiteCategory";
					}
				}
				else
				{
					actualValue = masterMysekaiRankRelease.MysekaiRankReleaseType;
					paramName = "MysekaiRankReleaseType";
				}
				throw new global::System.ArgumentOutOfRangeException(paramName, actualValue, null);
			}
			return global::Sekai.MysekaiReleaseConditionType.mysekai_fixture_release_put_limit;
		}

		public static string GetMysekaiRankReleaseMessage(global::Sekai.MysekaiReleaseConditionType conditionType)
		{
			if ((uint)conditionType <= 4u)
			{
				return global::Sekai.WordingManager.Get(conditionType switch
				{
					global::Sekai.MysekaiReleaseConditionType.mysekai_fixture_release_put_limit => "MSG_MYSEKAI_FIXTURE_RELEASE_PUT_LIMIT", 
					global::Sekai.MysekaiReleaseConditionType.harvest_site_release_new_site => "MSG_HARVST_SITE_RELEASE_NEW_SITE", 
					global::Sekai.MysekaiReleaseConditionType.myroom_site_release_new_floor => "MSG_MYROOM_SITE_RELEASE_NEW_FLOOR", 
					global::Sekai.MysekaiReleaseConditionType.myroom_site_size_expand => "MSG_MYROOM_SITE_SIZE_EXPAND", 
					_ => "MSG_HOME_SITE_SIZE_EXPAND", 
				});
			}
			return string.Empty;
		}

		public static string GetMysekaiRankReleaseWord(global::Sekai.MysekaiReleaseConditionType conditionType)
		{
			if ((uint)conditionType <= 4u)
			{
				return global::Sekai.WordingManager.Get(conditionType switch
				{
					global::Sekai.MysekaiReleaseConditionType.mysekai_fixture_release_put_limit => "WORD_MYSEKAI_FIXTURE_TOTAL_PUT_COST", 
					global::Sekai.MysekaiReleaseConditionType.harvest_site_release_new_site => "WORD_HARVST_SITE_RELEASE_NEW_SITE", 
					global::Sekai.MysekaiReleaseConditionType.myroom_site_release_new_floor => "WORD_MYROOM_SITE_RELEASE_NEW_FLOOR", 
					global::Sekai.MysekaiReleaseConditionType.myroom_site_size_expand => "WORD_MYROOM_SITE_SIZE_EXPAND", 
					_ => "WORD_HOME_SITE_SIZE_EXPAND", 
				});
			}
			throw new global::System.ArgumentOutOfRangeException("conditionType", conditionType, null);
		}
	}
}
