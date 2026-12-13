using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.FixtureIdleAnimation))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(FixtureCharacterEmoticonClip))]
	public class FixtureCharacterEmoticonTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FixtureCharacterEmoticonBehaviour> _behaviour;

		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			_playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			_behaviour = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FixtureCharacterEmoticonBehaviour>.Create(graph);
			_behaviour.GetBehaviour().Initialize(this, _playableDirector);
			return _behaviour;
		}
	}
}
