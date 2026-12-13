using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ChangeLipSyncPresetClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.NPCAvatarView))]
	public class ChangeLipSyncPresetTrack : MysekaiCharacterTrackAsset<ChangeLipSyncPresetClip>
	{
		private global::UnityEngine.Playables.PlayableDirector playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.ChangeLipSyncPresetBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.ChangeLipSyncPresetBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			ChangeLipSyncPresetClip changeLipSyncPresetClip = ((asset is null) ? null : (asset as ChangeLipSyncPresetClip));
			if (changeLipSyncPresetClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(changeLipSyncPresetClip, this);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.ChangeLipSyncPresetBehaviour>.Create(graph, inputCount);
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
