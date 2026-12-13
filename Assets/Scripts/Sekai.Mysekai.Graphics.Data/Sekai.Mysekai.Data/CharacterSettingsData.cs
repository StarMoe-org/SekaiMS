using System;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class CharacterSettingsData
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float shadowIntensity = 1f;

		public float ShadowIntensity => shadowIntensity;
	}
}
