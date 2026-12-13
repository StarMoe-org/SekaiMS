using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class ShowExpansionEffectClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.HeaderAttribute("エフェクトを発生させる中心座標")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 centerPosition;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("開始時の半径")]
		private float startRadius;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("終了時半径")]
		private float endRadius;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("表示可能な最小半径")]
		private float minRadius;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("表示可能な最大半径")]
		private float maxRadius;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("グラデーションの幅")]
		internal float gradientRange;

		[global::UnityEngine.HeaderAttribute("線の色")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color edgeColor;

		[global::UnityEngine.HeaderAttribute("グラデーションの色")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color fadeColor;

		public global::UnityEngine.Vector3 CenterPosition => centerPosition;

		public float StartRadius => startRadius;

		public float EndRadius => endRadius;

		public float MinRadius => minRadius;

		public float MaxRadius => maxRadius;

		public float GradientRange
		{
			get
			{
				float num = gradientRange;
				float num2 = 0f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3)))));
			}
		}

		public global::UnityEngine.Color FadeColor => fadeColor;

		public global::UnityEngine.Color EdgeColor => edgeColor;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ShowExpansionEffectBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ShowExpansionEffectBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().Clip = this;
			return scriptPlayable;
		}

		public ShowExpansionEffectClip()
		{
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			gradientRange = 4f;
			edgeColor.r = 0f;
			edgeColor.g = 1f;
			edgeColor.b = 1f;
			edgeColor.a = 1f;
			fadeColor.r = 0f;
			fadeColor.g = 1f;
			fadeColor.b = 1f;
			centerPosition = zero;
			fadeColor.a = 1f;
		}
	}
}
