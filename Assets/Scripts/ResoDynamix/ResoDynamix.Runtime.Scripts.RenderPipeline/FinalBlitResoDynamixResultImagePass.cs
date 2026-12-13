using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ResoDynamix.Runtime.Scripts.RenderPipeline
{
	public class FinalBlitResoDynamixResultImagePass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private readonly global::UnityEngine.Rendering.ProfilingSampler _profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("FinalBlitResoDynamixResultImagePass");

		private global::ResoDynamix.Runtime.Scripts.ResoDynamixController _resoDynamixController;

		public FinalBlitResoDynamixResultImagePass()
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
				Blit(commandBuffer, _resoDynamixController.ResultTexture, renderingData.cameraData.renderer.cameraColorTarget);
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}
	}
}
