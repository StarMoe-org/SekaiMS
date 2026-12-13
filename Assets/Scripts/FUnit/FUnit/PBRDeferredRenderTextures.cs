using UnityEngine;

namespace FUnit
{
	public class PBRDeferredRenderTextures : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Material deferredRenderMaterial;

		public global::UnityEngine.RenderTexture mainColorTexture;

		public global::UnityEngine.RenderTexture normalDepthTexture;

		public global::UnityEngine.RenderTexture diffuseColorTexture;

		public global::UnityEngine.RenderTexture colorRoughnessTexture;

		private static readonly int ViewRangeProperty = global::UnityEngine.Shader.PropertyToID("_ViewRange");

		private static readonly int InverseViewRangeProperty = global::UnityEngine.Shader.PropertyToID("_InverseViewRange");

		private static readonly int NormalDepthMapProperty = global::UnityEngine.Shader.PropertyToID("_NormalDepthMap");

		private static readonly int DiffuseColorMapProperty = global::UnityEngine.Shader.PropertyToID("_DiffuseColorMap");

		private static readonly int ColorRoughnessMapProperty = global::UnityEngine.Shader.PropertyToID("_ColorRoughnessMap");

		private global::UnityEngine.Camera cameraComponent;

		private int lastScreenWidth = -1;

		private int lastScreenHeight = -1;

		private void ReacquireTextures()
		{
			if (null == cameraComponent)
			{
				cameraComponent = GetComponent<global::UnityEngine.Camera>();
			}
			if (!(null == cameraComponent) && !(null == deferredRenderMaterial))
			{
				lastScreenWidth = global::UnityEngine.Screen.width;
				mainColorTexture = new global::UnityEngine.RenderTexture(height: lastScreenHeight = global::UnityEngine.Screen.height, width: lastScreenWidth, depth: 24, format: global::UnityEngine.RenderTextureFormat.ARGB32);
				normalDepthTexture = new global::UnityEngine.RenderTexture(lastScreenWidth, lastScreenHeight, 0, global::UnityEngine.RenderTextureFormat.ARGBFloat);
				diffuseColorTexture = new global::UnityEngine.RenderTexture(lastScreenWidth, lastScreenHeight, 0, global::UnityEngine.RenderTextureFormat.ARGB32);
				colorRoughnessTexture = new global::UnityEngine.RenderTexture(lastScreenWidth, lastScreenHeight, 0, global::UnityEngine.RenderTextureFormat.ARGB32);
				global::UnityEngine.RenderBuffer[] array = new global::UnityEngine.RenderBuffer[4]
				{
					mainColorTexture.colorBuffer,
					default,
					default,
					default
				};
				global::UnityEngine.RenderBuffer colorBuffer = normalDepthTexture.colorBuffer;
				int num = array.Length;
				array[1] = colorBuffer;
				global::UnityEngine.RenderBuffer colorBuffer2 = diffuseColorTexture.colorBuffer;
				int num2 = array.Length;
				array[2] = colorBuffer2;
				global::UnityEngine.RenderBuffer colorBuffer3 = colorRoughnessTexture.colorBuffer;
				int num3 = array.Length;
				array[3] = colorBuffer3;
				global::UnityEngine.RenderTexture renderTexture = mainColorTexture;
				cameraComponent.SetTargetBuffers(array, renderTexture.depthBuffer);
				deferredRenderMaterial.mainTexture = mainColorTexture;
			}
		}

		private void Start()
		{
			ReacquireTextures();
		}

		private void LateUpdate()
		{
			if (global::UnityEngine.Screen.width == lastScreenWidth)
			{
				if (global::UnityEngine.Screen.height != lastScreenHeight)
				{
					ReacquireTextures();
				}
			}
			else
			{
				ReacquireTextures();
			}
			if (!(null == cameraComponent) && !(null == normalDepthTexture) && !(null == colorRoughnessTexture))
			{
				float farClipPlane = cameraComponent.farClipPlane;
				global::UnityEngine.Shader.SetGlobalFloat(ViewRangeProperty, farClipPlane);
				global::UnityEngine.Shader.SetGlobalFloat(InverseViewRangeProperty, 1f / farClipPlane);
				global::UnityEngine.Shader.SetGlobalTexture(NormalDepthMapProperty, normalDepthTexture);
				global::UnityEngine.Shader.SetGlobalTexture(DiffuseColorMapProperty, diffuseColorTexture);
				global::UnityEngine.Shader.SetGlobalTexture(ColorRoughnessMapProperty, colorRoughnessTexture);
			}
		}
	}
}
