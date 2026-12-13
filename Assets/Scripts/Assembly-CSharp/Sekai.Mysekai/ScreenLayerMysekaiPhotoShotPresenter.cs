using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.FSM;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class ScreenLayerMysekaiPhotoShotPresenter : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		public enum ViewType
		{
			PhotoShot,
			FrameSelect
		}

		[global::UnityEngine.SerializeField]
		private MysekaiPhotoShotView _photoShotView;

		[global::UnityEngine.SerializeField]
		private MysekaiSelectFrameView _selectFrameView;

		[global::UnityEngine.SerializeField]
		private MysekaiPhotoSaveAnimation _photoSaveAnimation;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		private global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.ViewType> _viewStateMachine;

		private MysekaiPhotoShotState _photoShotState;

		private MysekaiPhotoFrameSelectState _photoFrameSelectState;

		private global::Sekai.Common2ButtonDialog _unSaveDialog;

		private global::System.Action<int> _onSelectAvatarMotion;

		private global::System.Action _onShowSelectPhotoEffectDialog;

		private global::System.Action<float> _onAdjustDof;

		private global::System.Action<int, string> _onSavePhoto;

		public async global::Cysharp.Threading.Tasks.UniTask InitializeAsync(global::System.Action<int> onSelectAvatarMotion, global::System.Action onShowSelectPhotoEffectDialog, global::System.Action<float> onAdjustDof, global::System.Action<int, string> onSavePhoto)
		{
			_onSelectAvatarMotion = onSelectAvatarMotion;
			_onShowSelectPhotoEffectDialog = onShowSelectPhotoEffectDialog;
			_onAdjustDof = onAdjustDof;
			_onSavePhoto = onSavePhoto;
			LoadAssetBundle();
			await SetupViewStateMachineAsync();
			HideAll();
		}

		private void LoadAssetBundle()
		{
			_assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui/mysekai_photo_shot");
			if (_assetBundleLoader != null)
			{
				return;
			}
			throw new global::System.ArgumentNullException("AssetBundle:mysekai/ui/mysekai_photo_shotのロードに失敗しました。");
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupViewStateMachineAsync()
		{
			_viewStateMachine = new global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter.ViewType>();
			_photoShotState = new MysekaiPhotoShotState(_photoShotView, _assetBundleLoader, OnSelectAvatarMotion, OnShowSelectPhotoEffectDialog, OnOpenPhotoAlbum, OnAdjustDof, OnPhotoShot, global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner());
			_viewStateMachine.Add(ViewType.PhotoShot, _photoShotState);
			await _selectFrameView.SetupAsync(_assetBundleLoader, OnSavePhoto);
			_photoFrameSelectState = new MysekaiPhotoFrameSelectState(_selectFrameView);
			_viewStateMachine.Add(ViewType.FrameSelect, _photoFrameSelectState);
		}

		public void Setup()
		{
			ChangeView(ViewType.PhotoShot);
		}

		public void ChangeView(ViewType viewType)
		{
			_viewStateMachine.ChangeTo(viewType);
			switch (viewType)
			{
			case ViewType.PhotoShot:
				global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
				break;
			default:
				global::CP.LogUtility.LogError($"撮影モードのタイプ未対応 -> ViewType：{viewType}");
				break;
			case ViewType.FrameSelect:
				OnBackUIScreenOverrideInFrameSelect();
				break;
			}
		}

		public void ShowCallCharacterTutorialGuideIfNeeded()
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
				if (!applicationLocalSettings.IsFinishedCallCharacterTutorialInPhotoMode)
				{
					applicationLocalSettings.IsFinishedCallCharacterTutorialInPhotoMode = true;
					global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
					_photoShotState.ShowCallCharacterTutorialGuide();
				}
			}
		}

		private void OnBackUIScreenOverrideInFrameSelect()
		{
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = (bool _) =>
			{
				ShowUnSaveDialog();
			};
		}

		private void ShowUnSaveDialog()
		{
			_unSaveDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "MSG_PHOTOSHOT_UNSAVE", "WORD_GO_BACK", "WORD_CANCEL", () =>
			{
				ChangeView(ViewType.PhotoShot);
				_unSaveDialog.OnClose -= OnBackUIScreenOverrideInFrameSelect;
			}, null);
			_unSaveDialog.OnClose += OnBackUIScreenOverrideInFrameSelect;
		}

		private void OnSelectAvatarMotion(int motionId)
		{
			_onSelectAvatarMotion?.Invoke(motionId);
		}

		private void OnShowSelectPhotoEffectDialog()
		{
			_onShowSelectPhotoEffectDialog?.Invoke();
		}

		private void OnOpenPhotoAlbum()
		{
			MysekaiPhotoAlbumUtility.TryShowPhotoAlbumScreen();
		}

		private void OnAdjustDof(float value)
		{
			_onAdjustDof?.Invoke(value);
		}

		private void OnPhotoShot(global::UnityEngine.Texture2D texture)
		{
			_photoFrameSelectState.SetPhotoTexture(texture);
			ChangeView(ViewType.FrameSelect);
		}

		private void OnSavePhoto(int photoFilmId, string encodePhotoTexture)
		{
			_onSavePhoto?.Invoke(photoFilmId, encodePhotoTexture);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayPhotoSaveAnimationAsync(global::System.Threading.CancellationToken ct)
		{
			try
			{
				await _photoSaveAnimation.SetupAsync(ct);
				await _photoSaveAnimation.ShowAsync(ct);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.20000000298023224), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
				await _photoSaveAnimation.PlayAsync(ct);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.20000000298023224), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				_photoSaveAnimation.Hide();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowPhotoShotSaveCompleteDialogAsync(global::System.Threading.CancellationToken ct)
		{
			bool isClosedSaveDialog = false;
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_MYSEKAI_PHOTO_SHOT_SAVE"), () =>
			{
				isClosedSaveDialog = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isClosedSaveDialog, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
		}

		public async global::Cysharp.Threading.Tasks.UniTask HidePhotoSaveAnimationAsync(global::System.Threading.CancellationToken ct)
		{
			await _photoSaveAnimation.HideAsync(ct).SuppressCancellationThrow();
			_photoSaveAnimation.Dispose();
		}

		private void HideAll()
		{
			_photoShotView.Hide();
			_selectFrameView.Hide();
		}

		public void Dispose()
		{
			_photoShotState?.Dispose();
			_photoFrameSelectState?.Dispose();
			_onSelectAvatarMotion = null;
			_onShowSelectPhotoEffectDialog = null;
			_onAdjustDof = null;
			_onSavePhoto = null;
			DisposeAssetBundle();
			_photoShotView.Dispose();
		}

		private void DisposeAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("mysekai/ui/mysekai_photo_shot");
		}

		private void Update()
		{
			_viewStateMachine?.Update();
		}
	}
}
