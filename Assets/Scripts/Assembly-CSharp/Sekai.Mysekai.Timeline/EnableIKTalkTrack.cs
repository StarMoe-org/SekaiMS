using System;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(EnableIKTalkClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.NPCAvatarView))]
	public class EnableIKTalkTrack : MysekaiCharacterTrackAsset<EnableIKTalkClip>
	{
		private global::UnityEngine.Playables.PlayableDirector playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.EnableIKTalkBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.EnableIKTalkBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			if (((asset is null) ? null : (asset as EnableIKTalkClip)) != null)
			{
				scriptPlayable.GetBehaviour().Initialize(this);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.EnableIKTalkMixerBehaviour>.Create(graph, inputCount);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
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
