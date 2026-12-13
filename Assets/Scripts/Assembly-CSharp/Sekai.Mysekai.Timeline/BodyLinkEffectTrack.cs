using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(BodyLinkEffectClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.PlayerAvatarView))]
	public class BodyLinkEffectTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.Playable playable = base.CreatePlayable(graph, gameObject, clip);
			if (playable.IsValid())
			{
				if (!(playable.GetPlayableType() == typeof(BodyLinkEffectBehaviour)))
				{
					return playable;
				}
				((global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.BodyLinkEffectBehaviour>)playable).GetBehaviour().BindContext(this, _playableDirector);
			}
			return playable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			_playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return base.CreateTrackMixer(graph, gameObject, inputCount);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.Mysekai.PlayerAvatarView GetBindingCharacter()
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
			if (!(genericBinding is global::Sekai.Mysekai.PlayerAvatarView))
			{
				return null;
			}
			return genericBinding as global::Sekai.Mysekai.PlayerAvatarView;
		}
	}
}
