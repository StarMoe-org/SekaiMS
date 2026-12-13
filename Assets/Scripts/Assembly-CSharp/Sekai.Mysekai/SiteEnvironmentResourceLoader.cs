using CP;
using RampTextureGenerator;
using Sekai.Mysekai.Data;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public static class SiteEnvironmentResourceLoader
	{
		private static class ResourcePath
		{
			public static string GetRoot(string phenomenaAssetBundleName)
			{
				return "OnDemand/mysekai/effect/site/environment/" + phenomenaAssetBundleName + "/global/";
			}

			public static string GetSitePrefabPath(string siteAssetBundleName)
			{
				return "OnDemand/mysekai/site/field/" + siteAssetBundleName + "/" + siteAssetBundleName;
			}

			public static string GetEnvironmentConfigPath(string phenomenaAssetBundleName)
			{
				return GetRoot(phenomenaAssetBundleName) + "env_" + phenomenaAssetBundleName;
			}

			public static string GetPlayableAssetPath(string phenomenaAssetBundleName)
			{
				return GetRoot(phenomenaAssetBundleName) + "env_" + phenomenaAssetBundleName;
			}

			public static string GetEnvironmentConfigPath(string phenomenaAssetBundleName, string siteAssetBundleName)
			{
				return "OnDemand/mysekai/effect/site/environment/" + phenomenaAssetBundleName + "/unique/" + siteAssetBundleName + "/env_" + phenomenaAssetBundleName;
			}

			public static string GetRampTexturePath(string phenomenaAssetBundleName)
			{
				return GetRoot(phenomenaAssetBundleName) + "ramp_sky_" + phenomenaAssetBundleName;
			}

			public static string GetPostProcessProfilePath(string phenomenaAssetBundleName)
			{
				return GetRoot(phenomenaAssetBundleName) + "postprocess_" + phenomenaAssetBundleName;
			}

			public static string GetPostProcessProfilePath(string phenomenaAssetBundleName, string siteAssetBundleName)
			{
				return "OnDemand/mysekai/effect/site/environment/" + phenomenaAssetBundleName + "/unique/" + siteAssetBundleName + "/postprocess_" + phenomenaAssetBundleName;
			}

			public static string GetEnvironmentSkyEffectPath(string phenomenaAssetBundleName)
			{
				return GetRoot(phenomenaAssetBundleName) + "fx_env_sky_" + phenomenaAssetBundleName;
			}

			public static string GetEnvironmentSkyEffectPath(string phenomenaAssetBundleName, string siteAssetBundleName)
			{
				return "OnDemand/mysekai/effect/site/environment/" + phenomenaAssetBundleName + "/unique/" + siteAssetBundleName + "/fx_env_sky_" + phenomenaAssetBundleName;
			}

			public static string GetEnvironmentCameraEffectPath(string phenomenaAssetBundleName)
			{
				return GetRoot(phenomenaAssetBundleName) + "fx_env_camera_" + phenomenaAssetBundleName;
			}

			public static string GetEnvironmentCameraEffectPath(string phenomenaAssetBundleName, string siteAssetBundleName)
			{
				return "OnDemand/mysekai/effect/site/environment/" + phenomenaAssetBundleName + "/unique/" + siteAssetBundleName + "/fx_env_camera_" + phenomenaAssetBundleName;
			}

			public static string GetEnvironmentUniqueEffectPath(string phenomenaAssetBundleName, string siteAssetBundleName)
			{
				return "OnDemand/mysekai/effect/site/environment/" + phenomenaAssetBundleName + "/unique/" + siteAssetBundleName + "/fx_env_site_" + phenomenaAssetBundleName + "_" + siteAssetBundleName;
			}
		}

		public static EnvironmentLoadData LoadEnvironmentData(string siteAssetBundleName, string phenomenaAssetBundleName)
		{
			string environmentConfigPath = ResourcePath.GetEnvironmentConfigPath(phenomenaAssetBundleName);
			global::Sekai.Mysekai.Data.SiteEnvironmentConfig siteEnvironmentConfig = global::UnityEngine.Resources.Load<global::Sekai.Mysekai.Data.SiteEnvironmentConfig>(ResourcePath.GetEnvironmentConfigPath(phenomenaAssetBundleName, siteAssetBundleName));
			if (siteEnvironmentConfig == null)
			{
				siteEnvironmentConfig = global::UnityEngine.Resources.Load<global::Sekai.Mysekai.Data.SiteEnvironmentConfig>(environmentConfigPath);
				if (siteEnvironmentConfig == null)
				{
					global::CP.LogUtility.LogError("環境configのロードに失敗しました(Resources.Load) configPath=" + environmentConfigPath);
				}
			}
			global::RampTextureGenerator.RampTexture rampTexture = global::UnityEngine.Resources.Load<global::RampTextureGenerator.RampTexture>(ResourcePath.GetRampTexturePath(phenomenaAssetBundleName));
			global::UnityEngine.Texture2D rampTexture2;
			float a;
			float b2;
			float g2;
			float r2;
			if (rampTexture != null)
			{
				rampTexture2 = rampTexture.Texture;
				global::UnityEngine.Color skyBottomColor = rampTexture.GetSkyBottomColor();
				float r = skyBottomColor.r;
				float g = skyBottomColor.g;
				float b = skyBottomColor.b;
				a = skyBottomColor.a;
				b2 = b;
				g2 = g;
				r2 = r;
			}
			else
			{
				rampTexture2 = null;
				r2 = 0f;
				g2 = 0f;
				b2 = 0f;
				a = 1f;
			}
			string postProcessProfilePath = ResourcePath.GetPostProcessProfilePath(phenomenaAssetBundleName);
			global::UnityEngine.Rendering.VolumeProfile volumeProfile = global::UnityEngine.Resources.Load<global::UnityEngine.Rendering.VolumeProfile>(ResourcePath.GetPostProcessProfilePath(phenomenaAssetBundleName, siteAssetBundleName));
			if (volumeProfile == null)
			{
				volumeProfile = global::UnityEngine.Resources.Load<global::UnityEngine.Rendering.VolumeProfile>(postProcessProfilePath);
				bool flag = volumeProfile == null;
			}
			global::UnityEngine.Playables.PlayableAsset playableAsset = global::UnityEngine.Resources.Load<global::UnityEngine.Playables.PlayableAsset>(ResourcePath.GetPlayableAssetPath(phenomenaAssetBundleName));
			bool flag2 = playableAsset == null;
			if (volumeProfile == null)
			{
				volumeProfile = global::UnityEngine.Resources.Load<global::UnityEngine.Rendering.VolumeProfile>("PostProcess/HomeSite");
				bool flag3 = volumeProfile == null;
			}
			string environmentSkyEffectPath = ResourcePath.GetEnvironmentSkyEffectPath(phenomenaAssetBundleName);
			global::UnityEngine.GameObject gameObject = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(ResourcePath.GetEnvironmentSkyEffectPath(phenomenaAssetBundleName, siteAssetBundleName));
			if (gameObject == null)
			{
				gameObject = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(environmentSkyEffectPath);
				bool flag4 = gameObject == null;
			}
			string environmentCameraEffectPath = ResourcePath.GetEnvironmentCameraEffectPath(phenomenaAssetBundleName);
			global::UnityEngine.GameObject gameObject2 = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(ResourcePath.GetEnvironmentCameraEffectPath(phenomenaAssetBundleName, siteAssetBundleName));
			if (gameObject2 == null)
			{
				gameObject2 = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(environmentCameraEffectPath);
				bool flag5 = gameObject2 == null;
			}
			global::UnityEngine.GameObject gameObject3 = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(ResourcePath.GetEnvironmentUniqueEffectPath(phenomenaAssetBundleName, siteAssetBundleName));
			bool flag6 = gameObject3 == null;
			return new EnvironmentLoadData
			{
				siteName = siteAssetBundleName,
				Config = siteEnvironmentConfig,
				RampTexture = rampTexture2,
				SkyBottomColor = 
				{
					r = r2,
					g = g2,
					b = b2,
					a = a
				},
				EffectSkyPrefab = gameObject,
				EffectCameraPrefab = gameObject2,
				EffectUniquePrefab = gameObject3,
				PostProcessProfile = volumeProfile,
				PlayableAsset = playableAsset
			};
		}
	}
}
