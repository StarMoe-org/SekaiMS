using UnityEngine;

namespace FUnit
{
	public class GlobalShaderPositionParameter : global::UnityEngine.MonoBehaviour
	{
		public string parameterName = "PointLightPos";

		private global::UnityEngine.Transform cachedTransform;

		private int parameterId;

		private void OnValidate()
		{
			parameterId = global::UnityEngine.Shader.PropertyToID(parameterName);
		}

		private void Awake()
		{
			cachedTransform = transform;
			parameterId = global::UnityEngine.Shader.PropertyToID(parameterName);
		}

		private void LateUpdate()
		{
			global::UnityEngine.Vector3 position = cachedTransform.position;
			global::UnityEngine.Shader.SetGlobalVector(parameterId, new global::UnityEngine.Vector4
			{
				x = position.x,
				y = position.y,
				z = position.z,
				w = 1f
			});
		}
	}
}
