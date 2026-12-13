using UnityEngine.Timeline;

namespace FUnit
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SetSpringBonesDisabledAsset))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(SpringManager))]
	public class SetSpringBonesDisabledTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public void ClearCachedBones()
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				((SetSpringBonesDisabledAsset)clip.asset).ClearCachedBones();
			}
		}

		public void CacheBones(SpringManager springManager)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				((SetSpringBonesDisabledAsset)clip.asset).CacheBones(springManager);
			}
		}
	}
}
