using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ChangeLipSyncStateClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.NPCAvatarView))]
	public class ChangeLipSyncStateTrack : MysekaiCharacterTrackAsset<ChangeLipSyncStateClip>
	{
		private global::UnityEngine.Playables.PlayableDirector playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeLipSyncStateBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeLipSyncStateBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			ChangeLipSyncStateClip changeLipSyncStateClip = ((asset is null) ? null : (asset as ChangeLipSyncStateClip));
			if (changeLipSyncStateClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(changeLipSyncStateClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeLipSyncStateMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeLipSyncStateMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(state, this);
			return scriptPlayable;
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
