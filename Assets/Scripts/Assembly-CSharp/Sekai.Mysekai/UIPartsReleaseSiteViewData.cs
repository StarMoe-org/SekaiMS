using System;

namespace Sekai.Mysekai
{
	public class UIPartsReleaseSiteViewData
	{
		public string Description { get; }

		public global::System.Action OnTransition { get; }

		public UIPartsReleaseSiteViewData(int siteId, global::System.Action onTransition = null)
		{
			Description = string.Format(global::Sekai.WordingManager.Get("WORD_SITE_RELEASE"), MysekaiUtility.GetMysekaiSiteUnlockLevel(siteId));
			OnTransition = onTransition;
		}
	}
}
