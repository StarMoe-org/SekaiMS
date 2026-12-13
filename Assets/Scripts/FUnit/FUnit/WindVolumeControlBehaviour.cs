using System;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class WindVolumeControlBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("力の全体にかかる割合")]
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

		[global::UnityEngine.TooltipAttribute("強さの変化する速度（回転／数）")]
		[global::UnityEngine.HeaderAttribute("速度（回転／秒）")]
		public float strengthSpeed = 1f;

		[global::UnityEngine.TooltipAttribute("上下の変化する速度（回転／数）")]
		public float spreadSpeed = 1f;

		[global::UnityEngine.TooltipAttribute("回転の変化する速度（回転／数）")]
		public float spinSpeed = 0.5f;

		[global::UnityEngine.TooltipAttribute("ボーン座標による変化の波の幅")]
		[global::UnityEngine.HeaderAttribute("ボーン座標による変化")]
		public float peakDistance = 0.2f;

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			WindVolume windVolume = ((playerData != null) ? (playerData as WindVolume) : null);
			if (windVolume != null)
			{
				float num = weight;
				float num2 = minStrength;
				float num3 = maxStrength;
				float num4 = maxAngle;
				windVolume.weight = num;
				windVolume.minStrength = num2;
				windVolume.maxStrength = num3;
				windVolume.maxAngle = num4;
				float num5 = strengthSpeed;
				float num6 = spreadSpeed;
				float num7 = spinSpeed;
				float num8 = peakDistance;
				windVolume.strengthSpeed = num5;
				windVolume.spreadSpeed = num6;
				windVolume.spinSpeed = num7;
				windVolume.peakDistance = num8;
			}
		}
	}
}
