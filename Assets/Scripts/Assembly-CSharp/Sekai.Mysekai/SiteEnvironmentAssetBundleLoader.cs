using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using RampTextureGenerator;
using Sekai.Mysekai.Data;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public class SiteEnvironmentAssetBundleLoader
	{
		private static string GetBundleName(string siteAssetBundleName)
		{
			return "mysekai/site/field/" + siteAssetBundleName;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.EnvironmentLoadData> LoadEnvironmentDataAsync(string siteAssetBundleName, int phenomenaId, global::System.Threading.CancellationToken ct)
		{
			float a = default;
			float b = default;
			float g = default;
			float r = default;
			string siteEnvironmentGlobalName;
			string siteEnvironmentUniqueName;
			global::System.Collections.Generic.List<string> list;
			string text;
			string text3;
			string text4;
			string text5;
			string text6;
			string text7;
			bool flag;
			global::Sekai.AssetBundleLoader assetBundleLoader;
			global::UnityEngine.Playables.PlayableAsset playableAsset;
			global::Sekai.AssetBundleLoader assetBundleLoader2;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.ExistsInstance)
			{
				string phenomenaAssetBundleName = SiteEnvironmentUtility.GetPhenomenaAssetBundleName(phenomenaId);
				if (!string.IsNullOrEmpty(phenomenaAssetBundleName))
				{
					siteEnvironmentGlobalName = global::Sekai.AssetBundleNames.GetSiteEnvironmentGlobalName(phenomenaAssetBundleName);
					siteEnvironmentUniqueName = global::Sekai.AssetBundleNames.GetSiteEnvironmentUniqueName(phenomenaAssetBundleName, siteAssetBundleName);
					list = new global::System.Collections.Generic.List<string>();
					text = "env_" + phenomenaAssetBundleName;
					string text2 = "env_" + phenomenaAssetBundleName;
					text3 = "postprocess_" + phenomenaAssetBundleName;
					text4 = "fx_env_sky_" + phenomenaAssetBundleName;
					text5 = "fx_env_camera_" + phenomenaAssetBundleName;
					text6 = "fx_env_site_" + phenomenaAssetBundleName + "_" + siteAssetBundleName + ".prefab";
					text7 = "ramp_sky_" + phenomenaAssetBundleName;
					flag = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(siteEnvironmentUniqueName);
					assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(siteEnvironmentGlobalName);
					if (assetBundleLoader != null)
					{
						if (assetBundleLoader.ExistsAsset(text2))
						{
							playableAsset = assetBundleLoader.LoadResource<global::UnityEngine.Playables.PlayableAsset>(text2);
							if (flag)
							{
								goto IL_0241;
							}
						}
						else
						{
							if (flag)
							{
								playableAsset = null;
								goto IL_0241;
							}
							playableAsset = null;
						}
						assetBundleLoader2 = null;
						goto IL_02b1;
					}
					global::CP.LogUtility.LogError("環境データのロードに失敗しました " + siteEnvironmentGlobalName);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("環境データをロードしようとしましたが、MasterDataManagerが存在しまないためロードできませんでした");
			}
			goto IL_0956;
			IL_06a3:
			global::UnityEngine.GameObject gameObject;
			if (assetBundleLoader.ExistsAsset(text4))
			{
				gameObject = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(text4);
				_ = gameObject == null;
				if (flag)
				{
					goto IL_072e;
				}
			}
			else
			{
				if (flag)
				{
					gameObject = null;
					goto IL_072e;
				}
				gameObject = null;
			}
			goto IL_077c;
			IL_02b1:
			list.Add(siteEnvironmentGlobalName);
			global::Sekai.Mysekai.Data.SiteEnvironmentConfig siteEnvironmentConfig;
			global::UnityEngine.Rendering.VolumeProfile volumeProfile;
			if (flag && assetBundleLoader2.ExistsAsset(text))
			{
				siteEnvironmentConfig = assetBundleLoader2.LoadResource<global::Sekai.Mysekai.Data.SiteEnvironmentConfig>(text);
				if (siteEnvironmentConfig == null)
				{
					global::CP.LogUtility.LogError($"環境config ABロードに失敗しました\u3000bundleName={siteEnvironmentGlobalName} resourceName={text} phenomenaId={phenomenaId}");
				}
			}
			else
			{
				siteEnvironmentConfig = assetBundleLoader.LoadResource<global::Sekai.Mysekai.Data.SiteEnvironmentConfig>(text);
				if (siteEnvironmentConfig == null)
				{
					global::CP.LogUtility.LogError($"環境config ABロードに失敗しました\u3000bundleName={siteEnvironmentUniqueName} resourceName={text} phenomenaId={phenomenaId}");
				}
				if (!flag)
				{
					volumeProfile = assetBundleLoader.LoadResource<global::UnityEngine.Rendering.VolumeProfile>(text3);
					goto IL_047c;
				}
			}
			if (!assetBundleLoader2.ExistsAsset(text3))
			{
				volumeProfile = assetBundleLoader.LoadResource<global::UnityEngine.Rendering.VolumeProfile>(text3);
				goto IL_047c;
			}
			volumeProfile = assetBundleLoader2.LoadResource<global::UnityEngine.Rendering.VolumeProfile>(text3);
			goto IL_047c;
			IL_072e:
			if (!assetBundleLoader2.ExistsAsset(text5))
			{
				goto IL_077c;
			}
			global::UnityEngine.GameObject gameObject2 = assetBundleLoader2.LoadResource<global::UnityEngine.GameObject>(text5);
			_ = gameObject2 == null;
			goto IL_0807;
			IL_08aa:
			ct.ThrowIfCancellationRequested();
			string siteName = siteAssetBundleName;
			global::UnityEngine.Color skyBottomColor = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			goto IL_099b;
			IL_077c:
			if (assetBundleLoader.ExistsAsset(text5))
			{
				gameObject2 = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(text5);
				_ = gameObject2 == null;
				if (flag)
				{
					goto IL_0807;
				}
			}
			else
			{
				if (flag)
				{
					gameObject2 = null;
					goto IL_0807;
				}
				gameObject2 = null;
			}
			global::UnityEngine.GameObject gameObject3 = null;
			goto IL_08aa;
			IL_0655:
			if (!assetBundleLoader2.ExistsAsset(text4))
			{
				goto IL_06a3;
			}
			gameObject = assetBundleLoader2.LoadResource<global::UnityEngine.GameObject>(text4);
			_ = gameObject == null;
			goto IL_072e;
			IL_0807:
			if (assetBundleLoader2.ExistsAsset(text6))
			{
				global::Sekai.AssetBundleLoader assetBundleLoader3 = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(siteEnvironmentUniqueName);
				if (assetBundleLoader3 != null)
				{
					gameObject3 = assetBundleLoader3.LoadResource<global::UnityEngine.GameObject>(text6);
					_ = gameObject3 == null;
					list.Add(siteEnvironmentUniqueName);
					goto IL_08aa;
				}
			}
			gameObject3 = null;
			goto IL_08aa;
			IL_0241:
			assetBundleLoader2 = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(siteEnvironmentUniqueName);
			if (assetBundleLoader2 != null)
			{
				goto IL_02b1;
			}
			global::CP.LogUtility.LogError("固有環境データのロードに失敗しました " + siteEnvironmentUniqueName);
			goto IL_0956;
			IL_047c:
			if (volumeProfile == null)
			{
				volumeProfile = global::UnityEngine.Resources.Load<global::UnityEngine.Rendering.VolumeProfile>("PostProcess/HomeSite");
				_ = volumeProfile == null;
			}
			global::UnityEngine.Texture2D rampTexture2;
			if (assetBundleLoader.ExistsAsset(text7))
			{
				global::RampTextureGenerator.RampTexture rampTexture = assetBundleLoader.LoadResource<global::RampTextureGenerator.RampTexture>(text7);
				if (!(rampTexture == null) && !(rampTexture.Texture == null))
				{
					rampTexture2 = rampTexture.Texture;
					global::UnityEngine.Color skyBottomColor2 = rampTexture.GetSkyBottomColor();
					if (!flag)
					{
						float r2 = skyBottomColor2.r;
						float g2 = skyBottomColor2.g;
						float b2 = skyBottomColor2.b;
						a = skyBottomColor2.a;
						b = b2;
						g = g2;
						r = r2;
						goto IL_06a3;
					}
					float r3 = skyBottomColor2.r;
					float g3 = skyBottomColor2.g;
					float b3 = skyBottomColor2.b;
					a = skyBottomColor2.a;
					b = b3;
					g = g3;
					r = r3;
					goto IL_0655;
				}
			}
			if (flag)
			{
				rampTexture2 = null;
				r = 0f;
				g = 0f;
				b = 0f;
				a = 1f;
				goto IL_0655;
			}
			rampTexture2 = null;
			r = 0f;
			g = 0f;
			b = 0f;
			a = 1f;
			goto IL_06a3;
			IL_0956:
			playableAsset = null;
			list = null;
			volumeProfile = null;
			gameObject3 = null;
			gameObject2 = null;
			gameObject = null;
			skyBottomColor = default;
			rampTexture2 = null;
			siteEnvironmentConfig = null;
			siteName = null;
			IL_099b:
			return new EnvironmentLoadData
			{
				siteName = siteName,
				Config = siteEnvironmentConfig,
				RampTexture = rampTexture2,
				SkyBottomColor = skyBottomColor,
				EffectSkyPrefab = gameObject,
				EffectCameraPrefab = gameObject2,
				EffectUniquePrefab = gameObject3,
				PostProcessProfile = volumeProfile,
				AssetBundles = list,
				PlayableAsset = playableAsset
			};
		}
	}
}
