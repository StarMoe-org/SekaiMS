using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Camera))]
	public class SetCameraShader : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Shader cameraShader;

		private global::UnityEngine.Camera cameraComponent;

		private void Start()
		{
			cameraComponent = GetComponent<global::UnityEngine.Camera>();
		}

		private void LateUpdate()
		{
			if (cameraComponent != null)
			{
				cameraComponent.SetReplacementShader(cameraShader, "");
			}
		}
	}
}
