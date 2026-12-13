using System.Diagnostics.CodeAnalysis;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Data;
using Sekai.Mysekai.HUD;
using Sekai.Mysekai.Site;
using Sekai.Rendering.Mysekai;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SiteEnvironmentViewManager : MysekaiSingletonMonoBehaviour<SiteEnvironmentViewManager>
	{
		private bool _isSetup;

		private ShaderDebugColorMode _shaderDebugColorMode;

		private SiteEnvironmentViewController _viewController;

		public global::UnityEngine.Transform ViewControllerTransform => _viewController.transform;

		private global::Sekai.Mysekai.HUD.GridColorProfile GridColorProfile
		{
			get
			{
				return SiteEnvironmentViewModel.Instance.GridColorProfile;
			}
			set
			{
				SiteEnvironmentViewModel.Instance.GridColorProfile = value;
			}
		}

		private global::Sekai.Mysekai.Data.SiteEnvironmentConfig CurrentSiteEnvironmentConfig => SiteEnvironmentViewModel.Instance.CurrentConfig;

		public ShaderDebugColorMode ShaderDebugMode
		{
			get
			{
				return _shaderDebugColorMode;
			}
			set
			{
				_shaderDebugColorMode = value;
			}
		}

		public void Setup(SiteEnvironmentViewController viewController)
		{
			_viewController = viewController;
			_isSetup = true;
		}

		private void Update()
		{
			if (_viewController != null)
			{
				_viewController.OnUpdate(global::UnityEngine.Time.deltaTime);
			}
			if (CurrentSiteEnvironmentConfig != null && CurrentSiteEnvironmentConfig.IsGridDirty && _viewController != null)
			{
				_viewController.RefreshGridColor(CurrentSiteEnvironmentConfig);
				CurrentSiteEnvironmentConfig.ResetGridDirtyFlag();
			}
			if (GridColorProfile != null && GridColorProfile.IsDirty)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HUD.MysekaiGridManager>.Instance.UpdateGridColor(GridColorProfile);
				GridColorProfile.ResetFlags();
			}
		}

		public void SetGridColor(global::Sekai.Mysekai.HUD.GridColorProfile colorProfile)
		{
			SiteEnvironmentViewModel.Instance.GridColorProfile = colorProfile;
		}

		public async global::Cysharp.Threading.Tasks.UniTask CreateEnvironmentAsync(MysekaiSiteView siteView, string siteName, int phenomenaId)
		{
			if (_isSetup)
			{
				if (_viewController == null)
				{
					global::CP.LogUtility.LogError("SiteEnvironmentViewControllerが存在しません。");
					return;
				}
				await _viewController.CreateEnvironmentAsync(siteView, siteName, phenomenaId);
				MysekaiSiteModel siteModel = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel;
				if (MysekaiUtility.IsPlaySitePhenomenaSound(siteModel.SiteType))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiPhenomenaSEManager>.Instance.PlaySitePhenomenaSE(phenomenaId, siteModel.SiteId);
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiPhenomenaSEManager>.Instance.StopSitePhenomenaSE();
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Setupが呼ばれていません。CreateEnvironmentAsyncを呼ぶ前にSetupを呼ぶ必要があります");
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask CrossFade(EnvironmentCrossFieldParam environmentCrossFieldParam)
		{
			await _viewController.CrossFade(environmentCrossFieldParam);
		}

		public void CancelClossFade()
		{
			_viewController.CancelClossFade();
		}

		public void ResetGlobalDissolve()
		{
			_viewController.SetSiteExtension(EnvironmentSiteExtensionData.Default);
		}

		public void SetSiteExtension(EnvironmentSiteExtensionData data)
		{
			_viewController.SetSiteExtension(data);
		}

		public void SetTreasureShadowPosition(int treasureIndex, global::UnityEngine.Vector3 treasurePosition)
		{
			_viewController.SetTreasureShadowPosition(treasureIndex, treasurePosition);
		}

		public void SetTreasureShadowIntensity(int treasureIndex, float intensity)
		{
			_viewController.SetTreasureShadowIntensity(treasureIndex, intensity);
		}

		public void ChangePlainBgTexture(global::UnityEngine.Texture2D texture)
		{
			_viewController.ChangePlainBgTexture(texture);
		}

		public void SetupPlainBackgroundCamera(global::UnityEngine.Camera camera)
		{
			_viewController.SetupPlainBackgroundCamera(camera);
		}

		public void DisableFog(bool disableFog)
		{
			global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.PostProcess.IsDisableFog = disableFog;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public SiteEnvironmentEffector GetGlobalSkyEffect()
		{
			return _viewController._skyView.EnvironmentSkyEffect;
		}

		public SiteUniqueEffectController GetSiteUniqueEffectController(MysekaiSiteView siteView)
		{
			return _viewController.GetSiteUniqueEffectController(siteView);
		}

		public void ShowPlainBackground(global::Sekai.MysekaiSiteType siteType)
		{
			_viewController.ShowPlainBackground((uint)(siteType + -1) < 3u);
		}
	}
}
