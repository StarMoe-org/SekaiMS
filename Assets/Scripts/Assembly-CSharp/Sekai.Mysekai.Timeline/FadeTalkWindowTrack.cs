using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(FadeTalkWindowClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.ScreenLayerMysekaiMysekaiCutScene))]
	public class FadeTalkWindowTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadeTalkWindowBehaviour> _behaviour;

		private global::UnityEngine.GameObject _gameObject;

		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			_behaviour = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadeTalkWindowBehaviour>.Create(graph);
			_gameObject = gameObject;
			_behaviour.GetBehaviour().Initialize(this);
			(clip.asset as FadeTalkWindowClip).Initialize(this);
			return _behaviour;
		}

		public void RefreshBindings()
		{
			SetReferences(_gameObject);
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
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadeTalkWindowMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadeTalkWindowMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(this);
			return scriptPlayable;
		}

		public void SetCurrentClip(global::UnityEngine.Timeline.TimelineClip clip)
		{
			_currentClip = clip;
		}

		public global::UnityEngine.Timeline.TimelineClip GetCurrentClip()
		{
			return _currentClip;
		}
	}
}
