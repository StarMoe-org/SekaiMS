using System;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class GlobalWindSettingsData
	{
		[global::UnityEngine.SerializeField]
		private float windSpeed = 2f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color windColor;

		[global::UnityEngine.SerializeField]
		private float vertexWaveAnimationAmount;

		[global::UnityEngine.SerializeField]
		private float vertexWaveExponent;

		[global::UnityEngine.SerializeField]
		private float vertexRandomAnimationAmount;

		[global::UnityEngine.SerializeField]
		private float vertexRandomAnimationSpeed;

		[global::UnityEngine.SerializeField]
		private float windWaveDistortionAmount;

		[global::UnityEngine.SerializeField]
		private float windWaveDistortionFrequency;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture2D windNoiseTexture;

		public float WindSpeed => windSpeed;

		public global::UnityEngine.Color WindColor => windColor;

		public float VertexWaveAnimationAmount => vertexWaveAnimationAmount;

		public float VertexWaveExponent => vertexWaveExponent;

		public float VertexRandomAnimationAmount => vertexRandomAnimationAmount;

		public float VertexRandomAnimationSpeed => vertexRandomAnimationSpeed;

		public global::UnityEngine.Texture2D WindNoiseTexture => windNoiseTexture;

		public float WindWaveDistortionAmount => windWaveDistortionAmount;

		public float WindWaveDistortionFrequency => windWaveDistortionFrequency;

		public GlobalWindSettingsData()
		{
			windColor.r = 1f;
			windColor.g = 1f;
			windColor.b = 1f;
			windColor.a = 0.2f;
			vertexWaveAnimationAmount = 0.03f;
			vertexWaveExponent = 4f;
			vertexRandomAnimationAmount = 0.2f;
			vertexRandomAnimationSpeed = 0.5f;
			windWaveDistortionAmount = 0.1f;
			windWaveDistortionFrequency = 1f;
		}
	}
}
