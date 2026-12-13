using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using Sekai.ApiData;
using Sekai.Mysekai.Data;
using Sekai.Mysekai.HUD;
using Sekai.Mysekai.PostProcess;
using Sekai.Mysekai.Site;
using Sekai.Rendering.Mysekai;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public sealed class SiteEnvironmentViewController : global::UnityEngine.MonoBehaviour
	{
		private const int MAX_ASSETBUNDLE_STACK = 4;

		private bool _isSetup;

		private SiteEnvironmentViewModel _viewModel;

		[global::UnityEngine.SerializeField]
		private EnvironmentShaderView _shaderView;

		[global::UnityEngine.SerializeField]
		internal EnvironmentSkyView _skyView;

		[global::UnityEngine.SerializeField]
		private EnvironmentPostProcessingView _postProcessingView;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::Sekai.Mysekai.PostProcess.SiteEnvironmentPostProcessController _postProcessController;

		[global::UnityEngine.SerializeField]
		private PlainBackground _plainBackground;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private global::UnityEngine.Light _directionalLight;

		private EnvironmentLoadData _currentData;

		private EnvironmentLoadData _prevData;

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiSiteView, global::Sekai.Mysekai.SiteUniqueEffectController> _siteUniqueEffectDict = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiSiteView, global::Sekai.Mysekai.SiteUniqueEffectController>();

		private global::System.Threading.CancellationTokenSource _clossfadeCancellationTokenSource;

		private global::System.Collections.Generic.List<string> _loadAssetBundles;

		private EnvironmentSiteExtensionData _siteExtensionData = EnvironmentSiteExtensionData.Default;

		private global::Sekai.Mysekai.Data.MysekaiGraphicsConfig _graphicsConfig;

		public global::Sekai.Mysekai.PostProcess.SiteEnvironmentPostProcessController PostProcessController => _postProcessController;

		public void Setup(global::UnityEngine.Camera camera)
		{
			_isSetup = true;
			_viewModel = SiteEnvironmentViewModel.Instance;
			_graphicsConfig = MysekaiGraphicsConfigLoader.LoadFromResource();
			enabled = true;
			_loadAssetBundles = new global::System.Collections.Generic.List<string>();
			global::Sekai.Rendering.Mysekai.MysekaiLightManager.ClearCache();
			SetupSky();
			SetupLight();
			_shaderView.Setup();
			_postProcessController = new global::Sekai.Mysekai.PostProcess.SiteEnvironmentPostProcessController();
			_postProcessController.Setup(_postProcessingView);
			_plainBackground.Setup(camera);
			_plainBackground.gameObject.SetActive(value: false);
			if (_playableDirector != null)
			{
				_playableDirector.playableAsset = _currentData.PlayableAsset;
			}
		}

		public void OnUpdate(float deltaTime)
		{
			FieldCamera fieldCamera = ((!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.ExistsInstance) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera);
			PlayerAvatarView avatarView = ((!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance) ? null : ((global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player != null) ? global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView : null));
			SiteEnvironmentViewModel viewModel = _viewModel;
			if (viewModel != null)
			{
				EnvironmentShaderViewModel shader = viewModel.Shader;
				shader.Light = _directionalLight;
				shader.SiteExtensionData = _siteExtensionData;
			}
			_shaderView?.OnUpdate();
			_skyView?.OnUpdate();
			if (_postProcessingView != null)
			{
				_postProcessingView.enabled = !global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.PostProcess.IsDisable;
			}
			_postProcessController?.OnUpdate(deltaTime, fieldCamera);
			UpdateDither(avatarView, fieldCamera);
		}

		private void UpdateDither(PlayerAvatarView avatarView, FieldCamera fieldCamera)
		{
			if (!(avatarView == null) && !(fieldCamera == null) && !(_graphicsConfig == null))
			{
				global::UnityEngine.Camera viewCamera = fieldCamera.ViewCamera;
				global::UnityEngine.Vector3 position = avatarView.transform.position;
				global::Sekai.Mysekai.Data.MysekaiGraphicsConfig graphicsConfig = _graphicsConfig;
				float y = graphicsConfig.SiteObjectCircleDitherPositionOffset.y;
				float z = graphicsConfig.SiteObjectCircleDitherPositionOffset.z;
				float x = graphicsConfig.SiteObjectCircleDitherPositionOffset.x;
				global::UnityEngine.Vector3 ditherAvatarViewPosition = viewCamera.WorldToScreenPoint(new global::UnityEngine.Vector3
				{
					x = position.x + x,
					y = position.y + y,
					z = position.z + z
				});
				float siteObjectDitherMinDistance = _graphicsConfig.SiteObjectDitherMinDistance;
				global::Sekai.Rendering.Mysekai.MysekaiDitherSettings.DitherStartDistance = ditherAvatarViewPosition.z + siteObjectDitherMinDistance;
				global::Sekai.Rendering.Mysekai.MysekaiDitherSettings.DitherAvatarViewPosition = ditherAvatarViewPosition;
			}
		}

		private static bool IsUseAssetBundle()
		{
			return true;
		}

		public async global::Cysharp.Threading.Tasks.UniTask CreateEnvironmentAsync(MysekaiSiteView siteView, string siteName, int phenomenaId)
		{
			if (!_isSetup)
			{
				global::CP.LogUtility.LogError("Setupが呼ばれていません。CreateEnvironmentAsyncを呼ぶ前にSetupを呼ぶ必要があります");
			}
			_prevData = _currentData;
			EnvironmentLoadData environmentLoadData = await LoadData(siteName, phenomenaId);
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
			_currentData = new EnvironmentLoadData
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
			};
			if (_currentData.Config != null)
			{
				RefreshShaderConfig();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.SetRenderer(_currentData.Config.RendererType);
				PushAndRotateAssetBundles(_currentData.AssetBundles);
			}
			RefreshPostProcess(_currentData.PostProcessProfile);
			RefreshRampTexture(_currentData.RampTexture);
			RefreshTimeline(_currentData.PlayableAsset);
			RefreshGlobalEffect(_currentData);
			RefreshUniqueEffect(siteView, _currentData);
			RefreshEffectVisible(siteName, siteView);
			RefreshGridColor(_currentData.Config);
		}

		public void RefreshGridColor(global::Sekai.Mysekai.Data.SiteEnvironmentConfig environmentConfig)
		{
			global::Sekai.Mysekai.HUD.GridColorProfile gridColorProfile = global::Sekai.Mysekai.HUD.GridColorProfileLoader.LoadColorProfile(environmentConfig);
			if (gridColorProfile == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "配色データが読み込めなかったので、グリッドカラーが更新できませんでした");
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentViewManager>.Instance.SetGridColor(gridColorProfile);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HUD.MysekaiGridManager>.Instance.UpdateGridColor(gridColorProfile);
		}

		private void RefreshTimeline(global::UnityEngine.Playables.PlayableAsset playableAsset)
		{
			if (!(_playableDirector == null))
			{
				_playableDirector.playableAsset = playableAsset;
				_playableDirector.Play();
			}
		}

		private void RefreshShaderConfig()
		{
			if (_shaderView == null)
			{
				global::CP.LogUtility.LogError("_shaderViewが null です。インスペクターを確認してください");
			}
			else
			{
				_shaderView.SetEnvironmentData(_currentData);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.EnvironmentLoadData> LoadData(string siteName, int phenomenaId)
		{
			global::UnityEngine.Playables.PlayableAsset playableAsset;
			global::System.Collections.Generic.List<string> assetBundles2;
			global::UnityEngine.Rendering.VolumeProfile volumeProfile;
			global::UnityEngine.GameObject effectUniquePrefab2;
			global::UnityEngine.GameObject effectCameraPrefab2;
			global::UnityEngine.GameObject effectSkyPrefab2;
			float a2;
			float b2;
			float g2;
			float r2;
			global::UnityEngine.Texture2D rampTexture2;
			global::Sekai.Mysekai.Data.SiteEnvironmentConfig siteEnvironmentConfig;
			int phenomenaId3;
			string text;
			global::UnityEngine.Color skyBottomColor;
			if (IsUseAssetBundle())
			{
				EnvironmentLoadData environmentLoadData = await SiteEnvironmentAssetBundleLoader.LoadEnvironmentDataAsync(siteName, phenomenaId, this.GetCancellationTokenOnDestroy());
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
				playableAsset = environmentLoadData.PlayableAsset;
				assetBundles2 = assetBundles;
				volumeProfile = postProcessProfile;
				effectUniquePrefab2 = effectUniquePrefab;
				effectCameraPrefab2 = effectCameraPrefab;
				effectSkyPrefab2 = effectSkyPrefab;
				a2 = a;
				b2 = b;
				g2 = g;
				r2 = r;
				rampTexture2 = rampTexture;
				siteEnvironmentConfig = config;
				phenomenaId3 = phenomenaId2;
				text = siteName2;
			}
			else
			{
				string phenomenaAssetBundleName = SiteEnvironmentUtility.GetPhenomenaAssetBundleName(phenomenaId);
				if (string.IsNullOrEmpty(phenomenaAssetBundleName))
				{
					playableAsset = null;
					assetBundles2 = null;
					effectUniquePrefab2 = null;
					effectCameraPrefab2 = null;
					effectSkyPrefab2 = null;
					skyBottomColor = default;
					rampTexture2 = null;
					phenomenaId3 = 0;
					text = null;
					volumeProfile = null;
					siteEnvironmentConfig = null;
				}
				else
				{
					EnvironmentLoadData environmentLoadData2 = SiteEnvironmentResourceLoader.LoadEnvironmentData(siteName, phenomenaAssetBundleName);
					global::Sekai.Mysekai.Data.SiteEnvironmentConfig config2 = environmentLoadData2.Config;
					global::UnityEngine.Rendering.VolumeProfile postProcessProfile2 = environmentLoadData2.PostProcessProfile;
					string siteName3 = environmentLoadData2.siteName;
					int phenomenaId4 = environmentLoadData2.phenomenaId;
					global::UnityEngine.Texture2D rampTexture3 = environmentLoadData2.RampTexture;
					global::UnityEngine.Color skyBottomColor2 = environmentLoadData2.SkyBottomColor;
					global::UnityEngine.GameObject effectSkyPrefab3 = environmentLoadData2.EffectSkyPrefab;
					global::UnityEngine.GameObject effectCameraPrefab3 = environmentLoadData2.EffectCameraPrefab;
					global::UnityEngine.GameObject effectUniquePrefab3 = environmentLoadData2.EffectUniquePrefab;
					global::System.Collections.Generic.List<string> assetBundles3 = environmentLoadData2.AssetBundles;
					playableAsset = environmentLoadData2.PlayableAsset;
					assetBundles2 = assetBundles3;
					effectUniquePrefab2 = effectUniquePrefab3;
					effectCameraPrefab2 = effectCameraPrefab3;
					effectSkyPrefab2 = effectSkyPrefab3;
					skyBottomColor = skyBottomColor2;
					rampTexture2 = rampTexture3;
					phenomenaId3 = phenomenaId4;
					text = siteName3;
					volumeProfile = postProcessProfile2;
					siteEnvironmentConfig = config2;
				}
				if (!(siteEnvironmentConfig == null) && !(volumeProfile == null))
				{
					goto IL_0564;
				}
				EnvironmentLoadData environmentLoadData3 = await SiteEnvironmentAssetBundleLoader.LoadEnvironmentDataAsync(siteName, phenomenaId, this.GetCancellationTokenOnDestroy());
				string siteName4 = environmentLoadData3.siteName;
				int phenomenaId5 = environmentLoadData3.phenomenaId;
				global::Sekai.Mysekai.Data.SiteEnvironmentConfig config3 = environmentLoadData3.Config;
				global::UnityEngine.Texture2D rampTexture4 = environmentLoadData3.RampTexture;
				float r3 = environmentLoadData3.SkyBottomColor.r;
				float g3 = environmentLoadData3.SkyBottomColor.g;
				float b3 = environmentLoadData3.SkyBottomColor.b;
				float a3 = environmentLoadData3.SkyBottomColor.a;
				global::UnityEngine.GameObject effectSkyPrefab4 = environmentLoadData3.EffectSkyPrefab;
				global::UnityEngine.GameObject effectCameraPrefab4 = environmentLoadData3.EffectCameraPrefab;
				global::UnityEngine.GameObject effectUniquePrefab4 = environmentLoadData3.EffectUniquePrefab;
				global::UnityEngine.Rendering.VolumeProfile postProcessProfile3 = environmentLoadData3.PostProcessProfile;
				global::System.Collections.Generic.List<string> assetBundles4 = environmentLoadData3.AssetBundles;
				playableAsset = environmentLoadData3.PlayableAsset;
				assetBundles2 = assetBundles4;
				volumeProfile = postProcessProfile3;
				effectUniquePrefab2 = effectUniquePrefab4;
				effectCameraPrefab2 = effectCameraPrefab4;
				effectSkyPrefab2 = effectSkyPrefab4;
				a2 = a3;
				b2 = b3;
				g2 = g3;
				r2 = r3;
				rampTexture2 = rampTexture4;
				siteEnvironmentConfig = config3;
				phenomenaId3 = phenomenaId5;
				text = siteName4;
			}
			skyBottomColor = new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = a2
			};
			IL_0564:
			if (string.IsNullOrEmpty(text))
			{
				text = siteName;
			}
			return new EnvironmentLoadData
			{
				siteName = text,
				phenomenaId = phenomenaId3,
				Config = siteEnvironmentConfig,
				RampTexture = rampTexture2,
				SkyBottomColor = skyBottomColor,
				EffectSkyPrefab = effectSkyPrefab2,
				EffectCameraPrefab = effectCameraPrefab2,
				EffectUniquePrefab = effectUniquePrefab2,
				PostProcessProfile = volumeProfile,
				AssetBundles = assetBundles2,
				PlayableAsset = playableAsset
			};
		}

		private void RefreshPostProcess(global::UnityEngine.Rendering.VolumeProfile profile)
		{
			if (_postProcessingView == null)
			{
				global::CP.LogUtility.LogError("_postProcessingViewが null です。インスペクターを確認してください");
			}
			else
			{
				_postProcessingView.SetProfile(profile);
			}
		}

		private void RefreshRampTexture(global::UnityEngine.Texture2D rampTexture)
		{
			if (!(rampTexture == null))
			{
				_skyView.Setup();
				_skyView.SetRampTexture(rampTexture);
			}
		}

		private void RefreshGlobalEffect(EnvironmentLoadData data)
		{
			if (_skyView.EnvironmentSkyEffect != null)
			{
				SiteEnvironmentUtility.StopEffect(_skyView.EnvironmentSkyEffect);
			}
			if (data.EffectSkyPrefab != null)
			{
				if (!(_skyView != null))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCameraEffectController.ChangeSiteEnvironmentEffect(data.EffectCameraPrefab);
					return;
				}
				if (!(_skyView.EffectRoot != null))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCameraEffectController.ChangeSiteEnvironmentEffect(data.EffectCameraPrefab);
					return;
				}
				EnvironmentSkyView skyView = _skyView;
				skyView.EnvironmentSkyEffect = SiteEnvironmentUtility.EmitEffect(targetTransform: skyView.EffectRoot, prefab: data.EffectSkyPrefab);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCameraEffectController.ChangeSiteEnvironmentEffect(data.EffectCameraPrefab);
		}

		private void RefreshUniqueEffect(MysekaiSiteView siteView, EnvironmentLoadData data)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentViewManager>.Instance.GetSiteUniqueEffectController(siteView).ChangeSiteEnvironmentEffect(data.EffectUniquePrefab);
		}

		public void ShowPlainBackground(bool isShow)
		{
			_plainBackground.gameObject.SetActive(isShow);
		}

		private void SetupComponents()
		{
			SetupSky();
			SetupLight();
		}

		private void SetupSky()
		{
			if (!(_skyView == null))
			{
				_skyView.Setup();
			}
		}

		private void SetupLight()
		{
			if (_directionalLight == null)
			{
				_directionalLight = base.gameObject.GetComponentInChildren<global::UnityEngine.Light>();
				if (_directionalLight == null)
				{
					_directionalLight = UnityEngine.Object.FindObjectOfType<global::UnityEngine.Light>();
				}
				if (_directionalLight == null)
				{
					global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("Directional Light");
					gameObject.transform.SetParent(transform);
					_directionalLight = gameObject.AddComponent<global::UnityEngine.Light>();
				}
			}
			_directionalLight.type = global::UnityEngine.LightType.Directional;
			_directionalLight.shadows = global::UnityEngine.LightShadows.Soft;
		}

		public bool IsRequirePlainBackground(global::Sekai.MysekaiSiteType siteType)
		{
			return (uint)(siteType + -1) < 3u;
		}

		public async global::Cysharp.Threading.Tasks.UniTask CrossFade(EnvironmentCrossFieldParam environmentCrossFieldParam)
		{
			global::System.Threading.CancellationTokenSource clossfadeCancellationTokenSource = _clossfadeCancellationTokenSource;
			if (clossfadeCancellationTokenSource != null)
			{
				clossfadeCancellationTokenSource.Cancel();
				_clossfadeCancellationTokenSource.Dispose();
				_clossfadeCancellationTokenSource = null;
			}
			_clossfadeCancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			await CrossFadeCore(environmentCrossFieldParam, _clossfadeCancellationTokenSource.Token);
			global::System.Threading.CancellationTokenSource clossfadeCancellationTokenSource2 = _clossfadeCancellationTokenSource;
			if (clossfadeCancellationTokenSource2 != null)
			{
				clossfadeCancellationTokenSource2.Dispose();
				_clossfadeCancellationTokenSource = null;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask CrossFadeCore(EnvironmentCrossFieldParam environmentCrossFieldParam, global::System.Threading.CancellationToken ct)
		{
			if (_skyView == null)
			{
				global::CP.LogUtility.LogError("_skyView is null");
				return;
			}
			global::Sekai.ApiData.MasterMysekaiSite afterSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(environmentCrossFieldParam.NextSiteId);
			(bool, EnvironmentLoadData) tuple = await SiteEnvironmentAssetBundleLoader.LoadEnvironmentDataAsync(afterSite.assetbundleName, environmentCrossFieldParam.NextPhenomenaId, ct).SuppressCancellationThrow();
			string siteName = tuple.Item2.siteName;
			int phenomenaId = tuple.Item2.phenomenaId;
			global::Sekai.Mysekai.Data.SiteEnvironmentConfig config = tuple.Item2.Config;
			global::UnityEngine.Texture2D rampTexture = tuple.Item2.RampTexture;
			float r = tuple.Item2.SkyBottomColor.r;
			float g = tuple.Item2.SkyBottomColor.g;
			float b = tuple.Item2.SkyBottomColor.b;
			float a = tuple.Item2.SkyBottomColor.a;
			global::UnityEngine.GameObject effectSkyPrefab = tuple.Item2.EffectSkyPrefab;
			global::UnityEngine.GameObject effectCameraPrefab = tuple.Item2.EffectCameraPrefab;
			global::UnityEngine.GameObject effectUniquePrefab = tuple.Item2.EffectUniquePrefab;
			global::UnityEngine.Rendering.VolumeProfile postProcessProfile = tuple.Item2.PostProcessProfile;
			global::System.Collections.Generic.List<string> assetBundles = tuple.Item2.AssetBundles;
			global::UnityEngine.Playables.PlayableAsset playableAsset = tuple.Item2.PlayableAsset;
			bool item = tuple.Item1;
			global::UnityEngine.Playables.PlayableAsset playableAsset2 = playableAsset;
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
			int phenomenaId2 = phenomenaId;
			string siteName2 = siteName;
			EnvironmentLoadData nextData = new EnvironmentLoadData
			{
				siteName = siteName2,
				phenomenaId = phenomenaId2,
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
				PlayableAsset = playableAsset2
			};
			if (!item)
			{
				if (nextData.Config == null)
				{
					global::CP.LogUtility.LogError("環境データのロードに失敗したため、クロスフェードを中断します");
					return;
				}
				if (!ct.IsCancellationRequested)
				{
					PushAndRotateAssetBundles(nextData.AssetBundles);
					_prevData = _currentData;
					_currentData = nextData;
					EmitCrossFadeUniqueEffect(environmentCrossFieldParam, nextData, ct).Forget();
					ShowPlainBackground(IsRequirePlainBackground(afterSite.SiteType));
					StopSkyEffect(environmentCrossFieldParam, nextData);
					_skyView.Setup();
					_skyView.PrepareCrossFade(_prevData.RampTexture, nextData.RampTexture);
					_shaderView.PrepareCrossFade(_prevData, nextData);
					await DoCrossFadeAsync(environmentCrossFieldParam.FadeAnimationDuration, 0f, 1f, ct);
					CreateSkyEffect(environmentCrossFieldParam, nextData);
					RefreshTimeline(nextData.PlayableAsset);
					if (_shaderView != null)
					{
						RefreshShaderView(nextData);
					}
					if (_postProcessingView != null)
					{
						RefreshPostProcess(nextData.PostProcessProfile);
					}
					return;
				}
				throw new global::System.OperationCanceledException();
			}
			throw new global::System.OperationCanceledException();
		}

		private void StopSkyEffect(EnvironmentCrossFieldParam parameter, EnvironmentLoadData nextData)
		{
			if (nextData.Config == null || _prevData.Config == null)
			{
				return;
			}
			if (parameter.NextPhenomenaId == parameter.PrevPhenomenaId)
			{
				global::Sekai.Mysekai.Data.SiteEnvironmentConfig config = _prevData.Config;
				if (nextData.Config.RendererType == config.RendererType)
				{
					return;
				}
			}
			if (_skyView.EnvironmentSkyEffect != null)
			{
				SiteEnvironmentUtility.StopEffect(_skyView.EnvironmentSkyEffect, immediate: true);
				_skyView.EnvironmentSkyEffect = null;
			}
		}

		private void CreateSkyEffect(EnvironmentCrossFieldParam parameter, EnvironmentLoadData nextData)
		{
			if (parameter.NextPhenomenaId == parameter.PrevPhenomenaId)
			{
				global::Sekai.Mysekai.Data.SiteEnvironmentConfig config = _prevData.Config;
				if (nextData.Config.RendererType != config.RendererType)
				{
					RefreshGlobalEffect(_currentData);
				}
			}
			else
			{
				RefreshGlobalEffect(_currentData);
			}
			RefreshEffectVisible(parameter.NextSiteId);
		}

		private async global::Cysharp.Threading.Tasks.UniTask DoCrossFadeAsync(float fadeTime, float startProgress, float endProgress, global::System.Threading.CancellationToken ct)
		{
			float time = 0f;
			float num = 0f;
			bool flag;
			while (true)
			{
				if (!(num < fadeTime))
				{
					flag = false;
					break;
				}
				EnvironmentShaderView shaderView = _shaderView;
				float num7;
				if (!(num / fadeTime < 0f))
				{
					float num2 = num / fadeTime;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				shaderView.FadeProgress = startProgress + num7 * (endProgress - startProgress);
				EnvironmentSkyView skyView = _skyView;
				float num13;
				if (!(num / fadeTime < 0f))
				{
					float num8 = num / fadeTime;
					float num9 = 1f;
					float num10 = num8;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
				}
				else
				{
					num13 = 0f;
				}
				skyView.FadeProgress = startProgress + num13 * (endProgress - startProgress);
				if (await global::Cysharp.Threading.Tasks.UniTask.Yield(ct).SuppressCancellationThrow())
				{
					flag = true;
					break;
				}
				float num14 = time;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				time = num14 + deltaTime;
				num = num14 + deltaTime;
			}
			float fadeProgress = (_shaderView.FadeProgress = endProgress);
			_skyView.FadeProgress = fadeProgress;
			if (!flag)
			{
				return;
			}
			throw new global::System.OperationCanceledException();
		}

		private void RefreshShaderView(EnvironmentLoadData nextData)
		{
			if (_shaderView == null)
			{
				global::CP.LogUtility.LogError("_shaderViewが null です。インスペクターを確認してください");
			}
			else
			{
				_shaderView.SetEnvironmentData(nextData);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask EmitCrossFadeUniqueEffect(EnvironmentCrossFieldParam environmentCrossFieldParam, EnvironmentLoadData data, global::System.Threading.CancellationToken ct)
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(environmentCrossFieldParam.PrevSiteId);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentViewManager>.Instance.GetSiteUniqueEffectController(site.SiteView).StopSiteEnvironmentEffect();
			ISiteController nextSiteController = null;
			float timeout = 0f;
			while (nextSiteController?.SiteView == null && timeout < 5f)
			{
				nextSiteController = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(environmentCrossFieldParam.NextSiteId);
				timeout += global::UnityEngine.Time.deltaTime;
				await global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
			}
			if (nextSiteController?.SiteView != null)
			{
				RefreshUniqueEffect(nextSiteController.SiteView, data);
			}
			RefreshEffectVisible(nextSiteController);
		}

		public void CancelClossFade()
		{
			_clossfadeCancellationTokenSource?.Cancel();
		}

		private void PushAndRotateAssetBundles(global::System.Collections.Generic.List<string> bundleNames)
		{
			if (bundleNames == null)
			{
				return;
			}
			foreach (string bundleName in bundleNames)
			{
				PushAndRotateAssetBundle(bundleName);
			}
		}

		private void PushAndRotateAssetBundle(string bundleName)
		{
			if (!_loadAssetBundles.Contains(bundleName))
			{
				_loadAssetBundles.Add(bundleName);
				global::System.Collections.Generic.List<string> loadAssetBundles = _loadAssetBundles;
				if (loadAssetBundles.Count >= 5)
				{
					string assetName = loadAssetBundles[0];
					_loadAssetBundles.RemoveAt(0);
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetName);
				}
			}
		}

		public void SetSiteExtension(EnvironmentSiteExtensionData data)
		{
			_siteExtensionData = data;
		}

		public void ChangePlainBgTexture(global::UnityEngine.Texture2D texture)
		{
			_plainBackground.ChangeTexture(texture);
		}

		public void SetTreasureShadowPosition(int treasureIndex, global::UnityEngine.Vector3 treasurePosition)
		{
			SiteEnvironmentViewModel viewModel = _viewModel;
			if (viewModel == null)
			{
				return;
			}
			SiteTreasureShadowViewModel treasureShadow = viewModel.TreasureShadow;
			if (treasureShadow == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (treasureIndex < 2)
			{
				treasureShadow.TreasureShadows[treasureIndex].TreasurePosition = treasurePosition;
				return;
			}
			object arg = treasureIndex;
			if (_viewModel.TreasureShadow == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::CP.LogUtility.LogError(string.Format("影の最大数を超える紙飛行機インデックスが指定されました。{0}={1} maxCount = {2}", "treasureIndex", arg, 2));
		}

		public void SetTreasureShadowIntensity(int treasureIndex, float intensity)
		{
			SiteEnvironmentViewModel viewModel = _viewModel;
			if (viewModel == null)
			{
				return;
			}
			SiteTreasureShadowViewModel treasureShadow = viewModel.TreasureShadow;
			if (treasureShadow == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (treasureIndex < 2)
			{
				treasureShadow.TreasureShadows[treasureIndex].ShadowIntensity = intensity;
				return;
			}
			object arg = treasureIndex;
			if (_viewModel.TreasureShadow == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::CP.LogUtility.LogError(string.Format("影の最大数を超える紙飛行機インデックスが指定されました。{0}={1} maxCount = {2}", "treasureIndex", arg, 2));
		}

		public void SetupPlainBackgroundCamera(global::UnityEngine.Camera camera)
		{
			_plainBackground.Setup(camera);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public SiteEnvironmentEffector GetGlobalEffector()
		{
			return _skyView.EnvironmentSkyEffect;
		}

		public SiteUniqueEffectController GetSiteUniqueEffectController(MysekaiSiteView siteView)
		{
			SiteUniqueEffectController siteUniqueEffectController;
			if (_siteUniqueEffectDict.TryGetValue(siteView, out var value))
			{
				siteUniqueEffectController = value;
			}
			else
			{
				siteUniqueEffectController = new SiteUniqueEffectController();
				_siteUniqueEffectDict.Add(siteView, siteUniqueEffectController);
			}
			siteUniqueEffectController.Setup(siteView);
			return siteUniqueEffectController;
		}

		private void RefreshEffectVisible(int siteId)
		{
			RefreshEffectVisible(global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(siteId));
		}

		private void RefreshEffectVisible(ISiteController siteController)
		{
			if (siteController != null)
			{
				RefreshEffectVisible(siteController.SiteModel.IsIndoor, siteController.SiteView);
			}
		}

		private void RefreshEffectVisible(string siteName, MysekaiSiteView siteView)
		{
			RefreshEffectVisible(siteName == "first_floor" || siteName == "second_floor" || siteName == "third_floor", siteView);
		}

		private void RefreshEffectVisible(bool isIndoor, MysekaiSiteView siteView)
		{
			SiteEnvironmentEffector globalSkyEffect = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentViewManager>.Instance.GetGlobalSkyEffect();
			SiteUniqueEffectController siteUniqueEffectController = GetSiteUniqueEffectController(siteView);
			SiteEnvironmentEffector siteEnvironmentEffect = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCameraEffectController.GetSiteEnvironmentEffect();
			if (globalSkyEffect != null)
			{
				globalSkyEffect.gameObject.SetActive(!isIndoor);
			}
			siteUniqueEffectController?.SetShow(!isIndoor);
			if (siteEnvironmentEffect != null)
			{
				siteEnvironmentEffect.gameObject.SetActive(!isIndoor);
			}
		}
	}
}
