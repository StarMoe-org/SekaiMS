using System;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class WindVolumeControlAsset : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.TooltipAttribute("力の全体にかかる割合")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float weight = 1f;

		[global::UnityEngine.TooltipAttribute("風の強さの下限")]
		[global::UnityEngine.HeaderAttribute("風の強さ")]
		public float minStrength;

		[global::UnityEngine.TooltipAttribute("風の強さの上限")]
		public float maxStrength = 100f;

		[global::UnityEngine.TooltipAttribute("上下の角度範囲（度）")]
		[global::UnityEngine.RangeAttribute(0f, 89f)]
		[global::UnityEngine.HeaderAttribute("角度範囲（度）")]
		public float maxAngle = 20f;

		[global::UnityEngine.HeaderAttribute("速度（回転／秒）")]
		[global::UnityEngine.TooltipAttribute("強さの変化する速度（回転／数）")]
		public float strengthSpeed = 1f;

		[global::UnityEngine.TooltipAttribute("上下の変化する速度（回転／数）")]
		public float spreadSpeed = 1f;

		[global::UnityEngine.TooltipAttribute("回転の変化する速度（回転／数）")]
		public float spinSpeed = 0.5f;

		[global::UnityEngine.HeaderAttribute("ボーン座標による変化")]
		[global::UnityEngine.TooltipAttribute("ボーン座標による変化の波の幅")]
		public float peakDistance = 0.2f;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::FUnit.WindVolumeControlBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::FUnit.WindVolumeControlBehaviour>.Create(graph);
			WindVolumeControlBehaviour behaviour = scriptPlayable.GetBehaviour();
			float num = weight;
			float num2 = minStrength;
			float num3 = maxStrength;
			float num4 = maxAngle;
			behaviour.weight = num;
			behaviour.minStrength = num2;
			behaviour.maxStrength = num3;
			behaviour.maxAngle = num4;
			float num5 = strengthSpeed;
			float num6 = spreadSpeed;
			float num7 = spinSpeed;
			float num8 = peakDistance;
			behaviour.strengthSpeed = num5;
			behaviour.spreadSpeed = num6;
			behaviour.spinSpeed = num7;
			behaviour.peakDistance = num8;
			return scriptPlayable;
		}
	}
}
