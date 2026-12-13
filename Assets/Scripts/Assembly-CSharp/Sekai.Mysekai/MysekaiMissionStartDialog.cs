using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiMissionStartDialog : global::Sekai.SubWindowDialog, global::System.IDisposable
	{
		private static readonly string PrefabName = "fx_mysekai_mission_start";

		private readonly float SkipStartTime = 0.5f;

		private readonly float SkipEndTime = 0.9f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _fxRootCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _skipButton;

		private MysekaiMissionStartPlayer _player;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public void Setup(string missionText)
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui_anim/mysekai_mission_start");
			string formatMessage;
			object[] args;
			if (assetBundleLoader != null)
			{
				global::UnityEngine.GameObject gameObject = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(PrefabName);
				if (gameObject == null)
				{
					formatMessage = "prefabのロードに失敗しました。" + PrefabName;
					args = global::System.Array.Empty<object>();
				}
				else
				{
					_player = global::CP.GameObjectUtility.Instantiate(gameObject, _fxRootCanvasGroup.transform).GetComponent<MysekaiMissionStartPlayer>();
					if (!(_player == null))
					{
						_player.Setup(missionText);
						DisableCloseButton();
						_skipButton.RemoveAllAndAddListener(OnClickSkipButton);
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_mission_start");
						return;
					}
					args = global::System.Array.Empty<object>();
					formatMessage = "_animatorがアタッチされていません。";
				}
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "AssetBundle:mysekai/ui_anim/mysekai_mission_startのロードに失敗しました。";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			Close();
		}

		private void OnClickSkipButton()
		{
			if (_fxRootCanvasGroup.alpha <= 0f)
			{
				return;
			}
			float normalizedTime = _player.Animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
			if (normalizedTime >= SkipStartTime)
			{
				float skipEndTime = SkipEndTime;
				if (normalizedTime <= skipEndTime)
				{
					_player.SkipPlay(skipEndTime);
				}
			}
		}

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			PlayAnimationAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayAnimationAsync()
		{
			ShowFxRoot();
			_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			try
			{
				global::Cysharp.Threading.Tasks.UniTask[] array = new global::Cysharp.Threading.Tasks.UniTask[1];
				global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
				array[0] = _player.PlayAsync(cancellationTokenSource.Token);
				await global::Cysharp.Threading.Tasks.UniTask.WhenAll(array);
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::System.OperationCanceledException))
				{
					throw ex;
				}
			}
			EnableCloseButton();
			Close();
		}

		private void ShowFxRoot()
		{
			_fxRootCanvasGroup.alpha = 1f;
		}

		private void HideFxRoot()
		{
			_fxRootCanvasGroup.alpha = 0f;
		}

		private void EnableCloseButton()
		{
			closeButton.enabled = true;
		}

		private void DisableCloseButton()
		{
			closeButton.enabled = false;
		}

		public override void Close()
		{
			Dispose();
			base.Close();
		}

		public void Dispose()
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				global::System.Threading.CancellationTokenSource cancellationTokenSource2 = _cancellationTokenSource;
				if (cancellationTokenSource2 == null)
				{
					DisposeAssetBundle();
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			DisposeAssetBundle();
		}

		private void DisposeAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("mysekai/ui_anim/mysekai_mission_start");
		}
	}
}
