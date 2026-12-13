using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline.Site
{
	[global::System.SerializableAttribute]
	public class SiteEnvironmentValueClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float _scale = 1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _curve = new global::UnityEngine.AnimationCurve();

		public float Scale => _scale;

		public global::UnityEngine.AnimationCurve Curve => _curve;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.Playable.Create(graph);
		}
	}
}
