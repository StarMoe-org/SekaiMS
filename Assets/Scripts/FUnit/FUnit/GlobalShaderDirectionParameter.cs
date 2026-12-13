using System;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class GlobalShaderDirectionParameter : global::UnityEngine.MonoBehaviour
	{
		public string parameterName = "_KeyLightDir";

		private global::UnityEngine.Transform cachedTransform;

		private int directionProperty;

		private void Start()
		{
			cachedTransform = transform;
			directionProperty = global::UnityEngine.Shader.PropertyToID(parameterName);
		}

		private void LateUpdate()
		{
			global::UnityEngine.Vector3 forward = cachedTransform.forward;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * forward.y)) > 1E-05f)
			{
				float num = forward.x / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * forward.y));
				float num2 = forward.y / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * forward.y));
				num3 = forward.z / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * forward.y));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num5 = global::UnityEngine.Vector3.zero.x;
				num4 = global::UnityEngine.Vector3.zero.y;
				num3 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Shader.SetGlobalVector(directionProperty, new global::UnityEngine.Vector4
			{
				x = -num5,
				y = -num4,
				z = -num3
			});
		}
	}
}
