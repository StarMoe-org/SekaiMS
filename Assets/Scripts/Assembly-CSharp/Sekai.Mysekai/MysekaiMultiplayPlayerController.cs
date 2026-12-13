using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CP.Extensions;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using Sekai.Avatar;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Timeline;
using Sekai.Utility;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai
{
	public class MysekaiMultiplayPlayerController : MysekaiSingletonMonoBehaviour<MysekaiMultiplayPlayerController>
	{
		private const int TIMEOUT_PLAYER_CREATE_SECONDS = 5;

		private global::System.Collections.Generic.List<string> _mutedUserIds = new global::System.Collections.Generic.List<string>();

		private bool _initializedOtherPlayerFixtureTimelineOccured;

		private bool _initializedMysekaiPhotoModeTripod;

		private bool _showsJoinNotice;

		public global::System.Action<string, bool> OnChangePlayerMute { get; set; }

		private bool ShowsJoinNotice
		{
			get
			{
				if (_showsJoinNotice)
				{
					return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.IsSyncPlayer;
				}
				return false;
			}
		}

		public bool IsSoloPlayer => ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList).Count == 1;

		public async global::Cysharp.Threading.Tasks.UniTask<bool> CreatePlayerAsync(global::System.Threading.CancellationToken ct)
		{
			bool result;
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.ExistsPlayer() || !(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId == global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.Room.MyPlayer.UserId))
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.ExistsPlayer())
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Dispose();
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.InstantiatePlayerNetworkObject();
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.InstantiatePlayerNetworkObject();
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.Gesture, OnClickPlayer);
				}
				(bool, int) tuple = await global::Cysharp.Threading.Tasks.UniTask.WhenAny(global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.ExistsPlayer(), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct), global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(5.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct)).SuppressCancellationThrow();
				result = !tuple.Item1 && (long)(uint)tuple.Item2 != 1L;
			}
			else
			{
				result = true;
			}
			return result;
		}

		public void OnPlayerChangeAvatar(string userId, Sekai.Mysekai.Multi.AvatarInfoData avatarInfoData)
		{
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(userId);
			if (playerAvatarPresenter != null)
			{
				global::Sekai.Avatar.AvatarData data = new global::Sekai.Avatar.AvatarData(avatarInfoData);
				playerAvatarPresenter.PlayerAvatarView.UpdateAvatar(data).Forget();
			}
		}

		public void OnUpdateAvatarMotion(string userId, global::Sekai.MasterAvatarMotion motion)
		{
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(userId);
			if (playerAvatarPresenter != null && !(playerAvatarPresenter.UserId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId.ToString()))
			{
				playerAvatarPresenter.PlayerAvatarView.ChangeMotion(motion);
			}
		}

		public void OnInstantiatePlayer(global::CP.Realtime.NetworkObject nobj, global::UnityEngine.GameObject gameObject)
		{
			InstantiatePlayer(nobj, gameObject).Forget();
		}

		internal async global::Cysharp.Threading.Tasks.UniTaskVoid InstantiatePlayer(global::CP.Realtime.NetworkObject nobj, global::UnityEngine.GameObject gameObject)
		{
			PlayerAvatarView playerView = gameObject.GetComponent<PlayerAvatarView>();
			global::CP.Realtime.NetworkView component = gameObject.GetComponent<global::CP.Realtime.NetworkView>();
			global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
			Sekai.Mysekai.Multi.RoomBase room2;
			if (room != null)
			{
				room2 = room as Sekai.Mysekai.Multi.RoomBase;
				if (room is Sekai.Mysekai.Multi.RoomBase)
				{
				}
			}
			else
			{
				room2 = null;
			}
			global::CP.Realtime.Player player = room2.GetPlayer(nobj.ownerUserId);
			MysekaiAudienceAvatarInfo model = global::Sekai.Utility.AvatarUtility.CreateAudienceAvatarInfo(room2, component);
			await AvatarFactory.CreatePlayerAvatar(isSolo: false, model, transform, playerView, this.GetCancellationTokenOnDestroy());
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(model.UserId);
			if (playerAvatarPresenter != null && global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.IsConnected)
			{
				int num = player.Property.Get("A_STATE", 0);
				if (ShowsJoinNotice && model.UserId != global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.Room.MyPlayer.UserId)
				{
					OnJoinNotice(model.UserId == room2.MysekaiOwnerId, model.NickName);
				}
				bool isSyncPlayer = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.IsSyncPlayer;
				bool flag = player.Property.Get("AVATAR_VISIBLE", defaultValue: false);
				GameStateType currentType = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType;
				PlayerAvatarView playerAvatarView = playerView;
				if (playerAvatarView is null)
				{
					throw new global::System.NullReferenceException();
				}
				playerAvatarView.SetVisible(isSyncPlayer && flag && currentType != GameStateType.Edit);
				playerAvatarPresenter.ChangeState((PlayerActionState)num);
				playerAvatarPresenter.ChangeSubState((PlayerActionState)player.Property.Get("A_SUB_STATE", 0));
				ApplyRemoteAvatarMotionOnNewJoin(model, player, playerView, (PlayerActionState)num);
				ApplyRemoteFixtureTimelineOnNewJoin(model, playerAvatarPresenter, (PlayerActionState)num);
			}
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCTalkDataChangedPayload(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList.Select((MysekaiTalkData talk) => talk.MysekaiMasterCharacterTalkId).ToArray());
				foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCAITalkData(nPC.CharacterUnitId, NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload(nPC.TalkData, nPC.TweetId));
				}
			}
			SetupPlayerName(model, playerView);
			RegisterPlayerHandler(model, playerView);
			OnChangePlayerStatusIconType(model.UserId, (Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType)player.Property.Get("PLAYER_STATUS_ICON_TYPE", 0));
		}

		private void SetupPlayerName(MysekaiAudienceAvatarInfo info, PlayerAvatarView view)
		{
			view.PlayerHud = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).SetupPlayerName(info, view);
		}

		private void SetPlayerGestureListenerHandler(MysekaiAudienceAvatarInfo info, PlayerAvatarView view)
		{
			RegisterPlayerHandler(info, view);
		}

		private void OnClickPlayer(MysekaiEventDataBase data)
		{
			if (data != null)
			{
				if (!(data is GestureEventData))
				{
					HidePlayerInfo();
					return;
				}
				GestureEventData gestureEventData = data as GestureEventData;
				if (gestureEventData.Gesture != GestureType.TAP)
				{
					HidePlayerInfo();
				}
				else if (gestureEventData.State == InputState.END)
				{
					global::UnityEngine.Camera view = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.View;
					float x = gestureEventData.Position.x;
					int width = global::UnityEngine.Screen.width;
					float y = gestureEventData.Position.y;
					int height = global::UnityEngine.Screen.height;
					PlayerAvatarView touchPlayer = GetTouchPlayer(view.ViewportPointToRay(new global::UnityEngine.Vector3
					{
						x = x / (float)width,
						y = y / (float)height
					}));
					if (touchPlayer != null)
					{
						touchPlayer.OnClick?.Invoke(touchPlayer);
					}
				}
			}
			else
			{
				HidePlayerInfo();
			}
		}

		private PlayerAvatarView GetTouchPlayer(global::UnityEngine.Ray ray)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RaycastHit> list = global::UnityEngine.Physics.RaycastAll(ray.origin, ray.direction, float.PositiveInfinity).ToList();
			list.Sort((global::UnityEngine.RaycastHit a, global::UnityEngine.RaycastHit b) => (!(((global::UnityEngine.RaycastHit)a).distance < ((global::UnityEngine.RaycastHit)b).distance)) ? 1 : (-1));
			PlayerAvatarView playerAvatarView;
			using (global::System.Collections.Generic.List<global::UnityEngine.RaycastHit>.Enumerator enumerator = list.GetEnumerator())
			{
				do
				{
					if (!enumerator.MoveNext())
					{
						playerAvatarView = null;
						break;
					}
					playerAvatarView = enumerator.Current.collider.gameObject.GetComponentInParent<PlayerAvatarView>();
				}
				while (!(playerAvatarView != null));
			}
			return playerAvatarView;
		}

		public void OnRestorePlayer(global::CP.Realtime.Player player)
		{
			PlayerAvatarPresenter playerAvatarPresenter = global::System.Linq.Enumerable.FirstOrDefault((global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList, (PlayerAvatarPresenter x) => x.UserId == player.UserId);
			if (playerAvatarPresenter == null || playerAvatarPresenter.PlayerAvatarView == null)
			{
				return;
			}
			MysekaiAudienceAvatarInfo audienceAvatarInfo = playerAvatarPresenter.AudienceAvatarInfo;
			if (audienceAvatarInfo == null)
			{
				return;
			}
			global::CP.Realtime.Player player2 = player;
			if (player2.Property == null)
			{
				return;
			}
			RestoreAvatarMotion(audienceAvatarInfo, player2);
			RestoreAvatarInfo(audienceAvatarInfo, player);
			RestorePlayerBusy(audienceAvatarInfo, player, playerAvatarPresenter);
			global::Sekai.MysekaiSiteType value = playerAvatarPresenter.AudienceAvatarInfo.Place.Value;
			global::Sekai.MysekaiSiteType value2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.AudienceAvatarInfo.Place.Value;
			GameStateType currentType = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType;
			bool flag = player.Property.Get("AVATAR_VISIBLE", defaultValue: false);
			bool isSyncPlayer = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.IsSyncPlayer;
			playerAvatarPresenter.SetVisible(value == value2 && currentType != GameStateType.Edit && flag && isSyncPlayer);
			if (!playerAvatarPresenter.AudienceAvatarInfo.IsMine)
			{
				global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload playerFixtureTimelineOccuredPayload = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.GetPlayerFixtureTimelineOccuredPayload(playerAvatarPresenter);
				if (playerFixtureTimelineOccuredPayload.fixtureUniqueId != null && playerFixtureTimelineOccuredPayload.userId != null && playerAvatarPresenter.CurrentState == PlayerActionState.UseTimelineFixture)
				{
					playerAvatarPresenter.RestorePlayerAvatarUseTimelineFixtureState();
				}
			}
			OnReceiveMysekaiPhotoModeTripodSyncData(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.GetPhotoModeTripodSyncData(playerAvatarPresenter));
		}

		private void ApplyRemoteAvatarMotionOnNewJoin(MysekaiAudienceAvatarInfo model, global::CP.Realtime.Player player, PlayerAvatarView playerView, PlayerActionState playerActionState)
		{
			if (model == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (playerActionState == PlayerActionState.UseTimelineFixture || model.IsMine)
			{
				return;
			}
			int num = player.Property.Get("A_MID", 0);
			if (num == 0)
			{
				return;
			}
			global::Sekai.MasterAvatarMotion masterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(num);
			if (masterAvatarMotion == null)
			{
				return;
			}
			global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MasterAvatarMotion> avatarMotion = model.AvatarMotion;
			global::Sekai.MasterAvatarMotion value = avatarMotion.Value;
			if (value != null)
			{
				if (value.id != num)
				{
					avatarMotion.Set(masterAvatarMotion);
					playerView.ChangeMotion(masterAvatarMotion);
				}
			}
			else
			{
				avatarMotion.Set(masterAvatarMotion);
				playerView.ChangeMotion(masterAvatarMotion);
			}
		}

		private void ApplyRemoteFixtureTimelineOnNewJoin(MysekaiAudienceAvatarInfo model, PlayerAvatarPresenter avatarPlayer, PlayerActionState playerActionState)
		{
			if (model == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (playerActionState != PlayerActionState.UseTimelineFixture || model.IsMine)
			{
				return;
			}
			try
			{
				global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload playerFixtureTimelineOccuredPayload = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.GetPlayerFixtureTimelineOccuredPayload(avatarPlayer);
				if (playerFixtureTimelineOccuredPayload.fixtureUniqueId != null && playerFixtureTimelineOccuredPayload.userId != null && !playerFixtureTimelineOccuredPayload.isEnd)
				{
					FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(MysekaiUniqueID.Build(playerFixtureTimelineOccuredPayload.fixtureUniqueId));
					if (fixture != null)
					{
						avatarPlayer.ChangeStateUseTimelineFixture(fixture, playerFixtureTimelineOccuredPayload.locateData);
					}
				}
			}
			catch (global::System.Exception)
			{
			}
		}

		private void RestoreAvatarMotion(MysekaiAudienceAvatarInfo model, global::CP.Realtime.Player player)
		{
			int num = player.Property.Get("A_MID", 0);
			global::Sekai.MasterAvatarMotion value = model.AvatarMotion.Value;
			if (value != null && value.id != num)
			{
				global::Sekai.MasterAvatarMotion masterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(num);
				model.AvatarMotion.Set(masterAvatarMotion);
			}
		}

		private void RestoreAvatarInfo(MysekaiAudienceAvatarInfo model, global::CP.Realtime.Player player)
		{
			global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
			if (room != null && room is global::Sekai.Mysekai.Multi.OnlineMysekaiRoom)
			{
				global::Sekai.Avatar.AvatarData avatarData = new global::Sekai.Avatar.AvatarData((room as global::Sekai.Mysekai.Multi.OnlineMysekaiRoom).GetAvatarInfo(player));
				if (!model.AvatarData.Value.CheckSameData(avatarData))
				{
					model.AvatarData.Set(avatarData);
				}
			}
		}

		private void RestorePlayerBusy(MysekaiAudienceAvatarInfo model, global::CP.Realtime.Player player, PlayerAvatarPresenter playerAvatarPresenter)
		{
			int num = player.Property.Get("PLAYER_STATUS_ICON_TYPE", 0);
			model.PlayerStatusIconType.Set((Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType)num);
			if (playerAvatarPresenter.PlayerAvatarView.PlayerHud != null)
			{
				playerAvatarPresenter.PlayerAvatarView.PlayerHud.SetupBusy((Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType)num);
			}
		}

		public void OnPlayerChangeActionState(string userId, PlayerActionState state)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(userId)?.ChangeState(state);
		}

		public void OnPlayerChangeActionSubState(string userId, PlayerActionState state)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(userId)?.ChangeSubState(state);
		}

		public void OnDestroyedPlayer(global::CP.Realtime.NetworkObject nobj)
		{
			if (nobj.objectType == 1)
			{
				global::Sekai.Mysekai.Multi.NPCMeta nPCMeta = global::CP.BinarySerializer.Deserialize<global::Sekai.Mysekai.Multi.NPCMeta>(nobj.objectData);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPC(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(nPCMeta.characterUnitId));
			}
			if (nobj.objectType == 0)
			{
				DestroyPlayer(nobj);
			}
		}

		private void DestroyPlayer(global::CP.Realtime.NetworkObject nobj)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(nobj.ownerUserId) != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeAvatar(nobj.ownerUserId);
			}
		}

		private void DestroyNPC(global::CP.Realtime.NetworkObject nobj)
		{
			string mysekaiOwnerId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId;
			if (nobj.ownerUserId == mysekaiOwnerId)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
			}
		}

		public void OnChangePlayerStatusIconType(string userId, Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType playerStatusIconType)
		{
			PlayerAvatarPresenter playerAvatarPresenter = global::System.Linq.Enumerable.FirstOrDefault((global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList, (PlayerAvatarPresenter p) => p.UserId == userId);
			if (playerAvatarPresenter != null)
			{
				playerAvatarPresenter.AudienceAvatarInfo.PlayerStatusIconType.Set(playerStatusIconType);
				if (playerAvatarPresenter.PlayerAvatarView.PlayerHud != null)
				{
					playerAvatarPresenter.PlayerAvatarView.PlayerHud.SetupBusy(playerStatusIconType);
				}
			}
		}

		public void OnPlayerChangePlace(string userId, global::Sekai.MysekaiSiteType place)
		{
			PlayerAvatarPresenter playerAvatarPresenter = global::System.Linq.Enumerable.FirstOrDefault((global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList, (PlayerAvatarPresenter p) => p.UserId == userId);
			if (playerAvatarPresenter == null)
			{
				return;
			}
			playerAvatarPresenter.AudienceAvatarInfo.Place.Set(place);
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.IsSyncPlayer)
			{
				return;
			}
			AvatarDataStore avatarDataStore = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance;
			this.HideOtherPlayersFromPlace(avatarDataStore.Player.AudienceAvatarInfo.Place.Value);
			if (!(userId == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId))
			{
				return;
			}
			foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				nPC.SetChangeSiteData(place);
			}
		}

		public void RegisterPlayerHandler(MysekaiAudienceAvatarInfo info, PlayerAvatarView player)
		{
			player.OnClick = (PlayerAvatarView p) =>
			{
				this.OnTapPlayer(info, p);
			};
		}

		public void UnregisterPlayerHandler(PlayerAvatarView player)
		{
			player.OnClick = null;
		}

		private void OnTapPlayer(MysekaiAudienceAvatarInfo info, PlayerAvatarView player)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.Talk && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.CutScene && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.Edit && !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday) && !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.HousingCompetitionScreenshot) && player.IsVisible)
			{
				global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).ShowPlayerInfo(info, player);
			}
		}

		public void HidePlayerInfo()
		{
			global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).HidePlayerInfo();
		}

		public void HidePlayerInfo(string userId)
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (!(layerComponent == null))
			{
				layerComponent.HidePlayerInfo(userId);
			}
		}

		public void SendStamp(int stampId)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendStamp(stampId);
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).ShowStamp(player, player.PlayerAvatarView, stampId);
		}

		public void OnReceiveStamp(string userId, int stampId)
		{
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(userId);
			if (playerAvatarPresenter != null && !playerAvatarPresenter.AudienceAvatarInfo.IsMine && !global::Sekai.Utility.UserDataUtility.IsOwnBlockedUser(userId) && !IsMutedUserId(userId))
			{
				global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).ShowStamp(playerAvatarPresenter, playerAvatarPresenter.PlayerAvatarView, stampId);
			}
		}

		public void OnReveiveNPCStateChanges(global::Sekai.Mysekai.Multi.NPCStateChangedPayload payload)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(payload.CharacterId).ChangeState((NPCActionStateType)payload.CharacterStateType);
		}

		public void OnReceiveNPCTalkDataChanges(global::Sekai.Mysekai.Multi.NPCTalkDataChangedPayload payload)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData> talkList = global::System.Linq.Enumerable.Select(payload.TalkIds, (int talk) => new MysekaiTalkData(talk)).ToList();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.SetTalkList(talkList);
		}

		public void OnReceiveNPCFixtureTimelineOccured(global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload payload)
		{
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(MysekaiUniqueID.Build(payload.fixtureUniqueId));
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (payload.characterUnitIds.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					string s = payload.characterUnitIds[(nint)num];
					NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(int.Parse(s));
					nPCAvatarPresenter.UpdateNpcAvatarFixtureTimelineData(fixtureUniqueId: fixture.UId, characterUnitId: nPCAvatarPresenter.CharacterUnitId, fixtureNpcActionLocateDataList: payload.characterAndLocatorNumbers.ToList(), fixtureAssetBundleName: payload.fixtureAssetBundleName, fixtureTimelineAssetName: payload.fixtureTimelineAssetName, isImmediately: false);
					list.Add(nPCAvatarPresenter);
					if (num + 1L >= payload.characterUnitIds.Length)
					{
						break;
					}
					num++;
				}
			}
			NPCAvatarPresenter nPCAvatarPresenter2 = list.FirstOrDefault();
			if (nPCAvatarPresenter2 != null)
			{
				global::Sekai.Mysekai.Timeline.FixtureTimelineFactory.CreateFixtureTimelineForNPCAsync(fixtureNpcActionLocateDataList: payload.characterAndLocatorNumbers.ToList(), fixtureAssetBundleName: payload.fixtureAssetBundleName, fixtureTimelineAssetName: payload.fixtureTimelineAssetName, fixture: fixture, actionCharacters: list, mainCharacter: nPCAvatarPresenter2, startedFixtureTimelineOccured: false, ct: default).Forget();
			}
		}

		public void OnReceivePlayerFixtureTimelineOccured(global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload payload, bool startedFixtureTimelineOccured = false)
		{
			if (!_initializedOtherPlayerFixtureTimelineOccured)
			{
				return;
			}
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(MysekaiUniqueID.Build(payload.fixtureUniqueId));
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(payload.userId);
			if (fixture != null && playerAvatarPresenter != null)
			{
				if (fixture.IsUsingActionSlotFromLocateIndex(payload.locateData.index))
				{
					throw new global::System.Exception($"指定した家具反応のスロットは使用中です。: {payload.locateData.index}");
				}
				playerAvatarPresenter.ChangeStateUseTimelineFixture(fixture, payload.locateData);
			}
		}

		public void OnReceivePlayerFixtureTimelineEndOccured(global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload payload)
		{
			if (!_initializedOtherPlayerFixtureTimelineOccured)
			{
				return;
			}
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(payload.userId);
			if (playerAvatarPresenter == null)
			{
				return;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(MysekaiUniqueID.Build(payload.fixtureUniqueId)) != null)
			{
				if (playerAvatarPresenter.AudienceAvatarInfo.Place.Value != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.AudienceAvatarInfo.Place.Value)
				{
					playerAvatarPresenter.PlayerAvatarView.SetParent(transform);
				}
			}
			else
			{
				playerAvatarPresenter.PlayerAvatarView.SetParent(transform);
			}
			playerAvatarPresenter.ChangeStateUseTimelineFixtureEnd();
		}

		public void OnReceivePlayerFixtureGimmickOccured(global::Sekai.Mysekai.Multi.PlayerFixtureGimmickOccuredPayload payload)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(MysekaiUniqueID.Build(payload.fixtureUniqueId)).SetAnimationTrigger(payload.triggerName);
		}

		public void ShowChatMessage(string userId, string message)
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(userId);
			if (playerAvatarPresenter != null && !playerAvatarPresenter.AudienceAvatarInfo.IsMine)
			{
				layerComponent.ShowChatBalloon(playerAvatarPresenter, playerAvatarPresenter.PlayerAvatarView, message);
			}
		}

		public void SendChat(string message)
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendChat(message);
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			layerComponent.ShowChatBalloon(player, player.PlayerAvatarView, message);
		}

		public void OnReceiveChat(string userId, string userName, string message, long speakTime)
		{
			global::Sekai.ScreenLayerMysekaiMultiplayUI layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMultiplayUI>(global::Sekai.MenuScreenType.MysekaiMultiplayUI);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.ChatLogManager>.Instance.AddChatMessage(userId, userName, message);
			layerComponent.AddLog(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.ChatLogManager>.Instance.GetLastChatMessage());
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(userId);
			if (playerAvatarPresenter != null && !playerAvatarPresenter.AudienceAvatarInfo.IsMine && !IsMutedUserId(userId) && (float)(global::Sekai.TimeUtility.GetCurrentTimestamp() - speakTime) / 1000f <= 5f)
			{
				ShowChatMessage(userId, message);
			}
		}

		public bool IsMutedUserId(string userId)
		{
			return _mutedUserIds.Contains(userId);
		}

		public void SetMuteUserId(string userId, bool isMute)
		{
			if (_mutedUserIds.Contains(userId))
			{
				if (!isMute)
				{
					bool flag = _mutedUserIds.Remove(userId);
					OnChangePlayerMute?.Invoke(userId, arg2: false);
				}
			}
			else if (isMute)
			{
				_mutedUserIds.Add(userId);
				OnChangePlayerMute?.Invoke(userId, arg2: true);
			}
		}

		public void ShowOtherPlayers(global::Sekai.MysekaiSiteType place)
		{
			Sekai.Extensions.CollectionExtensions.ForEach((global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList, (PlayerAvatarPresenter p) =>
			{
				if (!(p.UserId == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId) && p.CurrentState != PlayerActionState.EnterMoveHouse && p.CurrentState != PlayerActionState.ExitMoveHouse && p.CurrentState != PlayerActionState.EnterMoveMyRoom && p.CurrentState != PlayerActionState.ExitMoveMyRoom && p.AudienceAvatarInfo.Place.Value == place && p.CurrentSubState != PlayerActionState.MultiPlayUnVisible && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.HasVisiblePlayer(p.UserId))
				{
					p.Show();
				}
			});
			_showsJoinNotice = true;
		}

		public void HideAllOtherPlayers()
		{
			Sekai.Extensions.CollectionExtensions.ForEach((global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList, (PlayerAvatarPresenter p) =>
			{
				if (!(p.UserId == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId))
				{
					p.Hide();
				}
			});
		}

		public void HideOtherPlayersFromPlace(global::Sekai.MysekaiSiteType place)
		{
			Sekai.Extensions.CollectionExtensions.ForEach((global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList, (PlayerAvatarPresenter p) =>
			{
				if (!(p.UserId == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId))
				{
					global::Sekai.MysekaiSiteType value = p.AudienceAvatarInfo.Place.Value;
					global::Sekai.MysekaiSiteType mysekaiSiteType = place;
					GameStateType currentType = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType;
					bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.HasVisiblePlayer(p.UserId);
					PlayerActionState currentSubState = p.CurrentSubState;
					p.SetVisible(value == mysekaiSiteType && currentType != GameStateType.Edit && flag && currentSubState != PlayerActionState.MultiPlayUnVisible);
				}
			});
		}

		public bool ShowDisableSiteEditModeDialogIfNeeded(global::System.Action onClose = null, bool verifyAllPlayerPlaces = false)
		{
			string text = string.Empty;
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.PlayerAvatarPresenter> enumerator = ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList).GetEnumerator();
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					PlayerAvatarPresenter current = enumerator.Current;
					if (!verifyAllPlayerPlaces && current.AudienceAvatarInfo.Place.Value != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.AudienceAvatarInfo.Place.Value)
					{
						continue;
					}
					if (current.CurrentState == PlayerActionState.SelectSketchItem || current.CurrentState == PlayerActionState.Draw || current.CurrentState == PlayerActionState.Sketch || current.CurrentSubState == PlayerActionState.Sketch)
					{
						text = "MSG_WARNING_SKETCH_OTHER_PLAYER";
						break;
					}
					if (current.CurrentState == PlayerActionState.SwitchGimmick || current.CurrentState == PlayerActionState.UseTimelineFixture)
					{
						goto IL_0240;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator == null)
				{
					goto IL_02bd;
				}
				enumerator.Dispose();
				goto IL_02bd;
			}
			if (enumerator != null)
			{
				ex2 = null;
				enumerator.Dispose();
			}
			else
			{
				ex2 = null;
			}
			IL_02bd:
			if (ex2 == null)
			{
				if (text.IsNullOrEmpty())
				{
					return false;
				}
				global::Sekai.SubWindowDialog subWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get(text), onClose, allowCloseExternal: true, global::Sekai.DialogType.SubWindowDialog, global::Sekai.DisplayLayerType.Layer_Overlay);
				return true;
			}
			throw ex2;
			IL_0240:
			if (enumerator != null)
			{
				text = "MSG_WARNING_USE_FIXTURE_OTHER_PLAYER";
				ex2 = null;
				enumerator.Dispose();
				goto IL_02bd;
			}
			text = "MSG_WARNING_USE_FIXTURE_OTHER_PLAYER";
			ex2 = null;
			goto IL_02bd;
		}

		public void SyncOtherPlayerFixtureTimelineOccured()
		{
			_initializedOtherPlayerFixtureTimelineOccured = true;
			global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
			foreach (PlayerAvatarPresenter item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList)
			{
				if (item.AudienceAvatarInfo.IsMine)
				{
					continue;
				}
				global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload playerFixtureTimelineOccuredPayload = room.GetPlayerFixtureTimelineOccuredPayload(item);
				if (playerFixtureTimelineOccuredPayload.fixtureUniqueId.IsNullOrEmpty() || playerFixtureTimelineOccuredPayload.userId.IsNullOrEmpty() || item.CurrentState != PlayerActionState.UseTimelineFixture)
				{
					continue;
				}
				try
				{
					if (!playerFixtureTimelineOccuredPayload.isEnd)
					{
						FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(MysekaiUniqueID.Build(playerFixtureTimelineOccuredPayload.fixtureUniqueId));
						if (fixture != null && !fixture.IsUsingActionSlotFromLocateIndex(playerFixtureTimelineOccuredPayload.locateData.index))
						{
							OnReceivePlayerFixtureTimelineOccured(playerFixtureTimelineOccuredPayload);
						}
					}
					else
					{
						item.PlayerAvatarView.SetParent(transform);
					}
				}
				catch (global::System.Exception)
				{
					throw;
				}
			}
		}

		public void SyncMysekaiPhotoModeTripod()
		{
			_initializedMysekaiPhotoModeTripod = true;
			global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
			foreach (PlayerAvatarPresenter item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList)
			{
				OnReceiveMysekaiPhotoModeTripodSyncData(room.GetPhotoModeTripodSyncData(item));
			}
		}

		public void OnReceiveMysekaiPhotoModeTripodSyncData(global::Sekai.Mysekai.Multi.MysekaiPhotoModeTripodSyncData syncData)
		{
			if (!_initializedMysekaiPhotoModeTripod)
			{
				return;
			}
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(syncData.userId);
			if (playerAvatarPresenter != null && !playerAvatarPresenter.AudienceAvatarInfo.IsMine)
			{
				if (!syncData.isActive)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.TripodManager>.Instance.RemoveTripod(syncData.userId);
					return;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.TripodManager>.Instance.AddTripod(syncData.userId, new global::UnityEngine.Vector3
				{
					x = syncData.position.x,
					y = syncData.position.y,
					z = syncData.position.z
				}, new global::UnityEngine.Vector3
				{
					x = syncData.rotation.x,
					y = syncData.rotation.y,
					z = syncData.rotation.z
				});
			}
		}

		public void OnJoinNotice(bool isOwner, string nickName)
		{
			MysekaiUtility.DefaultNotice(string.Format(global::Sekai.WordingManager.Get((!isOwner) ? "MSG_PLAYER_VISIT_NOTICE" : "MSG_OWNER_JOIN_NOTICE"), nickName), "mysekai/icon/visit_icon", (!isOwner) ? "icon_playervisit_wh" : "icon_ownercomeback_wh", global::uPalette.Generated.ColorEntry.base_dbl, "se_ui_notice_player");
		}

		public void OnLeaveOwnerNotice(string nickName)
		{
			MysekaiUtility.DefaultNotice(string.Format(global::Sekai.WordingManager.Get("MSG_OWNER_LEAVE_NOTICE"), nickName, global::Sekai.ClientConfig.Mysekai.GuestLeaveTimer), "mysekai/icon/visit_icon", "icon_ownerout_wh", global::uPalette.Generated.ColorEntry.base_pk, "se_ui_notice_player");
		}

		public void OnVisibleAvatarChange(string userId, bool isVisible)
		{
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(userId);
			if (playerAvatarPresenter != null)
			{
				PlayerAvatarView playerAvatarView = playerAvatarPresenter.PlayerAvatarView;
				if (isVisible)
				{
					playerAvatarView.SetVisible(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.Edit);
					return;
				}
				playerAvatarView.SetVisible(isVisible: false);
				HidePlayerInfo(userId);
			}
		}
	}
}
