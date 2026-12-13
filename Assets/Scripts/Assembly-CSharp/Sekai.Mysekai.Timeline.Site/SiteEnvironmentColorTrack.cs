using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline.Site
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SiteEnvironmentColorClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 0f)]
	public class SiteEnvironmentColorTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.SerializeField]
		private ColorControlTarget _controlTarget;

		private SiteEnvironmentColorMixer _behaviour;

		public ColorControlTarget ControlTarget => _controlTarget;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip timelineClip)
		{
			return base.CreatePlayable(graph, gameObject, timelineClip);
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.Site.SiteEnvironmentColorMixer> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.Site.SiteEnvironmentColorMixer>.Create(graph, inputCount);
			SiteEnvironmentColorMixer behaviour = scriptPlayable.GetBehaviour();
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
