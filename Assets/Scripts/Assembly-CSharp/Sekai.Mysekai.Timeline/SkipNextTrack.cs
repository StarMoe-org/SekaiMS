using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SkipNextClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.ScreenLayerMysekaiMysekaiCutScene))]
	public class SkipNextTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.SkipNextBehaviour> _SkipNextBehaviour;

		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private global::UnityEngine.GameObject _gameObject;

		private global::Sekai.Mysekai.IScreenLayerMysekaiCutScene _screenLayerMysekaiCutScene;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			_SkipNextBehaviour = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.SkipNextBehaviour>.Create(graph);
			_playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			_gameObject = gameObject;
			return _SkipNextBehaviour;
		}

		public void SetupReferences()
		{
			if (!(_gameObject == null))
			{
				UnityEngine.Object genericBinding = _gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
				global::UnityEngine.GameObject gameObject = ((genericBinding is null) ? null : (genericBinding as global::UnityEngine.GameObject));
				if (!(gameObject == null))
				{
					_screenLayerMysekaiCutScene = gameObject.GetComponent<global::Sekai.Mysekai.IScreenLayerMysekaiCutScene>();
				}
			}
		}

		public global::Sekai.Mysekai.IScreenLayerMysekaiCutScene GetScreenLayer()
		{
			return _screenLayerMysekaiCutScene;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.SkipNextMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.SkipNextMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(_playableDirector, this);
			return scriptPlayable;
		}

		public global::UnityEngine.Timeline.TimelineClip GetCurrentClip()
		{
			if (_playableDirector == null)
			{
				return null;
			}
			double time = _playableDirector.time;
			return GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
			{
				double num = clip.start;
				double num2 = time;
				return num < num2 && num2 < clip.end;
			});
		}
	}
}
