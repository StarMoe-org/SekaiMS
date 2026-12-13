using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class CutSceneFactory
	{
		public static async global::Cysharp.Threading.Tasks.UniTask<bool> FadeAndSetUpAsync(CutScenePresenter presenter, int[] characterUnitIds, int cutSceneId, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform, global::UnityEngine.Camera camera, global::System.Threading.CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onStartFadeInCallback, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onEndFadeOutCallback)
		{
			return await presenter.FadeAndSetUpAsync(characterUnitIds, cutSceneId, parent, startTransform, camera, ct, showUI, useAlreadyExistCharacter, hidePlayer, onStartFadeInCallback, onEndFadeOutCallback);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> FadeAndSetUpTutorialCutSceneAsync(CutScenePresenter presenter, int[] characterUnitIds, int tutorialCutSceneId, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform, global::UnityEngine.Camera camera, global::System.Threading.CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onStartFadeInCallback, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onEndFadeOutCallback)
		{
			return await presenter.FadeAndSetUpForTutorialAsync(characterUnitIds, tutorialCutSceneId, parent, startTransform, camera, ct, showUI, useAlreadyExistCharacter, hidePlayer, onStartFadeInCallback, onEndFadeOutCallback);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.CutSceneView> LoadAssetAndSetUpAsync(string timelineName, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform)
		{
			return await CreateViewAsync(timelineName, parent, startTransform);
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.CutSceneView> CreateViewAsync(string assetBundleName, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform)
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(global::Sekai.AssetBundleNames.GetCutSceneAssetName(assetBundleName));
			CutSceneView result;
			if (assetBundleLoader == null)
			{
				result = null;
			}
			else
			{
				global::UnityEngine.GameObject gameObject = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(assetBundleName + ".prefab");
				result = ((gameObject == null) ? null : (await InstantiateAndSetUpViewAsync(gameObject, parent, startTransform)));
			}
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.CutSceneView> InstantiateAndSetUpViewAsync(global::UnityEngine.GameObject cutScenePrefab, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform)
		{
			CutSceneView cutSceneView = global::CP.GameObjectUtility.Instantiate(cutScenePrefab).GetComponent<CutSceneView>();
			if (!(cutSceneView == null))
			{
				cutSceneView.Setup(parent, startTransform, cutScenePrefab);
			}
			else
			{
				cutSceneView = null;
			}
			return cutSceneView;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<(bool isSuccess, global::Sekai.Mysekai.CutScenePresenter presenter)> DebugCreateAsync(PlayerAvatarPresenter player, int[] characterUnitIds, global::UnityEngine.GameObject cutScenePrefab, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform, global::UnityEngine.Camera camera, global::System.Threading.CancellationToken ct, bool showUI, string voiceAssetBundle)
		{
			CutScenePresenter presenter = new CutScenePresenter();
			return (await presenter.DebugSetUpAsync(player, characterUnitIds, cutScenePrefab, parent, startTransform, camera, ct, showUI, voiceAssetBundle), presenter);
		}
	}
}
