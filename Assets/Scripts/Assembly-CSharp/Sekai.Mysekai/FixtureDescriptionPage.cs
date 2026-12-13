using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureDescriptionPage : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		protected bool _isReady = true;

		private global::System.Threading.CancellationTokenSource _activeCts;

		public async global::Cysharp.Threading.Tasks.UniTask Show()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _activeCts);
			if (!(await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _isReady, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _activeCts.Token).SuppressCancellationThrow()))
			{
				SetCanvasGroupEnabled(enable: true);
			}
		}

		public void Hide()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _activeCts);
			SetCanvasGroupEnabled(enable: false);
		}

		private void SetCanvasGroupEnabled(bool enable)
		{
			_canvasGroup.interactable = enable;
			_canvasGroup.blocksRaycasts = enable;
			_canvasGroup.alpha = ((!enable) ? 0f : 1f);
		}

		private void OnDestroy()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _activeCts);
		}
	}
}
