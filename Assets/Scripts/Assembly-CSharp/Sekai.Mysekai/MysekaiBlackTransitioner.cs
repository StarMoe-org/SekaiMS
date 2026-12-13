using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiBlackTransitioner : global::Sekai.SubScreenStudio
	{
		private const float FADE_OUT_DELAY_TIME = 0f;

		private const float FADE_OUT_TIME = 1f;

		private const float SAFE_DESTROY_DELAY_TIME = 10f;

		private const float FADE_IN_DELAY_TIME = 1f;

		private const float FADE_IN_TIME = 1f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.ColorFader _coverFader;

		private static MysekaiBlackTransitioner _instance;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public static MysekaiBlackTransitioner Instance => _instance;

		public static bool Exists => !global::CP.GameObjectUtility.IsNull(_instance);

		protected override void Awake()
		{
			base.Awake();
			_instance = this;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}

		public void Play(global::System.Action onFinish, string seName = "SE_AREA_TRANSITION_SEKAI")
		{
			_coverFader.gameObject.SetActive(value: true);
			_coverFader.Set(global::Sekai.ColorUtility.BLACK_ALPHA_0);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(seName);
			int num = _coverFader.DOKill();
			_coverFader.Play(global::Sekai.ColorUtility.BLACK_ALPHA_1, 0f, 1f, () =>
			{
				onFinish?.Invoke();
				SafeFinish();
			});
			DestroyMySelf(10f).Forget();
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

		private static void SafeFinish(global::System.Action onFinish = null)
		{
			if (!(_instance == null))
			{
				_instance.Finish(onFinish);
			}
		}

		private void Finish(global::System.Action onFinish = null)
		{
			int num = _coverFader.DOKill();
			_coverFader.Play(global::Sekai.ColorUtility.BLACK_ALPHA_0, 1f, 1f, () =>
			{
				onFinish?.Invoke();
				DestroyInstance();
			});
		}

		public void DestroyInstance()
		{
			if (!(_instance == null))
			{
				_instance = null;
				_cancellationTokenSource?.Cancel();
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}
}
