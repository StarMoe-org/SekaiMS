using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(FixtureIdleAnimationLoopFlagClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 0.9f, 0.3f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.FixtureIdleAnimation))]
	public class FixtureIdleAnimationLoopFlagTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			_playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FixtureIdleAnimationLoopFlagBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FixtureIdleAnimationLoopFlagBehaviour>.Create(graph);
			global::UnityEngine.Object asset = clip.asset;
			FixtureIdleAnimationLoopFlagClip fixtureIdleAnimationLoopFlagClip = ((asset is null) ? null : (asset as FixtureIdleAnimationLoopFlagClip));
			if (fixtureIdleAnimationLoopFlagClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(startTime: clip.start, track: this, loopCount: fixtureIdleAnimationLoopFlagClip.LoopCount);
			}
			return scriptPlayable;
		}

		public global::Sekai.Mysekai.FixtureIdleAnimation GetBindingObject()
		{
			if (_playableDirector == null)
			{
				return null;
			}
			global::UnityEngine.Object genericBinding = _playableDirector.GetGenericBinding(this);
			if (genericBinding is null)
			{
				return null;
			}
			if (!(genericBinding is global::Sekai.Mysekai.FixtureIdleAnimation))
			{
				return null;
			}
			return genericBinding as global::Sekai.Mysekai.FixtureIdleAnimation;
		}
	}
}
