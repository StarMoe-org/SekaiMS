using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class SiteLayoutLoader
	{
		private const int LOAD_INTERVAL = 32;

		private static readonly MysekaiLayoutType[] FloorTargetLayoutType = new MysekaiLayoutType[3]
		{
			MysekaiLayoutType.floor,
			MysekaiLayoutType.rug,
			MysekaiLayoutType.road
		};

		private static readonly MysekaiLayoutType[] WallTargetLayoutType = new MysekaiLayoutType[4]
		{
			MysekaiLayoutType.wall_front,
			MysekaiLayoutType.wall_back,
			MysekaiLayoutType.wall_right,
			MysekaiLayoutType.wall_left
		};

		public static async global::Cysharp.Threading.Tasks.UniTask LoadPlayerLayoutDataAsync(MysekaiSiteView view, MysekaiSiteModel model)
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(model.SiteId);
			if (userMysekaiSiteHousingLayout != null)
			{
				await LoadLayoutData(view, model, userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ReloadPlayerLayoutDataAsyncAll()
		{
			ISiteController[] array = global::System.Linq.Enumerable.ToArray((global::System.Collections.Generic.List<global::Sekai.Mysekai.ISiteController>)global::Sekai.Mysekai.Site.SiteManager.Instance.GetSiteControllerAll());
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					ISiteController siteController = array[(nint)num];
					siteController.SiteView.RemoveFixtureAll();
					siteController.SiteModel.ClearAllTileData();
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			ISiteController[] array2 = array;
			int num3 = 0;
			int num4 = 0;
			long num5 = 0L;
			while (true)
			{
				ISiteController[] array3 = array2;
				if (num4 >= array3.Length)
				{
					break;
				}
				ISiteController siteController2 = array3[(nint)num5];
				await ReloadPlayerLayoutDataAsync(siteController2.SiteView, siteController2.SiteModel);
				siteController2.RebuildNavMeshSurface();
				int num6 = num3;
				num3 = num6 + 1;
				num4 = num6 + 1;
				num5 = (uint)(num6 + 1);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.SyncByUserData();
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ReloadPlayerLayoutDataAsyncBy(global::Sekai.MysekaiSiteType siteType)
		{
			ISiteController siteController = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(siteType);
			ISiteController siteController2 = siteController;
			if (siteController2 != null)
			{
				await ReloadPlayerLayoutDataAsync(siteController2.SiteView, siteController.SiteModel);
				siteController.RebuildNavMeshSurface();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.SyncByUserData();
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ReloadPlayerLayoutDataAsync(MysekaiSiteView view, MysekaiSiteModel model)
		{
			await LoadPlayerLayoutDataAsync(view, model);
			foreach (FixtureController cachedFixture in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetCachedFixtureList())
			{
				cachedFixture.Dispose();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ClearCachedFixtureData();
			if (model.IsIndoor)
			{
				await global::Sekai.Mysekai.Site.SiteManager.SetupRoom(view, model);
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask LoadLayoutData(MysekaiSiteView view, MysekaiSiteModel model, global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> targetLayoutList)
		{
			model.ClearAllTileData();
			view.RemoveFixtureAll();
			global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> list = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask>();
			foreach (global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData targetLayout in targetLayoutList)
			{
				if (global::System.Linq.Enumerable.Contains(value: targetLayout.LayoutType, source: FloorTargetLayoutType))
				{
					list.Add(PutFloorFixtureAll(targetLayout, view, model));
				}
				else if (global::System.Linq.Enumerable.Contains(value: targetLayout.LayoutType, source: WallTargetLayoutType))
				{
					list.Add(PutWallFixtureAll(targetLayout, view, model));
				}
			}
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(list);
			view.ShowFixtureAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.UpdateMotionAreaOverlapState(model.SiteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.UpdateCutsceneAreaWithinGridAll(model.SiteType);
			SiteLayoutUtility.UpdateConnectFence(model.SiteId);
			SiteLayoutUtility.UpdateConnectRoad(model.SiteId);
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutFloorFixtureAll(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			await PutFloorFixtureCaseNormal(layoutData, view, model);
			global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> list = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask>();
			list.Add(PutCanvasFixtureCaseNormal(layoutData, view, model));
			list.Add(PutFloorFixtureCaseGrowingPlant(layoutData, view, model));
			list.Add(PutFloorFixtureCaseCollection(layoutData, view, model));
			list.Add(PutFloorFixtureCasePenlight(layoutData, view, model));
			list.Add(PutFloorFixtureCaseHonor(layoutData, view, model));
			list.Add(PutFloorFixtureCaseBondsHonor(layoutData, view, model));
			list.Add(PutFloorFixtureCasePhoto(layoutData, view, model));
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(list);
			SetupStackedFixtures(view, model, layoutData);
		}

		private static void SetupStackedFixtures(MysekaiSiteView view, MysekaiSiteModel siteModel, global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData)
		{
			FixtureController[] array = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture().ToArray();
			int num = array.Length;
			if (num + -1 < 0)
			{
				return;
			}
			long num2 = (uint)(num + -1);
			uint num3 = (uint)(num + -1);
			int num4;
			while (true)
			{
				SetupStackedFixture(siteModel, layoutData, array[(nint)num2]);
				num4 = array.Length;
				if ((int)num3 + -1 < 0)
				{
					break;
				}
				num2 = (uint)((int)num3 + -1);
				num3 += uint.MaxValue;
			}
			if (num4 < 1)
			{
				return;
			}
			long num5 = 0L;
			while (true)
			{
				RemoveFloatingFixture(view, siteModel, layoutData, array[(nint)num5]);
				if (num5 + 1L >= array.Length)
				{
					break;
				}
				num5++;
			}
		}

		private static void SetupStackedFixture(MysekaiSiteModel siteModel, global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, FixtureController fixture)
		{
			if (fixture.LayoutData.LayoutType != layoutData.LayoutType || fixture.LocatedSiteType != siteModel.SiteType || !MysekaiFixtureUtility.IsPutTarget(fixture.FixtureId) || fixture.Center.Y < 1)
			{
				return;
			}
			TileData tileData = siteModel.GetTileData(gridPosition: fixture.LayoutData.Min + GridPosition.Down, layoutType: layoutData.LayoutType);
			if (!tileData.IsNull && tileData.IsExists)
			{
				FixtureController fixture2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tileData.UId);
				if (fixture2 != null)
				{
					fixture2.AddStackFixtureUid(fixture.UId);
					fixture.SetUnderFixtureUid(fixture2.UId);
				}
			}
		}

		private static void RemoveFloatingFixture(MysekaiSiteView view, MysekaiSiteModel siteModel, global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, FixtureController fixture)
		{
			if (fixture.LayoutData.LayoutType == layoutData.LayoutType && fixture.LocatedSiteType == siteModel.SiteType && MysekaiFixtureUtility.IsPutTarget(fixture.FixtureId) && fixture.Center.Y >= 1)
			{
				TileData tileData = siteModel.GetTileData(gridPosition: fixture.LayoutData.Min + GridPosition.Down, layoutType: layoutData.LayoutType);
				if (!tileData.IsNull && !tileData.IsExists)
				{
					RemoveStackFixtures(view, siteModel, layoutData, fixture);
					RemoveFixture(view, siteModel, layoutData, fixture);
				}
			}
		}

		private static void RemoveStackFixtures(MysekaiSiteView view, MysekaiSiteModel siteModel, global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, FixtureController fixture)
		{
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> stackFixtureUidList = fixture.GetStackFixtureUidList();
			if (stackFixtureUidList.IsNullOrEmpty())
			{
				return;
			}
			foreach (MysekaiUniqueID item in stackFixtureUidList)
			{
				FixtureController fixture2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(item);
				if (fixture2 != null)
				{
					RemoveFixture(view, siteModel, layoutData, fixture2);
				}
			}
		}

		private static void RemoveFixture(MysekaiSiteView view, MysekaiSiteModel siteModel, global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, FixtureController fixture)
		{
			siteModel.RemoveTileData(layoutData.LayoutType, fixture.UId);
			view.RemoveFixture(fixture.UId);
			layoutData.RemoveFixture(fixture.UId.ToString());
			fixture.Dispose();
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutFloorFixtureCaseNormal(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			_ = global::UnityEngine.Time.realtimeSinceStartup;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>(layoutData.mysekaiFixtures);
			list.Sort((global::Sekai.ApiData.UserMysekaiFixtureLayout a, global::Sekai.ApiData.UserMysekaiFixtureLayout b) =>
			{
				global::Sekai.ApiData.UserMysekaiFixturePosition position = a.position;
				if (position == null)
				{
					throw new global::System.NullReferenceException();
				}
				int y = b.position.y;
				return position.y.CompareTo(y);
			});
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>.Enumerator enumerator = list.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiFixtureLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>.Enumerator)enumerator).Current;
					MysekaiLayoutType putLayoutType = MysekaiFixtureUtility.GetPutLayoutType(fixtureData.mysekaiFixtureId);
					MysekaiLayoutType layoutType = putLayoutType;
					if (putLayoutType == MysekaiLayoutType.none)
					{
						continue;
					}
					global::Sekai.ApiData.UserMysekaiFixtureLayout userMysekaiFixtureLayout = fixtureData;
					FixtureController fixtureController = await view.CreateFixture(userMysekaiFixtureLayout.mysekaiFixtureId, userMysekaiFixtureLayout.textureId, new MysekaiUniqueID(userMysekaiFixtureLayout.mysekaiUniqueId), layoutData.LayoutType);
					if (fixtureController == null)
					{
						AddDummyPutDataIfNeeded(fixtureData, layoutType, model);
						continue;
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
					Direction dir = MysekaiFixtureUtility.RotationToDirection(fixtureData.rotation);
					global::Sekai.MysekaiSiteType siteType = model.SiteType;
					fixtureController.SetupLayout(siteType, layoutData.LayoutType, fixtureData.position.ToGridPosition(), dir);
					if (MysekaiFixtureUtility.IsJoint(fixtureController.FixtureId))
					{
						model.AddJointData(layoutData.LayoutType, fixtureData.mysekaiFixtureId, fixtureController.UId, fixtureController.LayoutData);
					}
					else
					{
						model.AddTileData(layoutData.LayoutType, fixtureData.mysekaiFixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
					}
					int num = loadCount;
					loadCount = num + 1;
					if (num + 1 >= 32)
					{
						loadCount = 0;
						await global::Cysharp.Threading.Tasks.UniTask.Yield();
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			_ = global::UnityEngine.Time.realtimeSinceStartup;
		}

		private static void AddDummyPutDataIfNeeded(global::Sekai.ApiData.UserMysekaiFixtureLayout fixtureData, MysekaiLayoutType layoutType, MysekaiSiteModel model)
		{
			if (MysekaiFixtureUtility.IsGateFixture(fixtureData.mysekaiFixtureId) && MysekaiTutorialManager.IsTutorial)
			{
				model.AddTileData(layoutData: new FixtureLayoutData(gridSize: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureData.mysekaiFixtureId).GridSize, gridPosition: fixtureData.position.ToGridPosition(), direction: MysekaiFixtureUtility.RotationToDirection(fixtureData.rotation), layoutType: layoutType), layoutType: layoutType, fixtureId: fixtureData.mysekaiFixtureId, uId: new MysekaiUniqueID(fixtureData.mysekaiUniqueId), addUsingGridBoundList: null);
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutCanvasFixtureCaseNormal(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout>.Enumerator enumerator = layoutData.mysekaiCanvases.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCanvasLayout canvasData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout>.Enumerator)enumerator).Current;
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(canvasData.mysekaiFixtureId);
					if (masterFixture == null)
					{
						continue;
					}
					int id = masterFixture.id;
					global::Sekai.ApiData.UserMysekaiCanvasLayout userMysekaiCanvasLayout = canvasData;
					int fixtureId = id;
					FixtureController fixtureController = await view.CreateCanvasFixture(assetBundleName: masterFixture.assetbundleName, fixtureId: userMysekaiCanvasLayout.mysekaiFixtureId, colorId: 1, cardId: userMysekaiCanvasLayout.cardId, layoutType: layoutData.LayoutType, uid: new MysekaiUniqueID(userMysekaiCanvasLayout.mysekaiUniqueId), isTraining: userMysekaiCanvasLayout.isSpecialTraining);
					if (fixtureController != null)
					{
						Direction dir = MysekaiFixtureUtility.RotationToDirection(canvasData.rotation);
						global::Sekai.MysekaiSiteType siteType = model.SiteType;
						fixtureController.SetupLayout(siteType, layoutData.LayoutType, canvasData.position.ToGridPosition(), dir);
						model.AddTileData(layoutData.LayoutType, fixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutFloorFixtureCaseGrowingPlant(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout>.Enumerator enumerator = layoutData.mysekaiGrowingPlants.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiGrowingPlantLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout>.Enumerator)enumerator).Current;
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureData.mysekaiFixtureId) == null)
					{
						continue;
					}
					global::Sekai.ApiData.UserMysekaiGrowingPlantLayout userMysekaiGrowingPlantLayout = fixtureData;
					FixtureController fixtureController = await view.CreateFixture(userMysekaiGrowingPlantLayout.mysekaiFixtureId, 1, new MysekaiUniqueID(userMysekaiGrowingPlantLayout.mysekaiUniqueId), layoutData.LayoutType);
					if (fixtureController != null)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
						Direction dir = MysekaiFixtureUtility.RotationToDirection(fixtureData.rotation);
						global::Sekai.MysekaiSiteType siteType = model.SiteType;
						fixtureController.SetupLayout(siteType, layoutData.LayoutType, fixtureData.position.ToGridPosition(), dir);
						model.AddTileData(layoutData.LayoutType, fixtureData.mysekaiFixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutFloorFixtureCaseCollection(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>.Enumerator enumerator = layoutData.mysekaiCustomFixtureCollections.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>.Enumerator)enumerator).Current;
					int mysekaiCustomFixtureId = fixtureData.mysekaiCustomFixtureId;
					global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(mysekaiCustomFixtureId);
					if (masterCustomFixture == null)
					{
						continue;
					}
					int mysekaiFixtureId = masterCustomFixture.mysekaiFixtureId;
					global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout userMysekaiCustomFixtureCollectionLayout = fixtureData;
					int fixtureId = mysekaiFixtureId;
					FixtureController fixtureController = await view.CreateCustomizedFixture(mysekaiFixtureId, userMysekaiCustomFixtureCollectionLayout.customProfileResourceId, mysekaiCustomFixtureId, layoutData.LayoutType, new MysekaiUniqueID(userMysekaiCustomFixtureCollectionLayout.mysekaiUniqueId));
					if (fixtureController != null)
					{
						Direction dir = MysekaiFixtureUtility.RotationToDirection(fixtureData.rotation);
						global::Sekai.MysekaiSiteType siteType = model.SiteType;
						fixtureController.SetupLayout(siteType, layoutData.LayoutType, fixtureData.position.ToGridPosition(), dir);
						fixtureController.RotateCustomFixtureAttach(fixtureData.ornamentRotation);
						model.AddTileData(layoutData.LayoutType, fixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutFloorFixtureCasePenlight(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout>.Enumerator enumerator = layoutData.mysekaiCustomFixturePenlights.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout>.Enumerator)enumerator).Current;
					int mysekaiCustomFixtureId = fixtureData.mysekaiCustomFixtureId;
					global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(mysekaiCustomFixtureId);
					if (masterCustomFixture == null)
					{
						continue;
					}
					int mysekaiFixtureId = masterCustomFixture.mysekaiFixtureId;
					global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout userMysekaiCustomFixturePenlightLayout = fixtureData;
					int fixtureId = mysekaiFixtureId;
					FixtureController fixtureController = await view.CreateCustomizedFixture(mysekaiFixtureId, userMysekaiCustomFixturePenlightLayout.penlightId, mysekaiCustomFixtureId, layoutData.LayoutType, new MysekaiUniqueID(userMysekaiCustomFixturePenlightLayout.mysekaiUniqueId));
					if (fixtureController != null)
					{
						Direction dir = MysekaiFixtureUtility.RotationToDirection(fixtureData.rotation);
						global::Sekai.MysekaiSiteType siteType = model.SiteType;
						fixtureController.SetupLayout(siteType, layoutData.LayoutType, fixtureData.position.ToGridPosition(), dir);
						fixtureController.RotateCustomFixtureAttach(fixtureData.ornamentRotation);
						model.AddTileData(layoutData.LayoutType, fixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutFloorFixtureCaseHonor(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout>.Enumerator enumerator = layoutData.mysekaiCustomFixtureHonors.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout>.Enumerator)enumerator).Current;
					global::Sekai.MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(fixtureData.honorId);
					global::Sekai.HonorUtility.ViewData viewData = ((!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner()) ? new global::Sekai.HonorUtility.ViewData(masterHonor, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.MysekaiOtherPlayerRoomEntryModel.GetUserHonor(masterHonor.id)) : new global::Sekai.HonorUtility.ViewData(masterHonor));
					global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(fixtureData.mysekaiCustomFixtureId);
					if (masterCustomFixture != null)
					{
						int missionProgress = global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(viewData.MasterData, viewData.UserHonorMissions);
						global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout userMysekaiCustomFixtureHonorLayout = fixtureData;
						global::Sekai.UserHonor userData = viewData.UserData;
						global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
						int mysekaiCustomFixtureId = userMysekaiCustomFixtureHonorLayout.mysekaiCustomFixtureId;
						int honorId = userMysekaiCustomFixtureHonorLayout.honorId;
						string mysekaiUniqueId = userMysekaiCustomFixtureHonorLayout.mysekaiUniqueId;
						int level = userData.level;
						int mysekaiFixtureId = masterMysekaiCustomFixture.mysekaiFixtureId;
						MysekaiLayoutType layoutType = layoutData.LayoutType;
						MysekaiUniqueID uid = new MysekaiUniqueID(mysekaiUniqueId);
						global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout userMysekaiCustomFixtureHonorLayout2 = fixtureData;
						FixtureController fixtureController = await view.CreateCustomizedHonorFixture(honorWordId: ((int?)userMysekaiCustomFixtureHonorLayout2.honorWordId).GetValueOrDefault(), customFixtureId: mysekaiCustomFixtureId, resourceId: honorId, honorLevel: level, missionProgress: missionProgress, fixtureID: mysekaiFixtureId, layoutType: layoutType, uid: uid, token: default, honorBackgroundId: ((int?)userMysekaiCustomFixtureHonorLayout2.honorBackgroundId).GetValueOrDefault());
						Direction dir = MysekaiFixtureUtility.RotationToDirection(fixtureData.rotation);
						global::Sekai.MysekaiSiteType siteType = model.SiteType;
						fixtureController.SetupLayout(siteType, layoutData.LayoutType, fixtureData.position.ToGridPosition(), dir);
						model.AddTileData(layoutData.LayoutType, masterCustomFixture.mysekaiFixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutFloorFixtureCaseBondsHonor(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout>.Enumerator enumerator = layoutData.mysekaiCustomFixtureBondsHonors.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout>.Enumerator)enumerator).Current;
					global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(fixtureData.mysekaiCustomFixtureId);
					if (masterCustomFixture == null)
					{
						continue;
					}
					global::Sekai.MasterBondsHonor masterBondsHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(fixtureData.bondsHonorId);
					if (masterBondsHonor != null)
					{
						global::Sekai.HonorUtility.ViewData viewData = ((!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner()) ? new global::Sekai.HonorUtility.ViewData(masterBondsHonor, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.MysekaiOtherPlayerRoomEntryModel.GetUserBondsHonor(masterBondsHonor.id)) : new global::Sekai.HonorUtility.ViewData(masterBondsHonor));
						global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout userMysekaiCustomFixtureBondsHonorLayout = fixtureData;
						if (userMysekaiCustomFixtureBondsHonorLayout == null)
						{
							throw new global::System.NullReferenceException();
						}
						FixtureController fixtureController = await view.CreateCustomizedBondsHonorFixture(userMysekaiCustomFixtureBondsHonorLayout.mysekaiCustomFixtureId, userMysekaiCustomFixtureBondsHonorLayout.bondsHonorId, viewData.BondsUserData.level, userMysekaiCustomFixtureBondsHonorLayout.bondsHonorWordId, global::Sekai.BondsUtility.GetBondsHonorViewType(userMysekaiCustomFixtureBondsHonorLayout.isInverse, userMysekaiCustomFixtureBondsHonorLayout.isUnitVirtualSinger), masterCustomFixture.mysekaiFixtureId, layoutData.LayoutType, new MysekaiUniqueID(fixtureData.mysekaiUniqueId), token);
						Direction dir = MysekaiFixtureUtility.RotationToDirection(fixtureData.rotation);
						global::Sekai.MysekaiSiteType siteType = model.SiteType;
						fixtureController.SetupLayout(siteType, layoutData.LayoutType, fixtureData.position.ToGridPosition(), dir);
						model.AddTileData(layoutData.LayoutType, masterCustomFixture.mysekaiFixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutFloorFixtureCasePhoto(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout>.Enumerator enumerator = layoutData.mysekaiCustomFixturePhotos.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout>.Enumerator)enumerator).Current;
					int mysekaiCustomFixtureId = fixtureData.mysekaiCustomFixtureId;
					global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(mysekaiCustomFixtureId);
					if (masterCustomFixture == null)
					{
						continue;
					}
					int fixtureId = masterCustomFixture.mysekaiFixtureId;
					global::Sekai.ApiData.UserMysekaiPhoto userMysekaiPhoto = MysekaiPhotoShotUtility.GetUserMysekaiPhoto().FirstOrDefault((global::Sekai.ApiData.UserMysekaiPhoto x) =>
					{
						global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout userMysekaiCustomFixturePhotoLayout2 = fixtureData;
						return x.seq == userMysekaiCustomFixturePhotoLayout2.userMysekaiPhotoSeq;
					});
					if (userMysekaiPhoto == null)
					{
						continue;
					}
					global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout userMysekaiCustomFixturePhotoLayout = fixtureData;
					FixtureController fixtureController = await view.CreateCustomizedPhotoFixture(fixtureId, mysekaiCustomFixtureId, userMysekaiPhoto.imagePath, userMysekaiCustomFixturePhotoLayout.userMysekaiPhotoSeq, userMysekaiPhoto.mysekaiPhotoDecorationId, layoutData.LayoutType, new MysekaiUniqueID(userMysekaiCustomFixturePhotoLayout.mysekaiUniqueId), token);
					if (fixtureController != null)
					{
						Direction dir = MysekaiFixtureUtility.RotationToDirection(fixtureData.rotation);
						global::Sekai.MysekaiSiteType siteType = model.SiteType;
						fixtureController.SetupLayout(siteType, layoutData.LayoutType, fixtureData.position.ToGridPosition(), dir);
						model.AddTileData(layoutData.LayoutType, fixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutWallFixtureAll(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			await PutWallNormalFixture(layoutData, view, model);
			await PutWallCustomFixtureCollection(layoutData, view, model);
			await PutWallCustomFixturePenlight(layoutData, view, model);
			await PutWallCustomFixtureHonor(layoutData, view, model);
			await PutWallCustomFixtureBondsHonor(layoutData, view, model);
			await PutWallCustomFixtureRecordJacket(layoutData, view, model);
			await PutWallCustomFixtureCanvas(layoutData, view, model);
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutWallNormalFixture(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>.Enumerator enumerator = layoutData.mysekaiFixtures.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiFixtureLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>.Enumerator)enumerator).Current;
					global::Sekai.ApiData.UserMysekaiFixtureLayout userMysekaiFixtureLayout = fixtureData;
					FixtureController fixtureController = await view.CreateFixture(userMysekaiFixtureLayout.mysekaiFixtureId, userMysekaiFixtureLayout.textureId, new MysekaiUniqueID(userMysekaiFixtureLayout.mysekaiUniqueId), layoutData.LayoutType);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
					fixtureController.LayoutData.SetLayoutType(layoutData.LayoutType);
					fixtureController.SetupLayout(gridPosition: FieldUtility.ConvertWallPositionToPosition(layoutData.LayoutType, fixtureData.position.ToGridPosition(), model.SiteId), dir: SiteLayoutUtility.GetDirectionFromLayerType(layoutData.LayoutType), modelSiteType: model.SiteType, layoutDataLayoutType: layoutData.LayoutType);
					model.AddTileData(layoutData.LayoutType, fixtureController.FixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
					int num = loadCount;
					loadCount = num + 1;
					if (num + 1 >= 32)
					{
						loadCount = 0;
						await global::Cysharp.Threading.Tasks.UniTask.Yield();
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutWallCustomFixtureCollection(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>.Enumerator enumerator = layoutData.mysekaiCustomFixtureCollections.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>.Enumerator)enumerator).Current;
					int mysekaiCustomFixtureId = fixtureData.mysekaiCustomFixtureId;
					global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(mysekaiCustomFixtureId);
					if (masterCustomFixture == null)
					{
						continue;
					}
					FixtureController fixtureController = await view.CreateCustomizedFixture(masterCustomFixture.mysekaiFixtureId, fixtureData.customProfileResourceId, mysekaiCustomFixtureId, layoutData.LayoutType);
					if (fixtureController != null)
					{
						fixtureController.LayoutData.SetLayoutType(layoutData.LayoutType);
						fixtureController.SetupLayout(gridPosition: FieldUtility.ConvertWallPositionToPosition(layoutData.LayoutType, fixtureData.position.ToGridPosition(), model.SiteId), dir: SiteLayoutUtility.GetDirectionFromLayerType(layoutData.LayoutType), modelSiteType: model.SiteType, layoutDataLayoutType: layoutData.LayoutType);
						model.AddTileData(layoutData.LayoutType, fixtureController.FixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutWallCustomFixturePenlight(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout>.Enumerator enumerator = layoutData.mysekaiCustomFixturePenlights.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout>.Enumerator)enumerator).Current;
					int mysekaiCustomFixtureId = fixtureData.mysekaiCustomFixtureId;
					global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(mysekaiCustomFixtureId);
					if (masterCustomFixture == null)
					{
						continue;
					}
					FixtureController fixtureController = await view.CreateCustomizedFixture(masterCustomFixture.mysekaiFixtureId, fixtureData.penlightId, mysekaiCustomFixtureId, layoutData.LayoutType);
					if (fixtureController != null)
					{
						fixtureController.LayoutData.SetLayoutType(layoutData.LayoutType);
						fixtureController.SetupLayout(gridPosition: FieldUtility.ConvertWallPositionToPosition(layoutData.LayoutType, fixtureData.position.ToGridPosition(), model.SiteId), dir: SiteLayoutUtility.GetDirectionFromLayerType(layoutData.LayoutType), modelSiteType: model.SiteType, layoutDataLayoutType: layoutData.LayoutType);
						model.AddTileData(layoutData.LayoutType, fixtureController.FixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutWallCustomFixtureHonor(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model)
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout>.Enumerator enumerator = layoutData.mysekaiCustomFixtureHonors.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout>.Enumerator)enumerator).Current;
					global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(fixtureData.mysekaiCustomFixtureId);
					if (masterCustomFixture == null)
					{
						continue;
					}
					global::Sekai.MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(fixtureData.honorId);
					if (masterHonor != null)
					{
						global::Sekai.HonorUtility.ViewData viewData = ((!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner()) ? new global::Sekai.HonorUtility.ViewData(masterHonor, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.MysekaiOtherPlayerRoomEntryModel.GetUserHonor(masterHonor.id)) : new global::Sekai.HonorUtility.ViewData(masterHonor));
						int missionProgress = global::Sekai.HonorUtility.TryFindUserHonorMissionProgress(viewData.MasterData, viewData.UserHonorMissions);
						global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout userMysekaiCustomFixtureHonorLayout = fixtureData;
						global::Sekai.UserHonor userData = viewData.UserData;
						global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
						FixtureController fixtureController = await view.CreateCustomizedHonorFixture(userMysekaiCustomFixtureHonorLayout.mysekaiCustomFixtureId, userMysekaiCustomFixtureHonorLayout.honorId, userData.level, fixtureID: masterMysekaiCustomFixture.mysekaiFixtureId, honorWordId: ((int?)userMysekaiCustomFixtureHonorLayout.honorWordId).GetValueOrDefault(), honorBackgroundId: ((int?)userMysekaiCustomFixtureHonorLayout.honorBackgroundId).GetValueOrDefault(), missionProgress: missionProgress, layoutType: layoutData.LayoutType);
						fixtureController.LayoutData.SetLayoutType(layoutData.LayoutType);
						fixtureController.SetupLayout(gridPosition: FieldUtility.ConvertWallPositionToPosition(layoutData.LayoutType, fixtureData.position.ToGridPosition(), model.SiteId), dir: SiteLayoutUtility.GetDirectionFromLayerType(layoutData.LayoutType), modelSiteType: model.SiteType, layoutDataLayoutType: layoutData.LayoutType);
						model.AddTileData(layoutData.LayoutType, masterCustomFixture.mysekaiFixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutWallCustomFixtureBondsHonor(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout>.Enumerator enumerator = layoutData.mysekaiCustomFixtureBondsHonors.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout fixtureData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout>.Enumerator)enumerator).Current;
					global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(fixtureData.mysekaiCustomFixtureId);
					if (masterCustomFixture == null)
					{
						continue;
					}
					global::Sekai.MasterBondsHonor masterBondsHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(fixtureData.bondsHonorId);
					if (masterBondsHonor != null)
					{
						global::Sekai.HonorUtility.ViewData viewData = ((!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner()) ? new global::Sekai.HonorUtility.ViewData(masterBondsHonor, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.MysekaiOtherPlayerRoomEntryModel.GetUserBondsHonor(masterBondsHonor.id)) : new global::Sekai.HonorUtility.ViewData(masterBondsHonor));
						global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout userMysekaiCustomFixtureBondsHonorLayout = fixtureData;
						FixtureController fixtureController = await view.CreateCustomizedBondsHonorFixture(userMysekaiCustomFixtureBondsHonorLayout.mysekaiCustomFixtureId, userMysekaiCustomFixtureBondsHonorLayout.bondsHonorId, viewData.BondsUserData.level, userMysekaiCustomFixtureBondsHonorLayout.bondsHonorWordId, global::Sekai.BondsUtility.GetBondsHonorViewType(userMysekaiCustomFixtureBondsHonorLayout.isInverse, userMysekaiCustomFixtureBondsHonorLayout.isUnitVirtualSinger), masterCustomFixture.mysekaiFixtureId, layoutData.LayoutType, token);
						fixtureController.LayoutData.SetLayoutType(layoutData.LayoutType);
						fixtureController.SetupLayout(gridPosition: FieldUtility.ConvertWallPositionToPosition(layoutData.LayoutType, fixtureData.position.ToGridPosition(), model.SiteId), dir: SiteLayoutUtility.GetDirectionFromLayerType(layoutData.LayoutType), modelSiteType: model.SiteType, layoutDataLayoutType: layoutData.LayoutType);
						model.AddTileData(layoutData.LayoutType, masterCustomFixture.mysekaiFixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutWallCustomFixtureRecordJacket(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model, global::System.Threading.CancellationToken tokken = default(global::System.Threading.CancellationToken))
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout>.Enumerator enumerator = layoutData.mysekaiCustomFixtureRecordJackets.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout recordJacketData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout>.Enumerator)enumerator).Current;
					global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(recordJacketData.mysekaiCustomFixtureId);
					if (masterCustomFixture != null)
					{
						global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout userMysekaiCustomFixtureRecordJacketLayout = recordJacketData;
						FixtureController fixtureController = await view.CreateCustomizedMusicRecordFixture(userMysekaiCustomFixtureRecordJacketLayout.mysekaiMusicRecordId, masterCustomFixture.mysekaiFixtureId, userMysekaiCustomFixtureRecordJacketLayout.mysekaiCustomFixtureId, userMysekaiCustomFixtureRecordJacketLayout.musicAssetVariantId, layoutData.LayoutType, tokken);
						fixtureController.LayoutData.SetLayoutType(layoutData.LayoutType);
						fixtureController.SetupLayout(gridPosition: FieldUtility.ConvertWallPositionToPosition(layoutData.LayoutType, recordJacketData.position.ToGridPosition(), model.SiteId), dir: SiteLayoutUtility.GetDirectionFromLayerType(layoutData.LayoutType), modelSiteType: model.SiteType, layoutDataLayoutType: layoutData.LayoutType);
						model.AddTileData(layoutData.LayoutType, fixtureController.FixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PutWallCustomFixtureCanvas(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layoutData, MysekaiSiteView view, MysekaiSiteModel model, global::System.Threading.CancellationToken tokken = default(global::System.Threading.CancellationToken))
		{
			int loadCount = 0;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout>.Enumerator enumerator = layoutData.mysekaiCanvases.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.UserMysekaiCanvasLayout canvasData = ((global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout>.Enumerator)enumerator).Current;
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(canvasData.mysekaiFixtureId);
					if (masterFixture != null)
					{
						global::Sekai.ApiData.UserMysekaiCanvasLayout userMysekaiCanvasLayout = canvasData;
						FixtureController fixtureController = await view.CreateCanvasFixture(assetBundleName: masterFixture.assetbundleName, fixtureId: userMysekaiCanvasLayout.mysekaiFixtureId, cardId: userMysekaiCanvasLayout.cardId, colorId: 1, layoutType: layoutData.LayoutType, isTraining: userMysekaiCanvasLayout.isSpecialTraining, token: tokken);
						fixtureController.LayoutData.SetLayoutType(layoutData.LayoutType);
						fixtureController.SetupLayout(gridPosition: FieldUtility.ConvertWallPositionToPosition(layoutData.LayoutType, canvasData.position.ToGridPosition(), model.SiteId), dir: SiteLayoutUtility.GetDirectionFromLayerType(layoutData.LayoutType), modelSiteType: model.SiteType, layoutDataLayoutType: layoutData.LayoutType);
						model.AddTileData(layoutData.LayoutType, fixtureController.FixtureId, fixtureController.UId, fixtureController.LayoutData, fixtureController.GetAddUsingGridBoundList());
						int num = loadCount;
						loadCount = num + 1;
						if (num + 1 >= 32)
						{
							loadCount = 0;
							await global::Cysharp.Threading.Tasks.UniTask.Yield();
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}
	}
}
