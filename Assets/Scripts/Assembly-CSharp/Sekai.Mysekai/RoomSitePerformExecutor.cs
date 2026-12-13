using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Site;

namespace Sekai.Mysekai
{
	public static class RoomSitePerformExecutor
	{
		public static bool IsExecuting { get; private set; }

		public static async global::Cysharp.Threading.Tasks.UniTask PlayRoomSiteExpansionPerformAsync(global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			if (IsExecuting)
			{
				return;
			}
			IsExecuting = true;
			global::Sekai.ScreenManager.Instance.SetLayerCanvasGroup(global::Sekai.DisplayLayerType.Layer_UI, interactable: false);
			MyRoomSiteController currentFloor = null;
			bool isExecutedOtherFloor = false;
			ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
			if (currentSite != null && currentSite is MyRoomSiteController)
			{
				MyRoomSiteController myRoomSiteController = currentSite as MyRoomSiteController;
				currentFloor = myRoomSiteController;
				currentFloor.RemoveCollisionSensorEvent();
				await myRoomSiteController.PlaySiteExpansionAnimationIfNeed();
			}
			int num = 1;
			while (true)
			{
				int i = num;
				if (num >= 4)
				{
					break;
				}
				if (num != (int)global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)
				{
					ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite((global::Sekai.MysekaiSiteType)i);
					if (site != null && site is MyRoomSiteController)
					{
						isExecutedOtherFloor = isExecutedOtherFloor | await (site as MyRoomSiteController).PlayOtherSiteExpansionAnimationIfNeed();
					}
				}
				num = i + 1;
			}
			if (isExecutedOtherFloor)
			{
				await global::Sekai.Mysekai.Site.SiteManager.SetupRoom(currentFloor);
				await global::Sekai.Mysekai.Site.SiteActionExecutor.FadeInMyRoomAsync(token, 1.5f);
			}
			if (currentFloor != null)
			{
				currentFloor.AddCollisionSensorEvent();
			}
			global::Sekai.ScreenManager.Instance.SetLayerCanvasGroup(global::Sekai.DisplayLayerType.Layer_UI, interactable: true);
			IsExecuting = false;
		}
	}
}
