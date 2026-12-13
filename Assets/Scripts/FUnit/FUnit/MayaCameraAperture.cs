using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class MayaCameraAperture
	{
		public const float DefaultXAperture = 38.887f;

		public const float DefaultYAperture = 24.003f;

		[global::UnityEngine.TooltipAttribute("Mayaの「Camera Aperture (mm)」")]
		public global::UnityEngine.Vector2 cameraAperture = new global::UnityEngine.Vector2
		{
			x = 38.887f,
			y = 24.003f
		};

		private const float DefaultSourceXResolution = 2340f;

		private const float DefaultSourceYResolution = 1440f;

		private const float SourceAspectRatio = 1.625f;

		public global::UnityEngine.Vector2 ComputeCameraSensorSize(float resolutionGateWidth, float resolutionGateHeight)
		{
			float x = cameraAperture.x;
			return new global::UnityEngine.Vector2
			{
				x = resolutionGateWidth / resolutionGateHeight * x / 1.625f,
				y = 1f / (resolutionGateWidth / resolutionGateHeight) * x / 1.625f
			};
		}

		public global::UnityEngine.Vector2 ComputeCameraSensorSize(float resolutionGateAspectRatio = 1.3333334f)
		{
			float x = cameraAperture.x;
			return new global::UnityEngine.Vector2
			{
				x = x * resolutionGateAspectRatio / 1.625f,
				y = 1f / resolutionGateAspectRatio * x / 1.625f
			};
		}

		public static global::UnityEngine.Vector2 ComputeCameraSensorSize(global::UnityEngine.Vector2 cameraAperture, float resolutionGateAspectRatio = 1.3333334f)
		{
			return new global::UnityEngine.Vector2
			{
				x = cameraAperture.x * resolutionGateAspectRatio / 1.625f,
				y = cameraAperture.x * (1f / resolutionGateAspectRatio) / 1.625f
			};
		}

		public static global::UnityEngine.Vector2 ComputeApertureFromSensorSize(global::UnityEngine.Vector2 sensorSize, float resolutionGateAspectRatio = 1.3333334f)
		{
			return new global::UnityEngine.Vector2
			{
				x = sensorSize.x * 1.625f / resolutionGateAspectRatio,
				y = 24.003f
			};
		}
	}
}
