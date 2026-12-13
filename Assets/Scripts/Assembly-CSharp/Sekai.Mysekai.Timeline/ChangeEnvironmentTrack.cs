using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ChangeEnvironmentClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.ScreenLayerMysekaiMysekaiCutScene))]
	public class ChangeEnvironmentTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeEnvironmentBehaviour> _ChangeEnvironmentBehaviour;

		private ChangeEnvironmentMixerBehaviour _textMixerBehaviour;

		private global::UnityEngine.GameObject _gameObject;

		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			_ChangeEnvironmentBehaviour = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeEnvironmentBehaviour>.Create(graph);
			_gameObject = gameObject;
			_ChangeEnvironmentBehaviour.GetBehaviour().Initialize(this);
			return _ChangeEnvironmentBehaviour;
		}

		private void SetReferences(global::UnityEngine.GameObject gameObject)
		{
			UnityEngine.Object genericBinding = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
			global::UnityEngine.GameObject gameObject2 = ((genericBinding is null) ? null : (genericBinding as global::UnityEngine.GameObject));
			if (!(gameObject2 == null))
			{
				_screenLayerMysekaiCutScene = gameObject2.GetComponent<global::Sekai.Mysekai.IScreenLayerMysekaiCutScene>();
			}
		}

		public global::Sekai.Mysekai.IScreenLayerMysekaiCutScene GetScreenLayer()
		{
			return _screenLayerMysekaiCutScene;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeEnvironmentMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeEnvironmentMixerBehaviour>.Create(graph, inputCount);
			_textMixerBehaviour = scriptPlayable.GetBehaviour();
			return scriptPlayable;
		}

		public void RefreshBindings()
		{
			SetReferences(_gameObject);
		}
	}
}
