using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(EmoticonClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.NPCAvatarView))]
	public class EmoticonTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.PlayableDirector playableDirector;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.EmoticonMixerBehaviour>.Create(graph, inputCount);
		}

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.EmoticonBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.EmoticonBehaviour>.Create(graph);
			EmoticonBehaviour behaviour = scriptPlayable.GetBehaviour();
			UnityEngine.Object asset = clip.asset;
			behaviour.SetClip((asset is null) ? null : (asset as EmoticonClip));
			behaviour.SetTrack(this);
			return scriptPlayable;
		}

		private global::Sekai.Mysekai.NPCAvatarView GetNPCAvatarView()
		{
			global::Sekai.Mysekai.NPCAvatarView bindingCharacter = GetBindingCharacter();
			return (!(bindingCharacter == null)) ? bindingCharacter : null;
		}

		public global::Sekai.Mysekai.NPCAvatarView GetBindingCharacter()
		{
			if (playableDirector == null)
			{
				return null;
			}
			UnityEngine.Object genericBinding = playableDirector.GetGenericBinding(this);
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
