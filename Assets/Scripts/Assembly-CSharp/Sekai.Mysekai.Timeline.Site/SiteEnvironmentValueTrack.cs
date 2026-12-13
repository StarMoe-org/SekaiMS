using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline.Site
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SiteEnvironmentValueClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 0f)]
	public class SiteEnvironmentValueTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.SerializeField]
		private float _scale = 1f;

		[global::UnityEngine.SerializeField]
		private ValueControlTarget _controlTarget;

		private SiteEnvironmentValueMixer _behaviour;

		public float Scale => _scale;

		public ValueControlTarget ControlTarget => _controlTarget;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip timelineClip)
		{
			return base.CreatePlayable(graph, gameObject, timelineClip);
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.Site.SiteEnvironmentValueMixer> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.Site.SiteEnvironmentValueMixer>.Create(graph, inputCount);
			SiteEnvironmentValueMixer behaviour = scriptPlayable.GetBehaviour();
			behaviour.Initialize(this, GetClips().ToArray(), go.GetComponent<global::UnityEngine.Playables.PlayableDirector>());
			_behaviour = behaviour;
			return scriptPlayable;
		}

		private void OnValidate()
		{
			_behaviour?.Execute();
		}
	}
}
