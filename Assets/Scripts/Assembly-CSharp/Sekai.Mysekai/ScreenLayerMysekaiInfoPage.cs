using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class ScreenLayerMysekaiInfoPage : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _leftCanvasGroups;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _rightCanvasGroups;

		public void Show()
		{
			SetupCanvasGroupAll(shows: true);
		}

		public void Hide()
		{
			SetupCanvasGroupAll(shows: false);
		}

		private void SetupCanvasGroupAll(bool shows)
		{
			_leftCanvasGroups.alpha = ((!shows) ? 0f : 1f);
			_leftCanvasGroups.interactable = shows;
			_leftCanvasGroups.blocksRaycasts = shows;
			_rightCanvasGroups.alpha = ((!shows) ? 0f : 1f);
			_rightCanvasGroups.interactable = shows;
			_rightCanvasGroups.blocksRaycasts = shows;
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeInAsync(float fadeTime, global::System.Threading.CancellationToken ct)
		{
			await FadeAsync(isFadeIn: true, fadeTime, ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeOutAsync(float fadeTime, global::System.Threading.CancellationToken ct)
		{
			await FadeAsync(isFadeIn: false, fadeTime, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask FadeAsync(bool isFadeIn, float fadeTime, global::System.Threading.CancellationToken ct)
		{
			bool flag = isFadeIn;
			SetupCanvasGroupAll(!flag);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(_leftCanvasGroups.DOFade(duration: fadeTime, endValue: flag ? 1f : 0f).ToAwaiter().ToUniTask(ct), _rightCanvasGroups.DOFade(duration: fadeTime, endValue: flag ? 1f : 0f).ToAwaiter().ToUniTask(ct)).SuppressCancellationThrow();
			SetupCanvasGroupAll(isFadeIn);
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeInOnNextAsync(float fadeTime, float interval, global::System.Threading.CancellationToken ct)
		{
			await FadeAsync(isFadeIn: true, isNext: true, fadeTime, interval, ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeInOnPrevAsync(float fadeTime, float interval, global::System.Threading.CancellationToken ct)
		{
			await FadeAsync(isFadeIn: true, isNext: false, fadeTime, interval, ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeOutOnNextAsync(float fadeTime, float interval, global::System.Threading.CancellationToken ct)
		{
			await FadeAsync(isFadeIn: false, isNext: true, fadeTime, interval, ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeOutOnPrevAsync(float fadeTime, float interval, global::System.Threading.CancellationToken ct)
		{
			await FadeAsync(isFadeIn: false, isNext: false, fadeTime, interval, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask FadeAsync(bool isFadeIn, bool isNext, float fadeTime, float interval, global::System.Threading.CancellationToken ct)
		{
			bool flag = isFadeIn;
			float target = (flag ? 1f : 0f);
			SetupCanvasGroupAll(!flag);
			try
			{
				await ((!isNext) ? _leftCanvasGroups : _rightCanvasGroups).DOFade(target, fadeTime).ToAwaiter().ToUniTask(ct);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(interval), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				await ((!isNext) ? _rightCanvasGroups : _leftCanvasGroups).DOFade(target, fadeTime).ToAwaiter().ToUniTask(ct);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
			finally
			{
				SetupCanvasGroupAll(isFadeIn);
			}
		}
	}
}
