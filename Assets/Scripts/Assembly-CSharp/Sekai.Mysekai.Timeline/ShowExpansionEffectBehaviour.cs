using System;
using CP;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class ShowExpansionEffectBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public ShowExpansionEffectClip Clip;

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentViewManager>.ExistsInstance)
			{
				float dissolveSmoothness = global::Sekai.Mysekai.EnvironmentSiteExtensionData.Default.DissolveSmoothness;
				float limitLineWidth = global::Sekai.Mysekai.EnvironmentSiteExtensionData.Default.LimitLineWidth;
				double time = playable.GetTime();
				double duration = playable.GetDuration();
				ShowExpansionEffectClip clip = Clip;
				float minRadius = clip.MinRadius;
				float maxRadius = clip.MaxRadius;
				global::UnityEngine.Color fadeColor = clip.FadeColor;
				float gradientRange = clip.gradientRange;
				float endRadius = clip.EndRadius;
				global::UnityEngine.Vector3 centerPosition = clip.CenterPosition;
				float startRadius = clip.StartRadius;
				global::UnityEngine.Color edgeColor = clip.EdgeColor;
				global::Sekai.Mysekai.SiteEnvironmentViewManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentViewManager>.Instance;
				if (instance is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Sekai.Mysekai.EnvironmentSiteExtensionData siteExtension = new global::Sekai.Mysekai.EnvironmentSiteExtensionData
				{
					IsActive = true,
					CenterPosition = centerPosition,
					DissolveSmoothness = dissolveSmoothness,
					DissoveEdgeColor = edgeColor,
					FadeColor = fadeColor
				};
				float num6;
				if (!((float)(time / duration) < 0f))
				{
					float num = (float)(time / duration);
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					num6 = 0f;
				}
				siteExtension.Radius = startRadius + num6 * (endRadius - startRadius);
				float num12;
				if (!((float)(time / duration) < 0f))
				{
					float num7 = (float)(time / duration);
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				float num13 = startRadius + num12 * (endRadius - startRadius);
				float num14 = 0f;
				float num15 = gradientRange;
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				siteExtension.InnerRadius = num13 - ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 > num14)) ? num14 : num15))))));
				siteExtension.FadeMinRadius = minRadius;
				siteExtension.FadeMaxRadius = maxRadius;
				siteExtension.LimitLineWidth = limitLineWidth;
				instance.SetSiteExtension(siteExtension);
			}
		}

		public override void OnGraphStop(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStop(playable);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentViewManager>.Instance.ResetGlobalDissolve();
		}
	}
}
