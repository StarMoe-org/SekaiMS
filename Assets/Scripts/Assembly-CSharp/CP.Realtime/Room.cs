using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Diarkis.Lib;
using Diarkis.Modules;
using MessagePack;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CP.Realtime
{
	public class Room : Diarkis.Modules.Room, IProtocolProvider
	{
		public delegate void MessageReceiverHandler(ref MessagePacketData packetData);

		public enum MessageTarget
		{
			All,
			Others
		}

		public enum JoinPattern
		{
			Create,
			DirectJoin,
			RandomJoin,
			MatchingMove,
			DirectMove,
			Recreate,
			Custom
		}

		public enum RoomSyncType
		{
			All,
			Simple
		}

		public enum JoinStatus
		{
			None,
			PreJoining,
			PreJoined,
			PostJoining,
			Moving,
			Joined,
			Leaving,
			Failed,
			Canceled
		}

		public enum JoinFailedCause
		{
			None,
			NotFound,
			AlreadyInRoom,
			OfflineRoom,
			Error
		}

		public enum SyncStatus
		{
			None,
			RequestUser,
			CleanUpNetworkObject,
			Complete
		}

		public enum SyncReason
		{
			Join,
			Restore
		}

		public class SyncProgressData
		{
			public int ResponseCount;

			public int RequestCount;

			public RoomSyncDataMinimal Data;

			public SyncStatus status;

			public global::System.Collections.Generic.List<global::CP.Realtime.NetworkObject> ServerNetworkObjects = new global::System.Collections.Generic.List<global::CP.Realtime.NetworkObject>();

			public SyncReason Reason { get; set; }

			public bool IsSyncing => (uint)(status + -1) < 2u;

			public bool IsComplete => status == SyncStatus.Complete;

			public void Reset()
			{
				global::System.Collections.Generic.List<global::CP.Realtime.NetworkObject> serverNetworkObjects = ServerNetworkObjects;
				ResponseCount = 0;
				RequestCount = 0;
				status = SyncStatus.None;
				int count = serverNetworkObjects.Count;
				serverNetworkObjects.Clear();
			}
		}

		public class SpawnNetworkObect
		{
			public global::UnityEngine.GameObject gameObject;

			public NetworkView view;
		}

		private IProtocol protocol;

		private const uint CUSTOM_RAND_JOIN_CMD = 1010u;

		public const uint CUSTOM_RAND_ROOM_JOIN_CMD = 10111u;

		private const uint PLAYER_INFO_CMD = 1011u;

		private const uint JOIN_POST_PROCESS = 1032u;

		private const uint JOIN_POST_PROCESS_MINIMAL = 1042u;

		private const uint REFRESH_USER_INDEX_CMD = 1021u;

		public const uint ROOM_SYNC_CMD = 1012u;

		private const uint ROOM_SYNC_MINIMAL_CMD = 1022u;

		private const uint CLOSE_MATCHMAKE_CMD = 1013u;

		private const uint CLOSE_ROOM_CMD = 1024u;

		private const uint CHANGE_MATCHMAKE_CONDITION_CMD = 1014u;

		private const uint ADD_MATCHMAKE_CONDITION_CMD = 1034u;

		private const uint OPEN_ROOM_CMD = 1023u;

		private const uint SCALEUP_MATCHMAKE_CONDITION_CMD = 1015u;

		private const uint RESET_SCALEUP_MATCHMAKE_CMD = 1025u;

		private const uint MATCHING_MOVE_AND_SCALEUP_CMD = 1035u;

		private const uint CUSTOM_CREATE_CMD = 1016u;

		protected const uint UPDATE_ROOM_PROPERTY_CMD = 10010u;

		private const uint UPDATE_PLAYER_PROPERTY_CMD = 10020u;

		private const uint UPDATE_PLAYER_PROPERTY_AND_INDEX_CMD = 10030u;

		private const uint CUSTOM_JOIN_CMD = 1019u;

		private const uint UNLOCK_JOIN_CMD = 1049u;

		private const uint INSTANTIATE_NETWORK_OBJECT_CMD = 1530u;

		private const uint INSTANTIATE_NETWORK_OBJECT_REJOIN_CMD = 1540u;

		public const uint NETWORK_OBJECT_SYNC_TRANSFORM_CMD = 1550u;

		public const uint DESTROY_NETWORK_OBJECT_CMD = 1055u;

		public const uint RELEASE_PRIVATE_ROOM_CMD = 2000u;

		public const uint MATCHING_ROOM_MOVE_CMD = 1020u;

		public const uint DIRECT_ROOM_MOVE_CMD = 1029u;

		public const uint DIRECT_ROOM_MOVE_NO_ANNOUNCE_CMD = 1039u;

		public const uint FORCE_DIRECT_ROOM_MOVE_CMD = 1059u;

		public const uint CUSTOM_RECREATE_CMD = 1300u;

		public const uint TIMESTAMP_CMD = 10000u;

		private const uint CHANGE_OWNER_CMD = 998u;

		private const uint ROOM_MEMBER_CMD = 600u;

		protected const uint ERROR_SCALEUP_LIMIT = 100u;

		protected const uint ERROR_MATCHING_MOVE_NOT_FOUND = 101u;

		public const byte ROOM_ID_LENGTH = 52;

		public const int UNKNOWN_USER_INDEX = 9999999;

		private static readonly global::System.Collections.Generic.List<byte[]> BOOL_BYTES = new global::System.Collections.Generic.List<byte[]>
		{
			new byte[1],
			new byte[1] { 1 }
		};

		protected global::UnityEngine.MonoBehaviour executor;

		protected global::System.Collections.IEnumerator responseRetryProcessCoroutine;

		protected global::System.Collections.Generic.List<string> roomMemberIds;

		protected bool isRejoin;

		protected RoomProperty roomProperty;

		protected global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player> players;

		protected Player myPlayer;

		protected Player lastMyPlayer;

		protected global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> playerPropertyKeyMap;

		protected global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> roomPropertyKeyMap;

		protected RoomProperty prevRoomProperty;

		protected PlayerProperty prevPlayerProperty;

		protected RoomProperty nextRoomProperty;

		protected PlayerProperty nextPlayerProperty;

		protected global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Room.SpawnNetworkObect> spawnNetworkObjects;

		protected global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Room.MessageReceiverHandler> messageReceiver;

		protected global::System.Collections.IEnumerator syncCoroutine;

		protected RoomSyncType syncType;

		protected JoinPattern joinPattern;

		protected JoinStatus joinStatusCancelNext;

		protected SyncProgressData syncProgress;

		protected global::System.Action OnJoinPostProcess { get; set; }

		public string RoomId
		{
			get
			{
				return innerRoomId;
			}
			protected set
			{
				innerRoomId = value;
				byte[] roomIdBytes;
				if (RoomIdIsValid(innerRoomId))
				{
					LastRoomId = innerRoomId;
					Player player = myPlayer;
					if (player != null)
					{
						lastMyPlayer = player;
					}
					roomIdBytes = global::System.Text.Encoding.UTF8.GetBytes(innerRoomId);
				}
				else
				{
					roomIdBytes = new byte[0];
				}
				_roomIdBytes = roomIdBytes;
			}
		}

		public string LastRoomId { get; protected set; } = string.Empty;

		private byte[] _roomIdBytes = new byte[0];

		private string innerRoomId = string.Empty;

		protected string myUserId = string.Empty;

		protected global::System.Collections.Generic.Dictionary<string, float> unknownUserLeaveTime = new global::System.Collections.Generic.Dictionary<string, float>();

		protected byte[] emptyPayload = new byte[1] { 1 };

		protected global::System.Collections.Generic.List<global::CP.ExpandableBuffer> _receiveBufferList = new global::System.Collections.Generic.List<global::CP.ExpandableBuffer>();

		private global::CP.BitConverterBuffer _bitConverterBuffer = new global::CP.BitConverterBuffer();

		protected global::System.Collections.Generic.List<string> _myUserIds = new global::System.Collections.Generic.List<string>();

		private global::CP.ExpandableBuffer _sendBuffer = new global::CP.ExpandableBuffer(1300);

		private byte[] _serializeBuffer = new byte[65536];

		private byte[] _messagePacketData = new byte[65536];

		private global::System.Collections.Generic.Dictionary<string, byte[]> _userIdByteCache = new global::System.Collections.Generic.Dictionary<string, byte[]>();

		protected global::System.Collections.Generic.IReadOnlyList<global::CP.ExpandableBuffer> ReceiveBufferList => _receiveBufferList;

		public bool EnableNetworkObjectInstantiated { get; set; }

		public bool IsRoomMigration { get; protected set; }

		public uint CmdVersion { get; protected set; }

		public Player LastMyPlayer => lastMyPlayer;

		public RoomProperty RoomProperty => roomProperty;

		public Player MyPlayer
		{
			get
			{
				Player player = myPlayer;
				if (player == null)
				{
					myPlayer = new Player(myUserId, protocol, playerPropertyKeyMap);
					player = myPlayer;
				}
				return player;
			}
		}

		public string MyUserId => myUserId;

		public Player MasterClient
		{
			get
			{
				foreach (Player value in players.Values)
				{
					if (!value.IsMasterClient)
					{
						continue;
					}
					return value;
				}
				return null;
			}
		}

		public global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Room.SpawnNetworkObect> SpawnNetworkObjects => spawnNetworkObjects;

		public global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player> Players => players;

		public JoinStatus CurrentJoinStatus { get; protected set; }

		public float JoinStartTme { get; protected set; }

		public bool IsJoining => (uint)(CurrentJoinStatus + -1) < 4u;

		public ServerTimestamp InnerServerTimestamp { get; protected set; }

		public long ServerTimestamp => InnerServerTimestamp.CurrentTime;

		public IProtocol Protocol => protocol;

		public bool IsCreatedRoom { get; protected set; }

		public SyncProgressData CurrentSyncProgress => syncProgress;

		public event global::System.Action<global::System.Collections.Generic.HashSet<string>> OnRoomPropertyChangedHandler;

		public event global::System.Action<global::CP.Realtime.Player, global::System.Collections.Generic.HashSet<string>> OnPlayerPropertyChangedHandler;

		public event global::System.Action<global::CP.Realtime.Player> OnSwitchMasterClientHandler;

		public event global::System.Action OnRoomSyncCompleteHandler;

		public event global::System.Action OnRoomSyncErrorHandler;

		public event global::System.Action OnJoinRoomHandler;

		public event global::System.Action<global::CP.Realtime.Room.JoinFailedCause> OnJoinRoomFailedHandler;

		public event global::System.Action<global::CP.Realtime.Room.JoinFailedCause> OnJoinRandomRoomFailedHandler;

		public event global::System.Action OnCreateRoomHandler;

		public event global::System.Action OnRecreateRoomHandler;

		public event global::System.Action OnCreateRoomFailedHandler;

		public event global::System.Action OnRecreateRoomFailedHandler;

		public event global::System.Action<string> OnEnterPlayerHandler;

		public event global::System.Action<string> OnLeavePlayerHandler;

		public event global::System.Action<string> OnRestorePlayerHandler;

		public event global::System.Action OnLeaveRoomHandler;

		public event global::System.Action OnLeaveRoomFailedHandler;

		public event global::System.Action<uint, bool> OnMatchmakeConditionChangedHandler;

		public event global::System.Action<global::CP.Realtime.NetworkObject, global::UnityEngine.GameObject> OnNetworkObjectInstantiateHandler;

		public event global::System.Action<global::CP.Realtime.NetworkObject> OnNetworkObjectDestroyHandler;

		public event global::System.Action<global::CP.Realtime.MessagePacketData> OnReceiveMemberMessage;

		public event global::System.Action OnCreateMoveRoomHandler;

		public event global::System.Action OnMoveRoomHandler;

		public event global::System.Action<global::CP.Realtime.Room.JoinFailedCause> OnMoveRoomFailedHandler;

		public event global::System.Action<global::CP.Realtime.Room.JoinFailedCause> OnMatchingMoveRoomFailedHandler;

		public event global::System.Action<string, string> OnAnnounceMoveRoomHandler;

		public event global::System.Action<string, string> OnAnnounceRecreateRoomHandler;

		public event global::System.Action<bool> OnMatchingMoveOrScaleUpHandler;

		public event global::System.Action<string> OnEmptyRoomCreatedHandler;

		public bool IsValidProtocol()
		{
			return IsValid(this);
		}

		public static bool RoomIdIsValid(string roomId)
		{
			if (string.IsNullOrEmpty(roomId))
			{
				return false;
			}
			return roomId.Length == 52;
		}

		public static bool IsValid(Room room)
		{
			if (room != null)
			{
				if (!RoomIdIsValid(room.innerRoomId))
				{
					return false;
				}
				return room.protocol != null;
			}
			return false;
		}

		public Room()
		{
			Initialize();
		}

		public virtual void Initialize()
		{
			CurrentJoinStatus = JoinStatus.None;
			InnerServerTimestamp = new ServerTimestamp();
			roomProperty = new RoomProperty();
			players = new global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player>();
			spawnNetworkObjects = new global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Room.SpawnNetworkObect>();
			EnableNetworkObjectInstantiated = true;
			messageReceiver = new global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Room.MessageReceiverHandler>();
			unknownUserLeaveTime = new global::System.Collections.Generic.Dictionary<string, float>();
			OnJoinPostProcess = ExecuteJoinPostProcess;
		}

		public void Setup(IProtocol protocol, string uid, global::UnityEngine.MonoBehaviour executor, uint cmdVersion)
		{
			this.executor = executor;
			this.protocol = protocol;
			CmdVersion = cmdVersion;
			myUserId = uid;
			RemoveListeners();
			Destroy();
			syncProgress = new SyncProgressData();
			syncProgress.Reset();
			global::CP.SystemUtility.StopCoroutine(this.executor, syncCoroutine);
			switch (protocol.ProtocolType)
			{
			case ProtocolType.Tcp:
			{
				bool flag2 = SetupAsTcp(protocol as Tcp);
				break;
			}
			case ProtocolType.Udp:
			{
				bool flag = SetupAsUdp(protocol as Udp);
				break;
			}
			}
			RoomId = string.Empty;
			SetupListeners();
			CurrentJoinStatus = JoinStatus.None;
		}

		public void RegisterMessageReceiver(int messageId, MessageReceiverHandler reveiver)
		{
			bool flag = messageReceiver.ContainsKey(messageId);
			global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Room.MessageReceiverHandler> dictionary = messageReceiver;
			if (flag)
			{
				dictionary[messageId] = reveiver;
			}
			else
			{
				dictionary.Add(messageId, reveiver);
			}
		}

		public void UnregisterMessageReceiver(int messageId)
		{
			if (messageReceiver.ContainsKey(messageId))
			{
				messageReceiver.Remove(messageId);
			}
		}

		public void ClearMessageReceiver()
		{
			messageReceiver.Clear();
		}

		public Player GetPlayer(string userId)
		{
			if (!string.IsNullOrEmpty(userId))
			{
				if (!players.ContainsKey(userId))
				{
					return null;
				}
				return players[userId];
			}
			return null;
		}

		public virtual void TakeOver(Room source, global::UnityEngine.MonoBehaviour executor)
		{
			Setup(source.protocol, source.myUserId, executor, source.CmdVersion);
			_roomID = source.innerRoomId;
			myPlayer = source.MyPlayer;
			RoomId = source.innerRoomId;
			if (!RoomIdIsValid(innerRoomId))
			{
				LastRoomId = source.LastRoomId;
				Player player = source.lastMyPlayer;
				if (player != null)
				{
					lastMyPlayer = player;
				}
			}
			players.Clear();
			roomProperty.ClearAll();
			spawnNetworkObjects.Clear();
			EnableNetworkObjectInstantiated = source.EnableNetworkObjectInstantiated;
			CurrentJoinStatus = source.CurrentJoinStatus;
			foreach (string key in source.players.Keys)
			{
				global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player> dictionary = source.players;
				players.Add(key, dictionary[key]);
				players[key].Property.ImportKeyMap(playerPropertyKeyMap);
			}
			roomProperty = source.roomProperty;
			roomProperty.ImportKeyMap(roomPropertyKeyMap);
			foreach (int key2 in source.spawnNetworkObjects.Keys)
			{
				global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Room.SpawnNetworkObect> dictionary2 = source.spawnNetworkObjects;
				spawnNetworkObjects.Add(key2, dictionary2[key2]);
				spawnNetworkObjects[key2].view.UpdateProtocolProvider(this);
			}
			InnerServerTimestamp.Copy(source.InnerServerTimestamp);
			syncProgress = source.syncProgress;
			source.RemoveListeners();
			source.Destroy();
			source.syncProgress = null;
			global::CP.SystemUtility.StopCoroutine(source.executor, source.syncCoroutine);
			SyncProgressData syncProgressData = syncProgress;
			if (syncProgressData != null && syncProgressData.IsSyncing)
			{
				SyncProgressData syncProgressData2 = syncProgress;
				StartSync(syncProgressData2.Data, SyncReason.Join, syncProgressData2.RequestCount);
			}
		}

		protected virtual void SetupListeners()
		{
			IProtocol protocol = this.protocol;
			if (protocol != null)
			{
				switch (protocol.ProtocolType)
				{
				case ProtocolType.Tcp:
				{
					IProtocol protocol3 = this.protocol;
					Tcp tcp = ((protocol3 == null) ? null : (protocol3 as Tcp));
					tcp.OnResponse += OnResponse;
					tcp.OnPush += OnPush;
					tcp.OnReset += OnReset;
					break;
				}
				case ProtocolType.Udp:
				{
					IProtocol protocol2 = this.protocol;
					Udp udp = ((protocol2 == null) ? null : (protocol2 as Udp));
					udp.OnResponse += OnResponse;
					udp.OnPush += OnPush;
					udp.OnReset += OnReset;
					break;
				}
				}
			}
			OnCreate += OnCreateRoomInternal;
			OnJoin += OnJoinRoomInternal;
			OnMemberJoin += OnMemberJoinInternal;
			OnMemberLeave += OnMemberLeaveInernal;
			OnMemberBroadcast += OnMemberBroadcastInternal;
			OnMemberMessage += OnMemberMessageInternal;
			OnLeave += OnLeaveRoomInternal;
			OnCreateRoomHandler += OnCreateRoom;
			OnCreateRoomFailedHandler += OnCreateRoomFailed;
			OnRecreateRoomHandler += OnRecreateRoom;
			OnRecreateRoomFailedHandler += OnRecreateRoomFailed;
			OnRoomPropertyChangedHandler += OnRoomPropertyChanged;
			OnPlayerPropertyChangedHandler += OnPlayerPropertyChanged;
			OnSwitchMasterClientHandler += OnSwitchMasterClient;
			OnRoomSyncCompleteHandler += OnRoomSyncComplete;
			OnRoomSyncErrorHandler += OnRoomSyncError;
			OnJoinRoomHandler += OnJoinRoom;
			OnJoinRoomFailedHandler += OnJoinRoomFailed;
			OnJoinRandomRoomFailedHandler += OnJoinRandomRoomFailed;
			OnEnterPlayerHandler += OnEnterPlayer;
			OnLeavePlayerHandler += OnLeavePlayer;
			OnRestorePlayerHandler += OnRestorePlayer;
			OnLeaveRoomHandler += OnLeaveRoom;
			OnLeaveRoomFailedHandler += OnLeaveRoomFailed;
			OnMatchmakeConditionChangedHandler += OnMatchmakeConditionChanged;
			OnNetworkObjectInstantiateHandler += OnNetworkObjectInstantiated;
			OnNetworkObjectDestroyHandler += OnNetworkObjectDestroy;
			OnCreateMoveRoomHandler += OnCreateMoveRoom;
			OnMoveRoomHandler += OnMoveRoom;
			OnMoveRoomFailedHandler += OnMoveRoomFailed;
			OnMatchingMoveRoomFailedHandler += OnMatchingMoveRoomFailed;
			OnAnnounceMoveRoomHandler += OnAnnounceMoveRoom;
			OnAnnounceRecreateRoomHandler += OnAnnounceRecreateRoom;
			OnMatchingMoveOrScaleUpHandler += OnMatchingMoveOrScaleUp;
			OnEmptyRoomCreatedHandler += OnEmptyRoomCreated;
		}

		protected virtual void RemoveListeners()
		{
			IProtocol protocol = this.protocol;
			if (protocol != null)
			{
				switch (protocol.ProtocolType)
				{
				case ProtocolType.Tcp:
				{
					IProtocol protocol3 = this.protocol;
					Tcp tcp = ((protocol3 == null) ? null : (protocol3 as Tcp));
					tcp.OnResponse -= OnResponse;
					tcp.OnPush -= OnPush;
					tcp.OnReset -= OnReset;
					break;
				}
				case ProtocolType.Udp:
				{
					IProtocol protocol2 = this.protocol;
					Udp udp = ((protocol2 == null) ? null : (protocol2 as Udp));
					udp.OnResponse -= OnResponse;
					udp.OnPush -= OnPush;
					udp.OnReset -= OnReset;
					break;
				}
				}
			}
			OnCreate -= OnCreateRoomInternal;
			OnJoin -= OnJoinRoomInternal;
			OnMemberJoin -= OnMemberJoinInternal;
			OnMemberLeave -= OnMemberLeaveInernal;
			OnMemberBroadcast -= OnMemberBroadcastInternal;
			OnMemberMessage -= OnMemberMessageInternal;
			OnLeave -= OnLeaveRoomInternal;
			ClearEvent();
		}

		public void Reset()
		{
			RoomId = string.Empty;
			players.Clear();
			myPlayer = null;
			roomProperty.ClearAll();
			syncProgress = null;
			global::CP.SystemUtility.StopCoroutine(executor, syncCoroutine);
			CurrentJoinStatus = JoinStatus.None;
		}

		public void DestroyRoomSync()
		{
			syncProgress = null;
			global::CP.SystemUtility.StopCoroutine(executor, syncCoroutine);
		}

		private void BackupMyPlayer()
		{
			Player player = myPlayer;
			if (player != null)
			{
				lastMyPlayer = player;
			}
		}

		public void DestroyRoom()
		{
			Reset();
			RemoveListeners();
		}

		public void SetUserId(string userId)
		{
			myUserId = userId;
		}

		public void Create(RoomCreateOption option, EntryMatchmakeConditionPayload entryCondition, RoomSyncType syncType)
		{
			Player player = MyPlayer;
			players.Clear();
			players.Add(myUserId, player);
			DynamicPropertyPayload dynamicPropertyPayload = roomProperty.PackToObject();
			DynamicPropertyPayload playerProperty = player.Property.PackToObject();
			byte[] payload = global::CP.BinarySerializer.Serialize(new SearchJoinData
			{
				isCreate = true,
				entryCondition = entryCondition,
				initialData = 
				{
					createOption = option,
					roomProperty = dynamicPropertyPayload,
					playerProperty = playerProperty
				}
			});
			IProtocol protocol = this.protocol;
			_createdTime = 1u;
			protocol.RSend(CmdVersion, 1016u, payload);
			this.syncType = syncType;
			joinPattern = JoinPattern.Create;
			CurrentJoinStatus = JoinStatus.PreJoining;
			JoinStartTme = global::UnityEngine.Time.realtimeSinceStartup;
		}

		public void Recreate(RoomCreateOption option, string annouceRoomId, RoomSyncType syncType)
		{
			Player value = MyPlayer;
			players.Clear();
			players.Add(myUserId, value);
			DynamicPropertyPayload dynamicPropertyPayload = nextRoomProperty.PackToObject();
			DynamicPropertyPayload playerProperty = nextPlayerProperty.PackToObject();
			byte[] payload = global::CP.BinarySerializer.Serialize(new RecreateRoomPayload
			{
				initialData = 
				{
					createOption = option,
					roomProperty = dynamicPropertyPayload,
					playerProperty = playerProperty
				},
				announceRoomId = annouceRoomId
			});
			IProtocol protocol = this.protocol;
			_createdTime = 1u;
			protocol.RSend(CmdVersion, 1300u, payload);
			this.syncType = syncType;
			joinPattern = JoinPattern.Recreate;
			CurrentJoinStatus = JoinStatus.PreJoining;
			JoinStartTme = global::UnityEngine.Time.realtimeSinceStartup;
		}

		protected void SetupStatusPreJoining()
		{
			CurrentJoinStatus = JoinStatus.PreJoining;
			JoinStartTme = global::UnityEngine.Time.realtimeSinceStartup;
		}

		public virtual void Join(string roomId, RoomSyncType roomSyncType = RoomSyncType.All)
		{
			if (roomId.Length == 52)
			{
				Player player = MyPlayer;
				players.Clear();
				players.Add(myUserId, player);
				DynamicPropertyPayload playerProperty = player.Property.PackToObject();
				byte[] payload = global::CP.BinarySerializer.Serialize(new DirectJoinData
				{
					roomId = roomId,
					playerProperty = playerProperty
				});
				IProtocol protocol = this.protocol;
				_createdTime = 1u;
				joinPattern = JoinPattern.DirectJoin;
				syncType = roomSyncType;
				protocol.RSend(CmdVersion, 1019u, payload);
				CurrentJoinStatus = JoinStatus.PreJoining;
				JoinStartTme = global::UnityEngine.Time.realtimeSinceStartup;
			}
			else
			{
				this.OnJoinRoomFailedHandler?.Invoke(JoinFailedCause.NotFound);
			}
		}

		public void UnlockJoin(string roomId, RoomSyncType roomSyncType = RoomSyncType.All)
		{
			if (roomId.Length == 52)
			{
				Player player = MyPlayer;
				players.Clear();
				players.Add(myUserId, player);
				DynamicPropertyPayload dynamicPropertyPayload = roomProperty.PackToObject();
				DynamicPropertyPayload playerProperty = player.Property.PackToObject();
				byte[] payload = global::CP.BinarySerializer.Serialize(new UnlockJoinData
				{
					roomId = roomId,
					roomProperty = dynamicPropertyPayload,
					playerProperty = playerProperty
				});
				IProtocol protocol = this.protocol;
				_createdTime = 1u;
				joinPattern = JoinPattern.DirectJoin;
				syncType = roomSyncType;
				protocol.RSend(CmdVersion, 1049u, payload);
				CurrentJoinStatus = JoinStatus.PreJoining;
				JoinStartTme = global::UnityEngine.Time.realtimeSinceStartup;
			}
			else
			{
				this.OnJoinRoomFailedHandler?.Invoke(JoinFailedCause.NotFound);
			}
		}

		public virtual void Rejoin()
		{
			myPlayer = lastMyPlayer;
			myPlayer.Property.SetupSendDataCurrentAll();
			isRejoin = true;
			Join(LastRoomId);
		}

		public void JoinRandom(RoomCreateOption option, EntryMatchmakeConditionPayload entryCondition, SearchMatchmakeConditionPayload searchCondition, RoomSyncType syncType)
		{
			JoinRandomOrCreate(searchCondition, syncType);
		}

		protected virtual byte[] CreateSearchJoinData(RoomCreateOption option, EntryMatchmakeConditionPayload entryCondition, SearchMatchmakeConditionPayload searchCondition, bool isCreate, RoomProperty roomProp, PlayerProperty playerProp)
		{
			DynamicPropertyPayload dynamicPropertyPayload = roomProp.PackToObject();
			DynamicPropertyPayload playerProperty = playerProp.PackToObject();
			return global::CP.BinarySerializer.Serialize(new SearchJoinData
			{
				isCreate = isCreate,
				entryCondition = entryCondition,
				searchCondition = searchCondition,
				initialData = 
				{
					createOption = option,
					roomProperty = dynamicPropertyPayload,
					playerProperty = playerProperty
				}
			});
		}

		protected virtual byte[] CreateSearchRandomJoinData(SearchMatchmakeConditionPayload searchCondition, RoomProperty roomProp, PlayerProperty playerProp)
		{
			DynamicPropertyPayload dynamicPropertyPayload = roomProp.PackToObject();
			DynamicPropertyPayload playerProperty = playerProp.PackToObject();
			return global::CP.BinarySerializer.Serialize(new SearchJoinOrCreateData
			{
				matchingName = searchCondition.matchingName,
				searchProps = searchCondition.searchProp,
				roomProperty = dynamicPropertyPayload,
				playerProperty = playerProperty
			});
		}

		protected virtual void JoinRandomOrCreate(SearchMatchmakeConditionPayload searchCondition, RoomSyncType syncType)
		{
			Player player = MyPlayer;
			players.Clear();
			players.Add(myUserId, player);
			JoinRandomCustom(CreateSearchRandomJoinData(searchCondition, roomProperty, player.Property), syncType);
			CurrentJoinStatus = JoinStatus.PreJoining;
			JoinStartTme = global::UnityEngine.Time.realtimeSinceStartup;
		}

		protected virtual void JoinRandomCustom(byte[] message, RoomSyncType syncType, long waitTime = 300L)
		{
			IProtocol protocol = this.protocol;
			_createdTime = 1u;
			this.syncType = syncType;
			joinPattern = JoinPattern.RandomJoin;
			protocol.RSend(CmdVersion, 1010u, message);
		}

		public void Move(string roomId, bool isMemberAnnounce, RoomSyncType roomSyncType = RoomSyncType.All)
		{
			if (IsValid(this))
			{
				MoveRoomCore((!isMemberAnnounce) ? 1039u : 1029u, roomId, roomSyncType);
				return;
			}
			global::CP.LogUtility.LogError("MatchingAndMoveは入室していないと実行できません。");
			this.OnMoveRoomFailedHandler?.Invoke(JoinFailedCause.NotFound);
		}

		public virtual void ForceMove(string roomId, bool ownerIsUpdateRoomProperty, RoomSyncType roomSyncType = RoomSyncType.All)
		{
			if (IsValid(this))
			{
				DynamicPropertyPayload dynamicPropertyPayload = roomProperty.PackToObject();
				DynamicPropertyPayload playerProperty = nextPlayerProperty.PackToObject();
				byte[] payload = global::CP.BinarySerializer.Serialize(new ForceMovePayload
				{
					roomId = roomId,
					ownerIsUpdateRoomProperty = ownerIsUpdateRoomProperty,
					roomProperty = dynamicPropertyPayload,
					playerProperty = playerProperty
				});
				IProtocol protocol = this.protocol;
				_createdTime = 1u;
				joinPattern = JoinPattern.DirectMove;
				syncType = roomSyncType;
				protocol.RSend(CmdVersion, 1059u, payload);
				CurrentJoinStatus = JoinStatus.Moving;
			}
			else
			{
				global::CP.LogUtility.LogError("MatchingAndMoveは入室していないと実行できません。");
				this.OnMoveRoomFailedHandler?.Invoke(JoinFailedCause.NotFound);
			}
		}

		protected internal void MoveRoomCore(uint command, string roomId, RoomSyncType roomSyncType = RoomSyncType.All)
		{
			DynamicPropertyPayload playerProperty = nextPlayerProperty.PackToObject();
			byte[] payload = global::CP.BinarySerializer.Serialize(new DirectJoinData
			{
				roomId = roomId,
				playerProperty = playerProperty
			});
			IProtocol protocol = this.protocol;
			_createdTime = 1u;
			joinPattern = JoinPattern.DirectMove;
			syncType = roomSyncType;
			protocol.RSend(CmdVersion, command, payload);
			CurrentJoinStatus = JoinStatus.Moving;
		}

		public void MatchingMove(RoomCreateOption option, EntryMatchmakeConditionPayload entryCondition, SearchMatchmakeConditionPayload searchCondition, RoomSyncType syncType, bool timeoutRetry = false)
		{
			MatchingMove(option, entryCondition, searchCondition, isCreate: false, syncType, timeoutRetry);
		}

		public void MatchingMoveOrCreate(RoomCreateOption option, EntryMatchmakeConditionPayload entryCondition, SearchMatchmakeConditionPayload searchCondition, RoomSyncType syncType, bool timeoutRetry = false)
		{
			MatchingMove(option, entryCondition, searchCondition, isCreate: true, syncType, timeoutRetry);
		}

		private void MatchingMove(RoomCreateOption option, EntryMatchmakeConditionPayload entryCondition, SearchMatchmakeConditionPayload searchCondition, bool isCreate, RoomSyncType syncType, bool timeoutRetry = false)
		{
			if (IsValid(this))
			{
				MatchingMove(CreateSearchJoinData(option, entryCondition, searchCondition, isCreate, nextRoomProperty, nextPlayerProperty), syncType, timeoutRetry);
				return;
			}
			global::CP.LogUtility.LogError("MatchingAndMoveは入室していないと実行できません。");
			this.OnMatchingMoveRoomFailedHandler?.Invoke(JoinFailedCause.NotFound);
		}

		protected virtual void MatchingMove(byte[] message, RoomSyncType syncType, bool timeoutRetry = false)
		{
			IProtocol protocol = this.protocol;
			_createdTime = 1u;
			this.syncType = syncType;
			joinPattern = JoinPattern.MatchingMove;
			protocol.RSend(CmdVersion, 1020u, message);
			CurrentJoinStatus = JoinStatus.Moving;
		}

		public virtual void RequestSync(RoomSyncType syncType)
		{
			switch (syncType)
			{
			case RoomSyncType.All:
				protocol.RSend(CmdVersion, 1012u, emptyPayload);
				break;
			case RoomSyncType.Simple:
				protocol.RSend(CmdVersion, 1022u, emptyPayload);
				break;
			}
		}

		protected void RequestTimestamp()
		{
			InnerServerTimestamp.Request(CmdVersion, this);
		}

		protected virtual void RequestPlayerInfo(string userId)
		{
			byte[] payload = global::CP.BinarySerializer.Serialize(new UserIdPayload
			{
				userId = userId
			});
			protocol.RSend(CmdVersion, 1011u, payload);
		}

		public void RequestUserIndex(string userId)
		{
			byte[] payload = global::CP.BinarySerializer.Serialize(new UserIdPayload
			{
				userId = userId
			});
			protocol.RSend(CmdVersion, 1021u, payload);
		}

		public void OpenRoom()
		{
			protocol.RSend(CmdVersion, 1023u, emptyPayload);
		}

		public void ChangeMatchmakeCondition(EntryMatchmakeConditionPayload data)
		{
			byte[] payload = global::CP.BinarySerializer.Serialize(data);
			protocol.RSend(CmdVersion, 1014u, payload);
		}

		public virtual void AddMatchmakeCondition(EntryMatchmakeConditionPayload data)
		{
			byte[] payload = global::CP.BinarySerializer.Serialize(data);
			protocol.RSend(CmdVersion, 1034u, payload);
		}

		public virtual void ScaleUpMatchmakeCondition()
		{
			protocol.RSend(CmdVersion, 1015u, emptyPayload);
		}

		public virtual void MatchingMoveOrScaleUp(ScaleUpOrJoinPayload data, RoomSyncType syncType = RoomSyncType.All, bool timeoutRetry = true)
		{
			this.syncType = syncType;
			_createdTime = 1u;
			joinPattern = JoinPattern.MatchingMove;
			byte[] payload = global::CP.BinarySerializer.Serialize(data);
			protocol.RSend(CmdVersion, 1035u, payload);
		}

		public virtual void CloseMatchmake()
		{
			protocol.RSend(CmdVersion, 1013u, emptyPayload);
		}

		public void Leave()
		{
			CurrentJoinStatus = JoinStatus.Leaving;
			Leave(message: global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(innerRoomId), global::System.Text.Encoding.UTF8.GetBytes(myUserId)), roomID: innerRoomId);
		}

		public virtual void SendRoomProperty(bool immediateSelf = false, bool reliable = false)
		{
			try
			{
				byte[] payload = roomProperty.Pack(reliable);
				IProtocol protocol = this.protocol;
				uint ver = CmdVersion;
				if (reliable)
				{
					protocol.RSend(ver, 10010u, payload);
				}
				else
				{
					protocol.Send(ver, 10010u, payload);
				}
				if (immediateSelf)
				{
					roomProperty.Unpack(payload);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void SendPlayerProperty(bool shouldUpdateIndex, bool immediateSelf = false, bool reliable = false)
		{
			SendPlayerProperty(MyPlayer, shouldUpdateIndex, immediateSelf, reliable);
		}

		protected void SendPlayerProperty(Player player, bool shouldUpdateIndex, bool immediateSelf = false, bool reliable = false)
		{
			try
			{
				byte[] payload = player.Property.Pack(reliable);
				IProtocol protocol = this.protocol;
				uint ver = CmdVersion;
				if (reliable)
				{
					protocol.RSend(ver, (!shouldUpdateIndex) ? 10020u : 10030u, payload);
				}
				else
				{
					protocol.Send(ver, (!shouldUpdateIndex) ? 10020u : 10030u, payload);
				}
				if (immediateSelf)
				{
					player.UnpackProperty(payload);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void RequestRoomMembers()
		{
			protocol.Send(1u, 600u, global::System.Text.Encoding.UTF8.GetBytes(innerRoomId));
		}

		public void InstantiateNetworkObject()
		{
			string ownerUserId = myUserId;
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add("NetworkObject");
			Vec3D vec3D = default;
			vec3D = new Vec3D(0f, 0f, 0f);
			global::UnityEngine.Quaternion identity = global::UnityEngine.Quaternion.identity;
			Vec4D vec4D = default;
			vec4D = new Vec4D(identity);
			Vec3D vec3D2 = default;
			vec3D2 = new Vec3D(1f, 1f, 1f);
			byte[] payload = global::CP.BinarySerializer.Serialize(new NetworkObject
			{
				prefab = "Prefabs/NetworkObject",
				scenes = list,
				ownerUserId = ownerUserId,
				position = vec3D,
				rotate = vec4D,
				scale = vec3D2
			});
			protocol.RSend(CmdVersion, 1530u, payload);
		}

		public void InstantiateNetworkObject(string prefabName, string[] scenes, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotate, global::UnityEngine.Vector3 scale)
		{
			InstantiateNetworkObject(prefabName, scenes, position, rotate, scale, myUserId);
		}

		public virtual void InstantiateNetworkObject(string prefabName, string[] scenes, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotate, global::UnityEngine.Vector3 scale, string userId)
		{
			_myUserIds.Add(userId);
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
			Vec3D vec3D = default;
			vec3D = new Vec3D(position.x, position.y, position.z);
			Vec4D vec4D = default;
			vec4D = new Vec4D(rotate.x, rotate.y, rotate.z, rotate.w);
			Vec3D vec3D2 = default;
			vec3D2 = new Vec3D(scale.x, scale.y, scale.z);
			byte[] payload = global::CP.BinarySerializer.Serialize(new NetworkObject
			{
				prefab = prefabName,
				scenes = list,
				ownerUserId = userId,
				position = vec3D,
				rotate = vec4D,
				scale = vec3D2
			});
			protocol.RSend(CmdVersion, 1530u, payload);
		}

		public virtual void UpdateNetworkObject(NetworkObject nobj)
		{
			byte[] payload = global::CP.BinarySerializer.Serialize(nobj);
			protocol.RSend(CmdVersion, 1540u, payload);
		}

		public virtual void DestroyNetworkObject(int viewId)
		{
			byte[] payload = global::CP.BinarySerializer.Serialize(new ViewIdPayload
			{
				viewId = viewId
			});
			protocol.RSend(CmdVersion, 1055u, payload);
		}

		protected void RestoreMyNetworkObjects()
		{
			foreach (SpawnNetworkObect value in spawnNetworkObjects.Values)
			{
				NetworkView view = value.view;
				if (view.IsMine)
				{
					global::UnityEngine.Vector3 position = view.transform.position;
					global::UnityEngine.Quaternion rotation = value.view.transform.rotation;
					view.nobj.position.Set(position);
					view.nobj.rotate.Set(rotation);
					UpdateNetworkObject(value.view.NetworkObject);
				}
			}
		}

		public void SendMessagePeer<T>(int msgId, T message, string userId, bool reliable = false)
		{
			int num = global::CP.MessagePackSerializerEx.Serialize(message, _serializeBuffer);
			SendMessagePeer(msgId, _serializeBuffer, num, userId, num > 1299 || reliable);
		}

		public void SendMessage<T>(int msgId, T message, MessageTarget target, bool reliable = false)
		{
			int num = global::CP.MessagePackSerializerEx.Serialize(message, _serializeBuffer);
			SendMessage(msgId, _serializeBuffer, num, target, num > 1299 || reliable);
		}

		public void SendMessage(int msgId, int message, MessageTarget target, bool reliable = false)
		{
			byte[] bytes = global::CP.CustomBitConverter.GetBytes(message, _bitConverterBuffer);
			SendMessage(msgId, bytes, bytes.Length, target, reliable);
		}

		public void SendMessage(int msgId, string message, MessageTarget target, bool reliable = false)
		{
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(message);
			SendMessage(msgId, bytes, bytes.Length, target, reliable);
		}

		public void SendMessage(int msgId, float message, MessageTarget target, bool reliable = false)
		{
			byte[] bytes = global::CP.CustomBitConverter.GetBytes(message, _bitConverterBuffer);
			SendMessage(msgId, bytes, bytes.Length, target, reliable);
		}

		public void SendMessage(int msgId, byte message, MessageTarget target, bool reliable = false)
		{
			byte[] array = new byte[1];
			int messageLength = array.Length;
			array[0] = message;
			SendMessage(msgId, array, messageLength, target, reliable);
		}

		public void SendMessage(int msgId, bool message, MessageTarget target, bool reliable = false)
		{
			SendMessage(msgId, message ? ((byte)1) : ((byte)0), target, reliable);
		}

		public void SendMessage(int msgId, byte[] message, MessageTarget target, bool reliable = false)
		{
			SendMessage(msgId, message, message.Length, target, reliable);
		}

		protected internal void SendMessage(int msgId, byte[] message, int messageLength, MessageTarget target, bool reliable = false)
		{
			byte[] messagePacketData = _messagePacketData;
			try
			{
				int messageLength2 = CreateMessagePacketData(msgId, message, messageLength, messagePacketData);
				switch (target)
				{
				case MessageTarget.Others:
					SendToOthers(_messagePacketData, messageLength2, reliable);
					break;
				case MessageTarget.All:
					SendToAll(_messagePacketData, messageLength2, reliable);
					break;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected internal void SendMessagePeer(int msgId, byte[] message, int messageLength, string userId, bool reliable = false)
		{
			byte[] messagePacketData = _messagePacketData;
			try
			{
				SendToPeer(messageLength: CreateMessagePacketData(msgId, message, messageLength, messagePacketData), userId: userId, message: _messagePacketData, reliable: reliable);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void SendToAll(byte[] message, int messageLength, bool reliable = true)
		{
			global::CP.TExpandableBuffer<byte> tExpandableBuffer = _sendBuffer.Rewind().Append(BOOL_BYTES[reliable ? 1 : 0]).Append(_roomIdBytes)
				.Append(message, messageLength);
			global::CP.ExpandableBuffer sendBuffer = _sendBuffer;
			SendTo(1u, 103u, sendBuffer.Buffer, sendBuffer.Position, reliable);
		}

		public void SendToOthers(byte[] message, int messageLength, bool reliable = true)
		{
			global::CP.TExpandableBuffer<byte> tExpandableBuffer = _sendBuffer.Rewind().Append(BOOL_BYTES[reliable ? 1 : 0]).Append(_roomIdBytes);
			foreach (string key in players.Keys)
			{
				if (!(key == myUserId))
				{
					byte[] userIdBytes = GetUserIdBytes(key);
					global::CP.TExpandableBuffer<byte> tExpandableBuffer2 = _sendBuffer.Append(global::CP.CustomBitConverter.GetReverseBytes(userIdBytes.Length, _bitConverterBuffer)).Append(userIdBytes);
				}
			}
			global::CP.TExpandableBuffer<byte> tExpandableBuffer3 = _sendBuffer.Append(message, messageLength);
			global::CP.ExpandableBuffer sendBuffer = _sendBuffer;
			SendTo(1u, 104u, sendBuffer.Buffer, sendBuffer.Position, reliable);
		}

		public void SendToPeer(string userId, byte[] message, int messageLength, bool reliable = true)
		{
			global::CP.TExpandableBuffer<byte> tExpandableBuffer = _sendBuffer.Rewind().Append(BOOL_BYTES[reliable ? 1 : 0]).Append(_roomIdBytes);
			byte[] userIdBytes = GetUserIdBytes(userId);
			global::CP.TExpandableBuffer<byte> tExpandableBuffer2 = _sendBuffer.Append(global::CP.CustomBitConverter.GetReverseBytes(userIdBytes.Length, _bitConverterBuffer)).Append(userIdBytes);
			global::CP.TExpandableBuffer<byte> tExpandableBuffer3 = _sendBuffer.Append(message, messageLength);
			global::CP.ExpandableBuffer sendBuffer = _sendBuffer;
			SendTo(1u, 104u, sendBuffer.Buffer, sendBuffer.Position, reliable);
		}

		private void SendTo(uint ver, uint cmd, byte[] payload, bool reliable)
		{
			SendTo(ver, cmd, payload, payload.Length, reliable);
		}

		private void SendTo(uint ver, uint cmd, byte[] payload, int payloadLength, bool reliable)
		{
			IProtocol protocol = this.protocol;
			if (reliable)
			{
				protocol.RSend(ver, cmd, payload, payloadLength);
			}
			else
			{
				protocol.Send(ver, cmd, payload, payloadLength);
			}
		}

		private int CreateMessagePacketData(int msgId, byte[] payload, int payloadLength, byte[] messagePacketData)
		{
			byte[] bytes = messagePacketData;
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, 0, 3);
			int num2 = global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, msgId);
			int num3 = global::MessagePack.MessagePackBinary.WriteString(ref bytes, num2 + num, myUserId);
			return global::MessagePack.MessagePackBinary.WriteBytes(ref bytes, num3 + (num2 + num), payload, 0, payloadLength) + (num3 + (num2 + num));
		}

		private byte[] GetUserIdBytes(string userId)
		{
			byte[] array;
			if (_userIdByteCache.TryGetValue(userId, out var value))
			{
				array = value;
			}
			else
			{
				array = global::System.Text.Encoding.UTF8.GetBytes(userId);
				_userIdByteCache.Add(userId, array);
			}
			return array;
		}

		protected void UpdateMasterClient(string ownerUserId)
		{
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player> dictionary = players;
			if (dictionary == null)
			{
				return;
			}
			foreach (Player value in dictionary.Values)
			{
				value.UpdateMasterClient(ownerUserId);
			}
		}

		private void OnCreateRoomInternal(bool success, string roomID, uint roomCreatedTime)
		{
			global::System.Action action;
			if (success)
			{
				RoomId = GetRoomIDJust();
				action = this.OnCreateRoomHandler;
				if (action == null)
				{
					return;
				}
			}
			else
			{
				RoomId = string.Empty;
				action = this.OnCreateRoomFailedHandler;
				CurrentJoinStatus = JoinStatus.Failed;
				if (action == null)
				{
					return;
				}
			}
			action();
		}

		private void OnCreateRoomCustomInternal()
		{
			this.OnCreateRoomHandler?.Invoke();
		}

		private void OnRecreateRoomCustomInternal()
		{
			this.OnRecreateRoomHandler?.Invoke();
		}

		protected virtual void OnCreateRoom()
		{
		}

		protected virtual void OnRecreateRoom()
		{
		}

		protected virtual void OnEmptyRoomCreated(string roomId)
		{
		}

		protected virtual void OnCreateRoomFailed()
		{
		}

		protected virtual void OnRecreateRoomFailed()
		{
		}

		private void OnJoinRoomInternal(bool success, uint roomCreatedTime)
		{
			if (success)
			{
				OnJoinPostProcess?.Invoke();
			}
			else
			{
				InvokeJoinError(4u);
			}
		}

		private void OnJoinRoomCustomInternal()
		{
			if (isRejoin)
			{
				OnRejoinRoom();
				isRejoin = false;
			}
			else
			{
				this.OnJoinRoomHandler?.Invoke();
			}
		}

		protected virtual void OnJoinRoom()
		{
		}

		protected virtual void OnRejoinRoom()
		{
		}

		protected virtual void OnJoinRoomFailed(JoinFailedCause cause)
		{
		}

		protected virtual void OnRejoinRoomFailed()
		{
		}

		protected virtual void OnJoinRandomRoomFailed(JoinFailedCause cause)
		{
		}

		private void OnCreateMoveRoomInternal()
		{
			this.OnCreateMoveRoomHandler?.Invoke();
		}

		protected virtual void OnCreateMoveRoom()
		{
		}

		private void OnMoveJoinRoomInternal()
		{
			this.OnMoveRoomHandler?.Invoke();
		}

		protected virtual void OnMoveRoom()
		{
		}

		protected virtual void OnMoveRoomFailed(JoinFailedCause cause)
		{
		}

		protected virtual void OnMatchingMoveRoomFailed(JoinFailedCause cause)
		{
		}

		protected virtual void OnCustomMemberJoinInternal(byte[] msg)
		{
			try
			{
				RoomSyncPlayer syncData = global::CP.BinarySerializer.Deserialize<RoomSyncPlayer>(msg);
				string userId = MyPlayer.UserId;
				if (syncData.userId == userId)
				{
					return;
				}
				if (unknownUserLeaveTime.ContainsKey(syncData.userId))
				{
					float num = unknownUserLeaveTime[syncData.userId];
					float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
					float realtimeSinceStartup2 = global::UnityEngine.Time.realtimeSinceStartup;
					if (realtimeSinceStartup - num <= 0.25f && realtimeSinceStartup2 > num)
					{
						return;
					}
					bool flag = unknownUserLeaveTime.Remove(syncData.userId);
				}
				Player pushedPlayer = GetPushedPlayer(syncData.userId);
				pushedPlayer.ImportSyncData(syncData);
				ValidateUserIndex(pushedPlayer);
				this.OnEnterPlayerHandler(pushedPlayer.UserId);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void ValidateUserIndex(Player player)
		{
			if (player.Index == 0)
			{
				string userId = player.UserId;
				player.UpdateIndex(9999999);
				RequestUserIndex(userId);
			}
		}

		private void OnMemberJoinInternal(byte[] msg)
		{
		}

		protected virtual void OnEnterPlayer(string userId)
		{
		}

		protected virtual void OnMemberLeaveInernal(byte[] msg)
		{
			if (msg.Length < 52)
			{
				return;
			}
			byte[] array = global::Diarkis.Lib.Packet.Slice(msg, 0, 52);
			byte[] bytes = global::Diarkis.Lib.Packet.Slice(msg, 52, msg.Length + -52);
			string text = global::System.Text.Encoding.UTF8.GetString(bytes);
			DestroySpawnedNetworkObject(text);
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
			this.OnLeavePlayerHandler(text);
		}

		protected virtual void OnAnnounceMoveRoom(string userId, string roomId)
		{
		}

		protected virtual void OnAnnounceRecreateRoom(string userId, string roomId)
		{
		}

		protected virtual void OnMatchingMoveOrScaleUp(bool isMoved)
		{
		}

		protected virtual void OnLeavePlayer(string userId)
		{
		}

		protected virtual void OnRestorePlayer(string userId)
		{
		}

		private void OnMemberBroadcastInternal(byte[] msg)
		{
			MessagePacketData receiveData = global::CP.BinarySerializer.Deserialize<MessagePacketData>(msg);
			OnReceiveMessage(ref receiveData);
		}

		private void OnMemberMessageInternal(byte[] msg)
		{
			MessagePacketData receiveData = global::CP.BinarySerializer.Deserialize<MessagePacketData>(msg);
			OnReceiveMessage(ref receiveData);
		}

		protected virtual void OnReceiveMessage(ref MessagePacketData receiveData)
		{
			if (messageReceiver.ContainsKey(receiveData.id))
			{
				messageReceiver[receiveData.id](ref receiveData);
			}
			this.OnReceiveMemberMessage?.Invoke(receiveData);
		}

		public void PlaybackMessage(MessagePacketData receiveData)
		{
			if (messageReceiver.ContainsKey(receiveData.id))
			{
				MessageReceiverHandler messageReceiverHandler = messageReceiver[receiveData.id];
				MessagePacketData packetData = receiveData;
				messageReceiverHandler(ref packetData);
			}
		}

		private void OnLeaveRoomInternal(bool success)
		{
			global::System.Action action;
			if (success)
			{
				if (!IsRoomMigration)
				{
					Reset();
				}
				action = this.OnLeaveRoomHandler;
			}
			else
			{
				action = this.OnLeaveRoomFailedHandler;
			}
			action();
		}

		protected virtual void OnLeaveRoom()
		{
		}

		protected virtual void OnLeaveRoomFailed()
		{
		}

		protected virtual void OnRoomPropertyChanged(global::System.Collections.Generic.HashSet<string> changeProps)
		{
		}

		protected virtual void OnPlayerPropertyChanged(Player target, global::System.Collections.Generic.HashSet<string> changeProps)
		{
		}

		protected virtual void OnSwitchMasterClient(Player masterClient)
		{
		}

		protected virtual void OnRoomSyncComplete()
		{
		}

		protected virtual void OnRoomSyncError()
		{
		}

		protected virtual void RoomPropertyChanged(byte[] msg)
		{
			try
			{
				roomProperty.Unpack(msg);
				this.OnRoomPropertyChangedHandler?.Invoke(roomProperty.ChageProps);
				roomProperty.ChageProps.Clear();
				roomProperty.ChageProps.Clear();
				roomProperty.ChageProps.Clear();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected virtual void PlyerPropertyChanged(byte[] msg)
		{
			if (msg == null || players == null)
			{
				return;
			}
			try
			{
				RoomSyncPlayer roomSyncPlayer = global::CP.BinarySerializer.Deserialize<RoomSyncPlayer>(msg);
				if (players.ContainsKey(roomSyncPlayer.userId))
				{
					Player pushedPlayer = GetPushedPlayer(roomSyncPlayer.userId);
					pushedPlayer.UnpackProperty(roomSyncPlayer.playerProperty);
					this.OnPlayerPropertyChangedHandler?.Invoke(pushedPlayer, pushedPlayer.Property.ChageProps);
					pushedPlayer.Property.ClearChangeProps();
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected virtual void RoomSynced(byte[] msg, RoomSyncType syncType)
		{
			try
			{
				CurrentJoinStatus = JoinStatus.Joined;
				switch (syncType)
				{
				case RoomSyncType.Simple:
				{
					RoomSyncDataMinimal data2 = global::CP.BinarySerializer.Deserialize<RoomSyncDataMinimal>(msg);
					_roomID = data2.roomId;
					RoomId = data2.roomId;
					SetupRoomSyncData(ref data2, SyncReason.Join);
					break;
				}
				case RoomSyncType.All:
				{
					RoomSyncData data = global::CP.BinarySerializer.Deserialize<RoomSyncData>(msg);
					_roomID = data.roomId;
					RoomId = data.roomId;
					bool flag = SetupRoomSyncData(ref data, SyncReason.Join);
					break;
				}
				}
				this.OnRoomSyncCompleteHandler?.Invoke();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected void ExecuteOnRoomSyncCompleteHandler()
		{
			this.OnRoomSyncCompleteHandler?.Invoke();
		}

		protected void RestoreRoomSyncPlayer(RoomSyncPlayer[] roomSyncPlayers, SyncReason reason)
		{
			if (roomSyncPlayers == null || reason != SyncReason.Restore)
			{
				return;
			}
			int num = roomSyncPlayers.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Action<string> action = this.OnRestorePlayerHandler;
				if (action != null)
				{
					action(roomSyncPlayers[(nint)num2].userId);
					num3 = (uint)roomSyncPlayers.Length;
				}
				if (num2 + 1L >= (int)num3)
				{
					break;
				}
				num2++;
			}
		}

		protected void ExecuteOnRestorePlayerHandler(string userId)
		{
			this.OnRestorePlayerHandler?.Invoke(userId);
		}

		protected void ExecuteOnRestorePlayerHandler(Player player, global::System.Collections.Generic.HashSet<string> changeProps)
		{
			this.OnPlayerPropertyChangedHandler?.Invoke(player, changeProps);
		}

		protected void ExecuteOnEmptyRoomCreatedHandler(string roomId)
		{
			this.OnEmptyRoomCreatedHandler?.Invoke(roomId);
		}

		protected void ExecuteOnJoinRoomFailedHandler(JoinFailedCause joinFailedCause)
		{
			this.OnJoinRoomFailedHandler?.Invoke(joinFailedCause);
		}

		protected void ExecuteOnEnterPlayerHandler(string userId)
		{
			this.OnEnterPlayerHandler?.Invoke(userId);
		}

		protected void ExecuteOnRoomSyncErrorHandler()
		{
			this.OnRoomSyncErrorHandler?.Invoke();
		}

		protected void ExecuteOnAnnounceMoveRoomHandler(string userId, string roomId)
		{
			this.OnAnnounceMoveRoomHandler?.Invoke(userId, roomId);
		}

		protected void ExecuteOnAnnounceMoveRoomHandler(JoinFailedCause cauce)
		{
			this.OnMoveRoomFailedHandler?.Invoke(cauce);
		}

		protected void ExecuteOnMatchmakeConditionChangedHandler(uint status, bool isMoved)
		{
			this.OnMatchmakeConditionChangedHandler?.Invoke(status, isMoved);
		}

		protected void ExecuteOnMatchingMoveOrScaleUpHandler(bool isMoved)
		{
			this.OnMatchingMoveOrScaleUpHandler?.Invoke(isMoved);
		}

		protected void ExecuteOnLeavePlayerHandler(string userId)
		{
			this.OnLeavePlayerHandler?.Invoke(userId);
		}

		protected void ExecuteOnNetworkObjectDestroyHandler(NetworkObject obj)
		{
			this.OnNetworkObjectDestroyHandler?.Invoke(obj);
		}

		protected void OnNetworkObjectInstatiateInternal(byte[] payload)
		{
			string text = default;
			try
			{
				text = "";
				NetworkObject nobj = global::CP.BinarySerializer.Deserialize<NetworkObject>(payload);
				text = "";
				text = nobj.ownerUserId;
				if (string.IsNullOrEmpty(text))
				{
					global::CP.LogUtility.LogError("OnNetworkObjectInstatiateInternal(): userId is null or empty.");
					return;
				}
				if (GetPlayer(text) != null)
				{
					bool flag = CreateNetworkObject(ref nobj);
					return;
				}
				global::UnityEngine.Coroutine coroutine = global::CP.SingletonMonoBehaviour<global::CP.SingletonManager>.Instance.StartCoroutine(WaitUserJoined(text, 1f, () =>
				{
					CreateNetworkObject(ref nobj);
				}));
			}
			catch (global::System.Exception exception)
			{
				object[] array = new object[1];
				if (text != null)
				{
					array[0] = text;
					global::CP.LogUtility.LogError("Exception: OnNetworkObjectInstatiateInternal(): userId={0}", array);
					global::CP.LogUtility.LogException(exception);
				}
				else
				{
					array[0] = text;
					global::CP.LogUtility.LogError("Exception: OnNetworkObjectInstatiateInternal(): userId={0}", array);
					global::CP.LogUtility.LogException(exception);
				}
			}
		}

		protected global::System.Collections.IEnumerator WaitUserJoined(string userId, float timeout, global::System.Action onFinished)
		{
			float startTime = global::UnityEngine.Time.realtimeSinceStartup;
			while (true)
			{
				if (GetPlayer(userId) != null)
				{
					onFinished?.Invoke();
					break;
				}
				if (global::UnityEngine.Time.realtimeSinceStartup - startTime > timeout)
				{
					break;
				}
				yield return null;
			}
		}

		protected void OnNetworkObjectDestroyInternal(byte[] payload)
		{
			try
			{
				DestroySpawnedNetworkObject(global::CP.BinarySerializer.Deserialize<ViewIdPayload>(payload).viewId);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected bool CreateNetworkObject(ref NetworkObject nobj)
		{
			if (EnableNetworkObjectInstantiated)
			{
				string name = global::UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
				if (!nobj.scenes.Contains(name))
				{
					return false;
				}
				global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Room.SpawnNetworkObect> dictionary = spawnNetworkObjects;
				int viewId = nobj.viewId;
				if (dictionary.ContainsKey(viewId) && spawnNetworkObjects[viewId].view.NetworkObject.prefab == nobj.prefab && spawnNetworkObjects[viewId].view.NetworkObject.ownerUserId == nobj.ownerUserId)
				{
					return false;
				}
				global::UnityEngine.GameObject gameObject = CreateNetworkObjectPrefab(nobj);
				if (gameObject == null)
				{
					return false;
				}
				global::UnityEngine.GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
				global::UnityEngine.Transform transform = gameObject2.transform;
				float y = nobj.position.y;
				float z = nobj.position.z;
				float x = nobj.position.x;
				transform.position = new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
				global::UnityEngine.Transform transform2 = gameObject2.transform;
				float z2 = nobj.rotate.z;
				float w = nobj.rotate.w;
				float x2 = nobj.rotate.x;
				float y2 = nobj.rotate.y;
				transform2.rotation = new global::UnityEngine.Quaternion
				{
					x = x2,
					y = y2,
					z = z2,
					w = w
				};
				global::UnityEngine.Transform transform3 = gameObject2.transform;
				float y3 = nobj.scale.y;
				float z3 = nobj.scale.z;
				float x3 = nobj.scale.x;
				transform3.localScale = new global::UnityEngine.Vector3
				{
					x = x3,
					y = y3,
					z = z3
				};
				NetworkView networkView = gameObject2.GetComponentInChildren<NetworkView>(includeInactive: true);
				SpawnNetworkObect spawnNetworkObect;
				if (networkView == null)
				{
					networkView = gameObject2.AddComponent<NetworkView>();
					networkView.Setup(nobj, this, _myUserIds.Contains(nobj.ownerUserId));
					spawnNetworkObect = new SpawnNetworkObect();
				}
				else
				{
					networkView.Setup(nobj, this, _myUserIds.Contains(nobj.ownerUserId));
					spawnNetworkObect = new SpawnNetworkObect();
				}
				spawnNetworkObect.view = networkView;
				spawnNetworkObect.gameObject = gameObject2;
				if (spawnNetworkObjects.ContainsKey(viewId))
				{
					DestroySpawnedNetworkObject(viewId);
				}
				spawnNetworkObjects.Add(viewId, spawnNetworkObect);
				this.OnNetworkObjectInstantiateHandler?.Invoke(nobj, gameObject2);
				return true;
			}
			return false;
		}

		protected virtual global::UnityEngine.GameObject CreateNetworkObjectPrefab(NetworkObject nobj)
		{
			return global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(nobj.prefab);
		}

		protected void DestroySpawnedNetworkObject(string userId)
		{
			global::System.Collections.Generic.List<global::CP.Realtime.NetworkObject> list = new global::System.Collections.Generic.List<global::CP.Realtime.NetworkObject>();
			foreach (SpawnNetworkObect value in spawnNetworkObjects.Values)
			{
				if (value.view.NetworkObject.ownerUserId == userId)
				{
					list.Add(value.view.NetworkObject);
					UnityEngine.Object.Destroy(value.gameObject);
					value.view = null;
					value.gameObject = null;
				}
			}
			foreach (NetworkObject item in list)
			{
				if (spawnNetworkObjects.ContainsKey(item.viewId))
				{
					bool flag = spawnNetworkObjects.Remove(item.viewId);
					this.OnNetworkObjectDestroyHandler?.Invoke(item);
				}
			}
		}

		protected void DestroyMyNetworkObject()
		{
			global::System.Collections.Generic.List<global::CP.Realtime.NetworkObject> list = new global::System.Collections.Generic.List<global::CP.Realtime.NetworkObject>();
			foreach (SpawnNetworkObect value in spawnNetworkObjects.Values)
			{
				NetworkView view = value.view;
				if (view.IsMine)
				{
					list.Add(view.NetworkObject);
					UnityEngine.Object.Destroy(value.gameObject);
					value.view = null;
					value.gameObject = null;
				}
			}
			foreach (NetworkObject item in list)
			{
				if (spawnNetworkObjects.ContainsKey(item.viewId))
				{
					DestroyNetworkObject(item.viewId);
				}
			}
		}

		public void DestroySpawnedNetworkObjectAll()
		{
			foreach (SpawnNetworkObect value in spawnNetworkObjects.Values)
			{
				NetworkObject networkObject = value.view.NetworkObject;
				if (value.gameObject != null)
				{
					UnityEngine.Object.Destroy(value.gameObject);
				}
				value.view = null;
				value.gameObject = null;
				this.OnNetworkObjectDestroyHandler?.Invoke(networkObject);
			}
			spawnNetworkObjects.Clear();
		}

		protected void DestroySpawnedNetworkObject(int viewId)
		{
			if (spawnNetworkObjects.ContainsKey(viewId) && spawnNetworkObjects[viewId].gameObject != null)
			{
				NetworkObject networkObject = spawnNetworkObjects[viewId].view.NetworkObject;
				UnityEngine.Object.Destroy(spawnNetworkObjects[viewId].gameObject);
				spawnNetworkObjects[viewId].view = null;
				spawnNetworkObjects[viewId].gameObject = null;
				bool flag = spawnNetworkObjects.Remove(viewId);
				this.OnNetworkObjectDestroyHandler?.Invoke(networkObject);
			}
		}

		protected virtual void OnNetworkObjectInstantiated(NetworkObject nobj, global::UnityEngine.GameObject go)
		{
		}

		protected virtual void OnNetworkObjectDestroy(NetworkObject nobj)
		{
		}

		protected virtual void OnMatchmakeConditionChanged(uint statusCode, bool isSuccess)
		{
		}

		protected Player GetPushedPlayer(string uid)
		{
			if (!players.ContainsKey(uid))
			{
				players.Add(uid, new Player(uid, protocol, playerPropertyKeyMap));
			}
			return players[uid];
		}

		protected virtual void SwitchMasterClient(string newOwnerId)
		{
			if (string.IsNullOrEmpty(newOwnerId.Trim()))
			{
				return;
			}
			foreach (Player value in players.Values)
			{
				value.UpdateMasterClient(newOwnerId);
			}
			Player pushedPlayer = GetPushedPlayer(newOwnerId);
			UpdateMasterClient(newOwnerId);
			this.OnSwitchMasterClientHandler?.Invoke(pushedPlayer);
		}

		protected void InvokeJoinError(uint status)
		{
			JoinPattern joinPattern = this.joinPattern;
			if ((uint)joinPattern > 5u)
			{
				return;
			}
			global::System.Action action;
			global::System.Action<global::CP.Realtime.Room.JoinFailedCause> action2;
			switch (joinPattern)
			{
			case JoinPattern.Recreate:
				action = this.OnRecreateRoomFailedHandler;
				if (action != null)
				{
					break;
				}
				return;
			case JoinPattern.DirectMove:
				action2 = this.OnMoveRoomFailedHandler;
				if (action2 == null)
				{
					return;
				}
				goto IL_0177;
			case JoinPattern.MatchingMove:
				action2 = this.OnMatchingMoveRoomFailedHandler;
				if (action2 == null)
				{
					return;
				}
				goto IL_0177;
			case JoinPattern.RandomJoin:
				action2 = this.OnJoinRandomRoomFailedHandler;
				if (action2 == null)
				{
					return;
				}
				goto IL_0177;
			case JoinPattern.DirectJoin:
				if (isRejoin)
				{
					OnRejoinRoomFailed();
					isRejoin = false;
					return;
				}
				action2 = this.OnJoinRoomFailedHandler;
				if (action2 != null)
				{
					goto IL_0177;
				}
				return;
			default:
				{
					action = this.OnCreateRoomFailedHandler;
					if (action == null)
					{
						return;
					}
					break;
				}
				IL_0177:
				action2((status != 5) ? JoinFailedCause.NotFound : JoinFailedCause.OfflineRoom);
				return;
			}
			action();
		}

		private void ExecuteJoinPostProcess()
		{
			global::CP.SingletonMonoBehaviour<global::CP.SingletonManager>.Instance.StartCoroutine(ExecuteJoinPostProcessCore());
		}

		private global::System.Collections.IEnumerator ExecuteJoinPostProcessCore()
		{
			while (true)
			{
				switch (CurrentJoinStatus)
				{
				default:
					yield return null;
					break;
				case JoinStatus.PreJoined:
				{
					yield return global::CP.SystemUtility.WaitForSeconds(0.25f);
					CurrentJoinStatus = JoinStatus.PostJoining;
					DynamicPropertyPayload playerProperty = MyPlayer.Property.PackToObject();
					byte[] payload = global::CP.BinarySerializer.Serialize(new PostProcessPayload
					{
						playerProperty = playerProperty
					});
					IProtocol protocol = this.protocol;
					uint ver = CmdVersion;
					if (syncType != RoomSyncType.All)
					{
						protocol.RSend(ver, 1042u, payload);
					}
					else
					{
						protocol.RSend(ver, 1032u, payload);
					}
					yield break;
				}
				case JoinStatus.Canceled:
					CurrentJoinStatus = joinStatusCancelNext;
					yield break;
				}
			}
		}

		protected virtual void ResponseJoinPostProcess(uint cmd, uint status, byte[] payload)
		{
			if (status == 1)
			{
				bool flag = isRejoin;
				CurrentJoinStatus = JoinStatus.Joined;
				switch (cmd)
				{
				case 1032u:
				{
					RoomSyncData data2 = global::CP.BinarySerializer.Deserialize<RoomSyncData>(payload);
					_createdTime = data2.roomCreateTime;
					_roomID = data2.roomId;
					RoomId = data2.roomId;
					if (SetupRoomSyncData(ref data2, flag ? SyncReason.Restore : SyncReason.Join))
					{
						CallJoinPatternProcessInternal(data2.isJoin);
						break;
					}
					global::CP.LogUtility.LogError("同期データに異常があったため、入室エラーとします。");
					InvokeJoinError(1u);
					break;
				}
				default:
					CallJoinPatternProcessInternal(isJoin: false);
					break;
				case 1042u:
				{
					RoomSyncDataMinimal data = global::CP.BinarySerializer.Deserialize<RoomSyncDataMinimal>(payload);
					_createdTime = data.roomCreateTime;
					_roomID = data.roomId;
					RoomId = data.roomId;
					SetupRoomSyncData(ref data, flag ? SyncReason.Restore : SyncReason.Join);
					CallJoinPatternProcessInternal(data.isJoin);
					break;
				}
				}
			}
			else
			{
				InvokeJoinError(status);
			}
		}

		protected void CallJoinPatternProcessInternal(bool isJoin)
		{
			JoinPattern joinPattern = this.joinPattern;
			if ((uint)joinPattern > 5u)
			{
				return;
			}
			global::System.Action action;
			switch (joinPattern)
			{
			case JoinPattern.Recreate:
				action = this.OnRecreateRoomHandler;
				if (action == null)
				{
					return;
				}
				break;
			case JoinPattern.MatchingMove:
				if (isJoin)
				{
					goto case JoinPattern.DirectMove;
				}
				action = this.OnCreateMoveRoomHandler;
				if (action == null)
				{
					return;
				}
				break;
			case JoinPattern.DirectMove:
				action = this.OnMoveRoomHandler;
				if (action == null)
				{
					return;
				}
				break;
			case JoinPattern.RandomJoin:
				if (isJoin)
				{
					goto case JoinPattern.DirectJoin;
				}
				goto default;
			case JoinPattern.DirectJoin:
				OnJoinRoomCustomInternal();
				return;
			default:
				action = this.OnCreateRoomHandler;
				if (action != null)
				{
					break;
				}
				return;
			}
			action();
		}

		protected virtual void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
		{
			if (ver == 0)
			{
				return;
			}
			UserIndexPayload userIndexPayload;
			Player player;
			try
			{
				if (ver == 1)
				{
					if (cmd == 600)
					{
						roomMemberIds = global::Diarkis.Lib.Packet.ToStringList(payload).ToList();
					}
					return;
				}
				InnerServerTimestamp.Response(cmd, status, payload);
				if (cmd < 1060)
				{
					if ((uint)((int)cmd + -1010) <= 32u)
					{
						global::System.Action<uint, bool> action;
						switch ((int)cmd + -1010)
						{
						case 3:
							return;
						case 4:
							return;
						case 7:
							return;
						case 8:
							return;
						case 13:
							return;
						case 14:
							return;
						case 15:
							return;
						case 16:
							return;
						case 17:
							return;
						case 18:
							return;
						case 20:
							return;
						case 21:
							return;
						case 23:
							return;
						case 24:
							return;
						case 26:
							return;
						case 27:
							return;
						case 28:
							return;
						case 30:
							return;
						case 31:
							return;
						case 25:
							break;
						case 22:
						case 32:
							ResponseJoinPostProcess(cmd, status, payload);
							return;
						case 12:
							if (status == 1)
							{
								RoomSynced(payload, RoomSyncType.Simple);
								return;
							}
							Reset();
							this.OnRoomSyncErrorHandler?.Invoke();
							return;
						case 11:
							userIndexPayload = global::CP.BinarySerializer.Deserialize<UserIndexPayload>(payload);
							player = GetPlayer(userIndexPayload.userId);
							goto IL_098a;
						case 5:
							action = this.OnMatchmakeConditionChangedHandler;
							if (status == 1)
							{
								action?.Invoke(1u, arg2: true);
							}
							else
							{
								action?.Invoke(status, arg2: false);
							}
							return;
						case 2:
							if (status == 1)
							{
								RoomSynced(payload, RoomSyncType.All);
								return;
							}
							Reset();
							this.OnRoomSyncErrorHandler?.Invoke();
							return;
						case 1:
							ParsePlayerInfo(payload, status);
							return;
						default:
							if (status == 1)
							{
								JoinRoomPayload joinRoomPayload5 = global::CP.BinarySerializer.Deserialize<JoinRoomPayload>(payload);
								_createdTime = joinRoomPayload5.roomCreateTime;
								_roomID = joinRoomPayload5.roomId;
								RoomId = joinRoomPayload5.roomId;
								IsCreatedRoom = true;
								CurrentJoinStatus = JoinStatus.PostJoining;
								ResponseJoinPostProcess(1010u, 1u, payload);
							}
							else
							{
								InvokeJoinError(status);
							}
							return;
						case 10:
						case 19:
						case 29:
							goto IL_0654;
						case 9:
							goto IL_06ae;
						case 6:
							goto IL_075a;
						}
						if (status == 1)
						{
							MatchingMoveOrScaleUpPayload matchingMoveOrScaleUpPayload = global::CP.BinarySerializer.Deserialize<MatchingMoveOrScaleUpPayload>(payload);
							if (!matchingMoveOrScaleUpPayload.isMoved)
							{
								this.OnMatchmakeConditionChangedHandler?.Invoke(1u, arg2: true);
								CurrentJoinStatus = JoinStatus.Canceled;
								joinStatusCancelNext = JoinStatus.Joined;
							}
							else
							{
								MoveRoomProcess(matchingMoveOrScaleUpPayload.joinPayload.roomCreateTime, matchingMoveOrScaleUpPayload.joinPayload.roomId);
							}
							this.OnMatchingMoveOrScaleUpHandler?.Invoke(matchingMoveOrScaleUpPayload.isMoved);
						}
						else
						{
							this.OnMatchingMoveOrScaleUpHandler?.Invoke(obj: false);
							this.OnMatchmakeConditionChangedHandler?.Invoke(status, arg2: false);
						}
						return;
					}
					if (cmd == 1049)
					{
						goto IL_06ae;
					}
					if (cmd == 1059)
					{
						goto IL_0654;
					}
					return;
				}
				if (cmd <= 2000)
				{
					if (cmd == 1300)
					{
						goto IL_075a;
					}
					return;
				}
				switch (cmd)
				{
				case 10111u:
					if (status == 1)
					{
						JoinRoomPayload joinRoomPayload = global::CP.BinarySerializer.Deserialize<JoinRoomPayload>(payload);
						_createdTime = joinRoomPayload.roomCreateTime;
						_roomID = joinRoomPayload.roomId;
						RoomId = joinRoomPayload.roomId;
						IsCreatedRoom = false;
						CurrentJoinStatus = JoinStatus.PostJoining;
						ResponseJoinPostProcess(10111u, 1u, payload);
					}
					else
					{
						InvokeJoinError(status);
					}
					break;
				case 3090u:
					if (status != 1)
					{
						InvokeJoinError(status);
					}
					break;
				}
				return;
				IL_06ae:
				if (status != 1)
				{
					InvokeJoinError(status);
					return;
				}
				JoinRoomPayload joinRoomPayload2 = global::CP.BinarySerializer.Deserialize<JoinRoomPayload>(payload);
				_createdTime = joinRoomPayload2.roomCreateTime;
				_roomID = joinRoomPayload2.roomId;
				RoomId = joinRoomPayload2.roomId;
				goto end_IL_001c;
				IL_075a:
				if (status != 1)
				{
					InvokeJoinError(status);
					return;
				}
				JoinRoomPayload joinRoomPayload3 = global::CP.BinarySerializer.Deserialize<JoinRoomPayload>(payload);
				if (!joinRoomPayload3.isJoined)
				{
					string empty = string.Empty;
					_createdTime = 0u;
					_roomID = empty;
					RoomId = empty;
					global::System.Action<string> action2 = this.OnEmptyRoomCreatedHandler;
					CurrentJoinStatus = JoinStatus.None;
					action2?.Invoke(joinRoomPayload3.roomId);
					return;
				}
				_roomID = joinRoomPayload3.roomId;
				_createdTime = joinRoomPayload3.roomCreateTime;
				RoomId = joinRoomPayload3.roomId;
				goto end_IL_001c;
				IL_0654:
				if (status == 1)
				{
					JoinRoomPayload joinRoomPayload4 = global::CP.BinarySerializer.Deserialize<JoinRoomPayload>(payload);
					MoveRoomProcess(joinRoomPayload4.roomCreateTime, joinRoomPayload4.roomId);
				}
				else
				{
					InvokeJoinError(status);
				}
				return;
				end_IL_001c:;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			CurrentJoinStatus = JoinStatus.PreJoined;
			return;
			IL_098a:
			player?.UpdateIndex(userIndexPayload.index);
		}

		protected void MoveRoomProcess(ref JoinRoomPayload data)
		{
			MoveRoomProcess(data.roomCreateTime, data.roomId);
		}

		protected void MoveRoomProcess(uint roomCreateTime, string roomId)
		{
			MoveRoomAfterProcess();
			_createdTime = roomCreateTime;
			_roomID = roomId;
			RoomId = roomId;
			CurrentJoinStatus = JoinStatus.PreJoined;
		}

		private void MoveRoomAfterProcess()
		{
			prevRoomProperty = roomProperty;
			prevPlayerProperty = MyPlayer.Property;
			if (nextRoomProperty != null)
			{
				MyPlayer.SwitchProperty(nextPlayerProperty);
				roomProperty = nextRoomProperty;
				roomProperty.ClearAll();
			}
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player> dictionary = players;
			if (dictionary != null)
			{
				dictionary.Clear();
				players.Add(MyPlayer.UserId, MyPlayer);
			}
			nextRoomProperty = null;
			nextPlayerProperty = null;
		}

		protected virtual void ParsePlayerInfo(byte[] payload, uint status)
		{
			if (status == 1)
			{
				try
				{
					RoomSyncPlayerMaximal syncData = global::CP.BinarySerializer.Deserialize<RoomSyncPlayerMaximal>(payload);
					Player pushedPlayer = GetPushedPlayer(syncData.userId);
					if (syncData.isOwner)
					{
						UpdateMasterClient(syncData.userId);
					}
					pushedPlayer.ImportSyncData(syncData);
					ValidateUserIndex(pushedPlayer);
					if (syncData.networkObjects != null)
					{
						int num = syncData.networkObjects.Length;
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
								bool flag = CreateNetworkObject(ref syncData.networkObjects[num4]);
								int num5 = syncData.networkObjects.Length;
								if (num2 + 1L >= num5)
								{
									break;
								}
								num2++;
								num3 = (uint)num5;
								num4++;
							}
						}
						SyncProgressData syncProgressData = syncProgress;
						if (syncProgressData.status == SyncStatus.RequestUser)
						{
							syncProgressData.ServerNetworkObjects.AddRange(syncData.networkObjects);
						}
					}
					SyncProgressData syncProgressData2 = syncProgress;
					if (syncProgressData2.status == SyncStatus.RequestUser && syncProgressData2.Reason == SyncReason.Restore)
					{
						this.OnRestorePlayerHandler?.Invoke(pushedPlayer.UserId);
					}
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			SyncProgressData syncProgressData3 = syncProgress;
			if (syncProgressData3.status == SyncStatus.RequestUser)
			{
				syncProgressData3.ResponseCount++;
			}
		}

		protected void SetupBasicData(ref RoomSyncData data)
		{
			_createdTime = data.roomCreateTime;
			_roomID = data.roomId;
			RoomId = data.roomId;
		}

		protected void SetupBasicData(uint roomCreateTime, string roomId)
		{
			_createdTime = roomCreateTime;
			_roomID = roomId;
			RoomId = roomId;
		}

		protected bool SetupRoomSyncData(ref RoomSyncData data, SyncReason reason)
		{
			SetupMasterClient(data.ownerId);
			roomProperty.Unpack(data.roomProperty);
			bool result = SetupPlayerProperty(data.players, shouldUpdateIndex: true);
			NetworkObject[] networkObjects = data.networkObjects;
			if (networkObjects != null)
			{
				long num = 0L;
				while (true)
				{
					int num2 = networkObjects.Length;
					if (num >= num2)
					{
						break;
					}
					if ((uint)num >= (uint)num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					bool flag = CreateNetworkObject(ref networkObjects[(nint)num]);
					networkObjects = data.networkObjects;
					num++;
				}
				global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
				foreach (int key in spawnNetworkObjects.Keys)
				{
					int viewId = key;
					if (!data.networkObjects.Any((NetworkObject x) =>
					{
						int num3 = viewId;
						return x.viewId == num3;
					}) && (!(spawnNetworkObjects[viewId].view != null) || !spawnNetworkObjects[viewId].view.IsMine))
					{
						list.Add(viewId);
					}
				}
				foreach (int item in list)
				{
					DestroySpawnedNetworkObject(item);
				}
			}
			else
			{
				spawnNetworkObjects.Clear();
			}
			RestoreRoomSyncPlayer(data.players, reason);
			syncProgress.status = SyncStatus.Complete;
			return result;
		}

		protected void SetupMasterClient(string ownerId)
		{
			if (!string.IsNullOrEmpty(ownerId))
			{
				Player pushedPlayer = GetPushedPlayer(ownerId);
				UpdateMasterClient(ownerId);
			}
		}

		protected bool SetupPlayerProperty(RoomSyncPlayer[] roomSyncPlayers, bool shouldUpdateIndex)
		{
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player>.ValueCollection.Enumerator enumerator;
			if (roomSyncPlayers != null)
			{
				if (roomSyncPlayers.Length < 1)
				{
					enumerator = players.Values.GetEnumerator();
				}
				else
				{
					long num = 0L;
					int num2;
					while (true)
					{
						string userId = roomSyncPlayers[(nint)num].userId;
						RoomSyncPlayer syncData = roomSyncPlayers[(nint)num];
						Player pushedPlayer = GetPushedPlayer(userId);
						pushedPlayer.ImportSyncData(syncData);
						if (shouldUpdateIndex)
						{
							ValidateUserIndex(pushedPlayer);
						}
						num2 = roomSyncPlayers.Length;
						if (num + 1L >= num2)
						{
							break;
						}
						num++;
					}
					if (num2 != 1)
					{
						enumerator = players.Values.GetEnumerator();
					}
					else
					{
						Player pushedPlayer2 = GetPushedPlayer(roomSyncPlayers[0].userId);
						UpdateMasterClient(roomSyncPlayers[0].userId);
						enumerator = players.Values.GetEnumerator();
					}
				}
			}
			else
			{
				enumerator = players.Values.GetEnumerator();
			}
			bool flag;
			while (true)
			{
				try
				{
					flag = enumerator.MoveNext();
					if (flag)
					{
						if (enumerator.Current.Property.Count > 0)
						{
							continue;
						}
						global::CP.LogUtility.LogError("PlayerProperyが空のユーザを検知 " + enumerator.Current.UserId);
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						return true;
					}
					throw;
				}
				break;
			}
			enumerator.Dispose();
			return !flag;
		}

		protected void SetupRoomSyncData(ref RoomSyncDataMinimal data, SyncReason reason, bool needsValidateUserIndex = true)
		{
			if (!string.IsNullOrEmpty(data.ownerId))
			{
				Player pushedPlayer = GetPushedPlayer(data.ownerId);
				UpdateMasterClient(data.ownerId);
			}
			global::System.Collections.Generic.Dictionary<int, byte[]> values = data.roomProperty.values;
			if (values != null)
			{
				RoomProperty roomProperty = this.roomProperty;
				byte isRSend = data.roomProperty.isRSend;
				roomProperty.Unpack(new DynamicPropertyPayload
				{
					isRSend = isRSend,
					values = values
				});
			}
			string[] userIds = data.userIds;
			if (userIds != null && userIds.Length == 1 && userIds[0] == myUserId)
			{
				UpdateMasterClient(myUserId);
			}
			MyPlayer.ImportSyncData(data.mySyncPlayer);
			if (needsValidateUserIndex)
			{
				ValidateUserIndex(MyPlayer);
			}
			StartSync(data, reason);
		}

		protected void StartSync(RoomSyncDataMinimal data, SyncReason reason, int startOffset = 0)
		{
			global::CP.SystemUtility.StopCoroutine(executor, syncCoroutine);
			syncProgress.Reason = reason;
			syncCoroutine = StartSyncCore(data, startOffset);
			executor.StartCoroutine(syncCoroutine);
		}

		protected global::System.Collections.IEnumerator StartSyncCore(RoomSyncDataMinimal data, int startOffset = 0)
		{
			string[] userIds = data.userIds;
			if (userIds != null && userIds.Length != 0)
			{
				syncProgress.Reset();
				syncProgress.Data = data;
				syncProgress.RequestCount = global::System.Math.Max(startOffset + -1, 0);
				SyncProgressData syncProgressData = syncProgress;
				int num = syncProgressData.RequestCount;
				syncProgressData.status = SyncStatus.RequestUser;
				syncProgressData.ResponseCount = num;
				float requestInterval = 0.05f;
				long num2 = (uint)num;
				SyncProgressData syncProgressData2;
				while (true)
				{
					int i = num;
					syncProgressData2 = syncProgress;
					string[] userIds2 = syncProgressData2.Data.userIds;
					if (num >= userIds2.Length)
					{
						break;
					}
					syncProgressData2.RequestCount++;
					string text = userIds2[(nint)num2];
					if (text == myUserId)
					{
						SyncProgressData syncProgressData3 = syncProgress;
						syncProgressData3.ResponseCount++;
					}
					else
					{
						RequestPlayerInfo(text);
						while (true)
						{
							SyncProgressData syncProgressData4 = syncProgress;
							int responseCount = syncProgressData4.ResponseCount;
							if (syncProgressData4.RequestCount <= responseCount)
							{
								break;
							}
							yield return null;
						}
						yield return new global::UnityEngine.WaitForSeconds(requestInterval);
					}
					int num3 = i;
					num = num3 + 1;
					num2 = (uint)(num3 + 1);
				}
				syncProgressData2.status = SyncStatus.CleanUpNetworkObject;
			}
			else
			{
				syncCoroutine = null;
				syncProgress.Reset();
			}
			CleanupNetworkObjects();
			syncProgress.status = SyncStatus.Complete;
		}

		private void CleanupNetworkObjects()
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			foreach (int key2 in spawnNetworkObjects.Keys)
			{
				int viewId = key2;
				bool flag = syncProgress.ServerNetworkObjects.Any((NetworkObject x) =>
				{
					int num = viewId;
					return x.viewId == num;
				});
				global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Room.SpawnNetworkObect> dictionary = spawnNetworkObjects;
				int key = viewId;
				if (flag)
				{
					if (!hashSet.Contains(dictionary[key].view.NetworkObject.ownerUserId))
					{
						bool flag2 = hashSet.Add(spawnNetworkObjects[viewId].view.NetworkObject.ownerUserId);
					}
				}
				else if (!(dictionary[key].view != null) || !spawnNetworkObjects[viewId].view.IsMine)
				{
					list.Add(viewId);
				}
			}
			foreach (int item in list)
			{
				NetworkView view = spawnNetworkObjects[item].view;
				global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player> dictionary2 = players;
				string ownerUserId = view.NetworkObject.ownerUserId;
				if (!dictionary2.ContainsKey(ownerUserId) || hashSet.Contains(ownerUserId))
				{
					DestroySpawnedNetworkObject(item);
				}
			}
		}

		public void StopSync()
		{
			global::CP.SystemUtility.StopCoroutine(executor, syncCoroutine);
		}

		protected virtual void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
		{
			if (ver < 2)
			{
				return;
			}
			try
			{
				if (cmd <= 1300)
				{
					if (cmd <= 1032)
					{
						if (cmd <= 1020)
						{
							switch (cmd)
							{
							default:
								return;
							case 998u:
							{
								global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.Packet.ToBytesList(payload);
								if (list.Count < 1)
								{
									return;
								}
								int num = 0;
								while (true)
								{
									SwitchMasterClient(global::System.Text.Encoding.UTF8.GetString(list[num]));
									if (num + 1 >= list.Count)
									{
										break;
									}
									num++;
								}
								return;
							}
							case 1020u:
								break;
							}
						}
						else if (cmd != 1029)
						{
							if (cmd != 1032)
							{
								return;
							}
							goto IL_094b;
						}
					}
					else
					{
						if (cmd > 1042)
						{
							switch (cmd)
							{
							case 1300u:
							{
								if (CurrentJoinStatus != JoinStatus.Joined)
								{
									break;
								}
								int num4 = ExtractReceivedBuffers(payload);
								if (num4 < 1)
								{
									break;
								}
								int num5 = 0;
								while (true)
								{
									MoveRoomAnnouncePayload moveRoomAnnouncePayload = global::CP.BinarySerializer.Deserialize<MoveRoomAnnouncePayload>(_receiveBufferList[num5].Buffer);
									this.OnAnnounceRecreateRoomHandler?.Invoke(moveRoomAnnouncePayload.userId, moveRoomAnnouncePayload.roomId);
									if (num4 == num5 + 1)
									{
										break;
									}
									num5++;
								}
								break;
							}
							case 1055u:
							{
								int num2 = ExtractReceivedBuffers(payload);
								if (num2 < 1)
								{
									break;
								}
								int num3 = 0;
								while (true)
								{
									OnNetworkObjectDestroyInternal(_receiveBufferList[num3].Buffer);
									if (num2 == num3 + 1)
									{
										break;
									}
									num3++;
								}
								break;
							}
							}
							return;
						}
						if (cmd != 1035)
						{
							if (cmd != 1042)
							{
								return;
							}
							goto IL_094b;
						}
					}
					if (CurrentJoinStatus != JoinStatus.Joined)
					{
						return;
					}
					int num6 = ExtractReceivedBuffers(payload);
					if (num6 < 1)
					{
						return;
					}
					int num7 = 0;
					while (true)
					{
						MoveRoomAnnouncePayload moveRoomAnnouncePayload2 = global::CP.BinarySerializer.Deserialize<MoveRoomAnnouncePayload>(_receiveBufferList[num7].Buffer);
						this.OnAnnounceMoveRoomHandler?.Invoke(moveRoomAnnouncePayload2.userId, moveRoomAnnouncePayload2.roomId);
						if (num6 == num7 + 1)
						{
							break;
						}
						num7++;
					}
					return;
				}
				if (cmd <= 2000)
				{
					if (cmd <= 1540)
					{
						if (cmd != 1530 && cmd != 1540)
						{
							return;
						}
						int num8 = ExtractReceivedBuffers(payload);
						if (num8 < 1)
						{
							return;
						}
						int num9 = 0;
						while (true)
						{
							OnNetworkObjectInstatiateInternal(_receiveBufferList[num9].Buffer);
							if (num8 == num9 + 1)
							{
								break;
							}
							num9++;
						}
						return;
					}
					switch (cmd)
					{
					case 2000u:
					{
						int num12 = ExtractReceivedBuffers(payload);
						if (num12 < 1)
						{
							break;
						}
						int num13 = 0;
						while (true)
						{
							RoomPropertyChanged(_receiveBufferList[num13].Buffer);
							if (num12 == num13 + 1)
							{
								break;
							}
							num13++;
						}
						break;
					}
					case 1550u:
					{
						int num10 = ExtractReceivedBuffers(payload);
						if (num10 < 1)
						{
							break;
						}
						int num11 = 0;
						while (true)
						{
							SyncTransformData data = global::CP.BinarySerializer.Deserialize<SyncTransformData>(_receiveBufferList[num11].Buffer);
							if (spawnNetworkObjects.ContainsKey(data.viewId))
							{
								spawnNetworkObjects[data.viewId].view.OnPush(1550u, data);
							}
							if (num10 == num11 + 1)
							{
								break;
							}
							num11++;
						}
						break;
					}
					}
					return;
				}
				if (cmd <= 10020)
				{
					switch (cmd)
					{
					default:
						return;
					case 10010u:
					{
						int num14 = ExtractReceivedBuffers(payload);
						if (num14 < 1)
						{
							return;
						}
						int num15 = 0;
						while (true)
						{
							RoomPropertyChanged(_receiveBufferList[num15].Buffer);
							if (num14 == num15 + 1)
							{
								break;
							}
							num15++;
						}
						return;
					}
					case 10020u:
						break;
					}
				}
				else if (cmd != 10030)
				{
					if (cmd == 10111)
					{
						goto IL_094b;
					}
					return;
				}
				int num16 = ExtractReceivedBuffers(payload);
				if (num16 < 1)
				{
					return;
				}
				int num17 = 0;
				while (true)
				{
					PlyerPropertyChanged(_receiveBufferList[num17].Buffer);
					if (num16 == num17 + 1)
					{
						break;
					}
					num17++;
				}
				return;
				IL_094b:
				int num18 = ExtractReceivedBuffers(payload);
				if (num18 < 1)
				{
					return;
				}
				int num19 = 0;
				while (true)
				{
					OnCustomMemberJoinInternal(_receiveBufferList[num19].Buffer);
					if (num18 == num19 + 1)
					{
						break;
					}
					num19++;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnReset()
		{
			ClearEvent();
			SetupListeners();
		}

		protected virtual void ClearEvent()
		{
			this.OnRoomPropertyChangedHandler = null;
			this.OnPlayerPropertyChangedHandler = null;
			this.OnSwitchMasterClientHandler = null;
			this.OnRoomSyncCompleteHandler = null;
			this.OnRoomSyncErrorHandler = null;
			this.OnJoinRoomHandler = null;
			this.OnJoinRoomFailedHandler = null;
			this.OnJoinRandomRoomFailedHandler = null;
			this.OnCreateRoomHandler = null;
			this.OnRecreateRoomHandler = null;
			this.OnCreateRoomFailedHandler = null;
			this.OnRecreateRoomFailedHandler = null;
			this.OnEnterPlayerHandler = null;
			this.OnLeavePlayerHandler = null;
			this.OnRestorePlayerHandler = null;
			this.OnLeaveRoomHandler = null;
			this.OnLeaveRoomFailedHandler = null;
			this.OnMatchmakeConditionChangedHandler = null;
			this.OnNetworkObjectInstantiateHandler = null;
			this.OnNetworkObjectDestroyHandler = null;
			this.OnCreateMoveRoomHandler = null;
			this.OnMoveRoomHandler = null;
			this.OnMoveRoomFailedHandler = null;
			this.OnMatchingMoveRoomFailedHandler = null;
			this.OnAnnounceMoveRoomHandler = null;
			this.OnAnnounceRecreateRoomHandler = null;
			this.OnMatchingMoveOrScaleUpHandler = null;
			this.OnEmptyRoomCreatedHandler = null;
		}

		protected string GetRoomIDJust()
		{
			string text = _roomID;
			if (text.Length != 52)
			{
				text = string.Empty;
			}
			return text;
		}

		public int ExtractReceivedBuffers(byte[] payload)
		{
			int num = payload.Length;
			int num3;
			if (num >= 5)
			{
				int num2 = 0;
				num3 = 0;
				while (num2 + 4 < num)
				{
					int num4 = global::CP.CustomBitConverter.ToReverseInt32(payload, num2);
					if (num4 + (num2 + 4) > payload.Length)
					{
						return num3;
					}
					global::System.Collections.Generic.List<global::CP.ExpandableBuffer> receiveBufferList = _receiveBufferList;
					if (receiveBufferList.Count <= num3)
					{
						receiveBufferList.Add(new global::CP.ExpandableBuffer(num4));
					}
					global::CP.TExpandableBuffer<byte> tExpandableBuffer = _receiveBufferList[num3].Rewind().BlockCopy(payload, num2 + 4, num4);
					num = payload.Length;
					if (num4 + (num2 + 4) < num)
					{
						num2 = num4 + (num2 + 4);
						num3++;
						continue;
					}
					num3++;
					break;
				}
			}
			else
			{
				num3 = 0;
			}
			return num3;
		}
	}
}
