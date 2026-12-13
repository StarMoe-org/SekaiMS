using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using CP;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai.Multi
{
	public class OfflineMysekaiRoom : RoomBase, IMysekaiRoom
	{
		private bool _isSyncPlayer = true;

		private PeerMessageData _peerMessagePayload;

		private NPCStateChangedPayload _npcStateChangedPayload;

		private int _viewId;

		public bool IsSyncPlayer => _isSyncPlayer;

		public override void Initialize()
		{
			myUserId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId.ToString();
			base.Initialize();
			SetupPlayerProperties();
			RemoveListeners();
			SetupListeners();
		}

		public void SetupMysekaiOwnerId(string mysekaiOwnerId)
		{
			MysekaiOwnerId = mysekaiOwnerId;
		}

		private void SetupPlayerProperties()
		{
			RoomUserBasicInfo roomUserBasicInfo = new RoomUserBasicInfo();
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.ExistsInstance || global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information == null)
			{
				return;
			}
			try
			{
				int deckId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck;
				global::Sekai.UserDeck userDeck = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks.Where((global::Sekai.UserDeck x) => x.deckId == deckId).FirstOrDefault();
				global::Sekai.UserCard card = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(userDeck.leader);
				global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(card.cardId);
				global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
				int totalPowerIncludeBuff = new global::Sekai.LiveDeckData(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck).TotalPowerIncludeBuff;
				global::System.Collections.Generic.Dictionary<global::Sekai.HonorSlot, global::Sekai.UserProfileHonor> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.HonorSlot, global::Sekai.UserProfileHonor>(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors.Count);
				for (int num = 0; num < global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors.Count; num++)
				{
					global::Sekai.UserProfileHonor userProfileHonor = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors[num];
					dictionary.Add((global::Sekai.HonorSlot)userProfileHonor.seq, userProfileHonor);
				}
				roomUserBasicInfo.CardId = userDeck.leader;
				roomUserBasicInfo.CardLevel = card.level;
				roomUserBasicInfo.CardMasterRank = card.masterRank;
				roomUserBasicInfo.TotalPowerIncludeBuff = totalPowerIncludeBuff;
				roomUserBasicInfo.IsTraining = card.specialTrainingStatus == "done";
				roomUserBasicInfo.DefaultImage = card.defaultImage;
				if (dictionary.TryGetValue(global::Sekai.HonorSlot.main, out var value))
				{
					roomUserBasicInfo.MainHonor = new RoomUserHonorInfo(userHonorMission: global::Sekai.HonorUtility.TryFindUserHonorMission(userHonorMissions: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray(), userProfileHonor: value), profileHonor: value);
				}
				else
				{
					roomUserBasicInfo.MainHonor = new RoomUserHonorInfo(0, 0, 0);
				}
				global::Sekai.HonorSlot[] array = new global::Sekai.HonorSlot[2];
				int num2 = array.Length;
				array[0] = global::Sekai.HonorSlot.sub1;
				array[1] = global::Sekai.HonorSlot.sub2;
				roomUserBasicInfo.SubHonors = new RoomUserHonorInfo[num2];
				if (array.Length >= 1)
				{
					long num3 = 8L;
					long num4 = 0L;
					while (true)
					{
						if (dictionary.TryGetValue(array[(nint)(num3 + -8L)], out var value2))
						{
							global::Sekai.UserHonorMission userHonorMission = global::Sekai.HonorUtility.TryFindUserHonorMission(userHonorMissions: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray(), userProfileHonor: value2);
							RoomUserHonorInfo[] subHonors = roomUserBasicInfo.SubHonors;
							RoomUserHonorInfo roomUserHonorInfo = new RoomUserHonorInfo(value2, userHonorMission);
							if (subHonors == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (roomUserHonorInfo != null)
							{
								object obj = roomUserHonorInfo;
								if (((!subHonors.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							if ((uint)(num3 + -8L) >= (uint)subHonors.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							subHonors[(nint)num4] = roomUserHonorInfo;
						}
						else
						{
							RoomUserHonorInfo[] subHonors2 = roomUserBasicInfo.SubHonors;
							RoomUserHonorInfo roomUserHonorInfo2 = new RoomUserHonorInfo(0, 0, 0);
							object obj2 = roomUserHonorInfo2;
							if (((!subHonors2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							if ((uint)(num3 + -8L) >= (uint)subHonors2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							subHonors2[(nint)num4] = roomUserHonorInfo2;
						}
						if (num3 + -7L >= array.Length)
						{
							break;
						}
						num3++;
						num4++;
					}
				}
				MyPlayer.Property.AddSendData("BASIC_INFO", roomUserBasicInfo);
				MyPlayer.Property.AddSendData("nickname", global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.name);
				global::Sekai.UserAvatar avatar = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatar;
				MyPlayer.Property.AddSendData("A_CID", ((int?)avatar.avatarCostumeId).HasValue ? avatar.avatarCostumeId.Value : 0);
				MyPlayer.Property.AddSendData("A_SCID", ((int?)avatar.avatarSkinColorId).HasValue ? avatar.avatarSkinColorId.Value : 0);
				MyPlayer.Property.AddSendData("A_AID", ((int?)avatar.avatarAccessoryId).HasValue ? avatar.avatarAccessoryId.Value : 0);
				MyPlayer.Property.AddSendData("A_CDID", ((int?)avatar.avatarCoordinateId).HasValue ? avatar.avatarCoordinateId.Value : 0);
				MyPlayer.Property.AddSendData("PLAYER_STATUS_ICON_TYPE", 0);
				MyPlayer.Property.AddSendData("PLACE", 0);
				MyPlayer.Property.AddSendData("A_STATE", 35);
				MyPlayer.Property.AddSendData("A_SUB_STATE", 35);
				MyPlayer.UnpackProperty(MyPlayer.Property.PackToObject());
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void SendPlayerActionState(global::Sekai.Mysekai.PlayerActionState state)
		{
		}

		public void SendPlayerActionSubState(global::Sekai.Mysekai.PlayerActionState state)
		{
		}

		public void SendPlayerAvatarUpdated()
		{
			AvatarInfoData arg = new AvatarInfoData(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatar);
			OnPlayerChangeAvatar?.Invoke(MyPlayer.UserId, arg);
		}

		public void SendPlayerActionState(int id)
		{
			global::Sekai.MasterAvatarMotion masterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(id);
			OnUpdateAvatarMotion?.Invoke(MyPlayer.UserId, masterAvatarMotion);
		}

		public void SendPlayerStatusIconType(PlayerPropertyConst.PlayerStatusIconType playerStatusIconType)
		{
			OnChangePlayerStatusIconType?.Invoke(MyPlayer.UserId, playerStatusIconType);
		}

		public void SendPlayerPlace(global::Sekai.MysekaiSiteType place)
		{
			OnPlayerChangePlace?.Invoke(MyPlayer.UserId, place);
		}

		public void SendStamp(int stampId)
		{
		}

		public void SendChat(string message)
		{
			OnReceiveChat?.Invoke(MyPlayer.UserId, MyPlayer.NickName, message, global::Sekai.TimeUtility.GetCurrentTimestamp());
		}

		public void SendUpdateMysekaiSiteLayout(int mysekaiSiteId)
		{
		}

		public void SendToActionPeer(string userId, PeerMessageData.MessageType messageType, bool reliable = true)
		{
		}

		public void InstantiatePlayerNetworkObject()
		{
			global::System.Collections.Generic.List<string> myUserIds = _myUserIds;
			global::CP.Realtime.Player player = MyPlayer;
			if (myUserIds == null)
			{
				throw new global::System.NullReferenceException();
			}
			myUserIds.Add(player.UserId);
			int viewId = _viewId;
			_viewId = viewId + 1;
			string userId = MyPlayer.UserId;
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			byte[] objectData = new byte[0];
			string[] pLAYER_PREFAB_SCENES = global::Sekai.Mysekai.MysekaiConstants.PLAYER_PREFAB_SCENES;
			int num = pLAYER_PREFAB_SCENES.Length;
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
					list.Add(pLAYER_PREFAB_SCENES[(nint)num2]);
					int num4 = pLAYER_PREFAB_SCENES.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			global::CP.Realtime.Vec3D vec3D = default;
			vec3D = new global::CP.Realtime.Vec3D(0f, 0f, 0f);
			global::UnityEngine.Quaternion identity = global::UnityEngine.Quaternion.identity;
			global::CP.Realtime.Vec4D vec4D = default;
			vec4D = new global::CP.Realtime.Vec4D(identity);
			global::UnityEngine.Vector3 one = global::UnityEngine.Vector3.one;
			global::CP.Realtime.Vec3D vec3D2 = default;
			vec3D2 = new global::CP.Realtime.Vec3D(one);
			players.Add(myUserId, MyPlayer);
			global::CP.Realtime.NetworkObject nobj = new global::CP.Realtime.NetworkObject
			{
				viewId = viewId,
				prefab = "Mysekai/Player/Prefab/MysekaiPlayerView",
				objectData = objectData,
				scenes = list,
				ownerUserId = userId,
				position = vec3D,
				rotate = vec4D,
				scale = vec3D2
			};
			bool flag = CreateNetworkObject(ref nobj);
		}

		public void InstantiateNPCNetworkObject(int characterUnitId, int categoryId, int visitCount)
		{
			InstantiateNPCNetworkObject(characterUnitId, categoryId, default, global::UnityEngine.Quaternion.identity, visitCount);
		}

		public void InstantiateNPCNetworkObject(int characterUnitId, int categoryId, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, int visitCount)
		{
			string nPCAvatarAssetBandleName = global::Sekai.AssetBundleNames.GetNPCAvatarAssetBandleName(characterUnitId, categoryId);
			byte[] objectData = global::CP.BinarySerializer.Serialize(new NPCMeta
			{
				characterUnitId = characterUnitId,
				categoryId = categoryId,
				visitCount = visitCount
			});
			int viewId = _viewId;
			_viewId = viewId + 1;
			string userId = MyPlayer.UserId;
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			string[] pLAYER_PREFAB_SCENES = global::Sekai.Mysekai.MysekaiConstants.PLAYER_PREFAB_SCENES;
			int num = pLAYER_PREFAB_SCENES.Length;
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
					list.Add(pLAYER_PREFAB_SCENES[(nint)num2]);
					int num4 = pLAYER_PREFAB_SCENES.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			global::CP.Realtime.Vec3D vec3D = default;
			vec3D = new global::CP.Realtime.Vec3D(position);
			global::CP.Realtime.Vec4D vec4D = default;
			vec4D = new global::CP.Realtime.Vec4D(rotation);
			global::UnityEngine.Vector3 one = global::UnityEngine.Vector3.one;
			global::CP.Realtime.Vec3D vec3D2 = default;
			vec3D2 = new global::CP.Realtime.Vec3D(one);
			global::CP.Realtime.NetworkObject nobj = new global::CP.Realtime.NetworkObject
			{
				viewId = viewId,
				objectType = 1u,
				prefab = nPCAvatarAssetBandleName,
				objectData = objectData,
				scenes = list,
				ownerUserId = userId,
				position = vec3D,
				rotate = vec4D,
				scale = vec3D2
			};
			bool flag = CreateNetworkObject(ref nobj);
		}

		public void SendNPCStateChangesMessage(string userId, int characterId, global::Sekai.Mysekai.NPCActionStateType stateType)
		{
		}

		public PlayerInfoData GetPlayerInfo(global::Sekai.Mysekai.PlayerAvatarPresenter player)
		{
			return new PlayerInfoData();
		}

		public PlayerFixtureTimelineOccuredPayload GetPlayerFixtureTimelineOccuredPayload(global::Sekai.Mysekai.PlayerAvatarPresenter player)
		{
			return default;
		}

		public bool HasLastUseTimelineFixtureData(string uid, int index)
		{
			return true;
		}

		public bool HasLastUseTimelineFixtureData(string uid)
		{
			return true;
		}

		public UseTimelineFixtureResponsePayload GetLastUseTimelineFixtureData(string uid, int slotId)
		{
			return default;
		}

		public NPCFixtureTimelineOccuredPayload GetNPCFixtureTimelineOccuredPayload(global::Sekai.Mysekai.NPCAvatarPresenter npc)
		{
			return default;
		}

		public NPCAvatarAITalkDataPayload GetNPCTalkDataChangedPayload(global::Sekai.Mysekai.NPCAvatarPresenter npc)
		{
			return new NPCAvatarAITalkDataPayload();
		}

		public void SendNPCFixtureTimelineOccuredMessage(string assetBundleName, string assetName, global::Sekai.Mysekai.MysekaiUniqueID fixtureUniqueId, int[] characterIds, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateData, NPCAvatarAITalkDataPayload npcAvatarAITalkDataPayload, bool isImmediatelyPlayTimeline)
		{
		}

		public void SendNPCFixtureTimelineLoopEndOccuredMessage(int characterId)
		{
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting GetMusicPlayFixtureSetting(int mysekaiSiteId)
		{
			if (global::Sekai.Mysekai.MysekaiMultiplayController.IsVisiting())
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.UserMysekaiMusicPlayFixtureSettings?.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting x) => x.mysekaiSiteId == mysekaiSiteId);
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMusicPlayFixtureSetting(mysekaiSiteId);
		}

		public MysekaiNPCAvatarAITalkPayloadDictionary GetMysekaiNPCAvatarAITalkPayloadDictionary()
		{
			return default;
		}

		public MysekaiPhotoModeTripodSyncData GetPhotoModeTripodSyncData(global::Sekai.Mysekai.PlayerAvatarPresenter player)
		{
			return default;
		}

		public void SendPlayerFixtureTimelineOccuredMessage(string userId, string assetBundleName, FixturePlayerActionLocateData fixturePlayerActionLocateData, global::Sekai.Mysekai.MysekaiUniqueID fixtureUniqueId)
		{
		}

		public void SendPlayerFixtureTimelineLoopEndOccuredMessage(string userId, string fixtureUniqueId)
		{
		}

		public void SendPlayerGimmickFixtureOccuredMessage(string userId, global::Sekai.Mysekai.MysekaiUniqueID fixtureUniqueId, string triggerName)
		{
		}

		public void SendPlayerPhotoModeTripodMessage(bool isActive, string userId, global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 rotation)
		{
		}

		public void SendNPCTalkDataMessage(string userId, int[] talkIds)
		{
		}

		public void SendChangeRoomBGM()
		{
		}

		public global::Cysharp.Threading.Tasks.UniTask<bool> RequestSyncRoom(global::CP.Realtime.Room.RoomSyncType syncType, global::System.Threading.CancellationToken ct)
		{
			return global::Cysharp.Threading.Tasks.UniTask.FromResult(value: true);
		}

		public void SendMysekaiRoomMigrate(string roomId)
		{
		}

		public void SendNPCAITalkData(int characterId, NPCAvatarAITalkDataPayload data)
		{
		}

		public void RemoveNPCAITalkData(int characterId)
		{
		}

		public void SendNPCTalkDataChangedPayload(int[] talkIds)
		{
		}

		public void SendNpcSpawnFlagsPayload(int[] characterIds, bool npcSpawnFlag, bool showsEffect = true)
		{
		}

		public void SendNpcSpawnFlagPayload(int characterId, bool npcSpawnFlag, bool showsEffect = true)
		{
		}

		public void SendLastUseTimelineFixtureRequest(string userId, string uid, int slotId)
		{
		}

		public bool HasNpcSpawned(int characterId)
		{
			return MysekaiMultiplayRoomController.IsOwner();
		}

		public void DestroySpawnedNetworkNPCObject()
		{
		}

		public void SendNPCTalkRequest(string userId, int characterId)
		{
		}

		public void SendNPCTalkEndRequest(string userId, int characterId)
		{
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterId);
			global::Sekai.Mysekai.NPCAvatarPresenter[] array = new global::Sekai.Mysekai.NPCAvatarPresenter[1];
			if (nPCAvatarPresenter != null)
			{
				array[0] = nPCAvatarPresenter;
				global::Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeIdleState(array);
			}
			else
			{
				array[0] = nPCAvatarPresenter;
				global::Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeIdleState(array);
			}
		}

		public void SendNPCTalkResponse(string userId, int characterId, bool talkableNpc)
		{
		}

		public void SendUseRoomDoor(int siteId, bool isOpen)
		{
		}

		public void SendAvatarVisible(bool isVisible)
		{
		}

		public bool HasVisiblePlayer(string playerId)
		{
			return true;
		}

		public void DestroySpawnedNetworkObjectByOtherUser()
		{
			foreach (global::Sekai.Mysekai.PlayerAvatarPresenter item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList)
			{
				if (!(item.UserId == myUserId))
				{
					DestroySpawnedNetworkObject(item.UserId, destroyUser: true, destroyNpc: true);
				}
			}
		}

		public void SendAllNPCWarpAndDestroy()
		{
		}

		public void SendAllNpcWarpImmediatelyAndDestroy(NpcLeavePayload npcLeavePayload)
		{
		}

		public void SendNpcPlace(int characterId, int place)
		{
		}

		public global::System.Collections.Generic.Dictionary<int, int> GetNpcPlace()
		{
			return null;
		}

		public void SendTimelineFixtureCancel(int characterUnitId)
		{
		}

		public void SendNpcEmoticon(int characterId, string emotionName, bool isHideEmoticon, bool isPlay = true)
		{
		}

		public void SendNpcPhotoShotCall(int characterId, global::UnityEngine.Vector3 cameraPosition, int seqNo)
		{
		}

		public void SetPlayerStateSyncEnabled(bool enabled)
		{
			_isSyncPlayer = enabled;
		}
	}
}
