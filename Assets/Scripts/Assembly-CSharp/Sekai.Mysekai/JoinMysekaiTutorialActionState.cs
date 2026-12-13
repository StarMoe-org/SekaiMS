using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class JoinMysekaiTutorialActionState : IJoinMysekaiActionState
	{
		private const float EXIT_HOME_ANIMATION_DELAY_TIME = 0.5f;

		private const float WARP_ANIMATION_TIME = 1f;

		private ISiteController _homeSite;

		public async global::Cysharp.Threading.Tasks.UniTask OnJoinMysekaiPreAction(global::System.Threading.CancellationToken token)
		{
			_homeSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site);
			if (!global::CP.GameObjectUtility.IsNull(_homeSite))
			{
				_homeSite.ShowSite();
				await _homeSite.PrepareForNextSite(token);
				token.ThrowIfCancellationRequested();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnJoinMysekaiActionCore(global::System.Threading.CancellationToken token)
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			PlayerAvatarPresenter playerAvatarPresenter = player;
			if (playerAvatarPresenter != null)
			{
				playerAvatarPresenter.Hide();
				global::UnityEngine.Transform transform = _homeSite.SiteView.transform;
				global::UnityEngine.Vector3 position = transform.position;
				player.PlayerAvatarView.ForceSetPosition(new global::UnityEngine.Vector3
				{
					x = position.x + 1f,
					y = position.y + 0f,
					z = position.z + -0.5f
				});
				global::UnityEngine.Vector3 forward = transform.forward;
				global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = -forward.x,
					y = -forward.y,
					z = -forward.z
				});
				player.PlayerAvatarView.transform.rotation = rotation;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.HouseEntry);
				await StartMysekaiTransition(token);
				token.ThrowIfCancellationRequested();
				await PlayJoinMysekaiAction(player, token);
				token.ThrowIfCancellationRequested();
				Finish(player);
			}
			else
			{
				global::CP.LogUtility.LogError("プレイヤーが存在しません");
				global::Sekai.LiveTransitioner.SafeFinish();
				MysekaiTransitioner.SafeFinish();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask StartMysekaiTransition(global::System.Threading.CancellationToken token)
		{
			MysekaiTransitioner.SafeFinish();
			global::Sekai.LiveTransitioner.SafeFinish();
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.5), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			token.ThrowIfCancellationRequested();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayJoinMysekaiAction(PlayerAvatarPresenter player, global::System.Threading.CancellationToken token)
		{
			player.ChangeState(PlayerActionState.JoinOtherMysekai);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			token.ThrowIfCancellationRequested();
			player.Show();
		}

		private void Finish(PlayerAvatarPresenter player)
		{
			player.NavMeshAgent.enabled = true;
			player.NavMeshAgent.updatePosition = true;
			player.ActionData.SetInterceptFlag(flag: true);
			player.PlayerAvatarView.PlayAnimation("c_000_mov_idle_00", 0.1f);
			player.ChangeState(PlayerActionState.Idle);
		}

		public async global::Cysharp.Threading.Tasks.UniTask JoinMysekaiEndAction(global::System.Threading.CancellationToken token)
		{
			await global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site).OnFinishEnterAsync();
			token.ThrowIfCancellationRequested();
		}
	}
}
