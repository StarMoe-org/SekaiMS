using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using CP;
using CP.Extensions;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Diarkis.Lib;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai.Multi
{
	public class OnlineMysekaiRoom : RoomBase, IMysekaiRoom
	{
		private enum InitializeStep
		{
			None,
			SyncRoom,
			Complete,
			Failed
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CSendAITalkDataTrailingAsync_003Ed__89 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public OnlineMysekaiRoom _003C_003E4__this;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				long num2;
				try
				{
					OnlineMysekaiRoom onlineMysekaiRoom = default;
					bool flag = default;
					try
					{
						int num = _003C_003E1__state;
						onlineMysekaiRoom = _003C_003E4__this;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter;
						if (num == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
						}
						else
						{
							flag = (uint)num >> 31 != 0;
							global::System.DateTime now = global::System.DateTime.Now;
							flag = (uint)num >> 31 != 0;
							global::System.DateTime lastDictionarySendTime = onlineMysekaiRoom._lastDictionarySendTime;
							flag = (uint)num >> 31 != 0;
							global::System.TimeSpan timeSpan = now - lastDictionarySendTime;
							flag = (uint)num >> 31 != 0;
							double totalSeconds = timeSpan.TotalSeconds;
							flag = (uint)num >> 31 != 0;
							double value = global::System.Math.Max(0.0, 1.0 - totalSeconds);
							flag = (uint)num >> 31 != 0;
							global::System.TimeSpan delayTimeSpan = global::System.TimeSpan.FromSeconds(value);
							flag = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.Delay(delayTimeSpan, global::Cysharp.Threading.Tasks.DelayType.Realtime);
							flag = (uint)num >> 31 != 0;
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag = (uint)num >> 31 != 0;
								awaiter = awaiter2;
								goto IL_032e;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							goto end_IL_0006;
						}
						IL_032e:
						awaiter.GetResult();
						if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance?.Room != onlineMysekaiRoom || onlineMysekaiRoom.MysekaiOwnerId != onlineMysekaiRoom.myUserId || onlineMysekaiRoom.MyPlayer == null || !onlineMysekaiRoom._isAITalkDataDirty)
						{
							goto IL_0522;
						}
						onlineMysekaiRoom.SendAITalkDataDictionary();
						goto IL_04ca;
						end_IL_0006:;
					}
					catch (global::System.Exception)
					{
						try
						{
							num2 = 14L;
						}
						finally
						{
							if (flag)
							{
								onlineMysekaiRoom._isAITalkDataTrailingSendScheduled = false;
							}
						}
						goto IL_061c;
					}
					goto end_IL_0006_2;
					IL_0522:
					global::System.Exception ex2;
					if (flag)
					{
						ex2 = null;
						num2 = 8L;
						onlineMysekaiRoom._isAITalkDataTrailingSendScheduled = false;
					}
					else
					{
						ex2 = null;
						num2 = 8L;
					}
					IL_058e:
					if (ex2 == null)
					{
						goto IL_061c;
					}
					throw ex2;
					IL_04ca:
					if (!flag)
					{
						ex2 = null;
						num2 = 14L;
						goto IL_058e;
					}
					ex2 = null;
					num2 = 14L;
					onlineMysekaiRoom._isAITalkDataTrailingSendScheduled = false;
					goto IL_058e;
					end_IL_0006_2:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				num2 = 4L;
				IL_061c:
				if ((uint)(((ulong)num2 >> 1) & 0x7FFFFFFFL) <= 7 && (((1 << (int)(((ulong)num2 >> 1) & 0x7FFFFFFFL)) & 1) | (int)((((uint)(1 << (int)(((ulong)num2 >> 1) & 0x7FFFFFFFL)) >> 4) & 1) << 4) | (int)((((uint)(1 << (int)(((ulong)num2 >> 1) & 0x7FFFFFFFL)) >> 7) & 1) << 7)) != 0)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetResult();
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private bool _isSyncPlayer = true;

		private PeerMessageData _peerMessagePayload;

		private NPCStateChangedPayload _npcStateChangedPayload;

		private NPCTalkDataChangedPayload _npcTalkDataChangedPayload;

		private PlayerFixtureTimelineOccuredPayload _playerFixtureTimelineOccuredPayload;

		private PlayerFixtureGimmickOccuredPayload _playerFixtureGimmickOccuredPayload;

		private MysekaiPhotoModeTripodSyncData _mysekaiPhotoModeTripodSyncData;

		private MysekaiRoomMigratePayload _mysekaiRoomMigratePayload;

		private NpcTalkRequestPayload _npcTalkRequestPayload;

		private NpcTalkResponsePayload _npcTalkResponsePayload;

		private UseTimelineFixtureRequestPayload _useTimelineFixtureRequestPayload;

		private UseTimelineFixtureResponsePayload _useTimelineFixtureResponsePayload;

		private UseRoomDoorPayload _useRoomDoorPayload;

		private NPCAvatarEmotionPayload _npcAvatarEmotionPayload;

		private NPCPhotoShotCallPayload _npcPhotoShotCallPayload;

		private NPCFixtureTimelineCancelPayload _npcFixtureTimelineCancelPayload;

		private LobbyChatData chatPayload = new LobbyChatData();

		private const double AITALKDATA_SEND_INTERVAL = 1.0;

		private global::System.Collections.Generic.Dictionary<int, global::System.DateTime> _lastSendTimeDictionary = new global::System.Collections.Generic.Dictionary<int, global::System.DateTime>();

		private global::System.DateTime _lastDictionarySendTime = global::System.DateTime.MinValue;

		private bool _isAITalkDataTrailingSendScheduled;

		private bool _isAITalkDataDirty;

		private MysekaiNPCAvatarAITalkPayloadDictionary _sendingNpcAvatarAITalkPayloadDictionary;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.UseTimelineFixtureResponsePayload> _lastUseTimelineFixtureList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.UseTimelineFixtureResponsePayload>();

		private global::System.Threading.CancellationTokenSource _npcLeaveCancellationTokenSource;

		private string _migrateRoomId;

		private InitializeStep _initStep;

		public bool IsSyncPlayer => _isSyncPlayer;

		public override void Initialize()
		{
			base.Initialize();
			RegisterMessageReceiver(1, OnMessageReceivePeerAction);
			RegisterMessageReceiver(2, OnMessageReceiveStamp);
			RegisterMessageReceiver(3, OnMessageReceiveChat);
			RegisterMessageReceiver(4, OnMessageReceiveNPCStateChanges);
			RegisterMessageReceiver(5, OnMessageReceiveNPCTalkDataChanges);
			RegisterMessageReceiver(6, OnMessageReceivePlayerGimmickTimelineOcuured);
			RegisterMessageReceiver(7, OnMessageReceiveMysekaiRoomMigrate);
			RegisterMessageReceiver(8, OnMessageReceiveNPCTalkRequest);
			RegisterMessageReceiver(9, OnMessageReceiveNPCTalkResponse);
			RegisterMessageReceiver(10, OnMessageReceiveNPCTalkEndRequest);
			RegisterMessageReceiver(11, OnMessageReceiveUseTimelineFixtureRequest);
			RegisterMessageReceiver(14, OnMessageReceiveUseTimelineFixtureResponse);
			RegisterMessageReceiver(12, OnMessageReceiveUseRoomDoor);
			RegisterMessageReceiver(13, OnMessageReceiveAllNPCWarpAndDestroy);
			RegisterMessageReceiver(17, OnMessageReceiveAllNPCWarpImmediatelyAndDestroy);
			RegisterMessageReceiver(16, OnMessageReceiveNPCFixtureTimelineCancelOccured);
			RegisterMessageReceiver(15, OnMessageReceiveNPCEmotion);
			RegisterMessageReceiver(18, OnMessageReceiveNPCPhotoShotCall);
		}

		public override void Rejoin()
		{
			myPlayer = lastMyPlayer;
			myPlayer.Property.SetupSendDataCurrentAll();
			myPlayer.Property.AddSendData("A_STATE", 0);
			RoomUserBasicInfo data = myPlayer.Property.Get<RoomUserBasicInfo>("BASIC_INFO");
			myPlayer.Property.AddSendData("BASIC_INFO", data);
			if (myPlayer.UserId == MysekaiOwnerId)
			{
				NpcSpawnFlagsPayload data2 = myPlayer.Property.Get<NpcSpawnFlagsPayload>("NPC_AVATAR_SPAWN_FLAGS");
				myPlayer.Property.AddSendData("NPC_AVATAR_SPAWN_FLAGS", data2);
				MysekaiNPCAvatarAITalkPayloadDictionary mysekaiNPCAvatarAITalkPayloadDictionary = myPlayer.Property.Get<MysekaiNPCAvatarAITalkPayloadDictionary>("NPC_AVATAR_AI_TALK_DATA");
				if (mysekaiNPCAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary != null)
				{
					MysekaiNPCAvatarAITalkPayloadDictionary sendingNpcAvatarAITalkPayloadDictionary = _sendingNpcAvatarAITalkPayloadDictionary;
					if (sendingNpcAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary == null)
					{
						global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload> npcAvatarAITalkDictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload>(mysekaiNPCAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary);
						_sendingNpcAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary = npcAvatarAITalkDictionary;
					}
				}
				myPlayer.Property.AddSendData("NPC_AVATAR_AI_TALK_DATA", _sendingNpcAvatarAITalkPayloadDictionary);
			}
			if (global::System.Linq.Enumerable.FirstOrDefault((global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList, (global::Sekai.Mysekai.PlayerAvatarPresenter x) => x.UserId == myPlayer.UserId) != null)
			{
				global::CP.Realtime.PlayerProperty property = myPlayer.Property;
				if (property == null)
				{
					throw new global::System.NullReferenceException();
				}
				PlayerFixtureTimelineOccuredPayload data3 = property.Get<PlayerFixtureTimelineOccuredPayload>("OCCURED_FIXTURE_TIMELINE_DATA");
				if (data3.fixtureUniqueId != null && data3.userId != null)
				{
					myPlayer.Property.AddSendData("OCCURED_FIXTURE_TIMELINE_DATA", data3);
				}
			}
			global::CP.Realtime.PlayerProperty property2 = myPlayer.Property;
			property2.AddSendData("AVATAR_VISIBLE", property2.Get("AVATAR_VISIBLE", defaultValue: false));
			MysekaiPhotoModeTripodSyncData data4 = myPlayer.Property.Get<MysekaiPhotoModeTripodSyncData>("PLAYER_PHOTO_MODE_TRIPOD_DATA");
			MyPlayer.Property.AddSendData("PLAYER_PHOTO_MODE_TRIPOD_DATA", data4);
			isRejoin = true;
			Join(LastRoomId);
		}

		private void OnMessageReceiveNPCStateChanges(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			if (!(receiveData.uid == myUserId))
			{
				NPCStateChangedPayload obj = receiveData.GetObject<NPCStateChangedPayload>();
				OnReceiveNPCStateChanges?.Invoke(obj);
			}
		}

		private void OnMessageReceiveNPCTalkDataChanges(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			if (!(receiveData.uid == myUserId))
			{
				NPCTalkDataChangedPayload obj = receiveData.GetObject<NPCTalkDataChangedPayload>();
				OnReceiveNPCTalkDataChanges?.Invoke(obj);
			}
		}

		private void OnMessageReceivePlayerGimmickTimelineOcuured(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			if (!(receiveData.uid == myUserId) && _isSyncPlayer)
			{
				PlayerFixtureGimmickOccuredPayload obj = receiveData.GetObject<PlayerFixtureGimmickOccuredPayload>();
				OnReceivePlayerFixtureGimmickOcuured?.Invoke(obj);
			}
		}

		private void OnMessageReceiveMysekaiRoomMigrate(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			IsRoomMigration = true;
			MysekaiRoomMigratePayload payload = receiveData.GetObject<MysekaiRoomMigratePayload>();
			MysekaiRoomMigratePayload mysekaiRoomMigratePayload = payload;
			byte[] array = emptyPayload;
			Move(mysekaiRoomMigratePayload.roomId, array, array, (bool success, uint _) =>
			{
				if (success || MyPlayer.IsMasterClient)
				{
					OnlineMysekaiRoom onlineMysekaiRoom = this;
					MysekaiRoomMigratePayload mysekaiRoomMigratePayload3 = payload;
					onlineMysekaiRoom._roomID = mysekaiRoomMigratePayload3.roomId;
					onlineMysekaiRoom.RoomId = mysekaiRoomMigratePayload3.roomId;
					OnlineMysekaiRoom onlineMysekaiRoom2 = this;
					onlineMysekaiRoom2.IsRoomMigration = false;
					onlineMysekaiRoom2._migrateRoomId = null;
				}
			});
			MysekaiRoomMigratePayload mysekaiRoomMigratePayload2 = payload;
			_migrateRoomId = mysekaiRoomMigratePayload2.roomId;
		}

		private void OnMessageReceiveNPCTalkRequest(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			NpcTalkRequestPayload obj = receiveData.GetObject<NpcTalkRequestPayload>();
			OnNPCTalkRequest?.Invoke(obj);
		}

		private void OnMessageReceiveNPCTalkResponse(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			NpcTalkResponsePayload npcTalkResponsePayload = receiveData.GetObject<NpcTalkResponsePayload>();
			if (ShouldRotateNpcOnTalkResponse(npcTalkResponsePayload))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.RotateNpcTowardTalkingPlayer(npcTalkResponsePayload.characterId, npcTalkResponsePayload.userId);
			}
			string text = myUserId;
			if (!(npcTalkResponsePayload.userId != text))
			{
				OnNPCTalkResponse?.Invoke(npcTalkResponsePayload);
			}
		}

		private bool ShouldRotateNpcOnTalkResponse(NpcTalkResponsePayload payload)
		{
			if ((ulong)(byte)((payload.talkableNpc ? 1 : 0) & 1) << 32 != 0L)
			{
				string text = myUserId;
				if (payload.userId == text)
				{
					return false;
				}
				return !MysekaiMultiplayRoomController.IsOwner();
			}
			return false;
		}

		private void OnMessageReceiveNPCFixtureTimelineCancelOccured(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			_npcFixtureTimelineCancelPayload = receiveData.GetObject<NPCFixtureTimelineCancelPayload>();
			if (!(_npcFixtureTimelineCancelPayload.userId == myUserId))
			{
				OnNPCFixtureTimelineCancelOccured?.Invoke(_npcFixtureTimelineCancelPayload);
			}
		}

		private void OnMessageReceiveNPCTalkEndRequest(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			NpcTalkRequestPayload obj = receiveData.GetObject<NpcTalkRequestPayload>();
			OnNPCTalkEndRequest?.Invoke(obj);
		}

		private void OnMessageReceiveUseTimelineFixtureRequest(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			UseTimelineFixtureRequestPayload useTimelineFixtureRequestPayload = receiveData.GetObject<UseTimelineFixtureRequestPayload>();
			if (MyPlayer.IsMasterClient)
			{
				int slotId;
				string uid;
				string userId2;
				if (HasLastUseTimelineFixtureData(useTimelineFixtureRequestPayload.fixtureUid, useTimelineFixtureRequestPayload.slotId))
				{
					UseTimelineFixtureResponsePayload lastUseTimelineFixtureData = GetLastUseTimelineFixtureData(useTimelineFixtureRequestPayload.fixtureUid, useTimelineFixtureRequestPayload.slotId);
					string userId = lastUseTimelineFixtureData.userId;
					string fixtureUid = lastUseTimelineFixtureData.fixtureUid;
					slotId = lastUseTimelineFixtureData.slotId;
					uid = fixtureUid;
					userId2 = userId;
				}
				else
				{
					string userId3 = useTimelineFixtureRequestPayload.userId;
					string fixtureUid2 = useTimelineFixtureRequestPayload.fixtureUid;
					slotId = useTimelineFixtureRequestPayload.slotId;
					uid = fixtureUid2;
					userId2 = userId3;
				}
				SendLastUseTimelineFixtureResponse(userId2, uid, slotId);
			}
		}

		private void OnMessageReceiveUseTimelineFixtureResponse(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			UseTimelineFixtureResponsePayload data = receiveData.GetObject<UseTimelineFixtureResponsePayload>();
			if (HasLastUseTimelineFixtureData(data.fixtureUid, data.slotId))
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.ExistsPlayer(data.userId))
				{
					AddLastUseTimelineFixtureData(data);
				}
			}
			else
			{
				AddLastUseTimelineFixtureData(data);
			}
		}

		private void OnMessageReceiveAllNPCWarpAndDestroy(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			if (!(MysekaiOwnerId != receiveData.uid) && !(myUserId == MysekaiOwnerId))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.DestroySpawnedNPC().Forget();
			}
		}

		private void OnMessageReceiveAllNPCWarpImmediatelyAndDestroy(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			if (MysekaiOwnerId != receiveData.uid || myUserId == MysekaiOwnerId)
			{
				return;
			}
			NpcLeavePayload npcLeavePayload = receiveData.GetObject<NpcLeavePayload>();
			switch (npcLeavePayload.LeaveType)
			{
			case NpcLeavePayload.Type.BirthdayParty:
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.NoticeLeave(global::Sekai.WordingManager.Get("MSG_MYSEKAI_BIRTHDAY_PARTY_NPC_LEAVED"), "icon_birthday_wh");
				break;
			default:
			{
				object[] array = new object[1];
				object obj = npcLeavePayload.LeaveType;
				if (obj != null)
				{
					array[0] = obj;
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "Unknown NPC leave type: {0}", array);
				}
				else
				{
					array[0] = obj;
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "Unknown NPC leave type: {0}", array);
				}
				break;
			}
			case NpcLeavePayload.Type.MysekaiHousingCompetitionCapture:
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.NoticeLeave(global::Sekai.WordingManager.Get("MSG_MYSEKAI_HOUSING_COMPETITION_CAPTURE_NPC_LEAVED"), "icon_housing_competition_wh");
				break;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.ShowNpcWarpEffectAllImmediately();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.DestroySpawnedNpcImmediately();
		}

		private void OnMessageReceiveNPCEmotion(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			if (!(receiveData.uid == myUserId))
			{
				NPCAvatarEmotionPayload nPCAvatarEmotionPayload = receiveData.GetObject<NPCAvatarEmotionPayload>();
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(nPCAvatarEmotionPayload.characterId);
				if (nPCAvatarPresenter != null)
				{
					(nPCAvatarEmotionPayload.isHide ? nPCAvatarPresenter.HideEmoticonAsync() : nPCAvatarPresenter.ShowEmoticonAsync(nPCAvatarEmotionPayload.emotionName, null, nPCAvatarEmotionPayload.isPlaySE)).Forget();
				}
			}
		}

		private void OnMessageReceiveNPCPhotoShotCall(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			if (receiveData.uid == myUserId)
			{
				return;
			}
			NPCPhotoShotCallPayload nPCPhotoShotCallPayload = receiveData.GetObject<NPCPhotoShotCallPayload>();
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(nPCPhotoShotCallPayload.characterId);
			if (nPCAvatarPresenter == null || nPCAvatarPresenter.IsInFixtureTimeline)
			{
				return;
			}
			global::Sekai.Mysekai.NPCHFSMController hFSMController = nPCAvatarPresenter.HFSMController;
			if (hFSMController != null)
			{
				global::Sekai.Mysekai.NPCLowerStateBase currentLowerState = hFSMController.CurrentLowerState;
				if (currentLowerState != null)
				{
					bool flag = currentLowerState is global::Sekai.Mysekai.PhotoShotLowerState;
					if (flag && flag)
					{
						goto IL_0172;
					}
				}
			}
			nPCAvatarPresenter.ChangeState(global::Sekai.Mysekai.NPCActionStateType.PhotoShot);
			hFSMController = nPCAvatarPresenter.HFSMController;
			if (hFSMController == null)
			{
				return;
			}
			IL_0172:
			global::Sekai.Mysekai.NPCLowerStateBase currentLowerState2 = hFSMController.CurrentLowerState;
			if (currentLowerState2 != null && currentLowerState2 is global::Sekai.Mysekai.PhotoShotLowerState)
			{
				(currentLowerState2 as global::Sekai.Mysekai.PhotoShotLowerState).PlayRemoteCall(new global::UnityEngine.Vector3
				{
					x = nPCPhotoShotCallPayload.cameraPosition.x,
					y = nPCPhotoShotCallPayload.cameraPosition.y,
					z = nPCPhotoShotCallPayload.cameraPosition.z
				}, nPCPhotoShotCallPayload.seqNo);
			}
		}

		private void OnMessageReceiveUseRoomDoor(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			if (_isSyncPlayer)
			{
				UseRoomDoorPayload obj = receiveData.GetObject<UseRoomDoorPayload>();
				OnUseRoomDoor?.Invoke(obj);
			}
		}

		public bool HasLastUseTimelineFixtureData(string uid, int slotId)
		{
			return _lastUseTimelineFixtureList.Any((UseTimelineFixtureResponsePayload x) =>
			{
				string text = uid;
				if (x.fixtureUid == text)
				{
					int num = slotId;
					return x.slotId == num;
				}
				return false;
			});
		}

		public bool HasLastUseTimelineFixtureData(string uid)
		{
			return _lastUseTimelineFixtureList.Any((UseTimelineFixtureResponsePayload x) =>
			{
				string text = uid;
				return x.fixtureUid == text;
			});
		}

		public UseTimelineFixtureResponsePayload GetLastUseTimelineFixtureData(string uid, int slotId)
		{
			return _lastUseTimelineFixtureList.FirstOrDefault((UseTimelineFixtureResponsePayload x) =>
			{
				string text = uid;
				if (x.fixtureUid == text)
				{
					int num = slotId;
					return x.slotId == num;
				}
				return false;
			});
		}

		private void AddLastUseTimelineFixtureData(UseTimelineFixtureResponsePayload data)
		{
			_lastUseTimelineFixtureList.Add(data);
		}

		public void RemoveLastUseTimelineFixtureData(string userId)
		{
			foreach (UseTimelineFixtureResponsePayload lastUseTimelineFixture in _lastUseTimelineFixtureList)
			{
				string text = userId;
				if (!(lastUseTimelineFixture.userId != text))
				{
					global::Sekai.Mysekai.MysekaiUniqueID uid = global::Sekai.Mysekai.MysekaiUniqueID.Build(lastUseTimelineFixture.fixtureUid);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uid).SetActionSlot(lastUseTimelineFixture.slotId, flag: false);
				}
			}
			int num = _lastUseTimelineFixtureList.RemoveAll((UseTimelineFixtureResponsePayload x) =>
			{
				string text2 = userId;
				return x.userId == text2;
			});
		}

		public void InstantiatePlayerNetworkObject()
		{
			InstantiateNetworkObject(data: new byte[0], scenes: global::Sekai.Mysekai.MysekaiConstants.PLAYER_PREFAB_SCENES, rotate: global::UnityEngine.Quaternion.identity, userId: myUserId, prefabName: "Mysekai/Player/Prefab/MysekaiPlayerView", position: default, scale: global::UnityEngine.Vector3.one, objectType: MultiplayConst.ObjectType.User);
		}

		public void InstantiateNPCNetworkObject(int characterUnitId, int categoryId, int visitCount)
		{
			InstantiateNPCNetworkObject(characterUnitId, categoryId, default, global::UnityEngine.Quaternion.identity, visitCount);
		}

		public void InstantiateNPCNetworkObject(int characterUnitId, int categoryId, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, int visitCount)
		{
			InstantiateNetworkObject(global::Sekai.AssetBundleNames.GetNPCAvatarAssetBandleName(characterUnitId, categoryId), userId: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId.ToString(), data: global::CP.BinarySerializer.Serialize(new NPCMeta
			{
				characterUnitId = characterUnitId,
				categoryId = categoryId,
				visitCount = visitCount
			}), scenes: global::Sekai.Mysekai.MysekaiConstants.PLAYER_PREFAB_SCENES, position: position, rotate: rotation, scale: global::UnityEngine.Vector3.one, objectType: MultiplayConst.ObjectType.Npc);
		}

		public void SendPlayerActionState(global::Sekai.Mysekai.PlayerActionState state)
		{
			MyPlayer.Property.ClearSendData();
			MyPlayer.Property.AddSendData("A_STATE", (int)state);
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		public void SendPlayerActionSubState(global::Sekai.Mysekai.PlayerActionState state)
		{
			MyPlayer.Property.ClearSendData();
			MyPlayer.Property.AddSendData("A_SUB_STATE", (int)state);
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		public void SendPlayerAvatarUpdated()
		{
			global::Sekai.UserAvatar avatar = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatar;
			MyPlayer.Property.ClearSendData();
			MyPlayer.Property.AddSendData("A_CID", ((int?)avatar.avatarCostumeId).HasValue ? avatar.avatarCostumeId.Value : 0);
			MyPlayer.Property.AddSendData("A_SCID", ((int?)avatar.avatarSkinColorId).HasValue ? avatar.avatarSkinColorId.Value : 0);
			MyPlayer.Property.AddSendData("A_AID", ((int?)avatar.avatarAccessoryId).HasValue ? avatar.avatarAccessoryId.Value : 0);
			MyPlayer.Property.AddSendData("A_CDID", ((int?)avatar.avatarCoordinateId).HasValue ? avatar.avatarCoordinateId.Value : 0);
			SendPlayerProperty(MyPlayer, shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		public void SendPlayerActionState(int id)
		{
			MyPlayer.Property.ClearSendData();
			MyPlayer.Property.AddSendData("A_MID", id);
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		public void SendPlayerStatusIconType(PlayerPropertyConst.PlayerStatusIconType playerStatusIconType)
		{
			OnChangePlayerStatusIconType?.Invoke(MyPlayer.UserId, playerStatusIconType);
			MyPlayer.Property.ClearSendData();
			MyPlayer.Property.AddSendData("PLAYER_STATUS_ICON_TYPE", (int)playerStatusIconType);
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		public void SendPlayerPlace(global::Sekai.MysekaiSiteType place)
		{
			MyPlayer.Property.ClearSendData();
			MyPlayer.Property.AddSendData("PLACE", (int)place);
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		protected override void OnPlayerPropertyChanged(global::CP.Realtime.Player target, global::System.Collections.Generic.HashSet<string> changeProps)
		{
			base.OnPlayerPropertyChanged(target, changeProps);
			if (changeProps.Contains("NPC_AVATAR_AI_TALK_DATA") && MysekaiOwnerId != myUserId)
			{
				MysekaiNPCAvatarAITalkPayloadDictionary obj = target.Property.Get<MysekaiNPCAvatarAITalkPayloadDictionary>("NPC_AVATAR_AI_TALK_DATA");
				OnReceiveNPCAITalkData?.Invoke(obj);
			}
			if (changeProps.Contains("NPC_AVATAR_TALK_ID_LIST") && MysekaiOwnerId != myUserId)
			{
				NPCTalkDataChangedPayload payload = target.Property.Get<NPCTalkDataChangedPayload>("NPC_AVATAR_TALK_ID_LIST");
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnReceiveNPCTalkDataChanges(payload);
			}
			if (changeProps.Contains("A_STATE") && target.UserId != MyPlayer.UserId && _isSyncPlayer)
			{
				int num = target.Property.Get("A_STATE", 0);
				global::System.Action<string, global::Sekai.Mysekai.PlayerActionState> onPlayerChangeActionState = OnPlayerChangeActionState;
				if (num == 1)
				{
					onPlayerChangeActionState?.Invoke(target.UserId, global::Sekai.Mysekai.PlayerActionState.AutoMove);
				}
				else
				{
					onPlayerChangeActionState?.Invoke(target.UserId, (global::Sekai.Mysekai.PlayerActionState)num);
				}
			}
			if (changeProps.Contains("A_SUB_STATE") && target.UserId != MyPlayer.UserId && _isSyncPlayer)
			{
				int arg = target.Property.Get("A_SUB_STATE", 0);
				OnPlayerChangeActionSubState?.Invoke(target.UserId, (global::Sekai.Mysekai.PlayerActionState)arg);
			}
			if (changeProps.Contains("PLAYER_STATUS_ICON_TYPE"))
			{
				int arg2 = target.Property.Get("PLAYER_STATUS_ICON_TYPE", 0);
				OnChangePlayerStatusIconType?.Invoke(target.UserId, (PlayerPropertyConst.PlayerStatusIconType)arg2);
			}
			if (changeProps.Contains("PLACE"))
			{
				int arg3 = target.Property.Get("PLACE", 0);
				OnPlayerChangePlace?.Invoke(target.UserId, (global::Sekai.MysekaiSiteType)arg3);
			}
			if (changeProps.Contains("A_MID"))
			{
				int avatarMotionId = target.Property.Get("A_MID", 0);
				global::Sekai.MasterAvatarMotion masterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(avatarMotionId);
				OnUpdateAvatarMotion?.Invoke(target.UserId, masterAvatarMotion);
			}
			if (changeProps.Contains("NPC_OCCURED_FIXTURE_TIMELINE_DATA") && target.UserId != MyPlayer.UserId)
			{
				NPCFixtureTimelineOccuredPayloadDictionary nPCFixtureTimelineOccuredPayloadDictionary = GetNPCFixtureTimelineOccuredPayloadDictionary();
				if (((int?)nPCFixtureTimelineOccuredPayloadDictionary.currentSendCharacterId).HasValue)
				{
					int? currentSendCharacterId = nPCFixtureTimelineOccuredPayloadDictionary.currentSendCharacterId;
					string key = currentSendCharacterId.ToString();
					if (nPCFixtureTimelineOccuredPayloadDictionary.PayloadList.ContainsKey(key) && _isSyncPlayer)
					{
						string key2 = currentSendCharacterId.ToString();
						NPCFixtureTimelineOccuredPayload nPCFixtureTimelineOccuredPayload = nPCFixtureTimelineOccuredPayloadDictionary.PayloadList[key2];
						if (nPCFixtureTimelineOccuredPayload.fixtureTimelineAssetName != null && nPCFixtureTimelineOccuredPayload.fixtureAssetBundleName != null && nPCFixtureTimelineOccuredPayload.fixtureUniqueId != null)
						{
							OnReceiveNPCFixtureTimelineOcuured?.Invoke(nPCFixtureTimelineOccuredPayload, arg2: false);
						}
						else
						{
							OnReceiveNPCFixtureTimelineEndOcuured?.Invoke(nPCFixtureTimelineOccuredPayload);
						}
					}
				}
			}
			if (changeProps.Contains("AVATAR_VISIBLE") && target.UserId != MyPlayer.UserId && _isSyncPlayer)
			{
				global::System.Action<string, bool> onVisibleAvatarChange = OnVisibleAvatarChange;
				if (onVisibleAvatarChange != null)
				{
					onVisibleAvatarChange(arg1: target.UserId, arg2: target.Property.Get("AVATAR_VISIBLE", defaultValue: false));
				}
			}
			if (changeProps.Contains("NPC_AVATAR_SPAWN_FLAGS") && target.UserId != MyPlayer.UserId)
			{
				NpcSpawnFlagsPayload obj2 = target.Property.Get<NpcSpawnFlagsPayload>("NPC_AVATAR_SPAWN_FLAGS");
				OnReceiveNpcSpawnFlagsPayload?.Invoke(obj2);
			}
			if (changeProps.Contains("OCCURED_FIXTURE_TIMELINE_DATA"))
			{
				PlayerFixtureTimelineOccuredPayload playerFixtureTimelineOccuredPayload = target.Property.Get<PlayerFixtureTimelineOccuredPayload>("OCCURED_FIXTURE_TIMELINE_DATA");
				if (playerFixtureTimelineOccuredPayload.userId != null)
				{
					string text = myUserId;
					if (playerFixtureTimelineOccuredPayload.userId != text && _isSyncPlayer)
					{
						if (!playerFixtureTimelineOccuredPayload.isEnd)
						{
							OnReceivePlayerFixtureTimelineOcuured?.Invoke(playerFixtureTimelineOccuredPayload, arg2: false);
						}
						else
						{
							OnReceivePlayerFixtureTimelineEndOcuured?.Invoke(playerFixtureTimelineOccuredPayload);
						}
					}
					if (playerFixtureTimelineOccuredPayload.isEnd)
					{
						RemoveLastUseTimelineFixtureData(playerFixtureTimelineOccuredPayload.userId);
					}
				}
			}
			if (changeProps.Contains("PLAYER_PHOTO_MODE_TRIPOD_DATA") && _isSyncPlayer)
			{
				OnReceivePhotoModeTripodSyncData?.Invoke(target.Property.Get<MysekaiPhotoModeTripodSyncData>("PLAYER_PHOTO_MODE_TRIPOD_DATA"));
			}
		}

		private void OnMessageReceiveStamp(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			if (!(receiveData.uid == myUserId) && _isSyncPlayer)
			{
				int arg = receiveData.GetInt();
				OnReceiveStamp?.Invoke(receiveData.uid, arg);
			}
		}

		public void SendStamp(int stampId)
		{
			SendMessage(2, stampId, global::CP.Realtime.Room.MessageTarget.All);
		}

		public void SendChat(string message)
		{
			chatPayload.Message = message;
			chatPayload.Nickname = MyPlayer.NickName;
			chatPayload.SpeakTime = global::Sekai.TimeUtility.GetCurrentTimestamp();
			SendMessage(3, chatPayload, global::CP.Realtime.Room.MessageTarget.All, true);
		}

		private void OnMessageReceiveChat(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			if (_isSyncPlayer)
			{
				chatPayload = receiveData.GetObject<LobbyChatData>();
				global::System.Action<string, string, string, long> onReceiveChat = OnReceiveChat;
				if (onReceiveChat != null)
				{
					LobbyChatData lobbyChatData = chatPayload;
					onReceiveChat(receiveData.uid, arg3: lobbyChatData.Message, arg4: lobbyChatData.SpeakTime, arg2: lobbyChatData.Nickname);
				}
			}
		}

		protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
		{
			try
			{
				if (cmd <= 8020)
				{
					switch (cmd)
					{
					case 8010u:
					case 8020u:
					{
						int num = ExtractReceivedBuffers(payload);
						if (num < 1)
						{
							return;
						}
						int num2 = 0;
						while (true)
						{
							OnNetworkObjectInstatiateInternal(_receiveBufferList[num2].Buffer);
							if (num == num2 + 1)
							{
								break;
							}
							num2++;
						}
						return;
					}
					case 20u:
					{
						string migrateRoomId = _migrateRoomId;
						IsRoomMigration = false;
						if (!migrateRoomId.IsNullOrEmpty())
						{
							RoomId = (_roomID = _migrateRoomId);
						}
						_migrateRoomId = null;
						return;
					}
					}
				}
				else if (cmd <= 8060)
				{
					switch (cmd)
					{
					case 8060u:
					{
						int num5 = ExtractReceivedBuffers(payload);
						if (num5 < 1)
						{
							return;
						}
						int num6 = 0;
						while (true)
						{
							UpdatedMysekaiSiteLayoutResponce updatedMysekaiSiteLayoutResponce = global::CP.BinarySerializer.Deserialize<UpdatedMysekaiSiteLayoutResponce>(_receiveBufferList[num6].Buffer);
							OnUpdatedMysekaiSiteLayout?.Invoke(updatedMysekaiSiteLayoutResponce.mysekaiSiteId);
							if (num5 == num6 + 1)
							{
								break;
							}
							num6++;
						}
						return;
					}
					case 8030u:
					{
						int num3 = ExtractReceivedBuffers(payload);
						if (num3 < 1)
						{
							return;
						}
						int num4 = 0;
						while (true)
						{
							global::CP.Realtime.SyncTransformData data = global::CP.BinarySerializer.Deserialize<global::CP.Realtime.SyncTransformData>(_receiveBufferList[num4].Buffer);
							if (spawnNetworkObjects.ContainsKey(data.viewId))
							{
								spawnNetworkObjects[data.viewId].view.OnPush(8030u, data);
							}
							if (num3 == num4 + 1)
							{
								break;
							}
							num4++;
						}
						return;
					}
					}
				}
				else
				{
					switch (cmd)
					{
					case 8110u:
						return;
					case 8070u:
					{
						if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.CurrentState == global::Sekai.Mysekai.PlayerActionState.Talk && global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiTalk))
						{
							global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.Mysekai.ScreenLayerMysekaiTalk>(global::Sekai.MenuScreenType.MysekaiTalk).SkipEvent?.Invoke();
						}
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Disconnect();
						global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, null, "MSG_KICKOUT_DIALOG_TEXT", "WORD_OK", () =>
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.JoinMysekai().Forget();
						}, global::Sekai.DisplayLayerType.Layer_Overlay);
						return;
					}
					}
				}
				base.OnPush(ver, cmd, payload, reliable: false);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
		{
			base.OnResponse(ver, cmd, status, payload, reliable: false);
			if (cmd == 8050)
			{
				if (status == 1)
				{
					RoomSynced(payload, global::CP.Realtime.Room.RoomSyncType.Simple);
					return;
				}
				Reset();
				ExecuteOnRoomSyncErrorHandler();
			}
		}

		protected override void RoomSynced(byte[] msg, global::CP.Realtime.Room.RoomSyncType syncType)
		{
			try
			{
				CurrentJoinStatus = global::CP.Realtime.Room.JoinStatus.Joined;
				switch (syncType)
				{
				case global::CP.Realtime.Room.RoomSyncType.Simple:
				{
					global::CP.Realtime.RoomSyncDataMinimal data2 = global::CP.BinarySerializer.Deserialize<global::CP.Realtime.RoomSyncDataMinimal>(msg);
					SetupRoomSyncData(ref data2, global::CP.Realtime.Room.SyncReason.Join, needsValidateUserIndex: false);
					break;
				}
				case global::CP.Realtime.Room.RoomSyncType.All:
				{
					global::CP.Realtime.RoomSyncData data = global::CP.BinarySerializer.Deserialize<global::CP.Realtime.RoomSyncData>(msg);
					_roomID = data.roomId;
					RoomId = data.roomId;
					bool flag = SetupRoomSyncData(ref data, global::CP.Realtime.Room.SyncReason.Join);
					break;
				}
				}
				ExecuteOnRoomSyncCompleteHandler();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected override void OnRestorePlayer(string userId)
		{
			base.OnRestorePlayer(userId);
			global::CP.Realtime.Player player = GetPlayer(userId);
			OnPlayerRestored?.Invoke(player);
		}

		public void SendUpdateMysekaiSiteLayout(int mysekaiSiteId)
		{
			byte[] payload = global::CP.BinarySerializer.Serialize(new UpdatedMysekaiSiteLayoutRequest
			{
				mysekaiSiteId = mysekaiSiteId
			});
			Protocol.RSend(CmdVersion, 8060u, payload);
		}

		protected override void OnLeavePlayer(string userId)
		{
			if (userId == MysekaiOwnerId && userId != myPlayer.UserId)
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _npcLeaveCancellationTokenSource);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnLeaveOwnerNotice(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.MysekaiUserName);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.DestroySpawnedNPC(_npcLeaveCancellationTokenSource.Token).Forget();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.RepeatMysekaiOwnerJoinCheckWithInterval().Forget();
				global::Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI();
			}
			if (cachedAvatarInfo.ContainsKey(userId))
			{
				bool flag = cachedAvatarInfo.Remove(userId);
			}
			if (cachedPlayerInfo.ContainsKey(userId))
			{
				bool flag2 = cachedPlayerInfo.Remove(userId);
			}
			foreach (global::Sekai.Mysekai.NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.IsPlayerTalkingToNpc(nPC.CharacterUnitId, userId))
				{
					nPC.SetEnableSyncTransformRotate(enable: true);
				}
			}
			RemoveLastUseTimelineFixtureData(userId);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.ForceRemoveTalkingNPCData(userId);
		}

		public void SendToActionPeer(string userId, PeerMessageData.MessageType messageType, bool reliable = true)
		{
			_peerMessagePayload.messageType = messageType;
			_peerMessagePayload.targetUserId = userId;
			SendMessage(1, _peerMessagePayload, global::CP.Realtime.Room.MessageTarget.All, reliable);
		}

		private void OnMessageReceivePeerAction(ref global::CP.Realtime.MessagePacketData receiveData)
		{
			try
			{
				_peerMessagePayload = receiveData.GetObject<PeerMessageData>();
				if (!(_peerMessagePayload.targetUserId == myUserId))
				{
					return;
				}
				switch (_peerMessagePayload.messageType)
				{
				case PeerMessageData.MessageType.UpdateFriend:
					
					break;
				case PeerMessageData.MessageType.CheckFriend:
					
					break;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void SendNPCStateChangesMessage(string userId, int characterId, global::Sekai.Mysekai.NPCActionStateType stateType)
		{
			_npcStateChangedPayload = new NPCStateChangedPayload
			{
				CharacterId = characterId,
				CharacterStateType = (int)stateType
			};
			SendMessage(4, _npcStateChangedPayload, global::CP.Realtime.Room.MessageTarget.All, true);
		}

		public void SendNPCTalkDataMessage(string userId, int[] talkIds)
		{
			_npcTalkDataChangedPayload.TalkIds = talkIds;
			SendMessage(5, _npcTalkDataChangedPayload, global::CP.Realtime.Room.MessageTarget.All, true);
		}

		public void SendNPCFixtureTimelineOccuredMessage(string assetBundleName, string assetName, global::Sekai.Mysekai.MysekaiUniqueID fixtureUniqueId, int[] characterIds, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateData, NPCAvatarAITalkDataPayload npcAvatarAITalkDataPayload, bool isImmediatelyPlayTimeline)
		{
			NPCFixtureTimelineOccuredPayloadDictionary nPCFixtureTimelineOccuredPayloadDictionary = GetNPCFixtureTimelineOccuredPayloadDictionary();
			global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload> dictionary = ((nPCFixtureTimelineOccuredPayloadDictionary.PayloadList == null) ? new global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload>() : nPCFixtureTimelineOccuredPayloadDictionary.PayloadList);
			string fixtureUniqueId2 = fixtureUniqueId.ToString();
			string[] characterUnitIds = characterIds.Select((int characterUnitId) => ((int)characterUnitId).ToString()).ToArray();
			FixtureNpcActionLocateData[] characterAndLocatorNumbers = fixtureNpcActionLocateData.ToArray();
			string userId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId;
			int num = characterIds.FirstOrDefault();
			string key = num.ToString();
			if (dictionary == null)
			{
				throw new global::System.NullReferenceException();
			}
			dictionary[key] = new NPCFixtureTimelineOccuredPayload
			{
				fixtureAssetBundleName = assetBundleName,
				fixtureTimelineAssetName = assetName,
				fixtureUniqueId = fixtureUniqueId2,
				characterUnitIds = characterUnitIds,
				characterAndLocatorNumbers = characterAndLocatorNumbers,
				isImmediatelyPlayTimeline = isImmediatelyPlayTimeline,
				userId = userId
			};
			int? num2 = null;
			num2 = num;
			MysekaiNPCAvatarAITalkPayloadDictionary sendingNpcAvatarAITalkPayloadDictionary = _sendingNpcAvatarAITalkPayloadDictionary;
			if (sendingNpcAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary == null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload> npcAvatarAITalkDictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload>();
				_sendingNpcAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary = npcAvatarAITalkDictionary;
				sendingNpcAvatarAITalkPayloadDictionary = _sendingNpcAvatarAITalkPayloadDictionary;
			}
			sendingNpcAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary[num] = npcAvatarAITalkDataPayload;
			MyPlayer.Property.ClearSendData();
			MyPlayer.Property.AddSendData("NPC_OCCURED_FIXTURE_TIMELINE_DATA", new NPCFixtureTimelineOccuredPayloadDictionary
			{
				PayloadList = dictionary,
				currentSendCharacterId = num2
			});
			MyPlayer.Property.AddSendData("NPC_AVATAR_AI_TALK_DATA", _sendingNpcAvatarAITalkPayloadDictionary);
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
			MarkAITalkDataDictionarySent();
		}

		public void SendPlayerFixtureTimelineOccuredMessage(string userId, string assetBundleName, FixturePlayerActionLocateData fixturePlayerActionLocateData, global::Sekai.Mysekai.MysekaiUniqueID fixtureUniqueId)
		{
			_playerFixtureTimelineOccuredPayload.fixtureAssetBundleName = assetBundleName;
			_playerFixtureTimelineOccuredPayload.locateData = fixturePlayerActionLocateData;
			string fixtureUniqueId2 = fixtureUniqueId.ToString();
			_playerFixtureTimelineOccuredPayload.fixtureUniqueId = fixtureUniqueId2;
			_playerFixtureTimelineOccuredPayload.userId = userId;
			_playerFixtureTimelineOccuredPayload.isEnd = false;
			MyPlayer.Property.ClearSendData();
			global::CP.Realtime.Player player = MyPlayer;
			PlayerFixtureTimelineOccuredPayload playerFixtureTimelineOccuredPayload = _playerFixtureTimelineOccuredPayload;
			player.Property.AddSendData("OCCURED_FIXTURE_TIMELINE_DATA", playerFixtureTimelineOccuredPayload);
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		public void SendPlayerPhotoModeTripodMessage(bool isActive, string userId, global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 rotation)
		{
			global::CP.Realtime.Vec3D vec3D = default;
			vec3D = new global::CP.Realtime.Vec3D(position.x, position.y, position.z);
			global::CP.Realtime.Vec3D vec3D2 = default;
			vec3D2 = new global::CP.Realtime.Vec3D(rotation.x, rotation.y, rotation.z);
			_mysekaiPhotoModeTripodSyncData.isActive = isActive;
			_mysekaiPhotoModeTripodSyncData.userId = userId;
			_mysekaiPhotoModeTripodSyncData.position = vec3D;
			_mysekaiPhotoModeTripodSyncData.rotation = vec3D2;
			MyPlayer.Property.ClearSendData();
			global::CP.Realtime.Player player = MyPlayer;
			MysekaiPhotoModeTripodSyncData mysekaiPhotoModeTripodSyncData = _mysekaiPhotoModeTripodSyncData;
			player.Property.AddSendData("PLAYER_PHOTO_MODE_TRIPOD_DATA", mysekaiPhotoModeTripodSyncData);
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		public void SendPlayerFixtureTimelineLoopEndOccuredMessage(string userId, string fixtureUniqueId)
		{
			_playerFixtureTimelineOccuredPayload.fixtureAssetBundleName = null;
			_playerFixtureTimelineOccuredPayload.fixtureUniqueId = fixtureUniqueId;
			_playerFixtureTimelineOccuredPayload.userId = userId;
			_playerFixtureTimelineOccuredPayload.isEnd = true;
			MyPlayer.Property.ClearSendData();
			global::CP.Realtime.Player player = MyPlayer;
			PlayerFixtureTimelineOccuredPayload playerFixtureTimelineOccuredPayload = _playerFixtureTimelineOccuredPayload;
			player.Property.AddSendData("OCCURED_FIXTURE_TIMELINE_DATA", playerFixtureTimelineOccuredPayload);
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		public void SendPlayerGimmickFixtureOccuredMessage(string userId, global::Sekai.Mysekai.MysekaiUniqueID fixtureUniqueId, string triggerName)
		{
			string fixtureUniqueId2 = fixtureUniqueId.ToString();
			_playerFixtureGimmickOccuredPayload = new PlayerFixtureGimmickOccuredPayload
			{
				fixtureUniqueId = fixtureUniqueId2,
				userId = userId,
				triggerName = triggerName
			};
			SendMessage(6, _playerFixtureGimmickOccuredPayload, global::CP.Realtime.Room.MessageTarget.All, true);
		}

		public void SendChangeRoomBGM()
		{
			roomProperty.ClearSendData();
			roomProperty.AddSendData("mysekaiMusicPlayList", global::Sekai.Mysekai.MysekaiBGMSelectUtility.ConvertMusicPlaySettingsToFixtureSettingList());
			SendRoomProperty(immediateSelf: false, reliable: true);
		}

		public void SendMysekaiRoomMigrate(string roomId)
		{
			_mysekaiRoomMigratePayload.roomId = roomId;
			SendMessage(7, _mysekaiRoomMigratePayload, global::CP.Realtime.Room.MessageTarget.All, true);
		}

		public void SendNPCAITalkData(int characterId, NPCAvatarAITalkDataPayload data)
		{
			if (data != null && !(MysekaiOwnerId != myUserId))
			{
				MysekaiNPCAvatarAITalkPayloadDictionary sendingNpcAvatarAITalkPayloadDictionary = _sendingNpcAvatarAITalkPayloadDictionary;
				if (sendingNpcAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary == null)
				{
					global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload> npcAvatarAITalkDictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload>();
					_sendingNpcAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary = npcAvatarAITalkDictionary;
					sendingNpcAvatarAITalkPayloadDictionary = _sendingNpcAvatarAITalkPayloadDictionary;
				}
				sendingNpcAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary[characterId] = data;
				global::System.Collections.Generic.Dictionary<int, global::System.DateTime> lastSendTimeDictionary = _lastSendTimeDictionary;
				_isAITalkDataDirty = true;
				bool flag = lastSendTimeDictionary.TryAdd(characterId, _lastDictionarySendTime);
				if ((global::System.DateTime.Now - _lastSendTimeDictionary[characterId]).TotalSeconds < 1.0)
				{
					ScheduleAITalkDataTrailingSend();
				}
				else
				{
					SendAITalkDataDictionary();
				}
			}
		}

		public void RemoveNPCAITalkData(int characterId)
		{
			if (MysekaiOwnerId != myUserId)
			{
				return;
			}
			MysekaiNPCAvatarAITalkPayloadDictionary sendingNpcAvatarAITalkPayloadDictionary = _sendingNpcAvatarAITalkPayloadDictionary;
			if (sendingNpcAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary != null && sendingNpcAvatarAITalkPayloadDictionary.npcAvatarAITalkDictionary.Remove(characterId))
			{
				global::System.Collections.Generic.Dictionary<int, global::System.DateTime> lastSendTimeDictionary = _lastSendTimeDictionary;
				_isAITalkDataDirty = true;
				bool flag = lastSendTimeDictionary.TryAdd(characterId, _lastDictionarySendTime);
				if ((global::System.DateTime.Now - _lastSendTimeDictionary[characterId]).TotalSeconds < 1.0)
				{
					ScheduleAITalkDataTrailingSend();
				}
				else
				{
					SendAITalkDataDictionary();
				}
			}
		}

		private void SendAITalkDataDictionary()
		{
			if (MyPlayer != null)
			{
				MyPlayer.Property.ClearSendData();
				MyPlayer.Property.AddSendData("NPC_AVATAR_AI_TALK_DATA", _sendingNpcAvatarAITalkPayloadDictionary);
				SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
				MarkAITalkDataDictionarySent();
			}
		}

		private void MarkAITalkDataDictionarySent()
		{
			global::System.DateTime now = global::System.DateTime.Now;
			global::System.Collections.Generic.Dictionary<int, global::System.DateTime> lastSendTimeDictionary = _lastSendTimeDictionary;
			_lastDictionarySendTime = now;
			foreach (int item in new global::System.Collections.Generic.List<int>(lastSendTimeDictionary.Keys))
			{
				_lastSendTimeDictionary[item] = now;
			}
			_isAITalkDataDirty = false;
		}

		private void ScheduleAITalkDataTrailingSend()
		{
			if (!_isAITalkDataTrailingSendScheduled)
			{
				_isAITalkDataTrailingSendScheduled = true;
				SendAITalkDataTrailingAsync().Forget();
			}
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CSendAITalkDataTrailingAsync_003Ed__89))]
		private global::Cysharp.Threading.Tasks.UniTaskVoid SendAITalkDataTrailingAsync()
		{
			_003CSendAITalkDataTrailingAsync_003Ed__89 stateMachine = default;
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return default;
		}

		public void SendNPCTalkDataChangedPayload(int[] talkIds)
		{
			_npcTalkDataChangedPayload.TalkIds = talkIds;
			MyPlayer.Property.ClearSendData();
			MyPlayer.Property.AddSendData("NPC_AVATAR_TALK_ID_LIST", _npcTalkDataChangedPayload);
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		public PlayerInfoData GetPlayerInfo(global::Sekai.Mysekai.PlayerAvatarPresenter player)
		{
			PlayerInfoData playerInfoData;
			if (player != null)
			{
				if (cachedPlayerInfo.ContainsKey(player.UserId))
				{
					return cachedPlayerInfo[player.UserId];
				}
				playerInfoData = new PlayerInfoData();
				RoomUserBasicInfo roomUserBasicInfo = GetPlayer(player.UserId).Property.Get<RoomUserBasicInfo>("BASIC_INFO");
				playerInfoData.IsTranining = roomUserBasicInfo.IsTraining;
				int cardId = roomUserBasicInfo.CardId;
				int cardLevel = roomUserBasicInfo.CardLevel;
				int cardMasterRank = roomUserBasicInfo.CardMasterRank;
				int totalPowerIncludeBuff = roomUserBasicInfo.TotalPowerIncludeBuff;
				playerInfoData.CardId = cardId;
				playerInfoData.CardLevel = cardLevel;
				playerInfoData.CardMRank = cardMasterRank;
				playerInfoData.TotalPower = totalPowerIncludeBuff;
				playerInfoData.DefaultImage = roomUserBasicInfo.DefaultImage;
				playerInfoData.MainHonor = roomUserBasicInfo.MainHonor;
				playerInfoData.SubHonors = roomUserBasicInfo.SubHonors;
				cachedPlayerInfo.Add(player.UserId, playerInfoData);
			}
			else
			{
				playerInfoData = new PlayerInfoData();
			}
			return playerInfoData;
		}

		public MysekaiNPCAvatarAITalkPayloadDictionary GetMysekaiNPCAvatarAITalkPayloadDictionary()
		{
			if (MysekaiOwnerId == myUserId)
			{
				return _sendingNpcAvatarAITalkPayloadDictionary;
			}
			return GetPlayer(MysekaiOwnerId)?.Property.Get<MysekaiNPCAvatarAITalkPayloadDictionary>("NPC_AVATAR_AI_TALK_DATA") ?? default(MysekaiNPCAvatarAITalkPayloadDictionary);
		}

		public PlayerFixtureTimelineOccuredPayload GetPlayerFixtureTimelineOccuredPayload(global::Sekai.Mysekai.PlayerAvatarPresenter player)
		{
			string fixtureAssetBundleName;
			string fixtureUniqueId;
			string userId;
			int index;
			int slotId;
			string assetName;
			bool isEnd;
			if (player != null)
			{
				global::CP.Realtime.Player player2 = GetPlayer(player.UserId);
				if (player2 == null)
				{
					fixtureAssetBundleName = null;
					fixtureUniqueId = null;
					userId = null;
					index = 0;
					slotId = 0;
					assetName = null;
					isEnd = false;
				}
				else
				{
					global::CP.Realtime.PlayerProperty property = player2.Property;
					if (property == null)
					{
						throw new global::System.NullReferenceException();
					}
					PlayerFixtureTimelineOccuredPayload playerFixtureTimelineOccuredPayload = property.Get<PlayerFixtureTimelineOccuredPayload>("OCCURED_FIXTURE_TIMELINE_DATA");
					string fixtureAssetBundleName2 = playerFixtureTimelineOccuredPayload.fixtureAssetBundleName;
					string fixtureUniqueId2 = playerFixtureTimelineOccuredPayload.fixtureUniqueId;
					string userId2 = playerFixtureTimelineOccuredPayload.userId;
					int index2 = playerFixtureTimelineOccuredPayload.locateData.index;
					int slotId2 = playerFixtureTimelineOccuredPayload.locateData.slotId;
					string assetName2 = playerFixtureTimelineOccuredPayload.locateData.assetName;
					isEnd = playerFixtureTimelineOccuredPayload.isEnd;
					assetName = assetName2;
					slotId = slotId2;
					index = index2;
					userId = userId2;
					fixtureUniqueId = fixtureUniqueId2;
					fixtureAssetBundleName = fixtureAssetBundleName2;
				}
			}
			else
			{
				fixtureAssetBundleName = null;
				fixtureUniqueId = null;
				userId = null;
				index = 0;
				slotId = 0;
				assetName = null;
				isEnd = false;
			}
			return new PlayerFixtureTimelineOccuredPayload
			{
				fixtureAssetBundleName = fixtureAssetBundleName,
				fixtureUniqueId = fixtureUniqueId,
				userId = userId,
				locateData = 
				{
					index = index,
					slotId = slotId,
					assetName = assetName
				},
				isEnd = isEnd
			};
		}

		private NPCFixtureTimelineOccuredPayloadDictionary GetNPCFixtureTimelineOccuredPayloadDictionary()
		{
			global::CP.Realtime.Player player = GetPlayer(MysekaiOwnerId);
			int? currentSendCharacterId;
			global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload> payloadList2;
			if (player != null)
			{
				NPCFixtureTimelineOccuredPayloadDictionary nPCFixtureTimelineOccuredPayloadDictionary = player.Property.Get<NPCFixtureTimelineOccuredPayloadDictionary>("NPC_OCCURED_FIXTURE_TIMELINE_DATA");
				global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload> payloadList = nPCFixtureTimelineOccuredPayloadDictionary.PayloadList;
				currentSendCharacterId = nPCFixtureTimelineOccuredPayloadDictionary.currentSendCharacterId;
				payloadList2 = payloadList;
			}
			else
			{
				currentSendCharacterId = null;
				payloadList2 = null;
			}
			return new NPCFixtureTimelineOccuredPayloadDictionary
			{
				PayloadList = payloadList2,
				currentSendCharacterId = currentSendCharacterId
			};
		}

		public NPCFixtureTimelineOccuredPayload GetNPCFixtureTimelineOccuredPayload(global::Sekai.Mysekai.NPCAvatarPresenter npc)
		{
			NPCFixtureTimelineOccuredPayloadDictionary nPCFixtureTimelineOccuredPayloadDictionary = GetPlayer(MysekaiOwnerId).Property.Get<NPCFixtureTimelineOccuredPayloadDictionary>("NPC_OCCURED_FIXTURE_TIMELINE_DATA");
			string fixtureAssetBundleName;
			string fixtureTimelineAssetName;
			string fixtureUniqueId;
			string[] characterUnitIds;
			FixtureNpcActionLocateData[] characterAndLocatorNumbers;
			bool isImmediatelyPlayTimeline;
			string userId;
			if (nPCFixtureTimelineOccuredPayloadDictionary.PayloadList == null)
			{
				fixtureAssetBundleName = null;
				fixtureTimelineAssetName = null;
				fixtureUniqueId = null;
				characterUnitIds = null;
				characterAndLocatorNumbers = null;
				isImmediatelyPlayTimeline = false;
				userId = null;
			}
			else
			{
				if (nPCFixtureTimelineOccuredPayloadDictionary.PayloadList.Count == 0)
				{
					fixtureAssetBundleName = null;
					fixtureTimelineAssetName = null;
					fixtureUniqueId = null;
					characterUnitIds = null;
					characterAndLocatorNumbers = null;
					isImmediatelyPlayTimeline = false;
					userId = null;
					return new NPCFixtureTimelineOccuredPayload
					{
						fixtureAssetBundleName = fixtureAssetBundleName,
						fixtureTimelineAssetName = fixtureTimelineAssetName,
						fixtureUniqueId = fixtureUniqueId,
						characterUnitIds = characterUnitIds,
						characterAndLocatorNumbers = characterAndLocatorNumbers,
						isImmediatelyPlayTimeline = isImmediatelyPlayTimeline,
						userId = userId
					};
				}
				string key = npc.CharacterUnitId.ToString();
				if (!nPCFixtureTimelineOccuredPayloadDictionary.PayloadList.ContainsKey(key))
				{
					fixtureAssetBundleName = null;
					fixtureTimelineAssetName = null;
					fixtureUniqueId = null;
					characterUnitIds = null;
					characterAndLocatorNumbers = null;
					isImmediatelyPlayTimeline = false;
					userId = null;
					return new NPCFixtureTimelineOccuredPayload
					{
						fixtureAssetBundleName = fixtureAssetBundleName,
						fixtureTimelineAssetName = fixtureTimelineAssetName,
						fixtureUniqueId = fixtureUniqueId,
						characterUnitIds = characterUnitIds,
						characterAndLocatorNumbers = characterAndLocatorNumbers,
						isImmediatelyPlayTimeline = isImmediatelyPlayTimeline,
						userId = userId
					};
				}
				string key2 = npc.CharacterUnitId.ToString();
				NPCFixtureTimelineOccuredPayload nPCFixtureTimelineOccuredPayload = nPCFixtureTimelineOccuredPayloadDictionary.PayloadList[key2];
				string fixtureAssetBundleName2 = nPCFixtureTimelineOccuredPayload.fixtureAssetBundleName;
				string fixtureTimelineAssetName2 = nPCFixtureTimelineOccuredPayload.fixtureTimelineAssetName;
				string fixtureUniqueId2 = nPCFixtureTimelineOccuredPayload.fixtureUniqueId;
				string[] characterUnitIds2 = nPCFixtureTimelineOccuredPayload.characterUnitIds;
				FixtureNpcActionLocateData[] characterAndLocatorNumbers2 = nPCFixtureTimelineOccuredPayload.characterAndLocatorNumbers;
				bool isImmediatelyPlayTimeline2 = nPCFixtureTimelineOccuredPayload.isImmediatelyPlayTimeline;
				userId = nPCFixtureTimelineOccuredPayload.userId;
				isImmediatelyPlayTimeline = isImmediatelyPlayTimeline2;
				characterAndLocatorNumbers = characterAndLocatorNumbers2;
				characterUnitIds = characterUnitIds2;
				fixtureUniqueId = fixtureUniqueId2;
				fixtureTimelineAssetName = fixtureTimelineAssetName2;
				fixtureAssetBundleName = fixtureAssetBundleName2;
			}
			return new NPCFixtureTimelineOccuredPayload
			{
				fixtureAssetBundleName = fixtureAssetBundleName,
				fixtureTimelineAssetName = fixtureTimelineAssetName,
				fixtureUniqueId = fixtureUniqueId,
				characterUnitIds = characterUnitIds,
				characterAndLocatorNumbers = characterAndLocatorNumbers,
				isImmediatelyPlayTimeline = isImmediatelyPlayTimeline,
				userId = userId
			};
		}

		public MysekaiPhotoModeTripodSyncData GetPhotoModeTripodSyncData(global::Sekai.Mysekai.PlayerAvatarPresenter player)
		{
			float z;
			float y;
			float x;
			global::CP.Realtime.Vec3D position;
			string userId;
			bool isActive;
			if (player != null)
			{
				global::CP.Realtime.Player player2 = GetPlayer(player.UserId);
				if (player2 == null)
				{
					z = 0f;
					y = 0f;
					x = 0f;
					position = default;
					userId = null;
					isActive = false;
				}
				else
				{
					global::CP.Realtime.PlayerProperty property = player2.Property;
					if (property == null)
					{
						throw new global::System.NullReferenceException();
					}
					MysekaiPhotoModeTripodSyncData mysekaiPhotoModeTripodSyncData = property.Get<MysekaiPhotoModeTripodSyncData>("PLAYER_PHOTO_MODE_TRIPOD_DATA");
					bool isActive2 = mysekaiPhotoModeTripodSyncData.isActive;
					string userId2 = mysekaiPhotoModeTripodSyncData.userId;
					global::CP.Realtime.Vec3D position2 = mysekaiPhotoModeTripodSyncData.position;
					float x2 = mysekaiPhotoModeTripodSyncData.rotation.x;
					float y2 = mysekaiPhotoModeTripodSyncData.rotation.y;
					z = mysekaiPhotoModeTripodSyncData.rotation.z;
					y = y2;
					x = x2;
					position = position2;
					userId = userId2;
					isActive = isActive2;
				}
			}
			else
			{
				z = 0f;
				y = 0f;
				x = 0f;
				position = default;
				userId = null;
				isActive = false;
			}
			return new MysekaiPhotoModeTripodSyncData
			{
				isActive = isActive,
				userId = userId,
				position = position,
				rotation = 
				{
					x = x,
					y = y,
					z = z
				}
			};
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting GetMusicPlayFixtureSetting(int mysekaiSiteId)
		{
			if (MysekaiMultiplayRoomController.IsOwner())
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMusicPlayFixtureSetting(mysekaiSiteId);
			}
			MysekaiMusicPlayFixtureSettingList mysekaiMusicPlayFixtureSettingList = roomProperty.Get<MysekaiMusicPlayFixtureSettingList>("mysekaiMusicPlayList");
			global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting userMysekaiMusicPlayFixtureSetting;
			if (mysekaiMusicPlayFixtureSettingList.SettingList != null)
			{
				if (mysekaiMusicPlayFixtureSettingList.SettingList.Count == 0)
				{
					userMysekaiMusicPlayFixtureSetting = null;
				}
				else
				{
					global::System.Predicate<global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSetting> match = (MysekaiMusicPlayFixtureSetting x) => mysekaiSiteId == x.mysekaiSiteId;
					int num = mysekaiMusicPlayFixtureSettingList.SettingList.FindIndex(match);
					if (num == -1)
					{
						userMysekaiMusicPlayFixtureSetting = null;
					}
					else
					{
						userMysekaiMusicPlayFixtureSetting = new global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting();
						userMysekaiMusicPlayFixtureSetting.mysekaiSiteId = mysekaiMusicPlayFixtureSettingList.SettingList[num].mysekaiSiteId;
						userMysekaiMusicPlayFixtureSetting.mysekaiMusicRecordId = mysekaiMusicPlayFixtureSettingList.SettingList[num].mysekaiMusicRecordId;
						userMysekaiMusicPlayFixtureSetting.musicVocalId = mysekaiMusicPlayFixtureSettingList.SettingList[num].musicVocalId;
						userMysekaiMusicPlayFixtureSetting.isInstrumental = mysekaiMusicPlayFixtureSettingList.SettingList[num].isInstrumental;
					}
				}
			}
			else
			{
				userMysekaiMusicPlayFixtureSetting = null;
			}
			return userMysekaiMusicPlayFixtureSetting;
		}

		public void SendNpcSpawnFlagsPayload(int[] characterIds, bool npcSpawnFlag, bool showsEffect = true)
		{
			if (MysekaiOwnerId != myUserId)
			{
				return;
			}
			global::CP.Realtime.Player player = GetPlayer(MysekaiOwnerId);
			if (player == null)
			{
				return;
			}
			NpcSpawnFlagsPayload npcSpawnFlagsPayload = player.Property.Get<NpcSpawnFlagsPayload>("NPC_AVATAR_SPAWN_FLAGS");
			global::System.Collections.Generic.Dictionary<int, bool> dictionary = ((npcSpawnFlagsPayload.npcSpawnFlags == null) ? new global::System.Collections.Generic.Dictionary<int, bool>() : npcSpawnFlagsPayload.npcSpawnFlags);
			int num = characterIds.Length;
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
					if (dictionary == null)
					{
						throw new global::System.NullReferenceException();
					}
					dictionary[characterIds[(nint)num2]] = npcSpawnFlag;
					int num4 = characterIds.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			MyPlayer.Property.ClearSendData();
			MyPlayer.Property.AddSendData("NPC_AVATAR_SPAWN_FLAGS", new NpcSpawnFlagsPayload
			{
				npcSpawnFlags = dictionary,
				showsEffect = showsEffect
			});
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		public void SendNpcSpawnFlagPayload(int characterId, bool npcSpawnFlag, bool showsEffect = true)
		{
			if (!(MysekaiOwnerId != myUserId))
			{
				NpcSpawnFlagsPayload npcSpawnFlagsPayload = GetPlayer(MysekaiOwnerId).Property.Get<NpcSpawnFlagsPayload>("NPC_AVATAR_SPAWN_FLAGS");
				global::System.Collections.Generic.Dictionary<int, bool> npcSpawnFlags2;
				global::System.Collections.Generic.Dictionary<int, bool> dictionary;
				if (npcSpawnFlagsPayload.npcSpawnFlags != null)
				{
					global::System.Collections.Generic.Dictionary<int, bool> npcSpawnFlags = npcSpawnFlagsPayload.npcSpawnFlags;
					npcSpawnFlags2 = npcSpawnFlagsPayload.npcSpawnFlags;
					dictionary = npcSpawnFlags;
				}
				else
				{
					dictionary = new global::System.Collections.Generic.Dictionary<int, bool>();
					npcSpawnFlags2 = dictionary;
				}
				dictionary[characterId] = npcSpawnFlag;
				MyPlayer.Property.ClearSendData();
				MyPlayer.Property.AddSendData("NPC_AVATAR_SPAWN_FLAGS", new NpcSpawnFlagsPayload
				{
					npcSpawnFlags = npcSpawnFlags2,
					showsEffect = showsEffect
				});
				SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
			}
		}

		public bool HasNpcSpawned(int characterId)
		{
			global::CP.Realtime.Player player = GetPlayer(MysekaiOwnerId);
			if (!global::CP.GameObjectUtility.IsNull(player))
			{
				NpcSpawnFlagsPayload npcSpawnFlagsPayload = player.Property.Get<NpcSpawnFlagsPayload>("NPC_AVATAR_SPAWN_FLAGS");
				if (npcSpawnFlagsPayload.npcSpawnFlags == null)
				{
					return false;
				}
				if (!npcSpawnFlagsPayload.npcSpawnFlags.ContainsKey(characterId))
				{
					return false;
				}
				return npcSpawnFlagsPayload.npcSpawnFlags[characterId];
			}
			return false;
		}

		protected override void OnRejoinRoom()
		{
			CachedRoomName = RoomId;
			RestoreMyNetworkObjects();
			OnRejoin?.Invoke();
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> RequestSyncRoom(global::CP.Realtime.Room.RoomSyncType syncType, global::System.Threading.CancellationToken ct)
		{
			_initStep = InitializeStep.SyncRoom;
			switch (syncType)
			{
			case global::CP.Realtime.Room.RoomSyncType.Simple:
				Protocol.RSend(CmdVersion, 8050u, emptyPayload);
				break;
			case global::CP.Realtime.Room.RoomSyncType.All:
				Protocol.RSend(CmdVersion, 1012u, emptyPayload);
				break;
			}
			float t = 0f;
			bool result;
			while (true)
			{
				InitializeStep initializeStep = _initStep;
				if ((uint)initializeStep >> 1 << 1 != 2)
				{
					if (!ct.IsCancellationRequested)
					{
						float num = t;
						float deltaTime = global::UnityEngine.Time.deltaTime;
						t = num + deltaTime;
						if (num + deltaTime >= 5f)
						{
							_initStep = InitializeStep.Failed;
							initializeStep = InitializeStep.Failed;
							goto IL_02c5;
						}
						if (!(await global::Cysharp.Threading.Tasks.UniTask.Yield(ct).SuppressCancellationThrow()))
						{
							continue;
						}
					}
					result = false;
					break;
				}
				IL_02c5:
				result = initializeStep != InitializeStep.Failed;
				break;
			}
			return result;
		}

		public void SendNPCTalkRequest(string userId, int characterId)
		{
			_npcTalkRequestPayload.characterId = characterId;
			_npcTalkRequestPayload.userId = userId;
			_npcTalkRequestPayload.isEnd = false;
			SendMessage(8, _npcTalkRequestPayload, global::CP.Realtime.Room.MessageTarget.All, true);
		}

		public void SendNPCTalkResponse(string userId, int characterId, bool talkableNpc)
		{
			if (MysekaiMultiplayRoomController.IsOwner())
			{
				_npcTalkResponsePayload.characterId = characterId;
				_npcTalkResponsePayload.talkableNpc = talkableNpc;
				_npcTalkResponsePayload.userId = userId;
				SendMessage(9, _npcTalkResponsePayload, global::CP.Realtime.Room.MessageTarget.All, true);
			}
		}

		public void SendLastUseTimelineFixtureRequest(string userId, string uid, int slotId)
		{
			_useTimelineFixtureRequestPayload.fixtureUid = uid;
			_useTimelineFixtureRequestPayload.slotId = slotId;
			_useTimelineFixtureRequestPayload.userId = userId;
			SendMessage(11, _useTimelineFixtureRequestPayload, global::CP.Realtime.Room.MessageTarget.All, true);
		}

		public void SendLastUseTimelineFixtureResponse(string userId, string uid, int slotId)
		{
			_useTimelineFixtureResponsePayload.fixtureUid = uid;
			_useTimelineFixtureResponsePayload.slotId = slotId;
			_useTimelineFixtureResponsePayload.userId = userId;
			SendMessage(14, _useTimelineFixtureResponsePayload, global::CP.Realtime.Room.MessageTarget.All, true);
		}

		public void SendNPCTalkEndRequest(string userId, int characterId)
		{
			_npcTalkRequestPayload.characterId = characterId;
			_npcTalkRequestPayload.userId = userId;
			_npcTalkRequestPayload.isEnd = true;
			SendMessage(10, _npcTalkRequestPayload, global::CP.Realtime.Room.MessageTarget.All, true);
		}

		public void SendUseRoomDoor(int siteId, bool isOpen)
		{
			_useRoomDoorPayload.siteId = siteId;
			string userId = myUserId;
			_useRoomDoorPayload.userId = userId;
			_useRoomDoorPayload.isOpen = isOpen;
			SendMessage(12, _useRoomDoorPayload, global::CP.Realtime.Room.MessageTarget.All, true);
		}

		public void SendAvatarVisible(bool isVisible)
		{
			MyPlayer.Property.ClearSendData();
			MyPlayer.Property.AddSendData("AVATAR_VISIBLE", isVisible);
			SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
		}

		public bool HasVisiblePlayer(string playerId)
		{
			return GetPlayer(playerId).Property.Get("AVATAR_VISIBLE", defaultValue: false);
		}

		protected override void OnMemberLeaveInernal(byte[] msg)
		{
			int num = msg.Length;
			if (num < 52)
			{
				return;
			}
			byte[] bytes = global::Diarkis.Lib.Packet.Slice(msg, 52, num + -52);
			string text = global::System.Text.Encoding.UTF8.GetString(bytes);
			DestroySpawnedNetworkObject(text, destroyUser: true, text != MysekaiOwnerId);
			if (players.ContainsKey(text))
			{
				bool flag = players.Remove(text);
			}
			else
			{
				bool flag2 = unknownUserLeaveTime.ContainsKey(text);
				global::System.Collections.Generic.Dictionary<string, float> dictionary = unknownUserLeaveTime;
				float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
				if (flag2)
				{
					dictionary[text] = realtimeSinceStartup;
				}
				else
				{
					dictionary.Add(text, realtimeSinceStartup);
				}
			}
			if (_myUserIds.Contains(text))
			{
				bool flag3 = _myUserIds.Remove(text);
			}
			ExecuteOnLeavePlayerHandler(text);
		}

		public void DestroySpawnedNetworkNPCObject()
		{
			DestroySpawnedNetworkObject(MysekaiOwnerId, destroyUser: false, destroyNpc: true);
		}

		protected override void OnRoomSyncComplete()
		{
			base.OnRoomSyncComplete();
			CachedRoomName = RoomId;
			if (_initStep == InitializeStep.SyncRoom)
			{
				_initStep = InitializeStep.Complete;
			}
		}

		protected override void OnRoomSyncError()
		{
			base.OnRoomSyncError();
			if (_initStep == InitializeStep.SyncRoom)
			{
				_initStep = InitializeStep.Failed;
			}
		}

		protected override void OnEnterPlayer(string userId)
		{
			if (userId == MysekaiOwnerId)
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _npcLeaveCancellationTokenSource);
			}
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
			if (myUserId != MysekaiOwnerId)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
			}
		}

		public void SendAllNPCWarpAndDestroy()
		{
			SendMessage(13, emptyPayload, global::CP.Realtime.Room.MessageTarget.All, true);
		}

		public void SendAllNpcWarpImmediatelyAndDestroy(NpcLeavePayload npcLeavePayload)
		{
			SendMessage(17, global::CP.BinarySerializer.Serialize(npcLeavePayload), global::CP.Realtime.Room.MessageTarget.All, true);
		}

		public override void DestroyNetworkObject(int viewId)
		{
			if (!(myUserId != MysekaiOwnerId))
			{
				byte[] payload = global::CP.BinarySerializer.Serialize(new global::CP.Realtime.ViewIdPayload
				{
					viewId = viewId
				});
				Protocol.RSend(CmdVersion, 8110u, payload);
			}
		}

		public void SendNpcPlace(int characterId, int place)
		{
			if (MysekaiMultiplayRoomController.IsOwner())
			{
				NpcPlacesPayload npcPlacesPayload = GetPlayer(MysekaiOwnerId).Property.Get<NpcPlacesPayload>("NPC_PLACE");
				NpcPlacesPayload data;
				if (npcPlacesPayload.npcPlaces != null)
				{
					data = npcPlacesPayload;
				}
				else
				{
					global::System.Collections.Generic.Dictionary<int, int> npcPlaces = new global::System.Collections.Generic.Dictionary<int, int>();
					NpcPlacesPayload npcPlacesPayload2 = new NpcPlacesPayload
					{
						npcPlaces = npcPlaces
					};
					data = new NpcPlacesPayload
					{
						npcPlaces = npcPlaces
					};
					npcPlacesPayload = npcPlacesPayload2;
				}
				npcPlacesPayload.npcPlaces[characterId] = place;
				MyPlayer.Property.ClearSendData();
				MyPlayer.Property.AddSendData("NPC_PLACE", data);
			}
		}

		public global::System.Collections.Generic.Dictionary<int, int> GetNpcPlace()
		{
			return GetPlayer(MysekaiOwnerId).Property.Get<NpcPlacesPayload>("NPC_PLACE").npcPlaces;
		}

		public void SendTimelineFixtureCancel(int characterUnitId)
		{
			if (MysekaiMultiplayRoomController.IsOwner())
			{
				_npcFixtureTimelineCancelPayload.TargetCharacterUnitId = characterUnitId;
				string userId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId;
				_npcFixtureTimelineCancelPayload.userId = userId;
				SendNPCFixtureTimelineLoopEndOccuredMessage(characterUnitId);
				SendMessage(16, _npcFixtureTimelineCancelPayload, global::CP.Realtime.Room.MessageTarget.All, true);
			}
		}

		public void SendNPCFixtureTimelineLoopEndOccuredMessage(int characterId)
		{
			if (MysekaiMultiplayRoomController.IsOwner())
			{
				NPCFixtureTimelineOccuredPayloadDictionary nPCFixtureTimelineOccuredPayloadDictionary = GetNPCFixtureTimelineOccuredPayloadDictionary();
				global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload> dictionary;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload> dictionary2;
				if (nPCFixtureTimelineOccuredPayloadDictionary.PayloadList != null)
				{
					global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload> payloadList = nPCFixtureTimelineOccuredPayloadDictionary.PayloadList;
					dictionary = nPCFixtureTimelineOccuredPayloadDictionary.PayloadList;
					dictionary2 = payloadList;
				}
				else
				{
					dictionary2 = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload>();
					dictionary = dictionary2;
				}
				int num = characterId;
				if (dictionary2.ContainsKey(num.ToString()))
				{
					bool flag = dictionary.Remove(num.ToString());
				}
				MyPlayer.Property.ClearSendData();
				MyPlayer.Property.AddSendData("NPC_OCCURED_FIXTURE_TIMELINE_DATA", new NPCFixtureTimelineOccuredPayloadDictionary
				{
					PayloadList = dictionary
				});
				SendPlayerProperty(shouldUpdateIndex: false, immediateSelf: true, reliable: true);
			}
		}

		public void SendNpcEmoticon(int characterId, string emotionName, bool isHideEmoticon, bool isPlaySE = true)
		{
			if (MysekaiMultiplayRoomController.IsOwner())
			{
				_npcAvatarEmotionPayload.characterId = characterId;
				_npcAvatarEmotionPayload.emotionName = emotionName;
				_npcAvatarEmotionPayload.isPlaySE = isPlaySE;
				_npcAvatarEmotionPayload.isHide = isHideEmoticon;
				SendMessage(15, _npcAvatarEmotionPayload, global::CP.Realtime.Room.MessageTarget.All, true);
			}
		}

		public void SendNpcPhotoShotCall(int characterId, global::UnityEngine.Vector3 cameraPosition, int seqNo)
		{
			if (MysekaiMultiplayRoomController.IsOwner())
			{
				_npcPhotoShotCallPayload.characterId = characterId;
				global::CP.Realtime.Vec3D vec3D = default;
				vec3D = new global::CP.Realtime.Vec3D(cameraPosition);
				_npcPhotoShotCallPayload.cameraPosition = vec3D;
				_npcPhotoShotCallPayload.seqNo = seqNo;
				int characterId2 = _npcPhotoShotCallPayload.characterId;
				float x = _npcPhotoShotCallPayload.cameraPosition.x;
				float y = _npcPhotoShotCallPayload.cameraPosition.y;
				float z = _npcPhotoShotCallPayload.cameraPosition.z;
				global::CP.Realtime.Vec3D cameraPosition2 = _npcPhotoShotCallPayload.cameraPosition;
				SendMessage(18, new NPCPhotoShotCallPayload
				{
					characterId = characterId2,
					cameraPosition = cameraPosition2,
					seqNo = seqNo
				}, global::CP.Realtime.Room.MessageTarget.All, true);
			}
		}

		public void SetPlayerStateSyncEnabled(bool enabled)
		{
			if (_isSyncPlayer == enabled)
			{
				return;
			}
			_isSyncPlayer = enabled;
			if (!enabled)
			{
				return;
			}
			foreach (global::CP.Realtime.Player value in players.Values)
			{
				int num = value.Property.Get("A_STATE", 0);
				global::System.Action<string, global::Sekai.Mysekai.PlayerActionState> onPlayerChangeActionState = OnPlayerChangeActionState;
				if (num == 1)
				{
					onPlayerChangeActionState?.Invoke(value.UserId, global::Sekai.Mysekai.PlayerActionState.AutoMove);
				}
				else
				{
					onPlayerChangeActionState?.Invoke(value.UserId, (global::Sekai.Mysekai.PlayerActionState)num);
				}
			}
		}
	}
}
