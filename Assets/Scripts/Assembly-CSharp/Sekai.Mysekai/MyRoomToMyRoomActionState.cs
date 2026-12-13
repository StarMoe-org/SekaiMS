using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Scripts.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MyRoomToMyRoomActionState : ISiteMoveActionState
	{
		private const float SEND_PLACE_DELAY = 1f;

		private const float OPEN_DOOR_ACTION_TIME = 0.2f;

		private const float EXIT_MY_ROOM_ANIMATION_TIME = 1f;

		private const float ENTER_MY_ROOM_DELAY_TIME = 1f;

		private const float EXIT_MY_ROOM_DELAY_TIME = 1f;

		public async global::Cysharp.Threading.Tasks.UniTask OnSiteMovePreAction(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player != null)
			{
				ISiteController prev = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
				await prev.CleanupCurrentSite(token);
				token.ThrowIfCancellationRequested();
				if (!global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.IsInitialized)
				{
					await global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.Init();
				}
				await AutoMoveEntrance(null, token);
				ShowFadeOutAnimation();
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUseRoomDoor(prev.SiteModel.SiteId, isOpen: false);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask AutoMoveEntrance(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null)
			{
				ISiteController siteController = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
				RoomController room = siteController.SiteView.Room;
				global::UnityEngine.Transform doorActionPoint = room.DoorActionPoint;
				player.ChangeStateAutoMove(doorActionPoint.position, 0.1f);
				player.ActionData.SetInterceptFlag(flag: false);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => player.CurrentState == PlayerActionState.Idle, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUseRoomDoor(siteController.SiteModel.SiteId, isOpen: true);
				room.OpenDoorAsync(token).Forget();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.None);
				player.ActionData.SetLookAtTarget(room.Door);
				global::UnityEngine.Transform transform = player.PlayerAvatarView.transform;
				global::UnityEngine.Vector3 forward = room.DoorActionPoint.forward;
				transform.rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = -forward.x,
					y = -forward.y,
					z = -forward.z
				});
				player.ChangeState(PlayerActionState.ExitMoveMyRoom);
				player.ActionData.SetInterceptFlag(flag: false);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.20000000298023224), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				token.ThrowIfCancellationRequested();
			}
		}

		private void ShowFadeOutAnimation()
		{
			if (!(global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.GetTransitioner() == null))
			{
				global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.GetTransitioner().FadeOut(global::UnityEngine.Vector3.zero, () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Hide();
				});
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnMoveActionCore(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			await MoveMyRoom(eventData, token);
			token.ThrowIfCancellationRequested();
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveMyRoom(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			PlayerAvatarPresenter playerAvatarPresenter = player;
			if (playerAvatarPresenter != null)
			{
				playerAvatarPresenter.ChangeSubState(PlayerActionState.MultiPlayUnVisible);
				MysekaiTransitioner.SafeFinish();
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				token.ThrowIfCancellationRequested();
				await global::Sekai.Mysekai.Site.SiteManager.Instance.ChangeSite(eventData.NextType);
				token.ThrowIfCancellationRequested();
				ISiteController siteController = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(eventData.NextType);
				siteController.ShowSite();
				await global::Sekai.Mysekai.Site.SiteManager.SetupRoom(siteController);
				RoomController room = siteController.SiteView.Room;
				room.OpenDoorAsync(token, isPlaySe: false).Forget();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUseRoomDoor(siteController.SiteModel.SiteId, isOpen: true);
				player.ActionData.SetInterceptFlag(flag: true);
				PlayerAvatarPresenter playerAvatarPresenter2 = player;
				global::UnityEngine.Transform doorActionPoint = room.DoorActionPoint;
				playerAvatarPresenter2.PlayerAvatarView.ForceSetPosition(doorActionPoint.position);
				player.PlayerAvatarView.transform.rotation = global::UnityEngine.Quaternion.LookRotation(room.DoorActionPoint.forward);
				player.ChangeState(PlayerActionState.EnterMoveMyRoom);
				player.Show();
				player.ChangeSubState(PlayerActionState.None);
				player.ActionData.SetInterceptFlag(flag: false);
				token.ThrowIfCancellationRequested();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.PlayBGMAsync(eventData.NextSiteId, token).Forget();
				if (global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.GetTransitioner() != null)
				{
					global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.GetTransitioner().FadeIn(global::UnityEngine.Vector3.zero, () =>
					{
					});
				}
				FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
				fieldCamera.ChangeState(CameraStateType.HouseEntry);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				token.ThrowIfCancellationRequested();
				fieldCamera.ChangeState(CameraStateType.Normal);
				player.ActionData.SetInterceptFlag(flag: true);
				room.CloseDoorAsync().Forget();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUseRoomDoor(siteController.SiteModel.SiteId, isOpen: false);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnSiteMoveEndAction(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			await global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(eventData.NextType).PrepareForNextSite(token);
		}
	}
}
