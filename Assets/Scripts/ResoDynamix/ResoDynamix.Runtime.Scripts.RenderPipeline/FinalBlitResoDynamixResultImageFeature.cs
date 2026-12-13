using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ResoDynamix.Runtime.Scripts.RenderPipeline
{
	public class FinalBlitResoDynamixResultImageFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		private FinalBlitResoDynamixResultImagePass _pass;

		public override void Create()
		{
			_pass = new FinalBlitResoDynamixResultImagePass();
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::ResoDynamix.Runtime.Scripts.ResoDynamixController resoDynamixController = global::ResoDynamix.Runtime.Scripts.ResoDynamix.FindController(renderingData.cameraData.camera);
			if (!(resoDynamixController == null) && resoDynamixController.IsEnable)
			{
				int width = global::UnityEngine.Screen.width;
				float resultRenderScale = resoDynamixController.ResultRenderScale;
				int height = global::UnityEngine.Screen.height;
				float resultRenderScale2 = resoDynamixController.ResultRenderScale;
				ref global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = ref renderingData.cameraData.cameraTargetDescriptor;
				int width2;
				if ((float)global::System.Math.Floor(resultRenderScale * (float)width) == float.PositiveInfinity)
				{
					width2 = int.MinValue;
				}
				else
				{
					float num = (float)global::System.Math.Floor(resultRenderScale * (float)width);
					width2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				cameraTargetDescriptor.width = width2;
				ref global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor2 = ref renderingData.cameraData.cameraTargetDescriptor;
				int height2;
				if ((float)global::System.Math.Floor(resultRenderScale2 * (float)height) == float.PositiveInfinity)
				{
					height2 = int.MinValue;
				}
				else
				{
					float num2 = (float)global::System.Math.Floor(resultRenderScale2 * (float)height);
					height2 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				cameraTargetDescriptor2.height = height2;
				int width3;
				if ((float)global::System.Math.Floor(resultRenderScale * (float)width) == float.PositiveInfinity)
				{
					width3 = int.MinValue;
				}
				else
				{
					float num3 = (float)global::System.Math.Floor(resultRenderScale * (float)width);
					width3 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				int height3;
				if ((float)global::System.Math.Floor(resultRenderScale2 * (float)height) == float.PositiveInfinity)
				{
					height3 = int.MinValue;
				}
				else
				{
					float num4 = (float)global::System.Math.Floor(resultRenderScale2 * (float)height);
					height3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				global::UnityEngine.Rendering.RTHandles.SetReferenceSize(width3, height3);
				_pass.Setup(resoDynamixController);
				renderer.EnqueuePass(_pass);
			}
		}
	}
}
