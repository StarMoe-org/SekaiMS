using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ResoDynamix.Runtime.Scripts.RenderPipeline
{
	public class DrawOverlayCameraImageToResultTexturePass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class PropertyId
		{
			public static readonly int ScreenParams = global::UnityEngine.Shader.PropertyToID("_ScreenParams");
		}

		private readonly global::UnityEngine.Rendering.ProfilingSampler _profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("DrawOverlayCameraImageToResultTexturePass");

		private global::UnityEngine.Camera _camera;

		private global::ResoDynamix.Runtime.Scripts.ResoDynamixController _resoDynamixController;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> _shaderTagIds = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId>();

		private readonly int _uiLayerMask;

		public DrawOverlayCameraImageToResultTexturePass()
		{
			renderPassEvent = global::UnityEngine.Rendering.Universal.RenderPassEvent.BeforeRenderingTransparents;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIds = _shaderTagIds;
			global::UnityEngine.Rendering.ShaderTagId shaderTagId = default;
			shaderTagIds.Add(new global::UnityEngine.Rendering.ShaderTagId("SRPDefaultUnlit"));
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIds2 = _shaderTagIds;
			global::UnityEngine.Rendering.ShaderTagId shaderTagId2 = default;
			shaderTagIds2.Add(new global::UnityEngine.Rendering.ShaderTagId("UniversalForward"));
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIds3 = _shaderTagIds;
			global::UnityEngine.Rendering.ShaderTagId shaderTagId3 = default;
			shaderTagIds3.Add(new global::UnityEngine.Rendering.ShaderTagId("UniversalForwardOnly"));
			_uiLayerMask = global::UnityEngine.LayerMask.GetMask("UI");
		}

		public void Setup(global::ResoDynamix.Runtime.Scripts.ResoDynamixController resoDynamixController)
		{
			_resoDynamixController = resoDynamixController;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			global::UnityEngine.Camera camera = renderingData.cameraData.camera;
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			global::UnityEngine.Rendering.ProfilingSampler sampler = _profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				scriptableRenderContext.SetupCameraProperties(camera);
				commandBuffer.SetRenderTarget(_resoDynamixController.ResultTexture);
				commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: false, new global::UnityEngine.Color
				{
					a = 1f
				});
				commandBuffer.SetGlobalVector(PropertyId.ScreenParams, global::ResoDynamix.Runtime.Scripts.ResoDynamix.Instance.ScreenParams);
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				global::UnityEngine.Rendering.DrawingSettings drawingSettings = global::UnityEngine.Rendering.Universal.RenderingUtils.CreateDrawingSettings(_shaderTagIds, ref renderingData, global::UnityEngine.Rendering.SortingCriteria.CommonTransparent);
				global::UnityEngine.Rendering.RenderQueueRange transparent = global::UnityEngine.Rendering.RenderQueueRange.transparent;
				global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange = null;
				renderQueueRange = transparent;
				int uiLayerMask = _uiLayerMask;
				global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
				filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange, uiLayerMask);
				camera.cullingMask = _resoDynamixController.GetOverlayCameraCullingMask(camera);
				if (camera.TryGetCullingParameters(out var cullingParameters))
				{
					global::UnityEngine.Rendering.ScriptableCullingParameters parameters = cullingParameters;
					scriptableRenderContext.DrawRenderers(scriptableRenderContext.Cull(ref parameters), ref drawingSettings, ref filteringSettings);
				}
			}
			scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
			(global::UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset).renderScale = _resoDynamixController.UrpRenderScale;
		}
	}
}
