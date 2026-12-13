using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.ActionButton;
using Sekai.Mysekai.Site;
using Sekai.Mysekai.Timeline;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.AI;
using uPalette.Generated;

namespace Sekai.Mysekai.Multi
{
	public class MysekaiMultiplayNPCController : global::Sekai.Mysekai.MysekaiSingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>
	{
		public const float TALK_DISTANCE = 0.6f;

		private float _NPCWarpDelayTime = 3f;

		private bool _initializedNPCFixtureTimelineOccured = true;

		private global::System.Collections.Generic.Dictionary<int, string> _playerTalkNPCDictionary = new global::System.Collections.Generic.Dictionary<int, string>();

		private readonly global::System.Collections.Generic.Dictionary<int, global::System.Threading.CancellationTokenSource> _talkRotationCtsMap = new global::System.Collections.Generic.Dictionary<int, global::System.Threading.CancellationTokenSource>();

		public async global::Cysharp.Threading.Tasks.UniTask OnInstantiateNPC(global::CP.Realtime.NetworkObject nobj, global::UnityEngine.GameObject gameObject)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player != null, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy());
			InstantiateNPC(nobj, gameObject);
		}

		private void InstantiateNPC(global::CP.Realtime.NetworkObject nobj, global::UnityEngine.GameObject gameObject)
		{
			NPCMeta nPCMeta = global::CP.BinarySerializer.Deserialize<NPCMeta>(nobj.objectData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPC(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(nPCMeta.characterUnitId));
			global::Sekai.Mysekai.NPCAvatarView component = gameObject.GetComponent<global::Sekai.Mysekai.NPCAvatarView>();
			global::CP.Realtime.NetworkView component2 = gameObject.GetComponent<global::CP.Realtime.NetworkView>();
			gameObject.SetActive(value: true);
			if (gameObject.GetComponentInChildren<MysekaiNetworkTransformView>(includeInactive: true) == null)
			{
				MysekaiNetworkTransformView mysekaiNetworkTransformView = gameObject.AddComponent<MysekaiNetworkTransformView>();
			}
			global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = global::Sekai.Utility.AvatarUtility.SetupNPCAvatarView(component, transform, nPCMeta.characterUnitId);
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::Sekai.Mysekai.AvatarFactory.CreateNPCAvatarForMulti(nPCMeta.characterUnitId, component, nPCMeta.visitCount);
			InitNpcPlace(nPCAvatarPresenter);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.HasNpcSpawned(nPCMeta.characterUnitId))
			{
				nPCAvatarPresenter.Show();
				return;
			}
			nPCAvatarPresenter.Hide();
			if (MysekaiMultiplayRoomController.IsOwner() && global::Sekai.Mysekai.MysekaiGateUtility.IsVisitingCharacterFromGate())
			{
				nPCAvatarPresenter.Model.AIModel.ForceUpdateEntrySiteObjective();
			}
		}

		public void CreateNPC(int characterUnitId, int categoryId, int visitCount)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.All((global::Sekai.Mysekai.NPCAvatarPresenter npc) => npc.CharacterUnitId != characterUnitId))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.InstantiateNPCNetworkObject(characterUnitId, categoryId, visitCount);
			}
		}

		public void CreateNPC(int characterUnitId, int categoryId, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, int visitCount)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.All((global::Sekai.Mysekai.NPCAvatarPresenter npc) => npc.CharacterUnitId != characterUnitId))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.InstantiateNPCNetworkObject(characterUnitId, categoryId, position, rotation, visitCount);
			}
		}

		public void OnReveiveNPCStateChanges(NPCStateChangedPayload payload)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(payload.CharacterId)?.ChangeState((global::Sekai.Mysekai.NPCActionStateType)payload.CharacterStateType);
		}

		public void OnReceiveNPCTalkDataChanges(NPCTalkDataChangedPayload payload)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData> talkList = global::System.Linq.Enumerable.Select(payload.TalkIds, (int talk) => new global::Sekai.Mysekai.MysekaiTalkData(talk)).ToList();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.SetTalkList(talkList);
		}

		public void OnReceiveNPCFixtureTimelineOccured(NPCFixtureTimelineOccuredPayload payload, bool startedFixtureTimelineOccured = false)
		{
			string userId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId;
			if (payload.userId == userId || !_initializedNPCFixtureTimelineOccured)
			{
				return;
			}
			global::Sekai.Mysekai.FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(global::Sekai.Mysekai.MysekaiUniqueID.Build(payload.fixtureUniqueId));
			if (fixture == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (payload.characterUnitIds.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					string s = payload.characterUnitIds[(nint)num];
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(int.Parse(s));
					if (nPCAvatarPresenter != null)
					{
						list.Add(nPCAvatarPresenter);
					}
					if (num + 1L >= payload.characterUnitIds.Length)
					{
						break;
					}
					num++;
				}
			}
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter2 = list.FirstOrDefault();
			if (nPCAvatarPresenter2 != null)
			{
				(payload.isImmediatelyPlayTimeline ? nPCAvatarPresenter2.MultiCreateImmediateFixtureTimelineForNPCAsync(payload, fixture, list, nPCAvatarPresenter2, startedFixtureTimelineOccured: false) : nPCAvatarPresenter2.MultiCreateFixtureTimelineForNPCAsync(payload, fixture, list, nPCAvatarPresenter2, startedFixtureTimelineOccured)).Forget();
			}
		}

		public void OnReceiveNPCFixtureTimelineEndOccured(NPCFixtureTimelineOccuredPayload payload)
		{
			if (!_initializedNPCFixtureTimelineOccured)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (payload.characterUnitIds.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					string s = payload.characterUnitIds[(nint)num];
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(int.Parse(s));
					if (nPCAvatarPresenter != null)
					{
						list.Add(nPCAvatarPresenter);
					}
					if (num + 1L >= payload.characterUnitIds.Length)
					{
						break;
					}
					num++;
				}
			}
			global::Sekai.Mysekai.NPCAvatarPresenter mainCharacter = list.FirstOrDefault();
			if (mainCharacter != null)
			{
				global::System.Linq.Enumerable.FirstOrDefault((global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.FixtureTimelineData>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.NpcFixtureTimelineDataList, (global::Sekai.Mysekai.Timeline.FixtureTimelineData data) =>
				{
					global::Sekai.Mysekai.NPCAvatarPresenter mainCharacter2 = data.MainCharacter;
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter2 = mainCharacter;
					return mainCharacter2.CharacterUnitId == nPCAvatarPresenter2.CharacterUnitId;
				})?.Controller.ChangeLoopFlag(state: false);
			}
		}

		public void SyncNPCFixtureTimelineOccured()
		{
			if (!MysekaiMultiplayRoomController.IsOwner())
			{
				IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
				MysekaiNPCAvatarAITalkPayloadDictionary mysekaiNPCAvatarAITalkPayloadDictionary = room.GetMysekaiNPCAvatarAITalkPayloadDictionary();
				if (mysekaiNPCAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary == null)
				{
					return;
				}
				foreach (global::Sekai.Mysekai.NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
				{
					if (nPC != null)
					{
						int characterUnitId = nPC.CharacterUnitId;
						if (mysekaiNPCAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary.TryGetValue(characterUnitId, out var value))
						{
							nPC.ApplyReceivedAITalkData(global::Sekai.Mysekai.NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataPayloadToNPCAvatarAITalkData(value), value.TweetId);
						}
						NPCFixtureTimelineOccuredPayload nPCFixtureTimelineOccuredPayload = room.GetNPCFixtureTimelineOccuredPayload(nPC);
						if (nPCFixtureTimelineOccuredPayload.fixtureAssetBundleName != null && nPCFixtureTimelineOccuredPayload.fixtureUniqueId != null && nPCFixtureTimelineOccuredPayload.characterUnitIds != null)
						{
							OnReceiveNPCFixtureTimelineOccured(nPCFixtureTimelineOccuredPayload, startedFixtureTimelineOccured: true);
						}
					}
					else
					{
						global::CP.LogUtility.LogError(global::CP.LogReportType.Error, "AvatarDataStoreにNPCが存在しません");
					}
				}
			}
			_initializedNPCFixtureTimelineOccured = true;
		}

		public void OnReceiveNPCAITalkData(MysekaiNPCAvatarAITalkPayloadDictionary payload)
		{
			if (payload.npcAvatarAITalkDictionary == null)
			{
				return;
			}
			if (global::Sekai.Mysekai.NPCHFSMController.EnableFileLog)
			{
				string text = string.Join(",", global::System.Linq.Enumerable.Select(payload.npcAvatarAITalkDictionary, (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload> pair) =>
				{
					object arg = pair.Key;
					object arg2 = ((pair.Value == null) ? (-1) : pair.Value.TweetId);
					global::Sekai.Mysekai.NPCAvatarAITalkType? nPCAvatarAITalkType;
					if (pair.Value != null)
					{
						global::Sekai.Mysekai.NPCAvatarAITalkType npcAvatarAITalkType = pair.Value.NpcAvatarAITalkType;
						nPCAvatarAITalkType = null;
						nPCAvatarAITalkType = npcAvatarAITalkType;
					}
					else
					{
						nPCAvatarAITalkType = null;
					}
					return $"{arg}:tweet={arg2}:type={nPCAvatarAITalkType}";
				}));
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				int characterUnitId = nPC.CharacterUnitId;
				if (payload.npcAvatarAITalkDictionary.TryGetValue(characterUnitId, out var value))
				{
					if (value != null)
					{
						nPC.ApplyReceivedAITalkData(global::Sekai.Mysekai.NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataPayloadToNPCAvatarAITalkData(value), value.TweetId);
					}
				}
				else
				{
					nPC.ClearReceivedAITalkData();
				}
			}
		}

		public void OnReceiveNPCFixtureTimelineCancelOccured(NPCFixtureTimelineCancelPayload payload)
		{
			if (payload.TargetCharacterUnitId != 0)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(payload.TargetCharacterUnitId)?.CancelFixtureTimeline();
			}
		}

		public void OnReceiveNpcSpawnFlagsPayload(NpcSpawnFlagsPayload payload)
		{
			if (payload.npcSpawnFlags == null)
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				int characterUnitId = nPC.CharacterUnitId;
				if (payload.npcSpawnFlags.TryGetValue(characterUnitId, out var value))
				{
					ProcessNpcVisibility(nPC, value, payload.showsEffect);
				}
			}
		}

		private void ProcessNpcVisibility(global::Sekai.Mysekai.NPCAvatarPresenter npc, bool shouldShow, bool showsEffect)
		{
			if (shouldShow)
			{
				ShowNpcWithSpawnFlag(npc, showsEffect);
			}
			else
			{
				HideNpcWithSpawnFlag(npc, showsEffect);
			}
		}

		private void ShowNpcWithSpawnFlag(global::Sekai.Mysekai.NPCAvatarPresenter npc, bool showsEffect)
		{
			if (npc.IsVisible)
			{
				return;
			}
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = npc;
			if (showsEffect)
			{
				nPCAvatarPresenter.ShowWarpEffect(showsAvatar: true, global::Sekai.Mysekai.MysekaiConstants.WARP_DELAY_TIME, default, () =>
				{
					npc.Show();
				}).Forget();
			}
			else
			{
				nPCAvatarPresenter.Show();
			}
		}

		private void HideNpcWithSpawnFlag(global::Sekai.Mysekai.NPCAvatarPresenter npc, bool showsEffect)
		{
			if (!npc.IsVisible)
			{
				return;
			}
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = npc;
			if (showsEffect)
			{
				nPCAvatarPresenter.ShowWarpEffect(showsAvatar: false, global::Sekai.Mysekai.MysekaiConstants.WARP_DELAY_TIME, default, () =>
				{
					npc.Hide();
				}).Forget();
			}
			else
			{
				nPCAvatarPresenter.Hide();
			}
		}

		public void OnMessageReceiveNPCTalkRequest(NpcTalkRequestPayload payload)
		{
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(payload.characterId);
			if (nPCAvatarPresenter == null)
			{
				return;
			}
			string mysekaiOwnerId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId;
			if (payload.userId == mysekaiOwnerId)
			{
				if (!MysekaiMultiplayRoomController.IsOwner())
				{
					UpdateTalkingNPC(nPCAvatarPresenter.CharacterUnitId, payload.userId);
				}
				return;
			}
			bool flag = CanTalkToNPC(nPCAvatarPresenter, payload.userId, out var avoidancePos);
			if (flag)
			{
				UpdateTalkingNPC(nPCAvatarPresenter.CharacterUnitId, payload.userId);
				if (MysekaiMultiplayRoomController.IsOwner())
				{
					if (!(avoidancePos.z * avoidancePos.z + (avoidancePos.x * avoidancePos.x + avoidancePos.y * avoidancePos.y) < 9.9999994E-11f))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.ForceSetPosition(avoidancePos);
					}
					nPCAvatarPresenter.ChangeState(global::Sekai.Mysekai.NPCActionStateType.Talk);
					nPCAvatarPresenter.SetEnableSyncTransformRotate(enable: false);
					SetTalkStateToTalkDataMembers(nPCAvatarPresenter, isTalkStart: true);
					RotateNpcTowardTalkingPlayer(payload.characterId, payload.userId);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCTalkResponse(payload.userId, payload.characterId, flag);
				}
			}
			else if (MysekaiMultiplayRoomController.IsOwner())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCTalkResponse(payload.userId, payload.characterId, flag);
			}
		}

		public void OnMessageReceiveNPCTalkEndRequest(NpcTalkRequestPayload payload)
		{
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(payload.characterId);
			if (nPCAvatarPresenter == null)
			{
				return;
			}
			CancelTalkRotation(payload.characterId);
			string mysekaiOwnerId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId;
			if (payload.userId == mysekaiOwnerId)
			{
				if (!MysekaiMultiplayRoomController.IsOwner())
				{
					UpdateTalkingNPC(nPCAvatarPresenter.CharacterUnitId, null);
				}
			}
			else
			{
				if (!IsPlayerTalkingToNpc(nPCAvatarPresenter.CharacterUnitId, payload.userId))
				{
					return;
				}
				UpdateTalkingNPC(nPCAvatarPresenter.CharacterUnitId, null);
				if (MysekaiMultiplayRoomController.IsOwner())
				{
					if (nPCAvatarPresenter.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Talk)
					{
						global::Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeIdleState(nPCAvatarPresenter);
					}
					nPCAvatarPresenter.SetEnableSyncTransformRotate(enable: true);
					SetTalkStateToTalkDataMembers(nPCAvatarPresenter, isTalkStart: false);
				}
			}
		}

		public void RotateNpcTowardTalkingPlayer(int characterId, string userId)
		{
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterId);
			if (nPCAvatarPresenter != null && !nPCAvatarPresenter.IsInFixtureTimeline)
			{
				global::Sekai.Mysekai.PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(userId);
				if (playerAvatarPresenter != null)
				{
					global::UnityEngine.Vector3 position = playerAvatarPresenter.Position;
					global::UnityEngine.Vector3 position2 = nPCAvatarPresenter.Position;
					global::System.Threading.CancellationTokenSource cancellationTokenSource = RenewTalkRotationCts(characterId);
					nPCAvatarPresenter.DoLookAtAsync(duration: global::Sekai.Mysekai.MysekaiUtility.GetRotateTime(nPCAvatarPresenter, new global::UnityEngine.Vector3
					{
						x = position.x,
						y = position2.y,
						z = position.z
					}), token: cancellationTokenSource.Token, towards: new global::UnityEngine.Vector3
					{
						x = position.x,
						y = position2.y,
						z = position.z
					}).SuppressCancellationThrow().Forget();
				}
			}
		}

		private global::System.Threading.CancellationTokenSource RenewTalkRotationCts(int characterId)
		{
			CancelTalkRotation(characterId);
			global::System.Threading.CancellationTokenSource cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			_talkRotationCtsMap[characterId] = cancellationTokenSource;
			return cancellationTokenSource;
		}

		private void CancelTalkRotation(int characterId)
		{
			if (_talkRotationCtsMap.TryGetValue(characterId, out var value))
			{
				value.Cancel();
				value.Dispose();
				bool flag = _talkRotationCtsMap.Remove(characterId);
			}
		}

		private void SetTalkStateToTalkDataMembers(global::Sekai.Mysekai.NPCAvatarPresenter npc, bool isTalkStart)
		{
			global::Sekai.Mysekai.NPCAvatarAITalkData talkData = npc.TalkData;
			if (talkData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = talkData.NPCAvatarCharacters;
			if (nPCAvatarCharacters == null)
			{
				return;
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter item in nPCAvatarCharacters)
			{
				if (item == null)
				{
					continue;
				}
				int characterUnitId = item.CharacterUnitId;
				if (characterUnitId == npc.CharacterUnitId || IsPlayerTalkingToNpc(characterUnitId))
				{
					continue;
				}
				if (!isTalkStart)
				{
					if (item.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Talk)
					{
						global::Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeIdleState(item);
					}
				}
				else
				{
					global::Sekai.Mysekai.NPCActionModel actionModel = item.ActionModel;
					if (actionModel == null || actionModel.TalkReservation == null)
					{
						item.ChangeState(global::Sekai.Mysekai.NPCActionStateType.Talk);
					}
				}
			}
		}

		public void OnMessageReceiveNPCTalkResponse(NpcTalkResponsePayload payload)
		{
			string userId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId;
			if (payload.userId != userId)
			{
				return;
			}
			global::Sekai.MysekaiSiteType currentSiteType = global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType;
			global::Sekai.ScreenManager screenManager = global::Sekai.ScreenManager.Instance;
			global::Sekai.Mysekai.ActionButton.MysekaiActionButtonBase buttonView;
			if (currentSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				buttonView = screenManager.GetLayerComponent<global::Sekai.Mysekai.ScreenLayerMysekaiMyRoom>(global::Sekai.MenuScreenType.MysekaiMyRoom).GetButtonView(global::Sekai.Mysekai.PlayerActionButtonType.Talk);
				if (buttonView is null || !(buttonView is global::Sekai.Mysekai.CharacterTalkButton))
				{
					return;
				}
			}
			else
			{
				buttonView = screenManager.GetLayerComponent<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome).GetButtonView(global::Sekai.Mysekai.PlayerActionButtonType.Talk);
				if (buttonView is null || !(buttonView is global::Sekai.Mysekai.CharacterTalkButton))
				{
					return;
				}
			}
			if (buttonView is global::Sekai.Mysekai.CharacterTalkButton characterTalkButton)
			{
				if ((ulong)(byte)((payload.talkableNpc ? 1 : 0) & 1) << 32 == 0L)
				{
					characterTalkButton.ChangeStateCantTalkBalloon(state: true);
					return;
				}
				characterTalkButton.ChangeStateCantTalkBalloon(state: false);
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(payload.characterId);
				global::Sekai.Mysekai.MysekaiPlayerTalkAction.OnClickPlayerTalkAction(nPCAvatarPresenter).Forget();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(PlayerPropertyConst.PlayerStatusIconType.Talk);
				nPCAvatarPresenter.SetEnableSyncTransformRotate(enable: false);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowAllNPCWarpEffect(global::System.Threading.CancellationToken token)
		{
			global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> list = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask>();
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				list.Add(nPC.ShowWarpEffect(showsAvatar: false, _NPCWarpDelayTime, token));
			}
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(list).AttachExternalCancellation(token);
		}

		public void ShowNpcWarpEffectAllImmediately()
		{
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				nPC.ShowWarpEffectImmediately();
			}
		}

		public void UpdateTalkingNPC(int characterUnitId, string userId)
		{
			_playerTalkNPCDictionary[characterUnitId] = userId;
		}

		public void ForceRemoveTalkingNPCData(string userId)
		{
			global::System.Collections.Generic.Dictionary<int, string> playerTalkNPCDictionary = _playerTalkNPCDictionary;
			if (playerTalkNPCDictionary == null)
			{
				return;
			}
			foreach (global::System.Collections.Generic.KeyValuePair<int, string> item in playerTalkNPCDictionary)
			{
				if (!(item.Value == userId))
				{
					continue;
				}
				_playerTalkNPCDictionary[item.Key] = null;
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(item.Key);
				if (nPCAvatarPresenter != null && MysekaiMultiplayRoomController.IsOwner())
				{
					global::Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeIdleState(nPCAvatarPresenter);
				}
				break;
			}
		}

		private bool IsNpcInTalkState(global::Sekai.Mysekai.NPCAvatarPresenter npc)
		{
			if (npc.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.Talk)
			{
				return true;
			}
			return !npc.EnableTalk;
		}

		public bool IsPlayerTalkingToNpc(int characterUnitId, string userId)
		{
			bool flag = _playerTalkNPCDictionary.TryGetValue(characterUnitId, out var value);
			if (value == null)
			{
				return true;
			}
			if (!flag)
			{
				return true;
			}
			global::Sekai.Mysekai.PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(userId);
			bool flag2 = value == userId;
			return playerAvatarPresenter != null && flag2;
		}

		public bool IsPlayerTalkingToNpc(int characterUnitId)
		{
			string value;
			return _playerTalkNPCDictionary.TryGetValue(characterUnitId, out value) && value != null;
		}

		public bool CanTalkToNPC(global::Sekai.Mysekai.NPCAvatarPresenter npc, string userId, out global::UnityEngine.Vector3 avoidancePos)
		{
			bool flag = IsEnabledTalk(npc, out avoidancePos);
			if (npc != null)
			{
				if (!flag)
				{
					return false;
				}
				if (npc.CurrentStateType == global::Sekai.Mysekai.NPCActionStateType.ChangeSite)
				{
					return npc.IsTweeting;
				}
				if (IsNpcInTalkState(npc))
				{
					return false;
				}
				return IsPlayerTalkingToNpc(npc.CharacterUnitId, userId);
			}
			return false;
		}

		public void NoticeLeave(string description, string iconFileName)
		{
			global::Sekai.Mysekai.MysekaiUtility.DefaultNotice(description, "mysekai/icon/visit_icon", iconFileName, global::uPalette.Generated.ColorEntry.base_pk, "se_ui_notice_player");
		}

		private static bool IsEnabledTalk(global::Sekai.Mysekai.NPCAvatarPresenter presenter, out global::UnityEngine.Vector3 avoidancePos)
		{
			avoidancePos = default;
			global::UnityEngine.Vector3 playerPos;
			global::UnityEngine.Vector3 vector = (playerPos = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position);
			global::UnityEngine.Vector3 position = presenter.HipTransform.position;
			bool result;
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Vector3> enumerator;
			global::UnityEngine.Vector3 position3;
			global::System.Exception ex2;
			int num3;
			if ((float)global::System.Math.Sqrt((vector.z - position.z) * (vector.z - position.z) + ((vector.x - position.x) * (vector.x - position.x) + (vector.y - position.y) * (vector.y - position.y))) >= 0.6f && !IsCharacterStaying(playerPos))
			{
				result = true;
				avoidancePos = playerPos;
			}
			else
			{
				global::UnityEngine.Vector3 position2 = presenter.HipTransform.position;
				global::Sekai.Mysekai.ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
				if (site != null)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(9);
					int num = -1;
					while (true)
					{
						int num2 = -1;
						while (true)
						{
							if ((num2 | num) != 0)
							{
								global::UnityEngine.Vector3 sitePosition = site.SiteModel.SitePosition;
								list.Add(new global::UnityEngine.Vector3
								{
									x = position2.x + (float)num * 0.6f,
									y = sitePosition.y,
									z = position2.z + (float)num2 * 0.6f
								});
							}
							if (num2 + 1 == 2)
							{
								break;
							}
							num2++;
						}
						if (num + 1 == 2)
						{
							break;
						}
						num++;
					}
					enumerator = list.OrderBy((global::UnityEngine.Vector3 pos) =>
					{
						float x = playerPos.x;
						float y = playerPos.y;
						float z = playerPos.z;
						return (float)global::System.Math.Sqrt((pos.z - z) * (pos.z - z) + ((pos.x - x) * (pos.x - x) + (pos.y - y) * (pos.y - y)));
					}).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							global::UnityEngine.Vector3 current = enumerator.Current;
							global::Sekai.Mysekai.MysekaiUtility.DrawRay(current, global::UnityEngine.Vector3.up, new global::UnityEngine.Color
							{
								r = 1f,
								a = 1f
							}, 10f);
							if (!global::UnityEngine.AI.NavMesh.SamplePosition(current, out var hit, 0.05f, -1))
							{
								continue;
							}
							global::UnityEngine.AI.NavMeshHit navMeshHit = hit;
							if (IsCharacterStaying(navMeshHit.position))
							{
								continue;
							}
							position3 = navMeshHit.position;
							goto IL_0499;
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (enumerator != null)
						{
							num3 = 0;
							result = false;
							enumerator.Dispose();
							goto IL_054a;
						}
						num3 = 0;
						result = false;
						goto IL_054a;
					}
					if (enumerator != null)
					{
						ex2 = null;
						num3 = 14;
						result = false;
						enumerator.Dispose();
						goto IL_054a;
					}
					ex2 = null;
					num3 = 14;
					result = false;
					goto IL_054a;
				}
				global::CP.LogUtility.LogError(global::CP.LogReportType.Error, "サイトが存在しません");
				result = false;
				avoidancePos = playerPos;
			}
			return result;
			IL_0499:
			avoidancePos = position3;
			if (enumerator != null)
			{
				ex2 = null;
				num3 = 13;
				result = true;
			}
			else
			{
				ex2 = null;
				num3 = 13;
				result = true;
				goto IL_054a;
			}
			enumerator.Dispose();
			IL_054a:
			if (ex2 == null)
			{
				if (num3 == 14)
				{
					result = false;
					avoidancePos = playerPos;
				}
				return result;
			}
			throw ex2;
		}

		private static bool IsCharacterStaying(global::UnityEngine.Vector3 position)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					global::UnityEngine.Vector3 position2 = enumerator.Current.HipTransform.position;
					if (!((float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y))) < 0.25f))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		private void InitNpcPlace(global::Sekai.Mysekai.NPCAvatarPresenter npc)
		{
			global::System.Collections.Generic.Dictionary<int, int> npcPlace = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.GetNpcPlace();
			if (npcPlace != null && npcPlace.TryGetValue(npc.CharacterUnitId, out var value))
			{
				npc.UpdateCurrentSiteType((global::Sekai.MysekaiSiteType)value);
			}
		}
	}
}
