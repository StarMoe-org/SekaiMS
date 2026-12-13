using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.FSM;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Rendering.Mysekai;

namespace Sekai.Mysekai
{
	public class EditGameState : global::Sekai.FSM.IState
	{
		public void OnEnter()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.Edit));
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ShowGrid, new ShowGridEventData(MysekaiLayoutType.floor));
			Sekai.Extensions.CollectionExtensions.ForEach((global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList, (PlayerAvatarPresenter player) =>
			{
				player.Hide();
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.ForEach((NPCAvatarPresenter npc) =>
			{
				ForceCancelFixtureActionAsync(npc).Forget();
				npc.HideAndCancelObjective();
				npc.PauseForEdit();
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.HideTweets, new HideTweetsEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.FloorEdit);
			global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.PostProcess.IsDisableFog = true;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask ForceCancelFixtureActionAsync(NPCAvatarPresenter npc)
		{
			try
			{
				await npc.ForceCancelFixtureAction();
			}
			catch (global::System.Exception arg)
			{
				global::CP.LogUtility.LogError($"[Mysekai] 編集モード突入時の家具反応停止に失敗しました characterUnitId={npc.CharacterUnitId}: {arg}");
			}
		}

		public void OnExit()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.HideGrid, HideGridEventData.Default);
			PlayerAvatarPresenter myPlayer = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			PlayerAvatarPresenter playerAvatarPresenter = myPlayer;
			if (playerAvatarPresenter == null)
			{
				return;
			}
			playerAvatarPresenter.Show();
			Sekai.Extensions.CollectionExtensions.ForEach((global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList, (PlayerAvatarPresenter player) =>
			{
				if (!player.AudienceAvatarInfo.IsMine && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.HasVisiblePlayer(player.UserId))
				{
					global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MysekaiSiteType> place = myPlayer.AudienceAvatarInfo.Place;
					global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MysekaiSiteType> place2 = player.AudienceAvatarInfo.Place;
					if (place.Value == place2.Value && player.CurrentState != PlayerActionState.EnterMoveHouse && player.CurrentState != PlayerActionState.ExitMoveMyRoom && player.CurrentState != PlayerActionState.VisitOtherMysekai)
					{
						player.Show();
					}
				}
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.ForEach((NPCAvatarPresenter npc) =>
			{
				npc.Show();
				npc.ResumeFromEdit();
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ShowTweets, new ShowTweetsEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.ShowAll();
			global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.PostProcess.IsDisableFog = false;
		}

		public void OnUpdate()
		{
		}
	}
}
