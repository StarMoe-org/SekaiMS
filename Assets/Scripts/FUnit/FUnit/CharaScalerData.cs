using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/CharaScalerData")]
	public class CharaScalerData : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public struct NamedScale
		{
			[global::UnityEngine.TooltipAttribute("スケールがかかるTransform名")]
			public string name;

			[global::UnityEngine.TooltipAttribute("ローカルスケール値")]
			public global::UnityEngine.Vector3 localScale;

			public override readonly string ToString()
			{
				return string.Format("{0} : {1}", name, localScale);
			}
		}

		public const string DefaultPositionJointName = "Hips";

		[global::UnityEngine.TooltipAttribute("キャラクター全体の移動値を指定するTransform名\n（デフォルト値: Hips）")]
		public string positionJointName = "Hips";

		[global::UnityEngine.TooltipAttribute("キャラクターの各Transformのスケール値")]
		public NamedScale[] scaleEntries;
	}
}
