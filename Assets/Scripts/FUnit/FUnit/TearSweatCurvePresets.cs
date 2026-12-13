using System;
using FUnit.TearSweat;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/TearSweat/TearSweatCurvePresets")]
	public class TearSweatCurvePresets : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class TearSweatCurvePreset
		{
			public string name;

			public global::FUnit.TearSweat.TearSweatSimpleAnimator.TearSweatCurves curves;
		}

		[global::UnityEngine.SerializeField]
		private TearSweatCurvePreset[] presets;

		public TearSweatCurvePreset[] Presets => presets;
	}
}
