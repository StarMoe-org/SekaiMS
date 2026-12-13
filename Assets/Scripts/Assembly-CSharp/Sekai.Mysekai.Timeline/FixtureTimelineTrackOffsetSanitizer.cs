using System;
using System.Collections.Generic;
using FUnit;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public static class FixtureTimelineTrackOffsetSanitizer
	{
		public static void Sanitize(global::UnityEngine.Playables.PlayableDirector playableDirector)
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
			foreach (global::UnityEngine.Timeline.AnimationTrack item in timelineAsset.GetAllTracksOfType<global::UnityEngine.Timeline.AnimationTrack>())
			{
				float x = item.position.x;
				float y = item.position.y;
				float z = item.position.z;
				float x2 = global::UnityEngine.Vector3.zero.x;
				float y2 = global::UnityEngine.Vector3.zero.y;
				float z2 = global::UnityEngine.Vector3.zero.z;
				if (!((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)) < 9.9999994E-11f))
				{
					continue;
				}
				global::UnityEngine.Quaternion rotation = item.rotation;
				float x3 = global::UnityEngine.Quaternion.identity.x;
				float y3 = global::UnityEngine.Quaternion.identity.y;
				float z3 = global::UnityEngine.Quaternion.identity.z;
				float w = global::UnityEngine.Quaternion.identity.w;
				if (rotation.w * w + (rotation.z * z3 + (rotation.x * x3 + rotation.y * y3)) > 0.999999f)
				{
					if (IsFixtureTrack(item))
					{
						string name = timelineAsset.name;
						SanitizeFixtureTrack(item, null);
					}
					else if (item.trackOffset != global::UnityEngine.Timeline.TrackOffset.ApplyTransformOffsets)
					{
						item.trackOffset = global::UnityEngine.Timeline.TrackOffset.ApplyTransformOffsets;
					}
				}
			}
		}

		private static bool IsFixtureTrack(global::UnityEngine.Timeline.AnimationTrack animationTrack)
		{
			return animationTrack.name.Contains("Fixture1");
		}

		private static void SanitizeFixtureTrack(global::UnityEngine.Timeline.AnimationTrack animationTrack, string timelineName)
		{
			if (animationTrack.trackOffset == global::UnityEngine.Timeline.TrackOffset.ApplyTransformOffsets)
			{
				bool flag = HasRootTransformClip(animationTrack);
				animationTrack.trackOffset = global::UnityEngine.Timeline.TrackOffset.ApplySceneOffsets;
			}
		}

		private static void NormalizeCharacterTrack(global::UnityEngine.Timeline.AnimationTrack animationTrack)
		{
			if (animationTrack.trackOffset != global::UnityEngine.Timeline.TrackOffset.ApplyTransformOffsets)
			{
				animationTrack.trackOffset = global::UnityEngine.Timeline.TrackOffset.ApplyTransformOffsets;
			}
		}

		private static bool HasRootTransformClip(global::UnityEngine.Timeline.AnimationTrack animationTrack)
		{
			if (HasRootTransforms(animationTrack.infiniteClip))
			{
				return true;
			}
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TimelineClip> enumerator = animationTrack.GetClips().GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					if (HasRootTransforms(enumerator.Current.GetAnimationClip()))
					{
						goto IL_00d5;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_010b;
			}
			ex2 = null;
			IL_010b:
			if (enumerator != null)
			{
				flag = false;
			}
			else
			{
				flag = false;
				goto IL_0144;
			}
			IL_0135:
			enumerator.Dispose();
			goto IL_0144;
			IL_00d5:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0135;
			}
			ex2 = null;
			IL_0144:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
		}

		private static bool HasRootTransforms(global::UnityEngine.AnimationClip animationClip)
		{
			if (!(animationClip == null))
			{
				if (animationClip.empty)
				{
					return false;
				}
				if (!animationClip.hasGenericRootTransform)
				{
					if (animationClip.hasMotionCurves)
					{
						return true;
					}
					return animationClip.hasRootCurves;
				}
				return true;
			}
			return false;
		}
	}
}
