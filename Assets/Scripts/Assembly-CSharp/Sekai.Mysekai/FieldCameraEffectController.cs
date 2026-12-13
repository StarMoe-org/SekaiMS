using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class FieldCameraEffectController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _mysekaiParticle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RawImage _concentrationLineImage;

		private SiteEnvironmentEffector _siteEnvironmentEffector;

		private global::UnityEngine.Transform _siteEnvironmentEffectRoot;

		private void Awake()
		{
		}

		public void Setup(global::UnityEngine.Transform cameraRoot)
		{
			_siteEnvironmentEffectRoot = cameraRoot;
		}

		public void SetMysekaiParticleActive(bool isActive)
		{
			_mysekaiParticle.Play(isActive);
		}

		public void SetConcentrationLineActive(bool isActive)
		{
			_concentrationLineImage.enabled = isActive;
		}

		public void ChangeSiteEnvironmentEffect(global::UnityEngine.GameObject prefab)
		{
			if (_siteEnvironmentEffector != null)
			{
				SiteEnvironmentUtility.StopEffect(_siteEnvironmentEffector);
			}
			if (!(prefab == null))
			{
				_siteEnvironmentEffector = SiteEnvironmentUtility.EmitEffect(prefab, _siteEnvironmentEffectRoot, SiteEnvironmentEffector.RotationType.Fix);
			}
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public SiteEnvironmentEffector GetSiteEnvironmentEffect()
		{
			return _siteEnvironmentEffector;
		}
	}
}
