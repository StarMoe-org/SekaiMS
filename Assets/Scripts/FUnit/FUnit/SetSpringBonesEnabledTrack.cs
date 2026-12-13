using UnityEngine.Timeline;

namespace FUnit
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SetSpringBonesEnabledAsset))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(SpringManager))]
	public class SetSpringBonesEnabledTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public void ClearCachedBones()
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				((SetSpringBonesEnabledAsset)clip.asset).ClearCachedBones();
			}
		}

		public void CacheBones(SpringManager springManager)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				((SetSpringBonesEnabledAsset)clip.asset).CacheBones(springManager);
			}
		}
	}
}
