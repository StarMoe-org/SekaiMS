using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sekai.Core.Rendering.Loader
{
	public static class MysekaiRenderPipelineAssetLoader
	{
		public static global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset Load()
		{
			global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset universalRenderPipelineAsset = global::UnityEngine.Resources.Load<global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>("MysekaiRenderPipelineAsset");
			if (universalRenderPipelineAsset == null)
			{
				global::UnityEngine.Debug.LogError("MysekaiRenderPipelineAssetのロードに失敗しました path=" + "MysekaiRenderPipelineAsset");
			}
			return universalRenderPipelineAsset;
		}
	}
}
