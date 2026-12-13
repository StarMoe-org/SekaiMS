using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FUnit
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Camera))]
	public class SilhouetteCamera : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.HeaderAttribute("Rendering")]
		[global::UnityEngine.TooltipAttribute("レンダーターゲットの横幅")]
		public int textureWidth = 960;

		[global::UnityEngine.TooltipAttribute("レンダーターゲットの縦幅")]
		public int textureHeight = 540;

		[global::UnityEngine.TooltipAttribute("シルエットレンダラーの深度を描画するターゲットのフォーマット。一つの16ビット以上のチャンネルが必要です。")]
		public global::UnityEngine.RenderTextureFormat depthTextureFormat = global::UnityEngine.RenderTextureFormat.RHalf;

		[global::UnityEngine.TooltipAttribute("実際にキャラシェーダーに適用されるターゲットのフォーマット。一つの8ビット以上のチャンネルが必要です。")]
		public global::UnityEngine.RenderTextureFormat maskTextureFormat = global::UnityEngine.RenderTextureFormat.R8;

		[global::UnityEngine.TooltipAttribute("シーン全体のシルエットのブレンド率。各マテリアル固有の割合と合成されます。")]
		[global::UnityEngine.HeaderAttribute("Silhouette Properties")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float silhouetteGlobalBlend = 1f;

		[global::UnityEngine.TooltipAttribute("シルエットの0にフェードアウトされる（消える）距離。")]
		public float silhouetteDepthScale = 300f;

		[global::UnityEngine.TooltipAttribute("シルエットの手前の限界。これより手前のもののシルエットは描画されません。")]
		public float silhouetteDepthThreshold = -0.0015f;

		[global::UnityEngine.HeaderAttribute("Blur Properties")]
		[global::UnityEngine.TooltipAttribute("ぼかしが広がる最大距離。Silhouette Depth Scaleとは別なのでご注意ください。")]
		public float blurDepthScale = 600f;

		[global::UnityEngine.TooltipAttribute("最大距離でぼかしが広がる距離。")]
		public float blurSpread = 10f;

		[global::UnityEngine.RangeAttribute(0f, 16f)]
		public int blurPassCount = 3;

		[global::UnityEngine.TooltipAttribute("マスク用シェーダー")]
		[global::UnityEngine.HeaderAttribute("Shaders")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader maskShader;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ぼかし用シェーダー")]
		private global::UnityEngine.Shader blurShader;

		private static readonly int DepthTextureId = global::UnityEngine.Shader.PropertyToID("_DepthTex");

		private static readonly int DepthScaleId = global::UnityEngine.Shader.PropertyToID("_DepthScale");

		private static readonly int DepthThresholdId = global::UnityEngine.Shader.PropertyToID("_DepthThreshold");

		private static readonly int BlurSpreadId = global::UnityEngine.Shader.PropertyToID("_BlurSpread");

		private static readonly int GlobalSilhouetteTextureId = global::UnityEngine.Shader.PropertyToID("_CharaShaderSilhouetteMap");

		private static readonly int GlobalSilhouetteBlendId = global::UnityEngine.Shader.PropertyToID("_CharaShaderSilhouetteBlend");

		private global::UnityEngine.Rendering.CommandBuffer silhouetteCommandBuffer;

		private global::UnityEngine.Rendering.CommandBuffer blurCommandBuffer;

		private global::UnityEngine.Material maskMaterial;

		private global::UnityEngine.Material blurMaterial;

		private global::UnityEngine.RenderTexture silhouetteTarget;

		private global::UnityEngine.RenderTexture maskTarget;

		private global::UnityEngine.Camera targetCamera;

		private void Start()
		{
			maskMaterial = new global::UnityEngine.Material(maskShader);
			blurMaterial = new global::UnityEngine.Material(blurShader);
			targetCamera = GetComponent<global::UnityEngine.Camera>();
		}

		private void OnDisable()
		{
			global::UnityEngine.Shader.SetGlobalFloat(GlobalSilhouetteBlendId, 0f);
		}

		private void OnPreCull()
		{
			if (!SceneSilhouetteRenderers.TryGetInstance(out var renderers) || renderers.MaskRenderers.Count == 0 || renderers.GetTotalSilhouetteRendererCount() == 0)
			{
				return;
			}
			global::UnityEngine.Camera camera = targetCamera;
			renderers.SortMaskRenderers(camera);
			int num = textureWidth;
			int num2 = textureHeight;
			global::UnityEngine.RenderTextureFormat colorFormat = depthTextureFormat;
			global::UnityEngine.RenderTextureDescriptor descriptor = default;
			descriptor = new global::UnityEngine.RenderTextureDescriptor((num <= 8) ? 8 : num, (num2 <= 8) ? 8 : num2, colorFormat, 24);
			silhouetteTarget = RecreateTargetIfNecessary(silhouetteTarget, descriptor);
			maskMaterial.SetTexture(DepthTextureId, silhouetteTarget);
			maskMaterial.SetFloat(DepthScaleId, silhouetteDepthScale);
			maskMaterial.SetFloat(DepthThresholdId, silhouetteDepthThreshold);
			int num3 = textureWidth;
			int num4 = textureHeight;
			global::UnityEngine.RenderTextureFormat colorFormat2 = maskTextureFormat;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
			renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor((num3 <= 8) ? 8 : num3, (num4 <= 8) ? 8 : num4, colorFormat2, 0);
			maskTarget = RecreateTargetIfNecessary(maskTarget, renderTextureDescriptor);
			global::UnityEngine.RenderTexture renderTexture = ((blurPassCount <= 0) ? maskTarget : global::UnityEngine.RenderTexture.GetTemporary(renderTextureDescriptor));
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = silhouetteCommandBuffer;
			if (commandBuffer == null)
			{
				global::UnityEngine.Rendering.CommandBuffer commandBuffer2 = new global::UnityEngine.Rendering.CommandBuffer();
				commandBuffer2.name = "Silhouette";
				silhouetteCommandBuffer = commandBuffer2;
				commandBuffer = silhouetteCommandBuffer;
			}
			commandBuffer.Clear();
			global::UnityEngine.RenderTexture renderTexture2 = silhouetteTarget;
			silhouetteCommandBuffer.SetRenderTarget(renderTexture2);
			silhouetteCommandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, new global::UnityEngine.Color
			{
				a = 1f
			});
			global::UnityEngine.Camera camera2 = targetCamera;
			silhouetteCommandBuffer.SetViewProjectionMatrices(camera2.worldToCameraMatrix, targetCamera.projectionMatrix);
			AddSilhouetteRenderers(silhouetteCommandBuffer, renderers.OpaqueSilhouetteRenderersDoubleSided);
			AddSilhouetteRenderers(silhouetteCommandBuffer, renderers.OpaqueSilhouetteRenderersBackCulled);
			AddSilhouetteRenderers(silhouetteCommandBuffer, renderers.OpaqueSilhouetteRenderersFrontCulled);
			AddSilhouetteRenderers(silhouetteCommandBuffer, renderers.TransparentSilhouetteRenderers);
			silhouetteCommandBuffer.SetRenderTarget(renderTexture);
			silhouetteCommandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, new global::UnityEngine.Color
			{
				a = 1f
			});
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> maskRenderers = renderers.MaskRenderers;
			foreach (global::UnityEngine.Renderer item in maskRenderers)
			{
				if (item.enabled && item.gameObject.activeInHierarchy)
				{
					silhouetteCommandBuffer.DrawRenderer(item, maskMaterial);
				}
			}
			global::UnityEngine.Graphics.ExecuteCommandBuffer(silhouetteCommandBuffer);
			if (blurPassCount >= 1)
			{
				if (blurCommandBuffer == null)
				{
					global::UnityEngine.Rendering.CommandBuffer commandBuffer3 = new global::UnityEngine.Rendering.CommandBuffer();
					commandBuffer3.name = "Blur pass";
					blurCommandBuffer = commandBuffer3;
				}
				blurMaterial.SetTexture(DepthTextureId, silhouetteTarget);
				blurMaterial.SetFloat(DepthScaleId, blurDepthScale);
				blurMaterial.SetFloat(BlurSpreadId, blurSpread);
				global::UnityEngine.RenderTexture renderTexture3;
				if (blurPassCount + -1 >= 1)
				{
					int num5 = 0;
					while (true)
					{
						renderTexture3 = global::UnityEngine.RenderTexture.GetTemporary(renderTextureDescriptor);
						PerformBlurPass(renderTexture, renderTexture3, blurMaterial, blurCommandBuffer, maskRenderers);
						global::UnityEngine.RenderTexture.ReleaseTemporary(renderTexture);
						if (num5 + 1 >= blurPassCount + -1)
						{
							break;
						}
						renderTexture = renderTexture3;
						num5++;
					}
				}
				else
				{
					renderTexture3 = renderTexture;
				}
				PerformBlurPass(renderTexture3, maskTarget, blurMaterial, blurCommandBuffer, maskRenderers);
				global::UnityEngine.RenderTexture.ReleaseTemporary(renderTexture3);
			}
			global::UnityEngine.Shader.SetGlobalTexture(GlobalSilhouetteTextureId, maskTarget);
			global::UnityEngine.Shader.SetGlobalFloat(GlobalSilhouetteBlendId, silhouetteGlobalBlend);
			static void AddSilhouetteRenderers(global::UnityEngine.Rendering.CommandBuffer commandBuffer4, global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> rendererItems)
			{
				foreach (SceneSilhouetteRenderers.SilhouetteRendererItem rendererItem in rendererItems)
				{
					if (rendererItem.renderer.enabled && rendererItem.renderer.gameObject.activeInHierarchy)
					{
						commandBuffer4.DrawRenderer(rendererItem.renderer, rendererItem.material, rendererItem.materialIndex);
					}
				}
			}
			static bool NeedToRecreateTarget(global::UnityEngine.RenderTexture target, global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2)
			{
				if (!(target == null))
				{
					if (target.width != renderTextureDescriptor2.width)
					{
						return true;
					}
					if (target.height != renderTextureDescriptor2.height)
					{
						return true;
					}
					return target.format != ((global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor2).colorFormat;
				}
				return true;
			}
			static global::UnityEngine.RenderTexture RecreateTargetIfNecessary(global::UnityEngine.RenderTexture target, global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2)
			{
				global::UnityEngine.RenderTexture renderTexture4 = (NeedToRecreateTarget(target, renderTextureDescriptor2) ? new global::UnityEngine.RenderTexture(renderTextureDescriptor2) : target);
				if (!renderTexture4.IsCreated())
				{
					bool flag = renderTexture4.Create();
				}
				return renderTexture4;
			}
		}

		private void PerformBlurPass(global::UnityEngine.Texture source, global::UnityEngine.RenderTexture dest, global::UnityEngine.Material material, global::UnityEngine.Rendering.CommandBuffer commandBuffer, global::System.Collections.Generic.List<global::UnityEngine.Renderer> maskRenderers)
		{
			material.mainTexture = source;
			commandBuffer.Clear();
			commandBuffer.SetRenderTarget(dest);
			commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, new global::UnityEngine.Color
			{
				a = 1f
			});
			commandBuffer.SetViewProjectionMatrices(targetCamera.worldToCameraMatrix, targetCamera.projectionMatrix);
			foreach (global::UnityEngine.Renderer maskRenderer in maskRenderers)
			{
				if (maskRenderer.enabled && maskRenderer.gameObject.activeInHierarchy)
				{
					commandBuffer.DrawRenderer(maskRenderer, material);
				}
			}
			global::UnityEngine.Graphics.ExecuteCommandBuffer(commandBuffer);
		}
	}
}
