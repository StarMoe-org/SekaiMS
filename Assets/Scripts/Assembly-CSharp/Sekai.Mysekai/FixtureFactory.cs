using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class FixtureFactory
	{
		private static readonly string BLOCK_FIXTURE_VIEW_MANAGER_PATH = "Mysekai/Prefabs/BlockFixture/BlockFixtureViewManager";

		public static void CreateBlockFixtureViewManager(global::UnityEngine.Transform parent)
		{
			BlockFixtureViewManager blockFixtureViewManager = global::UnityEngine.Resources.Load<BlockFixtureViewManager>(BLOCK_FIXTURE_VIEW_MANAGER_PATH);
			if (!(blockFixtureViewManager == null))
			{
				global::UnityEngine.Object.Instantiate(blockFixtureViewManager, parent, worldPositionStays: false);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixtureAsync(int fixtureId, int colorId, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken), bool isPreviewFixture = false)
		{
			return await CreateFixtureAsync(fixtureId, colorId, isUseCache: true, cancellationToken, isPreviewFixture);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixtureAsync(int fixtureId, int colorId, bool isUseCache, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken), bool isPreviewFixture = false)
		{
			if (colorId <= 0)
			{
				global::CP.LogUtility.LogError($"不正なカラーIDです。{1}以上の値を指定してください, fixtureId={fixtureId}, colorId={colorId}");
				colorId = 1;
			}
			global::Sekai.ApiData.MasterMysekaiFixture master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			FixtureController fixtureController;
			string name;
			global::Sekai.AssetBundleLoader assetBundleLoader;
			if (master == null || !CanCreateCraftBox(fixtureId))
			{
				fixtureController = null;
			}
			else
			{
				if (MysekaiFixtureUtility.IsGateFixture(fixtureId))
				{
					fixtureController = await CreateFixtureGateInSettingAsync(cancellationToken);
				}
				else
				{
					if (isUseCache)
					{
						fixtureController = GetCachedFixture(fixtureId);
						if (fixtureController != null)
						{
							fixtureController.SetColorId(colorId);
							fixtureController.SetDither(1f);
							fixtureController.ForceSetRotate(Direction.Front);
							fixtureController.ClearUnderFixtureUid();
							fixtureController.ClearStackFixtureUidList();
							return fixtureController;
						}
					}
					name = master.assetbundleName;
					string bundleName = "mysekai/fixture/" + master.assetbundleName;
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(bundleName))
					{
						assetBundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsync(bundleName, cancellationToken);
						if (assetBundleLoader != null)
						{
							goto IL_050a;
						}
						global::CP.LogUtility.LogError($"家具AssetBundleロードに失敗しました。 assetBundleName={master.assetbundleName}, fixtureId = {fixtureId}, colorId={colorId}");
						fixtureController = LoadFixture(master, null, name, isPreviewFixture);
					}
					else
					{
						assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
						if (assetBundleLoader != null && assetBundleLoader.AssetBundleLoadState != global::Sekai.AssetLoader.LoadState.Error)
						{
							goto IL_050a;
						}
						global::CP.LogUtility.LogError($"家具AssetBundleロードに失敗しました。 assetBundleName={master.assetbundleName}, fixtureId = {fixtureId}, colorId={colorId}");
						fixtureController = LoadFixture(master, null, name, isPreviewFixture);
					}
				}
				return fixtureController;
			}
			return fixtureController;
			IL_050a:
			fixtureController = LoadFixture(master, assetBundleLoader, name, isPreviewFixture);
			if (fixtureController != null)
			{
				fixtureController.SetColorId(colorId);
				return fixtureController;
			}
			global::CP.LogUtility.LogError($"家具ロードに失敗しました assetBundleName={master.assetbundleName}, fixtureId = {fixtureId}, colorId={colorId}");
			fixtureController = null;
			return fixtureController;
		}

		private static bool CanCreateCraftBox(int fixtureId)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				if (!MysekaiFixtureUtility.IsCraftTool(fixtureId))
				{
					return true;
				}
				int sectionId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId;
				if ((uint)(sectionId + -1) >= 2u)
				{
					if (sectionId != 3)
					{
						return true;
					}
					return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq != 1;
				}
				return false;
			}
			return true;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateDummyFixtureAsync(int fixtureId, int colorId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture = master;
			FixtureController fixtureController;
			if (masterMysekaiFixture != null)
			{
				string name = masterMysekaiFixture.assetbundleName;
				global::Sekai.AssetBundleLoader assetBundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsync("mysekai/fixture/" + master.assetbundleName);
				if (assetBundleLoader == null)
				{
					global::CP.LogUtility.LogError($"家具AssetBundleロードに失敗しました assetBundleName={master.assetbundleName}, fixtureId = {fixtureId}, colorId = {colorId}");
					assetBundleLoader = null;
				}
				fixtureController = LoadFixture(master, assetBundleLoader, name, isPreviewFixture: true);
				if (fixtureController != null)
				{
					fixtureController.SetColorId(colorId);
					return fixtureController;
				}
				global::CP.LogUtility.LogError($"家具ロードに失敗しました assetBundleName={master.assetbundleName}, fixtureId = {fixtureId}, colorId = {colorId}");
			}
			fixtureController = null;
			return fixtureController;
		}

		private static FixtureController GetCachedFixture(int fixtureId)
		{
			if (MysekaiFixtureUtility.IsCustomFixture(fixtureId))
			{
				return null;
			}
			FixtureController cachedFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetCachedFixture(fixtureId);
			if (cachedFixture == null)
			{
				return null;
			}
			if (!(cachedFixture.ViewObject == null))
			{
				return cachedFixture;
			}
			cachedFixture.Dispose();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.RemoveCachedFixture(cachedFixture._model.UId);
			return null;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixtureAsyncNoColor(string assetBundleName, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			return await CreateFixtureAsync(null, assetBundleName, cancellationToken);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixtureAsync([global::System.Diagnostics.CodeAnalysis.AllowNullAttribute] global::Sekai.ApiData.MasterMysekaiFixture master, string assetBundleName, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			return assetBundleName.IsNullOrEmpty() ? null : LoadFixture(master, await global::Sekai.AssetBundleUtility.LoadOrDownloadAsync("mysekai/fixture/" + assetBundleName, cancellationToken), assetBundleName);
		}

		public static FixtureController CreateAttachFixture(string assetBundleName)
		{
			if (assetBundleName.IsNullOrEmpty())
			{
				return null;
			}
			string mysekaiCustomFixtureAttachName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName(assetBundleName);
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(mysekaiCustomFixtureAttachName);
			if (assetBundleLoader == null)
			{
				global::CP.LogUtility.LogError("家具AssetBundleロードに失敗 " + assetBundleName);
			}
			return LoadFixture(null, assetBundleLoader, assetBundleName);
		}

		public static FixtureController CreateFixture(int id)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(id);
			if (masterFixture != null)
			{
				string assetbundleName = masterFixture.assetbundleName;
				return LoadFixture(masterFixture, global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/fixture/" + assetbundleName), assetbundleName);
			}
			return null;
		}

		private static FixtureController LoadFixture([global::System.Diagnostics.CodeAnalysis.AllowNullAttribute] global::Sekai.ApiData.MasterMysekaiFixture master, global::Sekai.AssetBundleLoader loader, string resourceName, bool isPreviewFixture = false)
		{
			global::UnityEngine.GameObject gameObject = loader?.LoadResource<global::UnityEngine.GameObject>(resourceName + ".prefab");
			if (global::CP.GameObjectUtility.IsNull(gameObject))
			{
				global::CP.LogUtility.LogError("家具のPrefabロードに失敗しました resourceName=" + resourceName + " ダミーを設定します。");
				return FixtureController.CreateDummy();
			}
			global::UnityEngine.GameObject obj = global::CP.GameObjectUtility.Instantiate(gameObject);
			FixtureBundleMeta fixtureBundleMeta = loader.LoadResource<FixtureBundleMeta>("fixture_metadata.asset");
			if (global::CP.GameObjectUtility.IsNull(fixtureBundleMeta))
			{
				fixtureBundleMeta = global::UnityEngine.ScriptableObject.CreateInstance<FixtureBundleMeta>();
				fixtureBundleMeta.stackEnables = new global::CP.D2Array<bool>(0, 0);
				fixtureBundleMeta.motionArea = new global::CP.D2Array<bool>(0, 0);
				fixtureBundleMeta.cutsceneArea = new global::CP.D2Array<bool>(0, 0);
				fixtureBundleMeta.AddUsingGrid = new global::CP.D2Array<bool>(0, 0);
			}
			FixtureColorDataCollection fixtureColorDataCollection = FixtureColorDataCollectionFactory.CreateByResourceName(master, loader, resourceName);
			FixtureController fixtureController = new FixtureController();
			bool duplicateMaterial;
			bool destroyMeshRenderer;
			if (isPreviewFixture)
			{
				if (master != null)
				{
					duplicateMaterial = true;
					destroyMeshRenderer = false;
					goto IL_0336;
				}
				duplicateMaterial = true;
				destroyMeshRenderer = false;
			}
			else
			{
				if (master != null)
				{
					if (MysekaiFixtureUtility.IsRoad(master.id))
					{
						fixtureController = ((!isPreviewFixture) ? fixtureController : null);
						duplicateMaterial = false;
						destroyMeshRenderer = true;
					}
					else if (MysekaiFixtureUtility.IsFence(master.id))
					{
						fixtureController = ((master == null) ? null : ((!isPreviewFixture) ? fixtureController : null));
						duplicateMaterial = false;
						destroyMeshRenderer = true;
					}
					else
					{
						FixtureController obj2 = ((master == null) ? null : ((!isPreviewFixture) ? fixtureController : null));
						destroyMeshRenderer = false;
						duplicateMaterial = true;
						fixtureController = obj2;
					}
					goto IL_0336;
				}
				duplicateMaterial = true;
				destroyMeshRenderer = false;
			}
			goto IL_0498;
			IL_0336:
			if (MysekaiFixtureUtility.IsFence(master.id))
			{
				global::Sekai.MysekaiFixtureId mysekaiFixtureId = (global::Sekai.MysekaiFixtureId)master.id;
				global::UnityEngine.Material material = loader.LoadResources<global::UnityEngine.Material>().FirstOrDefault();
				if (material == null)
				{
					global::CP.LogUtility.LogError($"マテリアルがロードできません fixtureId:{mysekaiFixtureId}");
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.RegisterColorData(mysekaiFixtureId, fixtureColorDataCollection, material);
			}
			if (MysekaiFixtureUtility.IsRoad(master.id))
			{
				int id = master.id;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.RegisterColorData(id, fixtureColorDataCollection);
			}
			IL_0498:
			fixtureController.Initialize(obj, fixtureBundleMeta, fixtureColorDataCollection, loader.BundleName, duplicateMaterial, destroyMeshRenderer);
			fixtureController.SetVisible(visible: false);
			return fixtureController;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomFixtureAsync(int customFixtureId, int resourceId, MysekaiUniqueID uid, MysekaiLayoutType layoutType, int attachFixtureAngle = 0, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
			FixtureController fixtureController;
			if (masterMysekaiCustomFixture != null)
			{
				fixtureController = await CreateFixtureAsyncNoColor(masterMysekaiCustomFixture.baseAssetBundleName, token);
				fixtureController.SetupCustom(masterCustomFixture.mysekaiFixtureId, customFixtureId, uid, layoutType);
				CustomFixtureBuilderBase builder = null;
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture2 = masterCustomFixture;
				switch (masterMysekaiCustomFixture2.MysekaiCustomFixtureOrnamentType)
				{
				case global::Sekai.MysekaiCustomFixtureOrnamentType.penlight:
					builder = new CustomFixturePenlightBuilder(fixtureController, masterMysekaiCustomFixture2, resourceId, attachFixtureAngle);
					break;
				case global::Sekai.MysekaiCustomFixtureOrnamentType.custom_profile_resource_collection:
				{
					global::Sekai.CustomProfileResourceCollectionType customProfileResourceCollectionType = masterMysekaiCustomFixture2.CustomProfileResourceCollectionType;
					if ((uint)customProfileResourceCollectionType <= 7u)
					{
						builder = customProfileResourceCollectionType switch
						{
							global::Sekai.CustomProfileResourceCollectionType.tapestry => (CustomFixtureBuilderBase)new CustomFixtureTapestryBuilder(fixtureController, masterMysekaiCustomFixture2, resourceId, attachFixtureAngle), 
							global::Sekai.CustomProfileResourceCollectionType.ticket_holder => new CustomFixtureTicketHolderBuilder(fixtureController, masterMysekaiCustomFixture2, resourceId, attachFixtureAngle), 
							global::Sekai.CustomProfileResourceCollectionType.silver_tape => new CustomFixtureSilverTapeBuilder(fixtureController, masterMysekaiCustomFixture2, resourceId, attachFixtureAngle), 
							global::Sekai.CustomProfileResourceCollectionType.towel => new CustomFixtureTowelBuilder(fixtureController, masterMysekaiCustomFixture2, resourceId, attachFixtureAngle), 
							global::Sekai.CustomProfileResourceCollectionType.sticker => new CustomFixtureStickerBuilder(fixtureController, masterMysekaiCustomFixture2, resourceId, attachFixtureAngle), 
							global::Sekai.CustomProfileResourceCollectionType.acrylic_stand => new CustomFixtureAcryicStandBuilder(fixtureController, masterMysekaiCustomFixture2, resourceId, attachFixtureAngle), 
							global::Sekai.CustomProfileResourceCollectionType.keyholder => new CustomFixtureKeyholderBuilder(fixtureController, masterMysekaiCustomFixture2, resourceId, attachFixtureAngle), 
							_ => new CustomFixtureCanBadgeBuilder(fixtureController, masterMysekaiCustomFixture2, resourceId, attachFixtureAngle), 
						};
					}
					break;
				}
				}
				CustomFixtureBuilderBase customFixtureBuilderBase = builder;
				if (customFixtureBuilderBase != null)
				{
					await customFixtureBuilderBase.Build(token);
					fixtureController = builder.FixtureController;
				}
			}
			else
			{
				fixtureController = null;
			}
			return fixtureController;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomFixtureSampleAsync(int customFixtureId, global::System.Threading.CancellationToken token)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
			FixtureController fixtureController;
			if (masterMysekaiCustomFixture != null)
			{
				fixtureController = await CreateFixtureAsyncNoColor(masterMysekaiCustomFixture.baseAssetBundleName, token);
				CustomFixtureBuilderBase builder = null;
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture2 = masterCustomFixture;
				global::Sekai.MysekaiCustomFixtureOrnamentType mysekaiCustomFixtureOrnamentType = masterMysekaiCustomFixture2.MysekaiCustomFixtureOrnamentType;
				if ((uint)mysekaiCustomFixtureOrnamentType <= 5u)
				{
					switch (mysekaiCustomFixtureOrnamentType)
					{
					case global::Sekai.MysekaiCustomFixtureOrnamentType.mysekai_music_record:
						builder = new CustomFixtureRecordJacketSampleBuilder(fixtureController, masterMysekaiCustomFixture2);
						break;
					case global::Sekai.MysekaiCustomFixtureOrnamentType.honor:
					case global::Sekai.MysekaiCustomFixtureOrnamentType.bonds_honor:
						builder = new CustomFixtureHonorSampleBuilder(fixtureController, masterMysekaiCustomFixture2);
						break;
					case global::Sekai.MysekaiCustomFixtureOrnamentType.mysekai_photo:
						builder = new CustomFixturePhotoSampleBuilder(fixtureController, masterMysekaiCustomFixture2);
						break;
					default:
						builder = new CustomFixtureCollectionSampleBuilder(fixtureController, masterMysekaiCustomFixture2);
						break;
					}
				}
				CustomFixtureBuilderBase customFixtureBuilderBase = builder;
				if (customFixtureBuilderBase != null)
				{
					await customFixtureBuilderBase.Build(token);
					fixtureController = builder.FixtureController;
				}
			}
			else
			{
				fixtureController = null;
			}
			return fixtureController;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCanvasFixtureAsync(int fixtureId, string assetBundleName, int cardId, bool isTraining, global::System.Threading.CancellationToken token)
		{
			FixtureController fixtureController = await CreateFixtureAsyncNoColor(assetBundleName, token);
			FixtureController result;
			if (global::CP.GameObjectUtility.IsNull(fixtureController))
			{
				global::CP.LogUtility.LogError("家具ロードに失敗 " + assetBundleName);
				result = null;
			}
			else
			{
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = new global::Sekai.ApiData.MasterMysekaiCustomFixture();
				masterMysekaiCustomFixture.mysekaiFixtureId = fixtureId;
				masterMysekaiCustomFixture.ornamentAssetBundleName = assetBundleName;
				CustomFixtureBuilderBase builder = new CustomFixtureCanvasBuilder(fixtureController, masterMysekaiCustomFixture, cardId, isTraining);
				await builder.Build(token);
				result = builder.FixtureController;
			}
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCanvasSampleFixtureAsync(string assetBundleName, global::System.Threading.CancellationToken token)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Text.RegularExpressions.Regex).TypeHandle);
			FixtureController result;
			if (global::System.Text.RegularExpressions.Regex.IsMatch(assetBundleName, "_canvas_large+[0-9]+board[0-9]"))
			{
				result = CreateAttachFixture("mdl_viewer_canvas_board1large1");
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Text.RegularExpressions.Regex).TypeHandle);
				if (global::System.Text.RegularExpressions.Regex.IsMatch(assetBundleName, "_canvas_medium+[0-9]+board[0-9]"))
				{
					result = CreateAttachFixture("mdl_viewer_canvas_board1medium1");
				}
				else
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Text.RegularExpressions.Regex).TypeHandle);
					if (global::System.Text.RegularExpressions.Regex.IsMatch(assetBundleName, "_canvas_small+[0-9]+board[0-9]"))
					{
						result = CreateAttachFixture("mdl_viewer_canvas_board1small1");
					}
					else
					{
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Text.RegularExpressions.Regex).TypeHandle);
						if (global::System.Text.RegularExpressions.Regex.IsMatch(assetBundleName, "_canvas_large+[0-9]+stand[0-9]"))
						{
							result = CreateAttachFixture("mdl_viewer_canvas_stand1large1");
						}
						else
						{
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Text.RegularExpressions.Regex).TypeHandle);
							if (global::System.Text.RegularExpressions.Regex.IsMatch(assetBundleName, "_canvas_medium+[0-9]+stand[0-9]"))
							{
								result = CreateAttachFixture("mdl_viewer_canvas_stand1medium1");
							}
							else
							{
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Text.RegularExpressions.Regex).TypeHandle);
								result = ((!global::System.Text.RegularExpressions.Regex.IsMatch(assetBundleName, "_canvas_small+[0-9]+stand[0-9]")) ? null : CreateAttachFixture("mdl_viewer_canvas_stand1small1"));
							}
						}
					}
				}
			}
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomHonorFixtureAsync(int customFixtureId, int honorMasterId, int honorLevel, int missionProgress, MysekaiUniqueID uid, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken token, int honorBackgroundId = 0, int honorWordId = 0)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
			FixtureController fixtureController;
			if (masterMysekaiCustomFixture != null)
			{
				fixtureController = await CreateFixtureAsyncNoColor(masterMysekaiCustomFixture.baseAssetBundleName, token);
				fixtureController.SetupCustom(masterCustomFixture.mysekaiFixtureId, customFixtureId, uid, layoutType);
				CustomFixtureBuilderBase builder = new CustomFixtureHonorBuilder(fixtureController, masterCustomFixture, honorMasterId, honorLevel, missionProgress, honorBackgroundId, honorWordId);
				CustomFixtureBuilderBase customFixtureBuilderBase = builder;
				if (customFixtureBuilderBase != null)
				{
					await customFixtureBuilderBase.Build(token);
					fixtureController = builder.FixtureController;
				}
			}
			else
			{
				fixtureController = null;
			}
			return fixtureController;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomBondsHonorFixtureAsync(int customFixtureId, int bondsHonorMasterId, global::Sekai.HonorViewType viewType, int honorLevel, int bondsHonorWordId, MysekaiUniqueID uid, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken token)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
			FixtureController fixtureController;
			if (masterMysekaiCustomFixture != null)
			{
				fixtureController = await CreateFixtureAsyncNoColor(masterMysekaiCustomFixture.baseAssetBundleName, token);
				fixtureController.SetupCustom(masterCustomFixture.mysekaiFixtureId, customFixtureId, uid, layoutType);
				CustomFixtureBuilderBase builder = new CustomFixtureBondsHonorBuilder(fixtureController, masterCustomFixture, bondsHonorMasterId, viewType, honorLevel, bondsHonorWordId);
				CustomFixtureBuilderBase customFixtureBuilderBase = builder;
				if (customFixtureBuilderBase != null)
				{
					await customFixtureBuilderBase.Build(token);
					fixtureController = builder.FixtureController;
				}
			}
			else
			{
				fixtureController = null;
			}
			return fixtureController;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomRecordJacketFixtureAsync(int customFixtureId, string jacketFileName, int resourceID, MysekaiUniqueID uid, MysekaiLayoutType layoutType, int? musicAssetVariantId = null, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
			FixtureController fixtureController;
			if (masterMysekaiCustomFixture != null)
			{
				fixtureController = await CreateFixtureAsyncNoColor(masterMysekaiCustomFixture.baseAssetBundleName, token);
				fixtureController.SetupCustom(masterCustomFixture.mysekaiFixtureId, customFixtureId, uid, layoutType);
				fixtureController.SetMusicAssetVariantId(musicAssetVariantId);
				CustomFixtureBuilderBase builder = null;
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture2 = masterCustomFixture;
				if (masterMysekaiCustomFixture2.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.mysekai_music_record)
				{
					builder = new CustomFixtureRecordJacketBuilder(fixtureController, masterMysekaiCustomFixture2, jacketFileName, resourceID);
				}
				CustomFixtureBuilderBase customFixtureBuilderBase = builder;
				if (customFixtureBuilderBase != null)
				{
					await customFixtureBuilderBase.Build(token);
					fixtureController = builder.FixtureController;
				}
			}
			else
			{
				fixtureController = null;
			}
			return fixtureController;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomPhotoFixtureAsync(int customFixtureId, string texturePath, int photoSeq, int photoFilmId, MysekaiUniqueID uid, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken token)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
			FixtureController fixtureController;
			if (masterMysekaiCustomFixture != null)
			{
				fixtureController = await CreateFixtureAsyncNoColor(masterMysekaiCustomFixture.baseAssetBundleName, token);
				fixtureController.SetupCustom(masterCustomFixture.mysekaiFixtureId, customFixtureId, uid, layoutType);
				CustomFixtureBuilderBase builder = null;
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture2 = masterCustomFixture;
				if (masterMysekaiCustomFixture2.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.mysekai_photo)
				{
					builder = new CustomFixturePhotoBuilder(fixtureController, masterMysekaiCustomFixture2, texturePath, photoSeq, photoFilmId);
				}
				CustomFixtureBuilderBase customFixtureBuilderBase = builder;
				if (customFixtureBuilderBase != null)
				{
					await customFixtureBuilderBase.Build(token);
					fixtureController = builder.FixtureController;
				}
			}
			else
			{
				fixtureController = null;
			}
			return fixtureController;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixtureGateInSettingAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			return await CreateFixtureGateAsync(MysekaiGateUtility.GetGateModelInSetting(), cancellationToken);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixtureGateAsync(MysekaiGateModel mysekaiGateModel, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			return (mysekaiGateModel == null) ? null : (await CreateFixtureAsyncNoColor(mysekaiGateModel.AssetBundleName, cancellationToken));
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixtureGateAsync(MysekaiGateSkinModel mysekaiGateSkinModel)
		{
			return (mysekaiGateSkinModel == null) ? null : (await CreateFixtureAsyncNoColor(mysekaiGateSkinModel.AssetBundleName));
		}
	}
}
