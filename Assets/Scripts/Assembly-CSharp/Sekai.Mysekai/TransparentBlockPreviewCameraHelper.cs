using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Camera))]
	public class TransparentBlockPreviewCameraHelper : global::UnityEngine.MonoBehaviour
	{
		private static readonly int TransparentBlockFixtureFaceOpacity = global::UnityEngine.Shader.PropertyToID("_TransparentBlockFixtureFaceOpacity");

		private float _savedOpacity;

		private BlockFixtureViewManager _blockFixtureViewManager;

		private global::UnityEngine.Camera _camera;

		private void Awake()
		{
			_camera = GetComponent<global::UnityEngine.Camera>();
			_blockFixtureViewManager = global::UnityEngine.Object.FindObjectOfType<BlockFixtureViewManager>();
		}

		private void OnEnable()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
			global::UnityEngine.Rendering.RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
		}

		private void OnDisable()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
			global::UnityEngine.Rendering.RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
		}

		private void OnBeginCameraRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			if (!(camera != _camera))
			{
				_savedOpacity = global::UnityEngine.Shader.GetGlobalFloat(TransparentBlockFixtureFaceOpacity);
				global::UnityEngine.Shader.SetGlobalFloat(value: (_blockFixtureViewManager != null) ? _blockFixtureViewManager.AnimationOpacity : 1f, nameID: TransparentBlockFixtureFaceOpacity);
			}
		}

		private void OnEndCameraRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			if (!(camera != _camera))
			{
				global::UnityEngine.Shader.SetGlobalFloat(TransparentBlockFixtureFaceOpacity, _savedOpacity);
			}
		}
	}
}
