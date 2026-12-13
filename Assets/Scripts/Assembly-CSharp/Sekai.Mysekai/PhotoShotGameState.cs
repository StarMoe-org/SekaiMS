using CP;
using Cysharp.Threading.Tasks;
using Sekai.FSM;
using Sekai.Rendering.Mysekai;

namespace Sekai.Mysekai
{
	public sealed class PhotoShotGameState : global::Sekai.FSM.IState
	{
		private int _selectedEffectId;

		public void OnEnter()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.PhotoShot));
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.SetEnableObstacleAvoidance(enable: true);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.ForEach((NPCAvatarPresenter npc) =>
				{
					npc.SetBlinkEnabled(isEnable: false);
				});
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.SetIdleEmote();
			}
			ChangePlayerState(PlayerActionState.Idle);
			ChangeFieldCameraState(CameraStateType.PhotoShot);
			_selectedEffectId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiPhotoEffectAll.First().id;
			ScreenLayerMysekaiPhotoShot.BootArg bootArg = new ScreenLayerMysekaiPhotoShot.BootArg(OnSelectAvatarMotion, ShowSelectPhotoEffectDialog, OnAdjustDof, OnSavePhoto, OnReadyScreen, OnExitedScreen, OnExitScene);
			MysekaiUtility.DisableJoyStick();
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::Sekai.ScreenManager.Instance);
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiPhotoShot, bootArg);
			ChangeMultiPlayUIState(show: false);
			MysekaiPhotoShotUtility.ResetCameraCapture();
			global::Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.SetDofActive(active: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.SetCameraCaptureFilter, SetCameraCaptureFilter);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.SetCameraCaptureDepthOfField, SetCameraCaptureDepthOfField);
		}

		private void OnReadyScreen()
		{
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::Sekai.ScreenManager.Instance);
		}

		private void OnExitedScreen()
		{
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::Sekai.ScreenManager.Instance);
			MysekaiPhotoShotUtility.ResetGameStateIfNeeded();
		}

		private void OnExitScene()
		{
			MysekaiPhotoShotUtility.ResetCameraCapture();
			global::Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.SetDofActive(active: false);
		}

		public void OnExit()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.SetEnableObstacleAvoidance(enable: false);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.ForEach((NPCAvatarPresenter npc) =>
				{
					npc.SetBlinkEnabled(isEnable: true);
				});
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.SetIdleEmote();
			}
			MysekaiUtility.EnableGestureLayer(isEnable: true);
			MysekaiUtility.EnableJoyStick(isEnable: true);
			ChangePlayerState(PlayerActionState.Idle);
			ChangeFieldCameraState(CameraStateType.Normal);
			ChangeMultiPlayUIState(show: true);
			MysekaiPhotoShotUtility.ResetCameraCapture();
			global::Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.SetDofActive(active: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.SetCameraCaptureFilter, SetCameraCaptureFilter);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.SetCameraCaptureDepthOfField, SetCameraCaptureDepthOfField);
		}

		private void ChangeMultiPlayUIState(bool show)
		{
			global::Sekai.ScreenLayerMysekaiMultiplayUI layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMultiplayUI>(global::Sekai.MenuScreenType.MysekaiMultiplayUI);
			if (!global::CP.GameObjectUtility.IsNull(layerComponent))
			{
				layerComponent.gameObject.SetActive(show);
			}
		}

		private void ChangePlayerState(PlayerActionState state)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player?.ChangeState(state);
		}

		private void ChangeFieldCameraState(CameraStateType state)
		{
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			if (fieldCamera != null)
			{
				fieldCamera.ChangeState(state);
			}
		}

		public void OnUpdate()
		{
		}

		private void OnSelectAvatarMotion(int motionId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.SetEmote(motionId);
			}
		}

		private void ShowSelectPhotoEffectDialog()
		{
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiPhotoEffectSelectSubWindowDialog>(null, null, allowCloseExternal: true, global::Sekai.DialogType.MysekaiPhotoEffectSelectSubWindowDialog).Setup(_selectedEffectId, OnSelectedPhotoEffect);
		}

		private void OnSelectedPhotoEffect(int photoEffectId)
		{
			_selectedEffectId = photoEffectId;
			MysekaiPhotoShotUtility.PublishSetCameraCaptureFilter(photoEffectId);
		}

		private void OnAdjustDof(float value)
		{
			MysekaiPhotoShotUtility.PublishSetCameraCaptureDof(value);
		}

		private void OnSavePhoto(int photoFilmId, string encodePhotoTexture)
		{
			SavePhotoProcessAsync(photoFilmId, encodePhotoTexture).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SavePhotoProcessAsync(int photoFilmId, string encodePhotoTexture)
		{
			if (await MysekaiPhotoShotUtility.ExecuteMysekaiPhotoAPIAsync(photoFilmId, encodePhotoTexture))
			{
				ScreenLayerMysekaiPhotoShot layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiPhotoShot>(global::Sekai.MenuScreenType.MysekaiPhotoShot);
				if (layerComponent == null)
				{
					MysekaiPhotoShotUtility.ResetGameStateIfNeeded();
					return;
				}
				layerComponent.ChangeView(ScreenLayerMysekaiPhotoShotPresenter.ViewType.PhotoShot);
				await layerComponent.PlayPhotoSaveAnimationAsync();
			}
		}

		private void SetCameraCaptureFilter(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is SetCameraCaptureFilterEventData)
			{
				global::Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.SetFilter((eventDataBase as SetCameraCaptureFilterEventData).FilterType);
			}
		}

		private void SetCameraCaptureDepthOfField(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is SetCameraCaptureDepthOfFieldEventData)
			{
				global::Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.DofIntensity = (eventDataBase as SetCameraCaptureDepthOfFieldEventData).DepthOfFieldIntensity;
			}
		}
	}
}
