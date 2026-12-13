using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ChangeIKTargetClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.NPCAvatarView))]
	public class ChangeIKTargetTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		public global::UnityEngine.Playables.PlayableDirector PlayableDirector => _playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeIKTargetBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeIKTargetBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			ChangeIKTargetClip changeIKTargetClip = ((asset is null) ? null : (asset as ChangeIKTargetClip));
			if (changeIKTargetClip != null)
			{
				scriptPlayable.GetBehaviour().SetTrack(this);
				changeIKTargetClip.Initialize(_playableDirector);
			}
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

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			_playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeIKTargetMixerBehaviour>.Create(graph, inputCount);
		}
	}
}
