using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.ContentList;
using Sekai.Mysekai.Site;

namespace Sekai.Mysekai
{
	public static class SiteEditModeUtility
	{
		public static async global::Cysharp.Threading.Tasks.UniTask OpenScreenLayerSiteEditMode(SiteLayoutEditor siteLayoutEditor, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.SiteEditMode);
			if (!(await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.SiteEditMode), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow()))
			{
				ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
				if (layerComponent != null)
				{
					layerComponent.SetSiteLayoutEditor(siteLayoutEditor);
				}
			}
		}

		public static bool CanPutFixtureInCurrentSite(int fixtureId, int colorId)
		{
			MysekaiSiteModel mysekaiSiteModel = new MysekaiSiteModel(global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel);
			mysekaiSiteModel.AddLayoutedPutCostData(fixtureId, colorId, "");
			return mysekaiSiteModel.GetTotalLayoutedCost() <= (GetCurrentFixturePutLimitLevel()?.putCostLimit ?? 0);
		}

		public static int GetMaxPlaceableFixtureCountInCurrentSite(int fixtureId, int colorId)
		{
			ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
			if (currentSite != null)
			{
				if (currentSite.SiteModel == null)
				{
					return 0;
				}
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
				if (masterFixture == null)
				{
					return 0;
				}
				int remainingPutCost = GetRemainingPutCost(currentSite.SiteModel);
				if (remainingPutCost < 1)
				{
					return 0;
				}
				if (masterFixture.firstPutCost < 1)
				{
					return 0;
				}
				return global::System.Math.Min(CalculateMaxPlaceableCount(remainingPutCost, masterFixture, IsFixtureAlreadyPlaced(currentSite.SiteModel, fixtureId, colorId)), GetFixturePlaceableCount(fixtureId, colorId));
			}
			return 0;
		}

		private static int GetRemainingPutCost(MysekaiSiteModel siteModel)
		{
			int totalLayoutedCost = siteModel.GetTotalLayoutedCost();
			return (GetCurrentFixturePutLimitLevel()?.putCostLimit ?? 0) - totalLayoutedCost;
		}

		public static bool IsFixtureAlreadyPlaced(MysekaiSiteModel siteModel, int fixtureId, int colorId)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.LayoutedPutCostData>.Enumerator enumerator = siteModel.LayoutedPutCostDataList.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						flag = false;
						num = 5;
						break;
					}
					LayoutedPutCostData current = enumerator.Current;
					if (current.FixtureId != fixtureId || current.ColorId != colorId)
					{
						continue;
					}
					flag = current.UniqueIDList.Any();
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public static int GetCurrentTotalPutCostIncludingPlanning(int fixtureId, int colorId, int planningCount)
		{
			ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
			if (currentSite == null)
			{
				return 0;
			}
			if (currentSite.SiteModel == null)
			{
				return 0;
			}
			int totalLayoutedCost = currentSite.SiteModel.GetTotalLayoutedCost();
			return CalculatePlanningCost(currentSite.SiteModel, fixtureId, colorId, planningCount) + totalLayoutedCost;
		}

		private static int CalculatePlanningCost(MysekaiSiteModel siteModel, int fixtureId, int colorId, int planningCount)
		{
			if (planningCount >= 1)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
				if (masterFixture == null)
				{
					return 0;
				}
				return CalculatePlanningPutCostByPlacementStatus(siteModel, fixtureId, colorId, masterFixture, planningCount);
			}
			return 0;
		}

		private static int CalculatePlanningPutCostByPlacementStatus(MysekaiSiteModel siteModel, int fixtureId, int colorId, global::Sekai.ApiData.MasterMysekaiFixture masterFixture, int planningCount)
		{
			int num;
			if (IsFixtureAlreadyPlaced(siteModel, fixtureId, colorId))
			{
				num = masterFixture.secondPutCost * planningCount;
			}
			else
			{
				num = masterFixture.firstPutCost;
				if (planningCount >= 2)
				{
					num += masterFixture.secondPutCost * (planningCount + -1);
				}
			}
			return num;
		}

		public static void UpdateLayoutCountWithPlanning(global::Sekai.Mysekai.ContentList.ContentListType contentListType, int fixtureId, int colorId, int planningCount)
		{
			global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode)?.RefreshWithPlanning(contentListType, fixtureId, colorId, planningCount);
		}

		public static void UpdateRemainCount(int fixtureId, int colorId, int planningCount)
		{
			int fixturePlaceableCount = GetFixturePlaceableCount(fixtureId, colorId);
			global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode)?.UpdatePlanningQuantity(fixturePlaceableCount - planningCount);
		}

		private static int CalculateMaxPlaceableCount(int remainingCost, global::Sekai.ApiData.MasterMysekaiFixture masterFixture, bool isAlreadyPlaced)
		{
			int secondPutCost = masterFixture.secondPutCost;
			if (isAlreadyPlaced)
			{
				if (secondPutCost < 1)
				{
					return 0;
				}
				if (secondPutCost > remainingCost)
				{
					return 0;
				}
				int num = remainingCost;
				int num2 = secondPutCost;
				int num3 = num;
				return num2 switch
				{
					0 => 0, 
					-1 => -num3, 
					_ => num3 / num2, 
				};
			}
			int firstPutCost = masterFixture.firstPutCost;
			if (firstPutCost > remainingCost)
			{
				return 0;
			}
			if (secondPutCost < 1)
			{
				return 1;
			}
			if (remainingCost - firstPutCost < secondPutCost)
			{
				return 1;
			}
			int num4 = remainingCost - firstPutCost;
			int num5 = secondPutCost;
			int num6 = num4;
			return num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			} + 1;
		}

		private static int CalculateCountForAlreadyPlaced(int remainingPutCost, int secondPutCost)
		{
			if (secondPutCost < 1)
			{
				return 0;
			}
			if (remainingPutCost < secondPutCost)
			{
				return 0;
			}
			int num = remainingPutCost;
			int num2 = secondPutCost;
			int num3 = num;
			return num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			};
		}

		private static int CalculateCountForNewFixture(int remainingPutCost, int firstPutCost, int secondPutCost)
		{
			if (remainingPutCost < firstPutCost)
			{
				return 0;
			}
			if (secondPutCost < 1)
			{
				return 1;
			}
			if (remainingPutCost - firstPutCost < secondPutCost)
			{
				return 1;
			}
			int num = remainingPutCost - firstPutCost;
			int num2 = secondPutCost;
			int num3 = num;
			return num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			} + 1;
		}

		public static bool CanReplaceFixture(int addCost, int removeCost)
		{
			return addCost - removeCost + GetCurrentSiteTotalPutCost() <= (GetCurrentFixturePutLimitLevel()?.putCostLimit ?? 0);
		}

		public static int GetCurrentSiteTotalPutCost()
		{
			return global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().GetCurrentTotalPutCost();
		}

		public static int GetFixturePutLimitPutCost()
		{
			return GetCurrentFixturePutLimitLevel()?.putCostLimit ?? 0;
		}

		private static global::Sekai.ApiData.MasterMysekaiFixturePutLimitLevel GetCurrentFixturePutLimitLevel()
		{
			int mysekaiRank = MysekaiUtility.GetMysekaiRank();
			global::Sekai.MysekaiSiteCategory siteCategory = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteCategory;
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixturePutLimitLevelFromMysekaiRankRelease(mysekaiRank, siteCategory);
		}

		public static int GetFixturePlaceableCount(int fixtureId, int fixtureColorId)
		{
			global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(fixtureId, fixtureColorId);
			if (userMysekaiFixture == null)
			{
				return 0;
			}
			int fixturePlacedCount = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlacedCount(fixtureId, fixtureColorId);
			return userMysekaiFixture.quantity - fixturePlacedCount;
		}
	}
}
