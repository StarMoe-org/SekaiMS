using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiTransitioner : global::Sekai.SubScreenStudio
	{
		private const float FADE_OUT_DELAY_TIME = 0f;

		private const float FADE_OUT_TIME = 0.5f;

		public const float SAFE_DESTROY_DELAY_TIME = 15f;

		private const float FADE_IN_DELAY_TIME = 1f;

		private const float FADE_IN_TIME = 0.5f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.ColorFader _coverFader;

		private static MysekaiTransitioner _instance;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public static MysekaiTransitioner Instance => _instance;

		public static bool Exists => !global::CP.GameObjectUtility.IsNull(_instance);

		protected override void Awake()
		{
			base.Awake();
			_instance = this;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}

		public global::Sekai.ColorFader Play(global::System.Action onFinish, string seName = "SE_AREA_TRANSITION_SEKAI", float delay = 15f)
		{
			_coverFader.gameObject.SetActive(value: true);
			_coverFader.Set(global::Sekai.ColorUtility.WHITE_ALPHA_0);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(seName);
			int num = _coverFader.DOKill();
			_coverFader.Play(global::Sekai.ColorUtility.WHITE_ALPHA_1, 0f, 0.5f, () =>
			{
				onFinish?.Invoke();
			});
			DestroyMySelf(delay).Forget();
			return _coverFader;
		}

		private async global::Cysharp.Threading.Tasks.UniTask DestroyMySelf(float delay)
		{
			_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(delay), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
				if (!global::CP.GameObjectUtility.IsNull(gameObject))
				{
					UnityEngine.Object.Destroy(gameObject);
				}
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
				_cancellationTokenSource.Dispose();
				_cancellationTokenSource = null;
			}
		}

		public static void SafeFinish(global::System.Action onFinish = null, float delay = 1f)
		{
			if (!(_instance == null))
			{
				_instance.Finish(onFinish, delay);
			}
		}

		private void Finish(global::System.Action onFinish = null, float delay = 1f)
		{
			int num = _coverFader.DOKill();
			_coverFader.Play(global::Sekai.ColorUtility.WHITE_ALPHA_0, delay, 0.5f, () =>
			{
				DestroyInstance();
				onFinish?.Invoke();
			});
		}

		public void DestroyInstance()
		{
			if (!(_instance == null))
			{
				_instance = null;
				_cancellationTokenSource?.Cancel();
				if (gameObject != null)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
	}
}
