using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	public class RimLightControlAsset : global::UnityEngine.Playables.PlayableAsset
	{
		public global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public float intensity = 1f;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::FUnit.RimLightControlBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::FUnit.RimLightControlBehaviour>.Create(graph);
			RimLightControlBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.color = color;
			behaviour.intensity = intensity;
			return scriptPlayable;
		}
	}
}
