using System.Collections.Generic;
using System.Threading;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai.Multi
{
	public interface IMysekaiRoom
	{
		bool IsSyncPlayer { get; }

		string MysekaiOwnerId { get; }

		string RoomId { get; }

		void SendPlayerActionState(global::Sekai.Mysekai.PlayerActionState state);

		void SendPlayerActionSubState(global::Sekai.Mysekai.PlayerActionState state);

		void SendPlayerAvatarUpdated();

		void SendPlayerActionState(int id);

		void SendPlayerStatusIconType(PlayerPropertyConst.PlayerStatusIconType playerStatusIconType);

		void SendPlayerPlace(global::Sekai.MysekaiSiteType place);

		void SendStamp(int stampId);

		void SendChat(string message);

		void SendUpdateMysekaiSiteLayout(int mysekaiSiteId);

		void SendNPCStateChangesMessage(string userId, int characterId, global::Sekai.Mysekai.NPCActionStateType stateType);

		void SendToActionPeer(string userId, PeerMessageData.MessageType messageType, bool reliable = true);

		void InstantiatePlayerNetworkObject();

		void InstantiateNPCNetworkObject(int characterUnitId, int categoryId, int visitCount);

		void InstantiateNPCNetworkObject(int characterUnitId, int categoryId, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, int visitCount);

		PlayerInfoData GetPlayerInfo(global::Sekai.Mysekai.PlayerAvatarPresenter player);

		PlayerFixtureTimelineOccuredPayload GetPlayerFixtureTimelineOccuredPayload(global::Sekai.Mysekai.PlayerAvatarPresenter player);

		bool HasLastUseTimelineFixtureData(string uid, int index);

		bool HasLastUseTimelineFixtureData(string uid);

		UseTimelineFixtureResponsePayload GetLastUseTimelineFixtureData(string uid, int slotId);

		NPCFixtureTimelineOccuredPayload GetNPCFixtureTimelineOccuredPayload(global::Sekai.Mysekai.NPCAvatarPresenter npc);

		MysekaiPhotoModeTripodSyncData GetPhotoModeTripodSyncData(global::Sekai.Mysekai.PlayerAvatarPresenter player);

		void SendLastUseTimelineFixtureRequest(string userId, string uid, int slotId);

		void SendNPCFixtureTimelineOccuredMessage(string assetBundleName, string assetName, global::Sekai.Mysekai.MysekaiUniqueID fixtureUniqueId, int[] characterIds, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateData, NPCAvatarAITalkDataPayload npcAvatarAITalkDataPayload, bool isImmediatelyPlayTimeline);

		void SendNPCFixtureTimelineLoopEndOccuredMessage(int characterId);

		void SendPlayerFixtureTimelineOccuredMessage(string userId, string assetBundleName, FixturePlayerActionLocateData fixturePlayerActionLocateData, global::Sekai.Mysekai.MysekaiUniqueID fixtureUniqueId);

		void SendPlayerFixtureTimelineLoopEndOccuredMessage(string userId, string fixtureUniqueId);

		void SendPlayerGimmickFixtureOccuredMessage(string userId, global::Sekai.Mysekai.MysekaiUniqueID fixtureUniqueId, string triggerName);

		void SendPlayerPhotoModeTripodMessage(bool isActive, string userId, global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 rotation);

		void SendNPCTalkDataMessage(string userId, int[] talkIds);

		void SendChangeRoomBGM();

		global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting GetMusicPlayFixtureSetting(int mysekaiSiteId);

		MysekaiNPCAvatarAITalkPayloadDictionary GetMysekaiNPCAvatarAITalkPayloadDictionary();

		global::Cysharp.Threading.Tasks.UniTask<bool> RequestSyncRoom(global::CP.Realtime.Room.RoomSyncType syncType, global::System.Threading.CancellationToken ct);

		void SendMysekaiRoomMigrate(string roomId);

		void SendNPCAITalkData(int characterId, NPCAvatarAITalkDataPayload data);

		void RemoveNPCAITalkData(int characterId);

		void SendNPCTalkDataChangedPayload(int[] talkIds);

		void SendNpcSpawnFlagsPayload(int[] characterIds, bool npcSpawnFlag, bool showsEffect = true);

		void SendNpcSpawnFlagPayload(int characterId, bool npcSpawnFlag, bool showsEffect = true);

		bool HasNpcSpawned(int characterId);

		void DestroySpawnedNetworkNPCObject();

		void SendNPCTalkRequest(string userId, int characterId);

		void SendNPCTalkResponse(string userId, int characterId, bool talkableNpc);

		void SendNPCTalkEndRequest(string userId, int characterId);

		void SendUseRoomDoor(int siteId, bool isOpen);

		void SendAvatarVisible(bool isVisible);

		bool HasVisiblePlayer(string playerId);

		void DestroySpawnedNetworkObjectByOtherUser();

		void SendAllNPCWarpAndDestroy();

		void SendAllNpcWarpImmediatelyAndDestroy(NpcLeavePayload npcLeavePayload);

		void SendNpcPlace(int characterId, int place);

		global::System.Collections.Generic.Dictionary<int, int> GetNpcPlace();

		void SendTimelineFixtureCancel(int characterUnitId);

		void SendNpcEmoticon(int characterId, string emotionName, bool isHideEmoticon, bool isPlaySE = true);

		void SendNpcPhotoShotCall(int characterId, global::UnityEngine.Vector3 cameraPosition, int seqNo);

		void SetPlayerStateSyncEnabled(bool enabled);
	}
}
