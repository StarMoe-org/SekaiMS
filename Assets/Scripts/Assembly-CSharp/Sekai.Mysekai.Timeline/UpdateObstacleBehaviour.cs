using Sekai.Mysekai.Site;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class UpdateObstacleBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public UpdateObstacleClip Clip;

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
			if (!(instance == null))
			{
				global::Sekai.Mysekai.ISiteController site = instance.GetSite(global::Sekai.MysekaiSiteType.home_site);
				global::Sekai.Mysekai.HomeSiteController homeSiteController = ((site == null) ? null : (site as global::Sekai.Mysekai.HomeSiteController));
				if (!(homeSiteController == null))
				{
					homeSiteController.UpdateObstacle(Clip.SiteLevel);
				}
			}
		}
	}
}
