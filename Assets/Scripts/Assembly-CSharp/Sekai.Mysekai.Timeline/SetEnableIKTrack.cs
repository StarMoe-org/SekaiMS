using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.NPCAvatarView))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SetEnableIKClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	public class SetEnableIKTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.SetEnableIKBehaviour>.Create(graph);
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			_playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.SetEnableIKMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.SetEnableIKMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().SetTrack(this);
			scriptPlayable.GetBehaviour().SetPlayableDirector(_playableDirector);
			return scriptPlayable;
		}

		public global::Sekai.Mysekai.NPCAvatarView GetBindingCharacter()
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
