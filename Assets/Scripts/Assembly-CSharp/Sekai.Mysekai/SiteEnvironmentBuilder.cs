using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Core.Rendering;
using Sekai.Mysekai.Data;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Mysekai
{
	public static class SiteEnvironmentBuilder
	{
		public static void SetupSiteEnvironment(SiteEnvironmentViewController viewController, SiteEnvironmentViewManager manager, global::UnityEngine.Camera camera)
		{
			if (viewController != null)
			{
				viewController.Setup(camera);
			}
			else
			{
				global::CP.LogUtility.LogError("SiteEnvironmentViewControllerがnullです");
			}
			if (manager != null)
			{
				manager.Setup(viewController);
			}
			else
			{
				global::CP.LogUtility.LogError("SiteEnvironmentViewManagerがnullです");
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask SetupSiteEnvironment(SiteEnvironmentViewController viewController, SiteEnvironmentViewManager manager, MysekaiSiteView siteView, string siteName, int phenomenaId, global::UnityEngine.Camera camera)
		{
			SetupSiteEnvironment(viewController, manager, camera);
			await manager.CreateEnvironmentAsync(siteView, siteName, phenomenaId);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask SetupSiteEnvironment(SiteEnvironmentViewController viewController, SiteEnvironmentViewManager manager, MysekaiSiteView siteView, string siteName, int phenomenaId, global::UnityEngine.Camera camera, global::System.Threading.CancellationToken ct)
		{
			await SetupSiteEnvironment(viewController, manager, siteView, siteName, phenomenaId, camera);
			EnvironmentLoadData environmentLoadData = await SiteEnvironmentAssetBundleLoader.LoadEnvironmentDataAsync(siteName, phenomenaId, ct);
			string siteName2 = environmentLoadData.siteName;
			int phenomenaId2 = environmentLoadData.phenomenaId;
			global::Sekai.Mysekai.Data.SiteEnvironmentConfig config = environmentLoadData.Config;
			global::UnityEngine.Texture2D rampTexture = environmentLoadData.RampTexture;
			float r = environmentLoadData.SkyBottomColor.r;
			float g = environmentLoadData.SkyBottomColor.g;
			float b = environmentLoadData.SkyBottomColor.b;
			float a = environmentLoadData.SkyBottomColor.a;
			global::UnityEngine.GameObject effectSkyPrefab = environmentLoadData.EffectSkyPrefab;
			global::UnityEngine.GameObject effectCameraPrefab = environmentLoadData.EffectCameraPrefab;
			global::UnityEngine.GameObject effectUniquePrefab = environmentLoadData.EffectUniquePrefab;
			global::UnityEngine.Rendering.VolumeProfile postProcessProfile = environmentLoadData.PostProcessProfile;
			global::System.Collections.Generic.List<string> assetBundles = environmentLoadData.AssetBundles;
			global::UnityEngine.Playables.PlayableAsset playableAsset = environmentLoadData.PlayableAsset;
			global::System.Collections.Generic.List<string> assetBundles2 = assetBundles;
			global::UnityEngine.Rendering.VolumeProfile postProcessProfile2 = postProcessProfile;
			global::UnityEngine.GameObject effectUniquePrefab2 = effectUniquePrefab;
			global::UnityEngine.GameObject effectCameraPrefab2 = effectCameraPrefab;
			global::UnityEngine.GameObject effectSkyPrefab2 = effectSkyPrefab;
			float a2 = a;
			float b2 = b;
			float g2 = g;
			float r2 = r;
			global::UnityEngine.Texture2D rampTexture2 = rampTexture;
			global::Sekai.Mysekai.Data.SiteEnvironmentConfig config2 = config;
			int phenomenaId3 = phenomenaId2;
			string siteName3 = siteName2;
			SetupRenderer(camera, new EnvironmentLoadData
			{
				siteName = siteName3,
				phenomenaId = phenomenaId3,
				Config = config2,
				RampTexture = rampTexture2,
				SkyBottomColor = 
				{
					r = r2,
					g = g2,
					b = b2,
					a = a2
				},
				EffectSkyPrefab = effectSkyPrefab2,
				EffectCameraPrefab = effectCameraPrefab2,
				EffectUniquePrefab = effectUniquePrefab2,
				PostProcessProfile = postProcessProfile2,
				AssetBundles = assetBundles2,
				PlayableAsset = playableAsset
			});
		}

		private static void SetupRenderer(global::UnityEngine.Camera camera, EnvironmentLoadData environmentData)
		{
			global::Sekai.Core.Rendering.RenderConfig.ApplyMysekaiRP((global::CP.LogFilterType)0);
			if (camera == null)
			{
				global::CP.LogUtility.LogError("Camera not found");
				return;
			}
			global::Sekai.Mysekai.Data.MysekaiRendererType mysekaiRendererType;
			if (environmentData.Config != null)
			{
				mysekaiRendererType = environmentData.Config.RendererType;
				if (mysekaiRendererType != global::Sekai.Mysekai.Data.MysekaiRendererType.Site && mysekaiRendererType != global::Sekai.Mysekai.Data.MysekaiRendererType.Indoor)
				{
					throw new global::System.ArgumentOutOfRangeException($"想定外のレンダラータイプです : {environmentData.Config.RendererType}");
				}
			}
			else
			{
				mysekaiRendererType = global::Sekai.Mysekai.Data.MysekaiRendererType.Site;
			}
			camera.GetUniversalAdditionalCameraData().SetRenderer((int)mysekaiRendererType);
		}
	}
}
