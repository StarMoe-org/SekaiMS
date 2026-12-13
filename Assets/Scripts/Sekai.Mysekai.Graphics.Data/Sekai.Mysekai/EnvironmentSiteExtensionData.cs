using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public struct EnvironmentSiteExtensionData
	{
		public bool IsActive;

		public global::UnityEngine.Vector3 CenterPosition;

		public float DissolveSmoothness;

		public global::UnityEngine.Color DissoveEdgeColor;

		public global::UnityEngine.Color FadeColor;

		public float Radius;

		public float InnerRadius;

		public float FadeMinRadius;

		public float FadeMaxRadius;

		[global::UnityEngine.RangeAttribute(0f, 0.05f)]
		public float LimitLineWidth;

		public static readonly EnvironmentSiteExtensionData Default = new EnvironmentSiteExtensionData
		{
			DissolveSmoothness = 0.2f,
			DissoveEdgeColor = 
			{
				g = 1f,
				b = 1f,
				a = 1f
			},
			FadeColor = 
			{
				g = 1f,
				b = 1f,
				a = 1f
			},
			FadeMaxRadius = 10f
		};
	}
}
