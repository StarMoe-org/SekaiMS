using System;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class ResetSpringBonesToAnimationAsset : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.TooltipAttribute("シミュレーションを行う回数")]
		public int iterationCount = 5;

		[global::UnityEngine.TooltipAttribute("一回のシミュレーションの時間間隔（秒）")]
		public float deltaTime = 1f / 30f;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::FUnit.ResetSpringBonesToAnimationBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::FUnit.ResetSpringBonesToAnimationBehaviour>.Create(graph);
			ResetSpringBonesToAnimationBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.iterationCount = iterationCount;
			behaviour.deltaTime = deltaTime;
			return scriptPlayable;
		}
	}
}
