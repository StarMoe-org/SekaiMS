using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline.Site
{
	[global::System.SerializableAttribute]
	public class ValueNoiseClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _noiseIntensityCurve = global::UnityEngine.AnimationCurve.Linear(0f, 1f, 1f, 1f);

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float _noiseIntensity;

		[global::UnityEngine.SerializeField]
		private float _noiseFrequency = 30f;

		public global::UnityEngine.AnimationCurve NoiseIntensityCurve => _noiseIntensityCurve;

		public float NoiseIntensity => _noiseIntensity;

		public float NoiseFrequency => _noiseFrequency;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.Playable.Create(graph);
		}
	}
}
