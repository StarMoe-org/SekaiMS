using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public static class FixtureTimelineEaseInjector
	{
		private const float EASE_DURATION_SECONDS = 0.25f;

		private const float MAX_EASE_RATIO_TO_CLIP_DURATION = 0.5f;

		private const double INJECTED_EASE_VALUE_TOLERANCE = 0.0001;

		public static void Inject(global::UnityEngine.Playables.PlayableDirector playableDirector, bool injectEaseOut = true)
		{
			if (!global::UnityEngine.Application.isPlaying || playableDirector == null)
			{
				return;
			}
			global::UnityEngine.Playables.PlayableAsset playableAsset = playableDirector.playableAsset;
			global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
			if (timelineAsset == null)
			{
				return;
			}
			foreach (global::UnityEngine.Timeline.AnimationTrack item in timelineAsset.GetOutputTracks().OfType<global::UnityEngine.Timeline.AnimationTrack>())
			{
				if (!IsFixtureTrack(item))
				{
					string name = timelineAsset.name;
					InjectToTrack(item, null, injectEaseOut);
				}
			}
		}

		private static bool IsFixtureTrack(global::UnityEngine.Timeline.AnimationTrack track)
		{
			return track.name.Contains("Fixture1");
		}

		private static void InjectToTrack(global::UnityEngine.Timeline.AnimationTrack track, string timelineName, bool injectEaseOut)
		{
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TimelineClip> enumerator = track.GetClips().GetEnumerator();
			global::UnityEngine.Timeline.TimelineClip timelineClip = null;
			global::UnityEngine.Timeline.TimelineClip timelineClip2 = null;
			try
			{
				while (enumerator.MoveNext())
				{
					global::UnityEngine.Timeline.TimelineClip current = enumerator.Current;
					while (true)
					{
						if (timelineClip2 != null)
						{
							if (current.start < timelineClip2.start)
							{
								timelineClip2 = null;
								continue;
							}
							break;
						}
						timelineClip2 = current;
						break;
					}
					if (timelineClip == null)
					{
						timelineClip = current;
					}
					else if (current.start + current.duration > timelineClip.start + timelineClip.duration)
					{
						timelineClip = current;
					}
				}
			}
			finally
			{
				enumerator?.Dispose();
			}
		}

		private static bool CanInjectEase(global::UnityEngine.Timeline.TimelineClip clip)
		{
			UnityEngine.Object asset = clip.asset;
			global::UnityEngine.Timeline.AnimationPlayableAsset animationPlayableAsset = ((asset is null) ? null : (asset as global::UnityEngine.Timeline.AnimationPlayableAsset));
			if (!(animationPlayableAsset == null))
			{
				if (animationPlayableAsset.clip == null)
				{
					return false;
				}
				double easeInDuration = clip.easeInDuration;
				if (!(easeInDuration <= 0.0) && !IsInjectedEaseValue(easeInDuration, clip))
				{
					return false;
				}
				double easeOutDuration = clip.easeOutDuration;
				if (!(easeOutDuration <= 0.0))
				{
					return IsInjectedEaseValue(easeOutDuration, clip);
				}
				return true;
			}
			return false;
		}

		private static bool IsEaseAbsentOrInjected(double easeDuration, global::UnityEngine.Timeline.TimelineClip clip)
		{
			if (!(easeDuration <= 0.0))
			{
				return IsInjectedEaseValue(easeDuration, clip);
			}
			return true;
		}

		private static bool IsInjectedEaseValue(double easeDuration, global::UnityEngine.Timeline.TimelineClip clip)
		{
			return global::System.Math.Abs(easeDuration - CalcEaseDuration(clip)) < 0.0001;
		}

		private static string BuildSkipReason(global::UnityEngine.Timeline.TimelineClip clip)
		{
			UnityEngine.Object asset = clip.asset;
			global::UnityEngine.Timeline.AnimationPlayableAsset animationPlayableAsset = ((asset is null) ? null : (asset as global::UnityEngine.Timeline.AnimationPlayableAsset));
			if (animationPlayableAsset == null)
			{
				string text = clip.asset?.GetType().Name;
				return "AnimationPlayableAssetではない(asset=" + ((text != null) ? text : "null") + ")";
			}
			if (animationPlayableAsset.clip == null)
			{
				return "AnimationClipがnull";
			}
			return $"Ease設定済み(easeIn={clip.easeInDuration:F3} easeOut={clip.easeOutDuration:F3})";
		}

		private static double CalcEaseDuration(global::UnityEngine.Timeline.TimelineClip clip)
		{
			return global::System.Math.Min(0.25, clip.duration * 0.5);
		}
	}
}
