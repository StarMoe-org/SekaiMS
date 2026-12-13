using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.FSM;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoShotEditAvatarState : IMysekaiPhotoShotEditState, global::Sekai.FSM.IState, global::System.IDisposable
	{
		private global::System.Action _showHUDCallback;

		private global::System.Threading.CancellationTokenSource _prepareCts = new global::System.Threading.CancellationTokenSource();

		public MysekaiPhotoShotEditAvatarState(global::System.Action showHUDCallback)
		{
			_showHUDCallback = showHUDCallback;
		}

		public void OnEnter()
		{
			EnterProcessAsync().Forget();
		}

		public void Refresh()
		{
			MysekaiUtility.EnableGestureLayer(isEnable: true);
			MysekaiUtility.EnableJoyStick(isEnable: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask EnterProcessAsync()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.TripodCamera);
			await PrepareAsyncIfNeeded();
			Refresh();
			_showHUDCallback?.Invoke();
		}

		private void SetupTripod()
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null)
			{
				global::UnityEngine.Vector3 eulerAngles = player.GetViewTransform().eulerAngles;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerPhotoModeTripodMessage(isActive: true, player.UserId, player.Position, new global::UnityEngine.Vector3
				{
					y = eulerAngles.y
				});
			}
		}

		private void RemoveTripod()
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null)
			{
				global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
				string userId = player.UserId;
				global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
				room.SendPlayerPhotoModeTripodMessage(isActive: false, userId, zero, zero);
			}
		}

		public void OnUpdate()
		{
		}

		private async global::Cysharp.Threading.Tasks.UniTask PrepareAsyncIfNeeded()
		{
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			if (fieldCamera == null)
			{
				return;
			}
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player == null)
			{
				return;
			}
			try
			{
				global::UnityEngine.Vector3 startPosInTripodMode = MysekaiPhotoShotUtility.GetStartPosInTripodMode(fieldCamera);
				global::UnityEngine.Vector3 targetPosInTripodMode = MysekaiPhotoShotUtility.GetTargetPosInTripodMode(fieldCamera, startPosInTripodMode);
				player.PlayerAvatarView.ForceSetPosition(startPosInTripodMode);
				player.LookAt(targetPosInTripodMode);
				SetupTripod();
				player.ChangeStateAutoMove(targetPosInTripodMode, 0.1f, isStoppedNoPositionChangeOverPeriod: true);
				player.ActionData.SetInterceptFlag(flag: false);
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _prepareCts);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => player.CurrentState == PlayerActionState.Idle, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _prepareCts.Token);
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _prepareCts);
			}
			finally
			{
				ResetPlayerState();
			}
		}

		private void ResetPlayerState()
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null)
			{
				player.ActionData.SetInterceptFlag(flag: true);
				player.ChangeState(PlayerActionState.Idle);
				player.SetMoveEnabled(state: false);
				player.SetMoveEnabled(state: true);
			}
		}

		public void OnExit()
		{
			RemoveTripod();
			_prepareCts.SafeCancel();
			ResetPlayerState();
		}

		public void Dispose()
		{
			_showHUDCallback = null;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _prepareCts);
		}
	}
}
