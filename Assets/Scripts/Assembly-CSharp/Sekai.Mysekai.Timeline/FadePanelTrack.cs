using System;
using CP;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.ScreenLayerMysekaiMysekaiCutScene))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(FadeInClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(FadeOutClip))]
	public class FadePanelTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadePanelBehaviour> _FadeInBehaviour;

		private global::UnityEngine.GameObject _gameObject;

		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			_FadeInBehaviour = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadePanelBehaviour>.Create(graph);
			_gameObject = gameObject;
			_FadeInBehaviour.GetBehaviour().Initialize(this);
			return _FadeInBehaviour;
		}

		private void SetReferences(global::UnityEngine.GameObject gameObject)
		{
			if (!global::CP.GameObjectUtility.IsNull(gameObject))
			{
				UnityEngine.Object genericBinding = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
				global::UnityEngine.GameObject gameObject2 = ((genericBinding is null) ? null : (genericBinding as global::UnityEngine.GameObject));
				if (!(gameObject2 == null))
				{
					_screenLayerMysekaiCutScene = gameObject2.GetComponent<global::Sekai.Mysekai.IScreenLayerMysekaiCutScene>();
				}
			}
		}

		public global::Sekai.Mysekai.IScreenLayerMysekaiCutScene GetScreenLayer()
		{
			return _screenLayerMysekaiCutScene;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadePanelMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadePanelMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(this);
			return scriptPlayable;
		}

		public void RefreshBindings()
		{
			SetReferences(_gameObject);
		}
	}
}
