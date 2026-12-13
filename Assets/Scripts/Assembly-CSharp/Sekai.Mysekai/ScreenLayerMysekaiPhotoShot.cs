using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiPhotoShot : global::Sekai.ScreenLayer
	{
		public sealed class BootArg : global::Sekai.ScreenLayer.BootArgBase
		{
			public readonly global::System.Action<int> OnSelectAvatarMotion;

			public readonly global::System.Action OnShowSelectPhotoEffectDialog;

			public readonly global::System.Action OnCallCharacter;

			public readonly global::System.Action<float> OnAdjustDof;

			public readonly global::System.Action OnReady;

			public readonly global::System.Action OnExited;

			public readonly global::System.Action OnExitScene;

			public readonly global::System.Action<int, string> OnSavePhoto;

			public BootArg(global::System.Action<int> onSelectAvatarMotion, global::System.Action onShowSelectPhotoEffectDialog, global::System.Action<float> onAdjustDof, global::System.Action<int, string> onSavePhoto, global::System.Action onReady, global::System.Action onExited, global::System.Action onExitScene)
			{
				OnSelectAvatarMotion = onSelectAvatarMotion;
				OnShowSelectPhotoEffectDialog = onShowSelectPhotoEffectDialog;
				OnAdjustDof = onAdjustDof;
				OnSavePhoto = onSavePhoto;
				OnReady = onReady;
				OnExited = onExited;
				OnExitScene = onExitScene;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _rootCanvasGroup;

		[global::UnityEngine.SerializeField]
		private ScreenLayerMysekaiPhotoShotPresenter _photoShotPresenter;

		private BootArg _bootArg;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArgBase)
		{
			OnBootAsync(bootArgBase).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnBootAsync(global::Sekai.ScreenLayer.BootArgBase bootArgBase)
		{
			global::Cysharp.Threading.Tasks.UniTask uniTask = default;
			int num;
			if (bootArgBase == null)
			{
				num = 0;
			}
			else if (!(bootArgBase is BootArg))
			{
				num = 0;
			}
			else
			{
				_bootArg = bootArgBase as BootArg;
				num = 1;
			}
			try
			{
				switch (num)
				{
				default:
					if (ScreenInsertDirection == global::Sekai.ScreenLayer.InsertDirection.Forward)
					{
						uniTask = _photoShotPresenter.InitializeAsync(OnSelectAvatarMotion, OnShowSelectPhotoEffectDialog, OnAdjustDof, OnSavePhoto);
						break;
					}
					goto end_IL_00ff;
				case 2:
					break;
				}
				await uniTask;
				end_IL_00ff:;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				global::Sekai.ScreenManager.Instance.BackUIScreen();
				return;
			}
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			if (ScreenInsertDirection == global::Sekai.ScreenLayer.InsertDirection.Forward)
			{
				_photoShotPresenter.Setup();
			}
		}

		protected override void OnScreenStart()
		{
			BootArg bootArg = _bootArg;
			if (bootArg != null)
			{
				global::System.Action onReady = bootArg.OnReady;
				if (onReady == null)
				{
					MysekaiUtility.HideHUDAsync(0.2f).Forget();
					return;
				}
				onReady();
			}
			MysekaiUtility.HideHUDAsync(0.2f).Forget();
		}

		protected override void OnFinishStartAnimation()
		{
			_photoShotPresenter.ShowCallCharacterTutorialGuideIfNeeded();
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			if (!MysekaiPhotoShotUtility.NeedsResetGameState())
			{
				return;
			}
			_photoShotPresenter.Dispose();
			BootArg bootArg = _bootArg;
			if (bootArg != null)
			{
				global::System.Action onExited = bootArg.OnExited;
				if (onExited == null)
				{
					MysekaiUtility.ShowHUDAsync(0.2f).Forget();
					return;
				}
				onExited();
			}
			MysekaiUtility.ShowHUDAsync(0.2f).Forget();
		}

		protected override void OnExitScene()
		{
			_photoShotPresenter.Dispose();
			_bootArg?.OnExitScene?.Invoke();
		}

		private void OnSelectAvatarMotion(int motionId)
		{
			_bootArg?.OnSelectAvatarMotion?.Invoke(motionId);
		}

		private void OnShowSelectPhotoEffectDialog()
		{
			_bootArg?.OnShowSelectPhotoEffectDialog?.Invoke();
		}

		private void OnCallCharacter()
		{
			_bootArg?.OnCallCharacter?.Invoke();
		}

		private void OnAdjustDof(float value)
		{
			_bootArg?.OnAdjustDof?.Invoke(value);
		}

		private void OnSavePhoto(int photoFilmId, string encodePhotoTexture)
		{
			_bootArg?.OnSavePhoto?.Invoke(photoFilmId, encodePhotoTexture);
		}

		public void ChangeView(ScreenLayerMysekaiPhotoShotPresenter.ViewType viewType)
		{
			_photoShotPresenter.ChangeView(viewType);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayPhotoSaveAnimationAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			try
			{
				global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
				await HideAsync(ct);
				await _photoShotPresenter.PlayPhotoSaveAnimationAsync(ct);
				global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
				await _photoShotPresenter.ShowPhotoShotSaveCompleteDialogAsync(ct);
				global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
				await _photoShotPresenter.HidePhotoSaveAnimationAsync(ct);
				await ShowAsync(ct);
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 16 : 15) != 15)
				{
					global::CP.LogUtility.LogException(ex);
				}
			}
			finally
			{
				global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await _rootCanvasGroup.DOFade(1f, 0.2f).ToAwaiter().ToUniTask(ct)
				.SuppressCancellationThrow();
			_rootCanvasGroup.interactable = true;
			_rootCanvasGroup.blocksRaycasts = true;
		}

		private async global::Cysharp.Threading.Tasks.UniTask HideAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_rootCanvasGroup.interactable = false;
			_rootCanvasGroup.blocksRaycasts = false;
			await _rootCanvasGroup.DOFade(0f, 0.2f).ToAwaiter().ToUniTask(ct)
				.SuppressCancellationThrow();
		}
	}
}
