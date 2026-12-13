using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class CutSceneExecutor
	{
		public static async global::Cysharp.Threading.Tasks.UniTask PlayAsync(int[] characterUnitIds, int cutSceneId, global::UnityEngine.Transform startTransform, bool useAlreadyExistCharacter, global::UnityEngine.Camera camera, bool hidePlayer, bool showUI = true, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onStartFadeInCallBack = null, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onEndFadeOutCallback = null, global::System.Action onSkip = null, bool restoreBGM = true)
		{
			try
			{
				global::UnityEngine.Transform transform = global::UnityEngine.GameObject.Find("CutSceneRoot").transform;
				if (startTransform == null)
				{
					startTransform = transform;
				}
				global::System.Threading.CancellationTokenSource cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				CutScenePresenter presenter = new CutScenePresenter();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMagicaClothManager>.Instance.RequestReset();
				if (await FadeAndSetUpAsync(presenter, characterUnitIds, cutSceneId, transform, startTransform, camera, cancellationTokenSource.Token, showUI, useAlreadyExistCharacter, hidePlayer, onStartFadeInCallBack, onEndFadeOutCallback))
				{
					await presenter.PlayAsync(cancellationTokenSource.Token, onSkip);
					await presenter.EndAsync(cancellationTokenSource.Token, restoreBGM);
					presenter.Dispose();
				}
			}
			finally
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
				global::Sekai.ScreenManager.Instance.BackUIScreen();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.SetIsNeedLowHeightDither(flag: true);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask DebugPlayAsync(CutScenePresenter presenter)
		{
			await presenter.PlayAsync(new global::System.Threading.CancellationTokenSource().Token);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask PlayTutorialCutSceneAsync(int[] characterUnitIds, int tutorialcutSceneId, global::UnityEngine.Transform startTransform, bool useAlreadyExistCharacter, global::UnityEngine.Camera camera, bool showUI = true, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onEndFadeOutCallback = null, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onStartFadeInCallBack = null, bool hidePlayer = true, float fadeDuration = 0.5f, bool restoreBgm = true)
		{
			try
			{
				global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
				global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find("CutSceneRoot");
				if (gameObject == null)
				{
					global::CP.LogUtility.LogError("オブジェクトCutSceneRootが見つかりませんでした");
				}
				global::UnityEngine.Transform transform = gameObject?.transform;
				if (startTransform == null)
				{
					startTransform = transform;
				}
				global::System.Threading.CancellationTokenSource cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				CutScenePresenter presenter = new CutScenePresenter();
				CutScenePresenter cutScenePresenter = presenter;
				cutScenePresenter.SetupFadeParam(fadeDuration);
				if (await FadeAndSetUpTutorialCutSceneAsync(cutScenePresenter, characterUnitIds, tutorialcutSceneId, transform, startTransform, camera, cancellationTokenSource.Token, showUI, useAlreadyExistCharacter, hidePlayer, onStartFadeInCallBack, onEndFadeOutCallback))
				{
					await presenter.PlayAsync(cancellationTokenSource.Token);
					await presenter.EndAsync(cancellationTokenSource.Token, restoreBgm);
					presenter.Dispose();
				}
			}
			finally
			{
				global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Show();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
				global::Sekai.ScreenManager.Instance.BackUIScreen();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<bool> FadeAndSetUpAsync(CutScenePresenter presenter, int[] characterUnitIds, int cutSceneId, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform, global::UnityEngine.Camera camera, global::System.Threading.CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onStartFadeInCallback, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onEndFadeOutCallback)
		{
			return await CutSceneFactory.FadeAndSetUpAsync(presenter, characterUnitIds, cutSceneId, parent, startTransform, camera, ct, showUI, useAlreadyExistCharacter, hidePlayer, onStartFadeInCallback, onEndFadeOutCallback);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<(bool isSuccess, global::Sekai.Mysekai.CutScenePresenter presenter)> DebugCreateAndSetupAsync(PlayerAvatarPresenter player, int[] characterUnitIds, global::UnityEngine.GameObject cutSceneView, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform, global::UnityEngine.Camera camera, global::System.Threading.CancellationToken ct, bool showUI, string voiceAssetBundle)
		{
			(bool, CutScenePresenter) tuple = await CutSceneFactory.DebugCreateAsync(player, characterUnitIds, cutSceneView, parent, startTransform, camera, ct, showUI, voiceAssetBundle);
			bool item = tuple.Item1;
			CutScenePresenter item2 = tuple.Item2;
			bool item3 = item;
			return new global::System.ValueTuple<bool, CutScenePresenter>
			{
				Item1 = item3,
				Item2 = item2
			};
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<bool> FadeAndSetUpTutorialCutSceneAsync(CutScenePresenter presenter, int[] characterUnitIds, int tutorialCutSceneId, global::UnityEngine.Transform parent, global::UnityEngine.Transform startTransform, global::UnityEngine.Camera camera, global::System.Threading.CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onStartFadeInCallback, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onEndFadeOutCallback)
		{
			return await CutSceneFactory.FadeAndSetUpTutorialCutSceneAsync(presenter, characterUnitIds, tutorialCutSceneId, parent, startTransform, camera, ct, showUI, useAlreadyExistCharacter, hidePlayer, onStartFadeInCallback, onEndFadeOutCallback);
		}

		public static void HideFixtureAll()
		{
			foreach (FixtureController item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture())
			{
				if (!MysekaiFixtureUtility.IsGateFixture(item.FixtureId) && !MysekaiFixtureUtility.IsHomeFixture(item.FixtureId))
				{
					item.SetVisible(visible: false);
				}
			}
		}

		public static void ShowFixtureAll()
		{
			foreach (FixtureController item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture())
			{
				if (!MysekaiFixtureUtility.IsGateFixture(item.FixtureId) && !MysekaiFixtureUtility.IsHomeFixture(item.FixtureId))
				{
					item.SetVisible(visible: true);
				}
			}
		}
	}
}
