using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(BGMClip))]
	public class BGMTrack : global::UnityEngine.Timeline.TrackAsset
	{
		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.BGMBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.BGMBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().Initialize(this);
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.BGMBehaviour>.Create(graph, inputCount);
		}
	}
}
