using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ResoDynamix.Runtime.Scripts.RenderPipeline
{
	public class BlitBaseCameraImageToResultTexturePass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private readonly global::UnityEngine.Rendering.ProfilingSampler _profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("BlitBaseCameraImageToResultTexturePass");

		private global::ResoDynamix.Runtime.Scripts.ResoDynamixController _resoDynamixController;

		public BlitBaseCameraImageToResultTexturePass()
		{
			renderPassEvent = global::UnityEngine.Rendering.Universal.RenderPassEvent.AfterRendering;
		}

		public void Setup(global::ResoDynamix.Runtime.Scripts.ResoDynamixController resoDynamixController)
		{
			_resoDynamixController = resoDynamixController;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			global::UnityEngine.Rendering.ProfilingSampler sampler = _profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
			{
				Blit(commandBuffer, renderingData.cameraData.renderer.cameraColorTarget, _resoDynamixController.ResultTexture);
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
			(global::UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset).renderScale = _resoDynamixController.ResultRenderScale;
		}
	}
}
