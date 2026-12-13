using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiMissionCompleteDialog : global::Sekai.SubWindowDialog, global::System.IDisposable
	{
		private static readonly string PrefabName = "fx_mysekai_mission_complete";

		private static readonly string AnimationName = "clip_mysekai_mission_complete";

		private readonly float SkipStartTime = 0.25f;

		private readonly float SkipEndTime = 0.75f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _fxRootCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _skipButton;

		private global::UnityEngine.Animator _animator;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public void Setup(string missionName)
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui_anim/mysekai_mission_complete");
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
					global::UnityEngine.GameObject gameObject2 = global::CP.GameObjectUtility.Instantiate(gameObject, _fxRootCanvasGroup.transform);
					_animator = gameObject2.GetComponent<global::UnityEngine.Animator>();
					if (!(_animator == null))
					{
						MysekaiMissionCompletePlayer component = gameObject2.GetComponent<MysekaiMissionCompletePlayer>();
						if (component != null)
						{
							component.Setup(missionName);
						}
						DisableCloseButton();
						_skipButton.RemoveAllAndAddListener(OnClickSkipButton);
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_mission_clear");
						return;
					}
					args = global::System.Array.Empty<object>();
					formatMessage = "_animatorがアタッチされていません。";
				}
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "AssetBundle:mysekai/ui_anim/mysekai_mission_completeのロードに失敗しました。";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			Close();
		}

		private void OnClickSkipButton()
		{
			if (!(_fxRootCanvasGroup.alpha <= 0f))
			{
				float normalizedTime = _animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
				if (normalizedTime >= SkipStartTime && normalizedTime <= SkipEndTime)
				{
					_animator.Play(AnimationName, 0, SkipEndTime);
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
				await global::Cysharp.Threading.Tasks.UniTask.WhenAll(_animator.PlayAsync(stateName: AnimationName, ctx: _cancellationTokenSource.Token));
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
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("mysekai/ui_anim/mysekai_mission_complete");
		}
	}
}
