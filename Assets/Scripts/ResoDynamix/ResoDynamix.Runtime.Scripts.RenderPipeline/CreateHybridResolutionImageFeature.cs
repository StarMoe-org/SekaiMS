using UnityEngine.Rendering.Universal;

namespace ResoDynamix.Runtime.Scripts.RenderPipeline
{
	public class CreateHybridResolutionImageFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		private BlitBaseCameraImageToResultTexturePass _blitBaseCameraImageToResultTexturePass;

		private DrawOverlayCameraImageToResultTexturePass _drawOverlayCameraImageToResultTexturePass;

		public override void Create()
		{
			_blitBaseCameraImageToResultTexturePass = new BlitBaseCameraImageToResultTexturePass();
			_drawOverlayCameraImageToResultTexturePass = new DrawOverlayCameraImageToResultTexturePass();
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::ResoDynamix.Runtime.Scripts.ResoDynamixController resoDynamixController = global::ResoDynamix.Runtime.Scripts.ResoDynamix.FindController(renderingData.cameraData.camera);
			if (resoDynamixController == null || !resoDynamixController.IsEnable)
			{
				return;
			}
			global::UnityEngine.Rendering.Universal.ScriptableRenderPass pass;
			if (resoDynamixController.IsBaseCamera(renderingData.cameraData.camera))
			{
				_blitBaseCameraImageToResultTexturePass.Setup(resoDynamixController);
				pass = _blitBaseCameraImageToResultTexturePass;
			}
			else
			{
				if (!resoDynamixController.IsOverlayCamera(renderingData.cameraData.camera))
				{
					return;
				}
				_drawOverlayCameraImageToResultTexturePass.Setup(resoDynamixController);
				pass = _drawOverlayCameraImageToResultTexturePass;
			}
			renderer.EnqueuePass(pass);
		}
	}
}
