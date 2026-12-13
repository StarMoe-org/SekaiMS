using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Site;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class UpdateMyRoomBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public UpdateMyRoomClip Clip;

		private global::UnityEngine.Playables.Playable _playable;

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			_playable = playable;
			UpdateRoomView().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateRoomView()
		{
			try
			{
				_playable.GetGraph().GetRootPlayable(0).SetSpeed(0.0);
				global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
				if (instance == null)
				{
					return;
				}
				global::Sekai.Mysekai.ISiteController site = instance.GetSite(instance.CurrentSiteType);
				global::Sekai.Mysekai.MyRoomSiteController myRoomSiteController;
				if (site != null)
				{
					myRoomSiteController = site as global::Sekai.Mysekai.MyRoomSiteController;
					if (site is global::Sekai.Mysekai.MyRoomSiteController)
					{
					}
				}
				else
				{
					myRoomSiteController = null;
				}
				if (!(myRoomSiteController == null))
				{
					await myRoomSiteController.UpdateRoomView(Clip.FromLevel);
					bool isFade = false;
					global::Sekai.ScreenManager.Instance.FadeOut(onFinish: () =>
					{
						isFade = true;
					}, color: new global::UnityEngine.Color
					{
						a = 1f
					}, delay: 0f, duration: 1f);
					await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFade);
					await myRoomSiteController.UpdateRoomView(Clip.ToLevel);
					isFade = false;
					global::Sekai.ScreenManager.Instance.FadeIn(0f, 1f, () =>
					{
						isFade = true;
					});
					await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFade);
				}
			}
			finally
			{
				_playable.GetGraph().GetRootPlayable(0).SetSpeed(1.0);
			}
		}
	}
}
