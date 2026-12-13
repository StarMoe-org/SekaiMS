using System;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class OverrideSpringManagerTimestepAsset : global::UnityEngine.Playables.PlayableAsset
	{
		public float timestep = 2f;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::FUnit.OverrideSpringManagerTimestepBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::FUnit.OverrideSpringManagerTimestepBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().timestep = timestep;
			return scriptPlayable;
		}
	}
}
