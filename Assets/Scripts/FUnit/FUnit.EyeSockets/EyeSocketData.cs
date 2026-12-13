using System;
using UnityEngine;

namespace FUnit.EyeSockets
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/Eye Socket Data")]
	public class EyeSocketData : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public struct EyeSocketRecord
		{
			[global::UnityEngine.TooltipAttribute("眼窩を制御するボーン名")]
			public string boneName;

			[global::UnityEngine.TooltipAttribute("眉毛の基準となる座標（ローカル空間）")]
			public global::UnityEngine.Vector3 eyebrowPoint;

			[global::UnityEngine.TooltipAttribute("眉毛の移動範囲の下限")]
			public float browYMin;

			[global::UnityEngine.TooltipAttribute("眉毛の移動範囲の上限")]
			public float browYMax;

			[global::UnityEngine.TooltipAttribute("眼窩の移動範囲の下限")]
			public float socketYMin;

			[global::UnityEngine.TooltipAttribute("眼窩の移動範囲の上限")]
			public float socketYMax;

			public EyeSocketRecord(string boneName, global::UnityEngine.Vector3 eyebrowPoint)
			{
				this.boneName = boneName;
				this.eyebrowPoint = eyebrowPoint;
				browYMin = 0.0523f;
				browYMax = 0.064f;
				socketYMin = 0.048f;
				socketYMax = 0.04968834f;
			}
		}

		public const string DefaultLeftSocketBoneName = "FJ_1_L_Eyesocket";

		public const string DefaultRightSocketBoneName = "FJ_1_R_Eyesocket";

		[global::UnityEngine.SerializeField]
		private EyeSocketRecord[] eyeSockets;

		public EyeSocketRecord[] EyeSockets => eyeSockets;
	}
}
