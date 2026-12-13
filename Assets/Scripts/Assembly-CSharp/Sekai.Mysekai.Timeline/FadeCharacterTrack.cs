using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(FadeCharacterClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.NPCAvatarView))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	public class FadeCharacterTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadeCharacterBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadeCharacterBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().SetTrack(this);
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			_playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadeCharacterMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadeCharacterMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(this);
			return scriptPlayable;
		}

		public global::Sekai.Mysekai.NPCAvatarView GetCurrentCharacter()
		{
			if (_playableDirector == null)
			{
				return null;
			}
			UnityEngine.Object genericBinding = _playableDirector.GetGenericBinding(this);
			if (genericBinding is null)
			{
				return null;
			}
			if (!(genericBinding is global::Sekai.Mysekai.NPCAvatarView))
			{
				return null;
			}
			return genericBinding as global::Sekai.Mysekai.NPCAvatarView;
		}
	}
}
