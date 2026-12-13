using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Core;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiShaderPreloader
	{
		private static global::Sekai.Core.ProgressiveShaderPreloader warmupShaderVariant;

		public static int WarmupCount { get; set; } = 1;

		private static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.ShaderVariantCollection> LoadShaderVariantCollection(string bundleName)
		{
			return await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.ShaderVariantCollection>("mysekai/shader", bundleName);
		}

		private static void WarmUpWhenNotLoaded(global::UnityEngine.ShaderVariantCollection shaderVariantCollection)
		{
			if (!(shaderVariantCollection == null) && !shaderVariantCollection.isWarmedUp)
			{
				shaderVariantCollection.WarmUp();
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> PreloadShaders(global::System.Threading.CancellationToken ct)
		{
			global::UnityEngine.ShaderVariantCollection shaderVariantCollection = await LoadShaderVariantCollection("MysekaiShaderVariantCollection");
			bool result;
			if (!ct.IsCancellationRequested)
			{
				if (!(shaderVariantCollection == null))
				{
					warmupShaderVariant = global::Sekai.Core.ProgressiveShaderPreloader.WarmupShaderVariant(shaderVariantCollection, WarmupCount);
					result = true;
					return result;
				}
				global::CP.LogUtility.LogError("ShaderVariantCollectionの読み込みに失敗しました");
			}
			result = false;
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask DisposeAsync()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => warmupShaderVariant.IsFinished);
			warmupShaderVariant.Destroy();
		}
	}
}
