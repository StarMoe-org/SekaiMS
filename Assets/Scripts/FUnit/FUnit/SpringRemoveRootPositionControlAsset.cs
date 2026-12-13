using System;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class SpringRemoveRootPositionControlAsset : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.TooltipAttribute("Y軸のみ動かないようにする")]
		public bool removeYAxisOnly;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::FUnit.SpringRemoveRootPositionControlBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::FUnit.SpringRemoveRootPositionControlBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().removeYAxisOnly = removeYAxisOnly;
			return scriptPlayable;
		}
	}
}
