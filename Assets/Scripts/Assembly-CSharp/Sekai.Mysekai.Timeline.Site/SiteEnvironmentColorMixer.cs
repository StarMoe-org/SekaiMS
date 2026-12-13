using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline.Site
{
	public class SiteEnvironmentColorMixer : global::UnityEngine.Playables.PlayableBehaviour
	{
		private SiteEnvironmentColorTrack _track;

		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		private global::UnityEngine.Playables.PlayableDirector _director;

		public void Initialize(SiteEnvironmentColorTrack track, global::UnityEngine.Timeline.TimelineClip[] clips, global::UnityEngine.Playables.PlayableDirector director)
		{
			_track = track;
			_clips = clips;
			_director = director;
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.PrepareFrame(playable, info);
			Execute();
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			ResetColor();
		}

		public void Execute()
		{
			if (_track == null)
			{
				return;
			}
			ResetColor();
			global::UnityEngine.Timeline.TimelineClip clip = GetClip(_director.time);
			SiteEnvironmentColorClip siteEnvironmentColorClip;
			if (clip != null)
			{
				UnityEngine.Object asset = clip.asset;
				siteEnvironmentColorClip = ((asset is not null) ? (asset as SiteEnvironmentColorClip) : null);
			}
			else
			{
				siteEnvironmentColorClip = null;
			}
			if (siteEnvironmentColorClip == null)
			{
				return;
			}
			global::UnityEngine.Gradient gradient = siteEnvironmentColorClip.Gradient;
			if (gradient != null)
			{
				double time = _director.time;
				double start = clip.start;
				double duration = clip.duration;
				float time2;
				if (!((float)((time - start) / duration) < 0f))
				{
					float num = (float)((time - start) / duration);
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					time2 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					time2 = 0f;
				}
				global::UnityEngine.Color color = gradient.Evaluate(time2);
				switch (_track.ControlTarget)
				{
				case ColorControlTarget.None:
					break;
				case ColorControlTarget.SkyAdditiveColor:
					global::Sekai.Mysekai.EnvironmentSkyView.Settings.AdditiveColor = color;
					break;
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case ColorControlTarget.LightAdditiveColor:
					global::Sekai.Mysekai.EnvironmentShaderView.Settings.LightAdditiveColor = color;
					break;
				}
			}
		}

		private void ResetColor()
		{
			switch (_track.ControlTarget)
			{
			case ColorControlTarget.None:
				break;
			case ColorControlTarget.SkyAdditiveColor:
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.Mysekai.EnvironmentSkyView.Settings).TypeHandle);
				global::Sekai.Mysekai.EnvironmentSkyView.Settings.AdditiveColor = default;
				break;
			default:
				throw new global::System.ArgumentOutOfRangeException();
			case ColorControlTarget.LightAdditiveColor:
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.Mysekai.EnvironmentShaderView.Settings).TypeHandle);
				global::Sekai.Mysekai.EnvironmentShaderView.Settings.LightAdditiveColor = default;
				break;
			}
		}

		private global::UnityEngine.Timeline.TimelineClip GetClip(double time)
		{
			global::UnityEngine.Timeline.TimelineClip[] clips = _clips;
			global::UnityEngine.Timeline.TimelineClip timelineClip;
			if (clips.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					timelineClip = clips[(nint)num];
					if (!(timelineClip.start > time) && !(timelineClip.end < time))
					{
						break;
					}
					if (num2 + 1 < clips.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					timelineClip = null;
					break;
				}
			}
			else
			{
				timelineClip = null;
			}
			return timelineClip;
		}
	}
}
