using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Site;

namespace Sekai.Mysekai
{
	public class JoinMysekaiActionExecutor
	{
		public static async global::Cysharp.Threading.Tasks.UniTask JoinMysekai()
		{
			IJoinMysekaiActionState actionState = GetActionState();
			if (actionState == null)
			{
				return;
			}
			try
			{
				await ChangeSiteCore(actionState, default);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				throw;
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask ChangeSiteCore(IJoinMysekaiActionState actionState, global::System.Threading.CancellationToken token)
		{
			await global::Sekai.Mysekai.Site.SiteManager.Instance.ChangeSite(global::Sekai.MysekaiSiteType.home_site);
			await actionState.OnJoinMysekaiPreAction(token);
			token.ThrowIfCancellationRequested();
			await actionState.OnJoinMysekaiActionCore(token);
			token.ThrowIfCancellationRequested();
			await actionState.JoinMysekaiEndAction(token);
			token.ThrowIfCancellationRequested();
		}

		private static IJoinMysekaiActionState GetActionState()
		{
			if (MysekaiMultiplayController.IsVisiting())
			{
				return new JoinOtherMysekaiActionState();
			}
			if (MysekaiTutorialManager.IsTutorial)
			{
				return new JoinMysekaiTutorialActionState();
			}
			return new JoinMysekaiActionState();
		}
	}
}
