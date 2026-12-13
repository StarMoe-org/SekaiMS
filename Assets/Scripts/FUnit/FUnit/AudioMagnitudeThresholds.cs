using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/AudioMagnitudeThresholds")]
	public class AudioMagnitudeThresholds : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float[] thresholds;

		public AudioMagnitudeThresholds()
		{
			float[] array = new float[2];
			int num = array.Length;
			array[0] = 0.09f;
			array[1] = 0.58f;
			thresholds = array;
		}
	}
}
