using System;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoShotState : global::Sekai.FSM.IState, global::System.IDisposable
	{
		public enum PhotoShotEditType
		{
			Camera,
			Tripod
		}

		private global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.MysekaiPhotoShotState.PhotoShotEditType> _photoShotEditStateMachine;

		private PhotoShotEditType _currentPhotoShotEditType;

		private MysekaiPhotoShotView _photoShotView;

		public MysekaiPhotoShotState(MysekaiPhotoShotView photoShotView, global::Sekai.AssetBundleLoader assetBundleLoader, global::System.Action<int> onSelectAvatarMotion, global::System.Action onShowSelectPhotoEffectDialog, global::System.Action onShowPhotoAlbum, global::System.Action<float> onAdjustDof, global::System.Action<global::UnityEngine.Texture2D> onPhotoShot, bool enableCallCharacterTutorialGuide)
		{
			string paramName;
			if (!(photoShotView == null))
			{
				if (assetBundleLoader != null)
				{
					_currentPhotoShotEditType = PhotoShotEditType.Camera;
					SetupPhotoShotEditStateMachine();
					photoShotView.Setup(assetBundleLoader, _currentPhotoShotEditType == PhotoShotEditType.Tripod, OnSwitchEditMode, onSelectAvatarMotion, onShowSelectPhotoEffectDialog, onShowPhotoAlbum, onAdjustDof, onPhotoShot, enableCallCharacterTutorialGuide);
					_photoShotView = photoShotView;
					return;
				}
				paramName = "assetBundleLoader is null.";
			}
			else
			{
				paramName = "photoShotView is null.";
			}
			throw new global::System.ArgumentNullException(paramName);
		}

		private void SetupPhotoShotEditStateMachine()
		{
			_photoShotEditStateMachine = new global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.MysekaiPhotoShotState.PhotoShotEditType>();
			MysekaiPhotoShotEditCameraState state = new MysekaiPhotoShotEditCameraState(HidePlayerHUD);
			_photoShotEditStateMachine.Add(PhotoShotEditType.Camera, state);
			MysekaiPhotoShotEditAvatarState state2 = new MysekaiPhotoShotEditAvatarState(ShowPlayerHUD);
			_photoShotEditStateMachine.Add(PhotoShotEditType.Tripod, state2);
		}

		public void ShowCallCharacterTutorialGuide()
		{
			_photoShotView.ShowCallCharacterTutorialGuide();
		}

		public void OnEnter()
		{
			RefreshPhotoShotEditState();
			_photoShotView.RefreshDofAdjustSlider();
			_photoShotView.UpdateRemainFilmCount();
			_photoShotView.Show();
		}

		private void OnSwitchEditMode(bool value)
		{
			if (value && !MysekaiPhotoShotUtility.IsValidToTripodMode())
			{
				_photoShotView.RefreshSwitchEditModeToggle(isEditAvatarMode: false);
				MysekaiPhotoShotUtility.ShowInvalidToTripodModeDialog();
			}
			else
			{
				_currentPhotoShotEditType = (value ? PhotoShotEditType.Tripod : PhotoShotEditType.Camera);
				RefreshPhotoShotEditState();
				_photoShotView.SwitchEditMode(value);
			}
		}

		private void ShowPlayerHUD()
		{
			_photoShotView.SwitchPlayerHeadUpDisplay(show: true);
		}

		private void HidePlayerHUD()
		{
			_photoShotView.SwitchPlayerHeadUpDisplay(show: false);
		}

		private void RefreshPhotoShotEditState()
		{
			global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.MysekaiPhotoShotState.PhotoShotEditType> photoShotEditStateMachine = _photoShotEditStateMachine;
			if (photoShotEditStateMachine.CurrentKey == _currentPhotoShotEditType)
			{
				if (photoShotEditStateMachine.CurrentState is IMysekaiPhotoShotEditState mysekaiPhotoShotEditState)
				{
					mysekaiPhotoShotEditState.Refresh();
					return;
				}
				photoShotEditStateMachine = _photoShotEditStateMachine;
			}
			photoShotEditStateMachine.ChangeTo(_currentPhotoShotEditType);
		}

		public void OnUpdate()
		{
			_photoShotEditStateMachine.Update();
		}

		public void OnExit()
		{
			_photoShotView.Hide();
		}

		public void Dispose()
		{
			_photoShotEditStateMachine.Exit();
			_photoShotView.Dispose();
		}
	}
}
