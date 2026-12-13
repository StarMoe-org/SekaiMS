using System;
using Sekai.Mysekai.Site;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class HideSiteObstacleBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public HideSiteObstacleClip Clip;

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			SetDitherObstacle(1f - (float)(playable.GetTime() / playable.GetDuration()));
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			SetDitherObstacle(1f);
		}

		public override void OnGraphStop(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStop(playable);
			SetDitherObstacle(0f);
		}

		private void SetDitherObstacle(float rate)
		{
			global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
			if (instance == null)
			{
				return;
			}
			global::Sekai.Mysekai.ISiteController site = instance.GetSite(global::Sekai.MysekaiSiteType.home_site);
			global::Sekai.Mysekai.HomeSiteController homeSiteController = ((site == null) ? null : (site as global::Sekai.Mysekai.HomeSiteController));
			if (!(homeSiteController == null))
			{
				int siteLevel = Clip.SiteLevel;
				float value;
				if (!(rate < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(rate);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					value = ((rate == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(rate < num)) ? num : rate))))));
				}
				else
				{
					value = 0f;
				}
				homeSiteController.SetDitherObstacle(siteLevel, value);
			}
		}
	}
}
