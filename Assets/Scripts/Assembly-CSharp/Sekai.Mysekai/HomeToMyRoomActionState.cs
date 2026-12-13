using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Scripts.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HomeToMyRoomActionState : ISiteMoveActionState
	{
		public async global::Cysharp.Threading.Tasks.UniTask OnSiteMovePreAction(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			await global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().CleanupCurrentSite(token);
			token.ThrowIfCancellationRequested();
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnMoveActionCore(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			HouseView houseView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView();
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (houseView == null)
			{
				return;
			}
			PlayerAvatarPresenter playerAvatarPresenter = player;
			if (playerAvatarPresenter == null)
			{
				return;
			}
			playerAvatarPresenter.ChangeSubState(PlayerActionState.MultiPlayUnVisible);
			global::UnityEngine.Transform startPoint = houseView.InsideDoorActionPoint;
			await MoveToEntrance(player, startPoint.position, token);
			token.ThrowIfCancellationRequested();
			await PlayEnterMyRoomAction(null, player, startPoint.forward, token);
			token.ThrowIfCancellationRequested();
			if (!global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.IsInitialized)
			{
				await global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.Init();
			}
			bool isTransitionFinish = false;
			if (global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.GetTransitioner() != null)
			{
				global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.GetTransitioner().FadeOut(global::UnityEngine.Vector3.zero, () =>
				{
					isTransitionFinish = true;
				});
			}
			else
			{
				isTransitionFinish = true;
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isTransitionFinish, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			await global::Sekai.Mysekai.Site.SiteManager.Instance.ChangeSite(eventData.NextType);
			token.ThrowIfCancellationRequested();
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(eventData.NextType);
			site.ShowSite();
			await global::Sekai.Mysekai.Site.SiteManager.SetupRoom(site);
			player.PlayerAvatarView.gameObject.layer = 0;
			await MoveMyRoom(eventData, token);
			token.ThrowIfCancellationRequested();
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveToEntrance(PlayerAvatarPresenter player, global::UnityEngine.Vector3 position, global::System.Threading.CancellationToken token)
		{
			player.ChangeStateAutoMove(position, 0.1f);
			player.ActionData.SetInterceptFlag(flag: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => player.CurrentState == PlayerActionState.Idle, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			token.ThrowIfCancellationRequested();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayEnterMyRoomAction(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, PlayerAvatarPresenter player, global::UnityEngine.Vector3 dir, global::System.Threading.CancellationToken token)
		{
			FixtureController homeFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture();
			HouseView houseView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView();
			global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.LookRotation(dir);
			player.PlayerAvatarView.transform.rotation = rotation;
			houseView.SetAnimationTrigger("PlayerOn");
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerGimmickFixtureOccuredMessage(player.UserId, homeFixture.UId, "PlayerOn");
			player.ChangeState(PlayerActionState.EnterMoveHouse);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.100000023841858), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			token.ThrowIfCancellationRequested();
			if (MysekaiTutorialManager.IsTutorial)
			{
				MysekaiTutorialUtility.HideNavigationIcon();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveMyRoom(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player == null)
			{
				return;
			}
			MysekaiTransitioner.SafeFinish();
			ISiteController siteController = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(eventData.NextType);
			RoomController room = siteController.SiteView.Room;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUseRoomDoor(siteController.SiteModel.SiteId, isOpen: true);
			room.OpenDoorAsync(token, isPlaySe: false).Forget();
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			token.ThrowIfCancellationRequested();
			PlayerAvatarPresenter playerAvatarPresenter = player;
			global::UnityEngine.Transform doorActionPoint = room.DoorActionPoint;
			playerAvatarPresenter.PlayerAvatarView.ForceSetPosition(doorActionPoint.position);
			player.PlayerAvatarView.transform.rotation = global::UnityEngine.Quaternion.LookRotation(room.DoorActionPoint.forward);
			player.ChangeState(PlayerActionState.EnterMoveMyRoom);
			player.ChangeSubState(PlayerActionState.None);
			player.ActionData.SetInterceptFlag(flag: false);
			token.ThrowIfCancellationRequested();
			ChangeEnvironment(eventData);
			MysekaiBGMManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance;
			int nextSiteId = eventData.NextSiteId;
			instance.PlayBGMAsync(nextSiteId, SiteEnvironmentUtility.GetSiteEnvironmentId(nextSiteId)).Forget();
			if (MysekaiTutorialManager.IsTutorial)
			{
				MysekaiTutorialUtility.FileterNavigateIcon(global::Sekai.MysekaiSiteType.first_floor);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(1, 2);
			}
			player.Show();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.HouseEntry);
			ISiteController siteController2 = siteController;
			if (siteController2 != null && siteController2 is MyRoomSiteController)
			{
				global::CP.SystemUtility.DelayCall(global::CP.SingletonMonoBehaviour<global::CP.SingletonManager>.Instance, () =>
				{
					(siteController as MyRoomSiteController).CullingWallFixture();
				}, 0.03f);
			}
			if (global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.GetTransitioner() != null)
			{
				global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.GetTransitioner().FadeIn(global::UnityEngine.Vector3.zero, () =>
				{
				});
			}
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			token.ThrowIfCancellationRequested();
			player.ActionData.SetInterceptFlag(flag: true);
			room.CloseDoorAsync().Forget();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUseRoomDoor(siteController.SiteModel.SiteId, isOpen: false);
		}

		private void ChangeEnvironment(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(eventData.NextType);
			object[] args;
			string formatMessage;
			if (masterMysekaiSite != null)
			{
				if (masterMysekaiSite2 != null)
				{
					int id = masterMysekaiSite2.id;
					int nextPhenomenaId = eventData.NextPhenomenaId;
					int id2 = masterMysekaiSite.id;
					int currentPhenomenaId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId;
					SiteEnvironmentManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance;
					if (instance is null)
					{
						throw new global::System.NullReferenceException();
					}
					instance.CrossFade(new EnvironmentCrossFieldParam
					{
						PrevSiteId = id2,
						PrevPhenomenaId = currentPhenomenaId,
						NextSiteId = id,
						NextPhenomenaId = nextPhenomenaId
					}).Forget();
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "nextSiteのサイトが存在しません";
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "currentSiteのサイトが存在しません";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnSiteMoveEndAction(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.Normal);
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.Mysekai.Site.SiteManager.Instance.PrevSiteType);
			if (!global::CP.GameObjectUtility.IsNull(site))
			{
				site.HideSite();
			}
			await global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(eventData.NextType).PrepareForNextSite(token);
		}
	}
}
