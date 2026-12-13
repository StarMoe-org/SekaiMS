using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	public class BodyLinkEffectClip : global::UnityEngine.Playables.PlayableAsset
	{
		public enum LinkTarget
		{
			Root,
			Hip,
			Head
		}

		public LinkTarget target;

		public global::UnityEngine.GameObject effectPrefab;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.BodyLinkEffectBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.BodyLinkEffectBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().Initialize(this);
			return scriptPlayable;
		}
	}
}
