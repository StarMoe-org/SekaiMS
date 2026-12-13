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
	public class MyRoomToHomeActionState : ISiteMoveActionState
	{
		private const float OPEN_DOOR_ACTION_TIME = 0.2f;

		private const float EXIT_HOME_ANIMATION_DELAY_TIME = 0.1f;

		private const float EXIT_HOME_ANIMATION_TIME = 1f;

		private const float SEND_PLACE_DELAY = 0.8f;

		public async global::Cysharp.Threading.Tasks.UniTask OnSiteMovePreAction(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null)
			{
				player.ChangeSubState(PlayerActionState.MultiPlayUnVisible);
				ISiteController prev = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
				global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(eventData.NextType).ShowSite();
				await prev.CleanupCurrentSite(token);
				await AutoMoveEntrance(eventData, token);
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
				if (!global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.IsInitialized)
				{
					await global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.Init();
				}
				ISiteController siteController = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
				RoomController room = siteController.SiteView.Room;
				global::UnityEngine.Transform doorActionPoint = room.DoorActionPoint;
				player.ChangeStateAutoMove(doorActionPoint.position, 0.1f);
				player.ActionData.SetInterceptFlag(flag: false);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => player.CurrentState == PlayerActionState.Idle, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				int siteId = siteController.SiteModel.SiteId;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUseRoomDoor(siteId, isOpen: true);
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
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.HideOtherPlayersFromPlace(eventData.NextType);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnMoveActionCore(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			ISiteController siteController = await global::Sekai.Mysekai.Site.SiteManager.Instance.ChangeSite(eventData.NextType);
			HomeSiteController homeSiteController = ((siteController == null || !(siteController is HomeSiteController)) ? null : (siteController as HomeSiteController));
			token.ThrowIfCancellationRequested();
			HouseView houseView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView();
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (!(houseView == null))
			{
				PlayerAvatarPresenter playerAvatarPresenter = player;
				if (playerAvatarPresenter != null)
				{
					playerAvatarPresenter.Hide();
					ShowFadeInAnimation();
					await homeSiteController.ExecuteNPCRandomFixtureAction();
					HouseView houseView2 = houseView;
					if (this == null)
					{
						throw new global::System.NullReferenceException();
					}
					MoveToEntrance(player, houseView2.OutsideDoorActionPoint);
					FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
					fieldCamera.ChangeState(CameraStateType.HouseEntry);
					MysekaiBGMManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance;
					int nextSiteId = eventData.NextSiteId;
					instance.PlayBGMAsync(nextSiteId, SiteEnvironmentUtility.GetSiteEnvironmentId(nextSiteId)).Forget();
					await StartMysekaiTransition(token);
					ChangeEnvironment(eventData);
					if (MysekaiTutorialManager.IsTutorial)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(2, 1);
						MysekaiTutorialUtility.FileterNavigateIcon(global::Sekai.MysekaiSiteType.home_site);
					}
					await PlayExitMyRoomAction(player, token);
					fieldCamera.ChangeState(CameraStateType.Normal);
					Finish(player);
					return;
				}
			}
			global::Sekai.LiveTransitioner.SafeFinish();
			MysekaiTransitioner.SafeFinish();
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

		private void ShowFadeInAnimation()
		{
			if (!(global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.GetTransitioner() == null))
			{
				global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.GetTransitioner().FadeIn(global::UnityEngine.Vector3.zero, () =>
				{
				});
			}
		}

		private void MoveToEntrance(PlayerAvatarPresenter player, global::UnityEngine.Transform startPoint)
		{
			player.PlayerAvatarView.ForceSetPosition(startPoint.position);
			player.NavMeshAgent.enabled = false;
			player.NavMeshAgent.updatePosition = false;
			global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.LookRotation(startPoint.forward);
			player.PlayerAvatarView.transform.rotation = rotation;
		}

		private async global::Cysharp.Threading.Tasks.UniTask StartMysekaiTransition(global::System.Threading.CancellationToken token)
		{
			MysekaiTransitioner.SafeFinish();
			global::Sekai.LiveTransitioner.SafeFinish();
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.10000000149011612), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayExitMyRoomAction(PlayerAvatarPresenter player, global::System.Threading.CancellationToken token)
		{
			player.ActionData.SetInterceptFlag(flag: true);
			FixtureController homeFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture();
			HouseView houseView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView();
			houseView.SetAnimationTrigger("PlayerOff");
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerGimmickFixtureOccuredMessage(player.UserId, homeFixture.UId, "PlayerOff");
			player.Show();
			player.ChangeState(PlayerActionState.ExitMoveHouse);
			player.ChangeSubState(PlayerActionState.None);
			player.ActionData.SetInterceptFlag(flag: false);
			houseView.AddIgnoreSe("se_door_open");
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			houseView.ClearIgnoreSe();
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

		private void Finish(PlayerAvatarPresenter player)
		{
			player.NavMeshAgent.enabled = true;
			player.NavMeshAgent.updatePosition = true;
			player.ActionData.SetInterceptFlag(flag: true);
			player.PlayerAvatarView.PlayAnimation("c_000_mov_idle_00", 0.1f);
			player.ChangeState(PlayerActionState.Idle);
			if (MysekaiTutorialManager.IsTutorial)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(11, 2);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnSiteMoveEndAction(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.Mysekai.Site.SiteManager.Instance.PrevSiteType);
			if (!global::CP.GameObjectUtility.IsNull(site))
			{
				site.HideSite();
			}
			ISiteController site2 = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(eventData.NextType);
			HomeSiteController homeSiteController = ((site2 == null || !(site2 is HomeSiteController)) ? null : (site2 as HomeSiteController));
			if (homeSiteController != null)
			{
				homeSiteController.SetupLockAtCameraBounds();
			}
			await site2.PrepareForNextSite(token);
		}
	}
}
