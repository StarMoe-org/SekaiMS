using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class SiteUniqueEffectController
	{
		private SiteEnvironmentEffector _siteEnvironmentEffector;

		private MysekaiSiteView _siteView;

		public void Setup(MysekaiSiteView siteView)
		{
			_siteView = siteView;
		}

		public void StopSiteEnvironmentEffect()
		{
			if (!(_siteView == null) && !(_siteEnvironmentEffector == null))
			{
				SiteEnvironmentUtility.StopEffect(_siteEnvironmentEffector);
			}
		}

		public void ChangeSiteEnvironmentEffect(global::UnityEngine.GameObject prefab)
		{
			if (!(_siteView == null))
			{
				StopSiteEnvironmentEffect();
				if (!(prefab == null))
				{
					_siteEnvironmentEffector = SiteEnvironmentUtility.EmitEffect(prefab, _siteView.transform);
				}
			}
		}

		public void SetShow(bool show)
		{
			if (!(_siteEnvironmentEffector == null))
			{
				_siteEnvironmentEffector.gameObject.SetActive(show);
			}
		}
	}
}
