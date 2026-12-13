using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;

using Sekai.Mysekai.Notification;
using Sekai.Mysekai.Site;

namespace Sekai.Mysekai
{
	public static class HomeSitePerformExecutor
	{
		private static bool _isExecuting;

		public static async global::Cysharp.Threading.Tasks.UniTask PlayHomeSitePerformAsync(global::System.Threading.CancellationToken cancellationTokenOnDestroy)
		{
			if (!_isExecuting)
			{
				_isExecuting = true;
				bool isExpansion = await global::Sekai.Mysekai.Site.SiteActionExecutor.PlaySiteExpansionCutSceneIfNeeded(global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId());
				await MysekaiUtility.ShowPlayerRankUpDialogIfNeededAsync(cancellationTokenOnDestroy);
				if (isExpansion)
				{
					MysekaiMissionUtility.ExpansionToMissionScreen();
				}
				_isExecuting = false;
			}
		}

		public static bool IsExecuting()
		{
			return _isExecuting;
		}
	}
}
