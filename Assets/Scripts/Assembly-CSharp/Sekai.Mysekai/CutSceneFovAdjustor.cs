using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public class CutSceneFovAdjustor : global::UnityEngine.MonoBehaviour
	{
		private const float BASE_ASPECT_RATIO = 2.1666667f;

		private global::UnityEngine.Camera _camera;

		private float _beforeFOV;

		private void Awake()
		{
			_camera = GetComponent<global::UnityEngine.Camera>();
		}

		private void Start()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
		}

		private void OnDestroy()
		{
			_camera = null;
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
		}

		private void OnBeginCameraRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera cam)
		{
			if (!(_camera == null))
			{
				global::UnityEngine.Camera camera = _camera;
				if (_beforeFOV != camera.fieldOfView)
				{
					int width = global::UnityEngine.Screen.width;
					int height = global::UnityEngine.Screen.height;
					global::UnityEngine.Camera camera2 = _camera;
					float fieldOfView = camera2.fieldOfView;
					camera2.fieldOfView = 1f / ((float)width / (float)height / 2.1666667f) * fieldOfView;
					_beforeFOV = _camera.fieldOfView;
				}
			}
		}

		private float GetAspectRatio()
		{
			return (float)global::UnityEngine.Screen.width / (float)global::UnityEngine.Screen.height;
		}
	}
}
