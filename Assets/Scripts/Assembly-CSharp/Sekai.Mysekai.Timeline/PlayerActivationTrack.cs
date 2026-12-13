using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(PlayerActivationClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	public class PlayerActivationTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.PlayerActivationBehaviour> _playerActivationBehaviour;

		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			_playerActivationBehaviour = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.PlayerActivationBehaviour>.Create(graph);
			_playerActivationBehaviour.GetBehaviour().Setup(gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>());
			return _playerActivationBehaviour;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.PlayerActivationMixerBehaviour>.Create(graph, inputCount);
		}
	}
}
