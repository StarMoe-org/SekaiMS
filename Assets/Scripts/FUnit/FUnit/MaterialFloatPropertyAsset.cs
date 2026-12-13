using System;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class MaterialFloatPropertyAsset : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float value;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::FUnit.MaterialFloatPropertyBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::FUnit.MaterialFloatPropertyBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().value = value;
			return scriptPlayable;
		}
	}
}
