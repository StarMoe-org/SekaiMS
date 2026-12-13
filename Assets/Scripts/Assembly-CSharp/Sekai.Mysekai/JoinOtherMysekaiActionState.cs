using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class JoinOtherMysekaiActionState : IJoinMysekaiActionState
	{
		private const float WARP_ANIMATION_DELAY_TIME = 1f;

		private const float WARP_ANIMATION_TIME = 2.5f;

		public async global::Cysharp.Threading.Tasks.UniTask OnJoinMysekaiPreAction(global::System.Threading.CancellationToken token)
		{
			MysekaiUtility.EnableGestureLayer(isEnable: false);
			MysekaiUtility.EnableJoyStick(isEnable: false);
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site);
			site.ShowSite();
			await site.PrepareForNextSite(token);
			token.ThrowIfCancellationRequested();
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnJoinMysekaiActionCore(global::System.Threading.CancellationToken token)
		{
			MysekaiUtility.HideMysekaiMultiplayUI();
			FixtureController gateFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (gateFixture != null)
			{
				PlayerAvatarPresenter playerAvatarPresenter = player;
				if (playerAvatarPresenter != null)
				{
					playerAvatarPresenter.PlayerAvatarView.SetVisible(isVisible: false);
					player.ChangeState(PlayerActionState.PreJoinOtherMysekai);
					global::UnityEngine.Vector3 position = gateFixture.ViewObject.transform.position;
					global::UnityEngine.Vector3 forward = gateFixture.ViewObject.transform.forward;
					PlayerAvatarPresenter player2 = player;
					global::UnityEngine.Transform transform = gateFixture.ViewObject.transform;
					if (this == null)
					{
						throw new global::System.NullReferenceException();
					}
					MoveToStartPoint(player2, new global::UnityEngine.Vector3
					{
						x = position.x - forward.x,
						y = position.y - forward.y,
						z = position.z - forward.z
					}, transform);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.HouseEntry);
					if (!(await StartMysekaiTransition(token)))
					{
						ShowOtherMysekaiNameNotice();
						if (!(await PlayWarpAction(player, token)))
						{
							Finish(player);
						}
					}
					return;
				}
			}
			global::Sekai.LiveTransitioner.SafeFinish();
			MysekaiTransitioner.SafeFinish();
		}

		private void MoveToStartPoint(PlayerAvatarPresenter player, global::UnityEngine.Vector3 startPoint, global::UnityEngine.Transform gateViewTransform)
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

		private async global::Cysharp.Threading.Tasks.UniTask<bool> StartMysekaiTransition(global::System.Threading.CancellationToken token)
		{
			MysekaiTransitioner.SafeFinish();
			global::Sekai.LiveTransitioner.SafeFinish();
			return await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> PlayWarpAction(PlayerAvatarPresenter player, global::System.Threading.CancellationToken token)
		{
			player.ChangeState(PlayerActionState.JoinOtherMysekai);
			return await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.5), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
		}

		private void ShowOtherMysekaiNameNotice()
		{
			ScreenLayerMysekaiNotice layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiNotice>(global::Sekai.MenuScreenType.MysekaiNotice);
			if (layerComponent != null)
			{
				layerComponent.ShowOtherMysekaiNameNotice(0.8f, 1f).Forget();
			}
		}

		private void HideOtherMysekaiNameNotice()
		{
			ScreenLayerMysekaiNotice layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiNotice>(global::Sekai.MenuScreenType.MysekaiNotice);
			if (layerComponent != null)
			{
				layerComponent.HideOtherMysekaiNameNotice(0f, 0.5f).Forget();
			}
		}

		private void Finish(PlayerAvatarPresenter player)
		{
			player.NavMeshAgent.enabled = true;
			player.NavMeshAgent.updatePosition = true;
			player.ActionData.SetInterceptFlag(flag: true);
			player.ChangeState(PlayerActionState.Idle);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendAvatarVisible(isVisible: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.LayoutSyncStarted = true;
		}

		public async global::Cysharp.Threading.Tasks.UniTask JoinMysekaiEndAction(global::System.Threading.CancellationToken token)
		{
			await global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site).OnFinishEnterAsync();
			token.ThrowIfCancellationRequested();
			global::CP.SystemUtility.DelayCall(global::Sekai.ScreenManager.Instance, HideOtherMysekaiNameNotice, 1f);
			MysekaiUtility.ShowMysekaiMultiplayUI();
			MysekaiUtility.EnableGestureLayer(isEnable: true);
			MysekaiUtility.EnableJoyStick(isEnable: true);
			MysekaiMissionUtility.SetNoticeWait(isWait: false);
		}
	}
}
