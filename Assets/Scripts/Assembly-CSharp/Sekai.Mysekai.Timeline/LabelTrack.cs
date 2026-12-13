using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.ScreenLayerMysekaiMysekaiCutScene))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(LabelClip))]
	public class LabelTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.LabelBehaviour> _labelBehaviour;

		private LabelMixerBehaviour _textMixerBehaviour;

		private global::UnityEngine.GameObject _gameObject;

		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			_labelBehaviour = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.LabelBehaviour>.Create(graph);
			_gameObject = gameObject;
			_labelBehaviour.GetBehaviour().Initialize(this);
			return _labelBehaviour;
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
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.LabelMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.LabelMixerBehaviour>.Create(graph, inputCount);
			_textMixerBehaviour = scriptPlayable.GetBehaviour();
			return scriptPlayable;
		}

		public void RefreshBindings()
		{
			SetReferences(_gameObject);
		}
	}
}
