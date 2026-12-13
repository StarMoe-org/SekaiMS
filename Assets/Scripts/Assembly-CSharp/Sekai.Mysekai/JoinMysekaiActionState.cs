using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class JoinMysekaiActionState : IJoinMysekaiActionState
	{
		private const float EXIT_HOME_ANIMATION_DELAY_TIME = 0.5f;

		private const float EXIT_HOME_ANIMATION_TIME = 1.5f;

		private const float WARP_ANIMATION_TIME = 2.5f;

		public async global::Cysharp.Threading.Tasks.UniTask OnJoinMysekaiPreAction(global::System.Threading.CancellationToken token)
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site);
			site.ShowSite();
			await site.PrepareForNextSite(token);
			token.ThrowIfCancellationRequested();
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnJoinMysekaiActionCore(global::System.Threading.CancellationToken token)
		{
			bool hasReturnedFromOtherRoom = SceneMysekai.BootData.HasReturnedFromOtherRoom;
			if (hasReturnedFromOtherRoom)
			{
				await ReturnMysekaiAction(token);
			}
			else
			{
				await JoinMysekaiActionCore(token);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask JoinMysekaiActionCore(global::System.Threading.CancellationToken token)
		{
			HouseView houseView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView();
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (!(houseView == null))
			{
				PlayerAvatarPresenter playerAvatarPresenter = player;
				if (playerAvatarPresenter != null)
				{
					playerAvatarPresenter.Hide();
					if (global::CP.GameObjectUtility.IsNull(houseView.InsideDoorActionPoint))
					{
						global::CP.LogUtility.LogError("家のドアのロケーターがありません");
					}
					else
					{
						MoveToEntrance(player, houseView.OutsideDoorActionPoint.transform);
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.HouseEntry);
						await StartMysekaiTransition(token);
						token.ThrowIfCancellationRequested();
						ShowSiteEnvironment().Forget();
						await PlayExitMyRoomAction(player, token);
						token.ThrowIfCancellationRequested();
					}
					Finish(player);
					return;
				}
			}
			global::CP.LogUtility.LogError("部屋、またはプレイヤーが存在しません");
			global::Sekai.LiveTransitioner.SafeFinish();
			MysekaiTransitioner.SafeFinish();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ReturnMysekaiAction(global::System.Threading.CancellationToken token)
		{
			MysekaiUtility.EnableGestureLayer(isEnable: false);
			MysekaiUtility.EnableJoyStick(isEnable: false);
			FixtureController gateFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (gateFixture != null)
			{
				PlayerAvatarPresenter playerAvatarPresenter = player;
				if (playerAvatarPresenter != null)
				{
					playerAvatarPresenter.PlayerAvatarView.SetVisible(isVisible: false);
					player.ChangeState(PlayerActionState.PreJoinOtherMysekai);
					global::UnityEngine.Vector3 globalPosition = gateFixture.GlobalPosition;
					global::UnityEngine.Vector3 globalPosition2 = gateFixture.GlobalPosition;
					global::UnityEngine.Vector3 globalPosition3 = gateFixture.GlobalPosition;
					PlayerAvatarPresenter player2 = player;
					global::UnityEngine.Transform transform = gateFixture.ViewObject.transform;
					if (this == null)
					{
						throw new global::System.NullReferenceException();
					}
					WarpMoveToStartPoint(player2, new global::UnityEngine.Vector3
					{
						x = globalPosition.x,
						y = globalPosition2.y,
						z = globalPosition3.z + -1f
					}, transform);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.HouseEntry);
					await StartMysekaiTransition(token);
					token.ThrowIfCancellationRequested();
					ShowSiteEnvironment().Forget();
					if (!(await PlayWarpAction(player, token)))
					{
						Finish(player);
					}
					return;
				}
			}
			global::Sekai.LiveTransitioner.SafeFinish();
			MysekaiTransitioner.SafeFinish();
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
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.5), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			token.ThrowIfCancellationRequested();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayExitMyRoomAction(PlayerAvatarPresenter player, global::System.Threading.CancellationToken token)
		{
			FixtureController homeFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView().SetAnimationTrigger("PlayerOff");
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerGimmickFixtureOccuredMessage(player.UserId, homeFixture.UId, "PlayerOff");
			player.Show();
			player.ChangeState(PlayerActionState.ExitMoveHouse);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.5), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			token.ThrowIfCancellationRequested();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowSiteEnvironment()
		{
			ScreenLayerMysekaiNotice layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiNotice>(global::Sekai.MenuScreenType.MysekaiNotice);
			if (layerComponent != null)
			{
				layerComponent.ShowSiteEnvironmentInfo(0.8f, 1f).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask HideSiteEnvironment()
		{
			ScreenLayerMysekaiNotice layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiNotice>(global::Sekai.MenuScreenType.MysekaiNotice);
			if (layerComponent != null)
			{
				layerComponent.HideSiteEnvironmentInfo(0f, 0.5f).Forget();
			}
		}

		private void Finish(PlayerAvatarPresenter player)
		{
			player.NavMeshAgent.enabled = true;
			player.NavMeshAgent.updatePosition = true;
			player.ActionData.SetInterceptFlag(flag: true);
			player.PlayerAvatarView.PlayAnimation("c_000_mov_idle_00", 0.1f);
			player.ChangeState(PlayerActionState.Idle);
			MysekaiUtility.EnableGestureLayer(isEnable: true);
			MysekaiUtility.EnableJoyStick(isEnable: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendAvatarVisible(isVisible: true);
		}

		private bool IsRefresh()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.HasTopic(MysekaiTopicEnum.StaminaRefresh))
			{
				return true;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ContainsTemporaryCache(global::Sekai.TemporaryCacheKey.MYSEKAI_TUTORIAL_END_FORCE_REFRESH_FLAG);
		}

		public async global::Cysharp.Threading.Tasks.UniTask JoinMysekaiEndAction(global::System.Threading.CancellationToken token)
		{
			ISiteController next = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site);
			if (IsRefresh())
			{
				await Refresh();
				token.ThrowIfCancellationRequested();
			}
			else
			{
				global::CP.SystemUtility.DelayCall(global::Sekai.ScreenManager.Instance, () =>
				{
					HideSiteEnvironment().Forget();
				}, 1f);
			}
			await next.OnFinishEnterAsync();
			token.ThrowIfCancellationRequested();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Refresh()
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			player.ChangeState(PlayerActionState.Refresh);
			HarvestPlayerHeadUpDisplay staminaView = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).HarvestPlayerHeadUpDisplay;
			global::System.Threading.CancellationToken token = default;
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(RefreshStaminaOnJoin(staminaView, token), global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => player.CurrentState == PlayerActionState.Idle, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token));
			token.ThrowIfCancellationRequested();
			HideSiteEnvironment().Forget();
			staminaView.Hide();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.HasTopic(MysekaiTopicEnum.StaminaRefresh))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.RemoveTopic(MysekaiTopicEnum.StaminaRefresh);
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ContainsTemporaryCache(global::Sekai.TemporaryCacheKey.MYSEKAI_TUTORIAL_END_FORCE_REFRESH_FLAG))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.RemoveTemporaryCache(global::Sekai.TemporaryCacheKey.MYSEKAI_TUTORIAL_END_FORCE_REFRESH_FLAG);
				MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask RefreshStaminaOnJoin(HarvestPlayerHeadUpDisplay staminaView, global::System.Threading.CancellationToken token)
		{
			staminaView.Init();
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(53, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			staminaView.Show();
			await staminaView.RefreshStaminaViewAsync(0f, 1f, token);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> PlayWarpAction(PlayerAvatarPresenter player, global::System.Threading.CancellationToken token)
		{
			player.ChangeState(PlayerActionState.JoinOtherMysekai);
			return await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.5), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
		}

		private void WarpMoveToStartPoint(PlayerAvatarPresenter player, global::UnityEngine.Vector3 startPoint, global::UnityEngine.Transform gateViewTransform)
		{
			player.PlayerAvatarView.ForceSetPosition(startPoint);
			player.NavMeshAgent.enabled = false;
			player.NavMeshAgent.updatePosition = false;
			global::UnityEngine.Vector3 forward = gateViewTransform.forward;
			global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = -forward.x,
				y = -forward.y,
				z = -forward.z
			});
			player.PlayerAvatarView.transform.rotation = rotation;
		}
	}
}
