using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class OutlineController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera characterCamera;

		public float outlineSize = 1f;

		public float outlinePatternSize = 5f;

		public float outlineBias = -0.002f;

		public float outlineScaleMax = 20f;

		private static int outlineThicknessId;

		private static int outlinePatternSizeId;

		private static int globalOutlineDepthBiasId;

		private static int outlineScaleMaxId;

		private bool hasCamera;

		public global::UnityEngine.Camera CharacterCamera
		{
			get
			{
				return characterCamera;
			}
			set
			{
				characterCamera = value;
				hasCamera = characterCamera != null;
			}
		}

		private static global::UnityEngine.Camera FindCamera(global::UnityEngine.GameObject gameObject)
		{
			global::UnityEngine.Camera camera;
			if (gameObject.TryGetComponent<global::UnityEngine.Camera>(out var component))
			{
				camera = component;
			}
			else
			{
				camera = global::UnityEngine.Camera.main;
				if (!(camera != null))
				{
					global::UnityEngine.Camera[] allCameras = global::UnityEngine.Camera.allCameras;
					camera = ((allCameras.Length == 0) ? null : allCameras[0]);
				}
			}
			return camera;
		}

		private void OnValidate()
		{
			hasCamera = characterCamera != null;
		}

		private void Reset()
		{
			characterCamera = FindCamera(gameObject);
			hasCamera = characterCamera != null;
		}

		private void Start()
		{
			if (!hasCamera)
			{
				characterCamera = FindCamera(gameObject);
				hasCamera = characterCamera != null;
			}
			outlineThicknessId = global::UnityEngine.Shader.PropertyToID("_OutlineThickness");
			outlinePatternSizeId = global::UnityEngine.Shader.PropertyToID("_OutlinePatternSize");
			globalOutlineDepthBiasId = global::UnityEngine.Shader.PropertyToID("_GlobalOutlineDepthBias");
			outlineScaleMaxId = global::UnityEngine.Shader.PropertyToID("_OutlineScaleMax");
		}

		private void LateUpdate()
		{
			global::UnityEngine.Shader.SetGlobalFloat(outlineThicknessId, outlineSize);
			global::UnityEngine.Shader.SetGlobalFloat(outlinePatternSizeId, outlinePatternSize);
			global::UnityEngine.Shader.SetGlobalFloat(globalOutlineDepthBiasId, outlineBias);
			if (hasCamera)
			{
				bool usePhysicalProperties = characterCamera.usePhysicalProperties;
				global::UnityEngine.Camera camera = characterCamera;
				float num = ((!usePhysicalProperties) ? camera.fieldOfView : global::UnityEngine.Camera.FocalLengthToFieldOfView(camera.focalLength, characterCamera.sensorSize.y));
				float num2 = outlineScaleMax;
				global::UnityEngine.Shader.SetGlobalFloat(outlineScaleMaxId, (num2 + num2) / num);
			}
		}
	}
}
