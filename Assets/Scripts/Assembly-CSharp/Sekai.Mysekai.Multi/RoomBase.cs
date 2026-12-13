using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai.Multi
{
	public class RoomBase : global::CP.Realtime.Room
	{
		protected global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.PlayerInfoData> cachedPlayerInfo;

		protected global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.AvatarInfoData> cachedAvatarInfo;

		public global::System.Action<global::Sekai.Mysekai.Multi.NPCStateChangedPayload> OnReceiveNPCStateChanges;

		public global::System.Action<global::Sekai.Mysekai.Multi.NPCTalkDataChangedPayload> OnReceiveNPCTalkDataChanges;

		public global::System.Action<global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload, bool> OnReceiveNPCFixtureTimelineOcuured;

		public global::System.Action<global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload> OnReceiveNPCFixtureTimelineEndOcuured;

		public global::System.Action<global::Sekai.Mysekai.Multi.MysekaiNPCAvatarAITalkPayloadDictionary> OnReceiveNPCAITalkData;

		public global::System.Action<global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload, bool> OnReceivePlayerFixtureTimelineOcuured;

		public global::System.Action<global::Sekai.Mysekai.Multi.PlayerFixtureGimmickOccuredPayload> OnReceivePlayerFixtureGimmickOcuured;

		public global::System.Action<global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload> OnReceivePlayerFixtureTimelineEndOcuured;

		public global::System.Action<global::Sekai.Mysekai.Multi.MysekaiPhotoModeTripodSyncData> OnReceivePhotoModeTripodSyncData;

		public global::System.Action<global::Sekai.Mysekai.Multi.NpcSpawnFlagsPayload> OnReceiveNpcSpawnFlagsPayload;

		public global::System.Action<global::Sekai.Mysekai.Multi.NpcTalkRequestPayload> OnNPCTalkRequest;

		public global::System.Action<global::Sekai.Mysekai.Multi.NpcTalkResponsePayload> OnNPCTalkResponse;

		public global::System.Action<global::Sekai.Mysekai.Multi.NPCFixtureTimelineCancelPayload> OnNPCFixtureTimelineCancelOccured;

		public global::System.Action<global::Sekai.Mysekai.Multi.NpcTalkRequestPayload> OnNPCTalkEndRequest;

		public global::System.Action<int> OnUpdatedMysekaiSiteLayout;

		public global::System.Action<global::Sekai.Mysekai.Multi.UseRoomDoorPayload> OnUseRoomDoor;

		public global::System.Action<string, string, string, long> OnReceiveChat;

		public global::System.Action<string, int> OnReceiveStamp;

		public global::System.Action<string, bool> OnVisibleAvatarChange;

		protected global::System.Threading.CancellationToken ctx;

		private global::System.Threading.CancellationTokenSource _joinAfterCancellationToken;

		public string CachedRoomName { get; protected set; }

		public string MysekaiOwnerId { get; protected set; }

		public MultiplayConst.MatchingStep CurrentStep { get; protected set; }

		public global::System.Action OnRejoin { get; set; }

		public global::System.Action OnRejoinFailed { get; set; }

		public global::System.Action OnError { get; set; }

		public global::System.Action<global::CP.Realtime.NetworkObject, global::UnityEngine.GameObject> OnAvatarInstantiated { get; set; }

		public global::System.Action<global::CP.Realtime.NetworkObject> OnPlayerDestroyed { get; set; }

		public global::System.Action<string, global::Sekai.Mysekai.PlayerActionState> OnPlayerChangeActionState { get; set; }

		public global::System.Action<string, global::Sekai.Mysekai.PlayerActionState> OnPlayerChangeActionSubState { get; set; }

		public global::System.Action<string, global::Sekai.Mysekai.Multi.AvatarInfoData> OnPlayerChangeAvatar { get; set; }

		public global::System.Action<string, global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType> OnChangePlayerStatusIconType { get; set; }

		public global::System.Action<string, global::Sekai.MysekaiSiteType> OnPlayerChangePlace { get; set; }

		public global::System.Action<global::CP.Realtime.Player> OnPlayerRestored { get; set; }

		public global::System.Action<string, global::Sekai.MasterAvatarMotion> OnUpdateAvatarMotion { get; set; }

		public global::System.Action<global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSettingList> OnBGMChange { get; set; }

		public override void Initialize()
		{
			base.Initialize();
			cachedPlayerInfo = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.PlayerInfoData>();
			cachedAvatarInfo = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.AvatarInfoData>();
			ClearCallbacks();
			CachedRoomName = string.Empty;
			CurrentStep = MultiplayConst.MatchingStep.SearchRoom;
			roomPropertyKeyMap = new global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta>();
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary = roomPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta = default;
			dictionary.Add("mysekaiMusicPlayList", new global::CP.Realtime.SyncProperty.Meta(1, 7));
			roomProperty = new global::CP.Realtime.RoomProperty();
			roomProperty.ImportKeyMap(roomPropertyKeyMap);
			playerPropertyKeyMap = new global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta>();
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary2 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta2 = default;
			dictionary2.Add("nickname", new global::CP.Realtime.SyncProperty.Meta(1, 4));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary3 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta3 = default;
			dictionary3.Add("A_STATE", new global::CP.Realtime.SyncProperty.Meta(2, 2));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary4 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta4 = default;
			dictionary4.Add("PLAYER_STATUS_ICON_TYPE", new global::CP.Realtime.SyncProperty.Meta(3, 2));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary5 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta5 = default;
			dictionary5.Add("PLACE", new global::CP.Realtime.SyncProperty.Meta(4, 2));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary6 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta6 = default;
			dictionary6.Add("BASIC_INFO", new global::CP.Realtime.SyncProperty.Meta(5, 7));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary7 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta7 = default;
			dictionary7.Add("A_CID", new global::CP.Realtime.SyncProperty.Meta(6, 2));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary8 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta8 = default;
			dictionary8.Add("A_SCID", new global::CP.Realtime.SyncProperty.Meta(7, 2));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary9 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta9 = default;
			dictionary9.Add("A_AID", new global::CP.Realtime.SyncProperty.Meta(8, 2));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary10 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta10 = default;
			dictionary10.Add("A_CDID", new global::CP.Realtime.SyncProperty.Meta(9, 2));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary11 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta11 = default;
			dictionary11.Add("OCCURED_FIXTURE_TIMELINE_DATA", new global::CP.Realtime.SyncProperty.Meta(10, 7));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary12 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta12 = default;
			dictionary12.Add("A_MID", new global::CP.Realtime.SyncProperty.Meta(11, 2));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary13 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta13 = default;
			dictionary13.Add("PLAYER_PHOTO_MODE_TRIPOD_DATA", new global::CP.Realtime.SyncProperty.Meta(12, 7));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary14 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta14 = default;
			dictionary14.Add("NPC_OCCURED_FIXTURE_TIMELINE_DATA", new global::CP.Realtime.SyncProperty.Meta(13, 7));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary15 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta15 = default;
			dictionary15.Add("NPC_AVATAR_AI_TALK_DATA", new global::CP.Realtime.SyncProperty.Meta(14, 7));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary16 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta16 = default;
			dictionary16.Add("NPC_AVATAR_TALK_ID_LIST", new global::CP.Realtime.SyncProperty.Meta(15, 7));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary17 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta17 = default;
			dictionary17.Add("NPC_AVATAR_SPAWN_FLAGS", new global::CP.Realtime.SyncProperty.Meta(16, 7));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary18 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta18 = default;
			dictionary18.Add("AVATAR_VISIBLE", new global::CP.Realtime.SyncProperty.Meta(17, 6));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary19 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta19 = default;
			dictionary19.Add("A_SUB_STATE", new global::CP.Realtime.SyncProperty.Meta(18, 2));
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary20 = playerPropertyKeyMap;
			global::CP.Realtime.SyncProperty.Meta meta20 = default;
			dictionary20.Add("NPC_PLACE", new global::CP.Realtime.SyncProperty.Meta(19, 7));
		}

		public void AttachCancellationToken(global::System.Threading.CancellationToken cancellationToken)
		{
			ctx = cancellationToken;
		}

		public void SetRoomId(string roomId)
		{
			_roomID = roomId;
			RoomId = roomId;
		}

		public AvatarInfoData GetAvatarInfo(global::CP.Realtime.Player player)
		{
			AvatarInfoData avatarInfoData;
			if (player != null)
			{
				if (cachedAvatarInfo.ContainsKey(player.UserId))
				{
					return cachedAvatarInfo[player.UserId];
				}
				avatarInfoData = new AvatarInfoData();
				avatarInfoData.CostumeId = player.Property.Get("A_CID", 0);
				avatarInfoData.SkinColorId = player.Property.Get("A_SCID", 0);
				avatarInfoData.AccessoryId = player.Property.Get("A_AID", 0);
				avatarInfoData.CoordinateId = player.Property.Get("A_CDID", 0);
				cachedAvatarInfo.Add(player.UserId, avatarInfoData);
			}
			else
			{
				avatarInfoData = new AvatarInfoData();
			}
			return avatarInfoData;
		}

		protected override void OnPlayerPropertyChanged(global::CP.Realtime.Player target, global::System.Collections.Generic.HashSet<string> changeProps)
		{
			base.OnPlayerPropertyChanged(target, changeProps);
			if (changeProps.Contains("A_MID"))
			{
				int avatarMotionId = target.Property.Get("A_MID", 0);
				global::Sekai.MasterAvatarMotion masterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(avatarMotionId);
				OnUpdateAvatarMotion?.Invoke(target.UserId, masterAvatarMotion);
			}
			if (changeProps.Contains("A_CID"))
			{
				if (cachedAvatarInfo.ContainsKey(target.UserId))
				{
					bool flag = cachedAvatarInfo.Remove(target.UserId);
				}
				AvatarInfoData avatarInfo = GetAvatarInfo(target);
				OnPlayerChangeAvatar?.Invoke(target.UserId, avatarInfo);
			}
		}

		protected override void OnRoomPropertyChanged(global::System.Collections.Generic.HashSet<string> changeProps)
		{
			base.OnRoomPropertyChanged(changeProps);
			if (changeProps.Contains("mysekaiMusicPlayList") && MysekaiOwnerId != myUserId)
			{
				MysekaiMusicPlayFixtureSettingList obj = roomProperty.Get<MysekaiMusicPlayFixtureSettingList>("mysekaiMusicPlayList");
				OnBGMChange?.Invoke(obj);
			}
		}

		protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
		{
			base.OnPush(ver, cmd, payload, reliable: false);
			if (cmd != 8100 && cmd != 8001)
			{
				return;
			}
			try
			{
				int num = ExtractReceivedBuffers(payload);
				if (num < 1)
				{
					return;
				}
				int num2 = 0;
				while (true)
				{
					OnCustomMemberJoinInternal(_receiveBufferList[num2].Buffer);
					if (num == num2 + 1)
					{
						break;
					}
					num2++;
				}
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError($"{ex}_{ex.Message}, payload: {payload}");
			}
		}

		public void InstantiateNetworkObject(string prefabName, byte[] data, string[] scenes, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotate, global::UnityEngine.Vector3 scale, string userId, MultiplayConst.ObjectType objectType)
		{
			if (!_myUserIds.Contains(userId))
			{
				_myUserIds.Add(userId);
			}
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			int num = scenes.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					list.Add(scenes[(nint)num2]);
					int num4 = scenes.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			global::CP.Realtime.Vec3D vec3D = default;
			vec3D = new global::CP.Realtime.Vec3D(position.x, position.y, position.z);
			global::CP.Realtime.Vec4D vec4D = default;
			vec4D = new global::CP.Realtime.Vec4D(rotate.x, rotate.y, rotate.z, rotate.w);
			global::CP.Realtime.Vec3D vec3D2 = default;
			vec3D2 = new global::CP.Realtime.Vec3D(scale.x, scale.y, scale.z);
			byte[] payload = global::CP.BinarySerializer.Serialize(new global::CP.Realtime.NetworkObject
			{
				objectType = (uint)objectType,
				prefab = prefabName,
				objectData = data,
				scenes = list,
				ownerUserId = userId,
				position = vec3D,
				rotate = vec4D,
				scale = vec3D2
			});
			Protocol.RSend(CmdVersion, 8010u, payload);
		}

		protected override global::UnityEngine.GameObject CreateNetworkObjectPrefab(global::CP.Realtime.NetworkObject nobj)
		{
			if (nobj.objectType == 1)
			{
				NPCMeta nPCMeta = global::CP.BinarySerializer.Deserialize<NPCMeta>(nobj.objectData);
				global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(global::Sekai.Utility.AvatarUtility.GetNPCAvatarPath(nPCMeta.characterUnitId, nPCMeta.categoryId), nobj.prefab + ".prefab");
				gameObject.SetActive(value: false);
				return gameObject;
			}
			return global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(nobj.prefab);
		}

		protected override void OnCustomMemberJoinInternal(byte[] msg)
		{
			try
			{
				JoinMysekaiRoomResponse joinMysekaiRoomResponse = global::CP.BinarySerializer.Deserialize<JoinMysekaiRoomResponse>(msg);
				string userId = MyPlayer.UserId;
				if (joinMysekaiRoomResponse.userId == userId)
				{
					return;
				}
				if (unknownUserLeaveTime.ContainsKey(joinMysekaiRoomResponse.userId))
				{
					float num = unknownUserLeaveTime[joinMysekaiRoomResponse.userId];
					float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
					float realtimeSinceStartup2 = global::UnityEngine.Time.realtimeSinceStartup;
					if (realtimeSinceStartup - num <= 0.25f && realtimeSinceStartup2 > num)
					{
						return;
					}
					bool flag = unknownUserLeaveTime.Remove(joinMysekaiRoomResponse.userId);
				}
				global::CP.Realtime.Player pushedPlayer = GetPushedPlayer(joinMysekaiRoomResponse.userId);
				pushedPlayer.ImportSyncData(joinMysekaiRoomResponse.userId, joinMysekaiRoomResponse.playerProperty);
				ExecuteOnEnterPlayerHandler(pushedPlayer.UserId);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected override void RequestPlayerInfo(string userId)
		{
			byte[] payload = global::CP.BinarySerializer.Serialize(new global::CP.Realtime.UserIdPayload
			{
				userId = userId
			});
			Protocol.RSend(CmdVersion, 8040u, payload);
		}

		protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
		{
			base.OnResponse(ver, cmd, status, payload, reliable: false);
			uint num;
			if (cmd >> 1 <= 4000)
			{
				if (cmd == 8000)
				{
					global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _joinAfterCancellationToken);
					if (status != 1)
					{
						goto IL_01c1;
					}
					JoinAfterAsync(_joinAfterCancellationToken.Token, payload).Forget();
					return;
				}
				num = 8001u;
			}
			else
			{
				if (cmd == 8040)
				{
					ParsePlayerInfo(payload, status);
					return;
				}
				num = 8100u;
			}
			if (cmd != num)
			{
				return;
			}
			if (status == 1)
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _joinAfterCancellationToken);
				if (CurrentJoinStatus != global::CP.Realtime.Room.JoinStatus.PostJoining)
				{
					JoinMysekaiRoomResponse joinMysekaiRoomResponse = global::CP.BinarySerializer.Deserialize<JoinMysekaiRoomResponse>(payload);
					SetupBasicData(joinMysekaiRoomResponse.roomCreateTime, joinMysekaiRoomResponse.roomId);
					IsCreatedRoom = false;
					CurrentJoinStatus = global::CP.Realtime.Room.JoinStatus.PostJoining;
					ResponseJoinPostProcess(cmd, 1u, payload);
				}
				return;
			}
			IL_01c1:
			InvokeJoinError(status);
		}

		public override void RequestSync(global::CP.Realtime.Room.RoomSyncType syncType)
		{
			switch (syncType)
			{
			case global::CP.Realtime.Room.RoomSyncType.All:
				Protocol.RSend(CmdVersion, 1012u, emptyPayload);
				break;
			case global::CP.Realtime.Room.RoomSyncType.Simple:
				Protocol.RSend(CmdVersion, 8050u, emptyPayload);
				break;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask JoinAfterAsync(global::System.Threading.CancellationToken token, byte[] payload)
		{
			if (!(await global::Cysharp.Threading.Tasks.UniTask.Delay(2000, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow()) && !ctx.IsCancellationRequested && CurrentJoinStatus == global::CP.Realtime.Room.JoinStatus.PreJoining)
			{
				Protocol.RSend(CmdVersion, 8100u, payload);
			}
		}

		public override void Join(string roomId, global::CP.Realtime.Room.RoomSyncType roomSyncType = global::CP.Realtime.Room.RoomSyncType.All)
		{
			global::CP.Realtime.DynamicPropertyPayload playerProperty = MyPlayer.Property.PackToObject();
			JoinMysekai(global::CP.BinarySerializer.Serialize(new JoinOrCreateMysekaiRoomRequest
			{
				roomId = roomId,
				playerProperty = playerProperty
			}), roomSyncType);
		}

		public void JoinMysekai(byte[] message, global::CP.Realtime.Room.RoomSyncType syncType)
		{
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player> dictionary = players;
			_createdTime = 1u;
			dictionary.Clear();
			players.Add(myUserId, MyPlayer);
			global::CP.Realtime.IProtocol protocol = Protocol;
			base.syncType = syncType;
			joinPattern = global::CP.Realtime.Room.JoinPattern.DirectJoin;
			protocol.RSend(CmdVersion, 8000u, message);
			EnableNetworkObjectInstantiated = false;
			SetupStatusPreJoining();
		}

		protected void DestroySpawnedNetworkObject(string userId, bool destroyUser, bool destroyNpc)
		{
			global::System.Collections.Generic.List<global::CP.Realtime.NetworkObject> list = new global::System.Collections.Generic.List<global::CP.Realtime.NetworkObject>();
			foreach (global::CP.Realtime.Room.SpawnNetworkObect value in spawnNetworkObjects.Values)
			{
				if (!(value.view.OwnerUserId == userId) || (!destroyUser && value.view.NetworkObject.objectType == 0))
				{
					continue;
				}
				global::CP.Realtime.NetworkView view = value.view;
				if (destroyNpc || view.NetworkObject.objectType != 1)
				{
					list.Add(view.NetworkObject);
					global::CP.Realtime.NetworkView view2 = value.view;
					switch (view2.NetworkObject.objectType)
					{
					case 1u:
					{
						NPCMeta nPCMeta = global::CP.BinarySerializer.Deserialize<NPCMeta>(view2.NetworkObject.objectData);
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPC(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(nPCMeta.characterUnitId));
						break;
					}
					case 0u:
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeAvatar(value.view.NetworkObject.ownerUserId);
						break;
					}
				}
			}
			foreach (global::CP.Realtime.NetworkObject item in list)
			{
				if (spawnNetworkObjects.ContainsKey(item.viewId))
				{
					bool flag = spawnNetworkObjects.Remove(item.viewId);
					ExecuteOnNetworkObjectDestroyHandler(item);
					DestroyNetworkObject(item.viewId);
				}
			}
		}

		public override void UpdateNetworkObject(global::CP.Realtime.NetworkObject nobj)
		{
			byte[] payload = global::CP.BinarySerializer.Serialize(nobj);
			Protocol.RSend(CmdVersion, 8020u, payload);
		}

		protected override void ParsePlayerInfo(byte[] payload, uint status)
		{
			if (status == 1)
			{
				try
				{
					MysekaiRoomSyncPlayerMaximal mysekaiRoomSyncPlayerMaximal = global::CP.BinarySerializer.Deserialize<MysekaiRoomSyncPlayerMaximal>(payload);
					global::CP.Realtime.Player pushedPlayer = GetPushedPlayer(mysekaiRoomSyncPlayerMaximal.userId);
					if (mysekaiRoomSyncPlayerMaximal.isOwner)
					{
						UpdateMasterClient(mysekaiRoomSyncPlayerMaximal.userId);
					}
					pushedPlayer.ImportSyncData(mysekaiRoomSyncPlayerMaximal.userId, mysekaiRoomSyncPlayerMaximal.playerProperty);
					if (mysekaiRoomSyncPlayerMaximal.networkObjects != null)
					{
						int num = mysekaiRoomSyncPlayerMaximal.networkObjects.Length;
						if (num >= 1)
						{
							long num2 = 0L;
							uint num3 = (uint)num;
							int num4 = 0;
							while (true)
							{
								if ((uint)num2 >= num3)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								bool flag = CreateNetworkObject(ref mysekaiRoomSyncPlayerMaximal.networkObjects[num4]);
								int num5 = mysekaiRoomSyncPlayerMaximal.networkObjects.Length;
								if (num2 + 1L >= num5)
								{
									break;
								}
								num2++;
								num3 = (uint)num5;
								num4++;
							}
						}
						global::CP.Realtime.Room.SyncProgressData syncProgressData = syncProgress;
						if (syncProgressData.status == global::CP.Realtime.Room.SyncStatus.RequestUser)
						{
							syncProgressData.ServerNetworkObjects.AddRange(mysekaiRoomSyncPlayerMaximal.networkObjects);
						}
					}
					global::CP.Realtime.Room.SyncProgressData syncProgressData2 = syncProgress;
					if (syncProgressData2.status == global::CP.Realtime.Room.SyncStatus.RequestUser && syncProgressData2.Reason == global::CP.Realtime.Room.SyncReason.Restore)
					{
						ExecuteOnRestorePlayerHandler(pushedPlayer.UserId);
					}
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			global::CP.Realtime.Room.SyncProgressData syncProgressData3 = syncProgress;
			if (syncProgressData3.status == global::CP.Realtime.Room.SyncStatus.RequestUser)
			{
				syncProgressData3.ResponseCount++;
			}
		}

		protected override void ResponseJoinPostProcess(uint cmd, uint status, byte[] payload)
		{
			if (status == 1)
			{
				bool flag = isRejoin;
				CurrentJoinStatus = global::CP.Realtime.Room.JoinStatus.Joined;
				bool isJoin;
				if (cmd != 8100 && cmd != 8001)
				{
					isJoin = false;
				}
				else
				{
					JoinMysekaiRoomResponse joinMysekaiRoomResponse = global::CP.BinarySerializer.Deserialize<JoinMysekaiRoomResponse>(payload);
					SetupBasicData(joinMysekaiRoomResponse.roomCreateTime, joinMysekaiRoomResponse.roomId);
					string[] array;
					if (joinMysekaiRoomResponse.players != null)
					{
						array = global::System.Linq.Enumerable.Select(joinMysekaiRoomResponse.players, (global::CP.Realtime.RoomSyncPlayer x) => x.userId).ToArray();
						if (array == null)
						{
							array = global::System.Array.Empty<string>();
						}
					}
					else
					{
						array = global::System.Array.Empty<string>();
					}
					MysekaiOwnerId = joinMysekaiRoomResponse.mysekaiOwnerUserID;
					global::CP.Realtime.RoomSyncDataMinimal data = new global::CP.Realtime.RoomSyncDataMinimal
					{
						isJoin = (cmd == 8001),
						roomCreateTime = joinMysekaiRoomResponse.roomCreateTime,
						roomId = joinMysekaiRoomResponse.roomId,
						ownerId = joinMysekaiRoomResponse.ownerId,
						roomProperty = joinMysekaiRoomResponse.roomProperty,
						mySyncPlayer = 
						{
							userId = joinMysekaiRoomResponse.userId,
							playerProperty = joinMysekaiRoomResponse.playerProperty
						},
						userIds = array
					};
					SetupRoomSyncData(ref data, flag ? global::CP.Realtime.Room.SyncReason.Restore : global::CP.Realtime.Room.SyncReason.Join, needsValidateUserIndex: false);
					RoomId = joinMysekaiRoomResponse.roomId;
					isJoin = data.isJoin;
				}
				CallJoinPatternProcessInternal(isJoin);
			}
			else
			{
				InvokeJoinError(status);
			}
		}

		protected override void OnNetworkObjectInstantiated(global::CP.Realtime.NetworkObject nobj, global::UnityEngine.GameObject go)
		{
			OnAvatarInstantiated?.Invoke(nobj, go);
		}

		protected override void OnNetworkObjectDestroy(global::CP.Realtime.NetworkObject nobj)
		{
			OnPlayerDestroyed?.Invoke(nobj);
		}

		public override void TakeOver(global::CP.Realtime.Room source, global::UnityEngine.MonoBehaviour executor)
		{
			RoomBase roomBase = source as RoomBase;
			MysekaiOwnerId = roomBase.MysekaiOwnerId;
			base.TakeOver(roomBase, executor);
		}

		protected override void OnRejoinRoomFailed()
		{
			base.OnRejoinRoomFailed();
			OnRejoinFailed?.Invoke();
		}

		public void ClearCallbacks()
		{
			OnPlayerChangeActionState = null;
			OnPlayerChangeActionSubState = null;
			OnPlayerChangeAvatar = null;
			OnAvatarInstantiated = null;
			OnPlayerDestroyed = null;
			OnPlayerRestored = null;
			OnReceiveNPCStateChanges = null;
			OnReceiveNPCTalkDataChanges = null;
			OnReceiveNPCFixtureTimelineOcuured = null;
			OnReceivePlayerFixtureTimelineOcuured = null;
			OnReceivePlayerFixtureGimmickOcuured = null;
			OnReceivePhotoModeTripodSyncData = null;
			OnReceiveNPCAITalkData = null;
			OnReceiveNPCFixtureTimelineEndOcuured = null;
			OnReceivePlayerFixtureTimelineEndOcuured = null;
			OnUpdateAvatarMotion = null;
			OnChangePlayerStatusIconType = null;
			OnPlayerChangePlace = null;
			OnReceiveChat = null;
			OnReceiveStamp = null;
			OnBGMChange = null;
			OnRejoin = null;
			OnRejoinFailed = null;
			OnError = null;
			OnReceiveNpcSpawnFlagsPayload = null;
			OnNPCTalkRequest = null;
			OnNPCTalkResponse = null;
			OnNPCTalkEndRequest = null;
			OnUpdatedMysekaiSiteLayout = null;
			OnUseRoomDoor = null;
			OnNPCFixtureTimelineCancelOccured = null;
		}
	}
}
