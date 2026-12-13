using System;
using System.Collections.Generic;
using System.Text;
using Diarkis;
using UnityEngine;

namespace CP.Realtime
{
	public class MultiplayCore<T> : global::CP.SingletonMonoBehaviour<T> where T : global::CP.SingletonMonoBehaviour<T>
	{
		protected struct ConnectInfo
		{
			public string address;

			public int port;

			public bool IsValid
			{
				get
				{
					if (string.IsNullOrEmpty(address))
					{
						return false;
					}
					return port != 0;
				}
			}

			public ConnectInfo(string address, int port)
			{
				this.address = address;
				this.port = port;
			}
		}

		public class ConnectResponse
		{
			public string WS;

			public string TCP;

			public string UDP;

			public string sid;

			public string encryptionKey;

			public string encryptionIV;

			public string encryptionMacKey;
		}

		protected Udp udp;

		protected Tcp tcp;

		protected string host;

		protected string uid;

		protected string clientKey;

		protected int responseCount;

		protected int pushCount;

		protected int connectRetry;

		protected internal int clientTimeout = 60000;

		protected Room room;

		protected global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Group> groups = new global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Group>();

		protected CommonMessage commonMessage;

		protected internal IProtocol currentProtocol;

		protected MultiplayCoreConst.ConnectionStatus connectionStatus;

		protected global::System.Action<bool> authCallback;

		protected bool cancelSetuplProtocol;

		private static DiarkisLogLevel logLevel = DiarkisLogLevel.INFO;

		public global::System.Action OnConnected { get; set; }

		public global::System.Action OnConnectFailed { get; set; }

		public global::System.Action OnDisconnected { get; set; }

		public global::System.Action OnErrorDisconnected { get; set; }

		public global::System.Action OnErrorForceTermination { get; set; }

		public global::System.Action<global::CP.Realtime.MultiplayCoreConst.ExceptionStatus> OnException { get; set; }

		public global::System.Action OnOffline { get; set; }

		public global::System.Action<bool> OnOnlineStatus { get; set; }

		public uint CmdVersion { get; protected set; }

		public string MultiplayVersion { get; protected set; }

		public bool IsOffline { get; protected set; }

		public int ProtocolExceptionCode { get; protected set; }

		public int ProtocolErrorReason
		{
			get
			{
				IProtocol protocol = currentProtocol;
				if (protocol != null)
				{
					int disconnectionReason = (protocol as Udp).GetDisconnectionReason();
					return (disconnectionReason != -1) ? disconnectionReason : 0;
				}
				return 0;
			}
		}

		public static DiarkisLogLevel LogLevel
		{
			get
			{
				return logLevel;
			}
			set
			{
				logLevel = value;
				if (logLevel != DiarkisLogLevel.DISABLE)
				{
					Diarkis.Logger.Level((int)logLevel);
				}
				else
				{
					Diarkis.Logger.Disable();
				}
			}
		}

		public MultiplayCoreConst.ConnectionStatus CurrentConnectionStatus
		{
			get
			{
				return connectionStatus;
			}
			set
			{
				connectionStatus = value;
			}
		}

		public bool IsConnected
		{
			get
			{
				if (currentProtocol != null)
				{
					return connectionStatus == MultiplayCoreConst.ConnectionStatus.Connected;
				}
				return false;
			}
		}

		public bool InRoom
		{
			get
			{
				if (currentProtocol != null)
				{
					if (connectionStatus != MultiplayCoreConst.ConnectionStatus.Connected)
					{
						return false;
					}
					Room room = this.room;
					if (room == null)
					{
						return false;
					}
					if (string.IsNullOrEmpty(room.RoomId))
					{
						return false;
					}
					Room room2 = this.room;
					if (room2.RoomId.Length != 52)
					{
						return false;
					}
					return room2.CurrentJoinStatus == Room.JoinStatus.Joined;
				}
				return false;
			}
		}

		public global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Group> Groups => groups;

		public Room Room => room;

		public override void OnInitialize()
		{
			commonMessage = new CommonMessage();
		}

		public void SetConfig(string clientKey, string host, string userId, uint cmdVersion)
		{
			UpdateConfig(clientKey, host, userId, cmdVersion);
			connectionStatus = MultiplayCoreConst.ConnectionStatus.None;
			IsOffline = false;
			cancelSetuplProtocol = false;
			ClearProtocol();
		}

		public void UpdateConfig(string clientKey, string host, string userId, uint cmdVersion)
		{
			this.clientKey = clientKey;
			this.host = host;
			uid = userId;
			CmdVersion = cmdVersion;
		}

		public void SetUserId(string userId)
		{
			uid = userId;
		}

		public void AttachRoomModule(Room attachRoom)
		{
			room = attachRoom;
			room.SetUserId(uid);
		}

		public void TakeOverRoomModule(Room nextRoom)
		{
			Room room = this.room;
			if (room != null)
			{
				nextRoom.TakeOver(room, this);
				this.room = nextRoom;
				this.room.SetUserId(uid);
			}
		}

		public void AttachGroupModule(string name, Group attachGroup)
		{
			bool flag = groups.ContainsKey(name);
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Group> dictionary = groups;
			if (flag)
			{
				dictionary[name] = attachGroup;
			}
			else
			{
				dictionary.Add(name, attachGroup);
			}
			groups[name].SetUserId(uid);
		}

		public Group GetGroup(string name)
		{
			if (groups.ContainsKey(name))
			{
				return groups[name];
			}
			return null;
		}

		public void DetachRoomModule()
		{
			room = null;
		}

		public void DetachGroupModule(string name)
		{
			if (groups.ContainsKey(name))
			{
				groups[name].DestroyGroup();
				groups.Remove(name);
			}
		}

		public void DetachGroupModuleAll()
		{
			foreach (Group value in groups.Values)
			{
				value.DestroyGroup();
			}
			groups.Clear();
		}

		public void ConnectSelfAuth(global::System.Action<bool> callback, int clientTimeout = 60000)
		{
			authCallback = callback;
			connectionStatus = MultiplayCoreConst.ConnectionStatus.None;
			IsOffline = false;
			cancelSetuplProtocol = false;
			ClearProtocol();
			connectRetry = 0;
			ConnectAuth();
			this.clientTimeout = clientTimeout;
		}

		private void ConnectAuth()
		{
			connectionStatus = MultiplayCoreConst.ConnectionStatus.Auth;
			string url = $"http://{host}/auth/{uid}";
			global::Diarkis.Http http = new global::Diarkis.Http();
			http.Get();
			http.Url(url);
			http.Header("ClientKey", clientKey);
			http.OnError += OnServerConnectionError;
			http.OnResponse += OnServerConnected;
			http.Send();
		}

		public void Initialize()
		{
			connectionStatus = MultiplayCoreConst.ConnectionStatus.None;
			IsOffline = false;
			cancelSetuplProtocol = false;
			ClearProtocol();
		}

		public void Initialize(string userId, uint cmdVersion, string multiplayVersion)
		{
			uid = userId;
			connectionStatus = MultiplayCoreConst.ConnectionStatus.None;
			IsOffline = false;
			cancelSetuplProtocol = false;
			ClearProtocol();
			MultiplayVersion = multiplayVersion;
			CmdVersion = cmdVersion;
		}

		public void ClearListener()
		{
			OnConnected = null;
			OnConnectFailed = null;
			OnDisconnected = null;
			OnErrorDisconnected = null;
			OnErrorForceTermination = null;
			OnOffline = null;
			OnOnlineStatus = null;
		}

		public virtual void Disconnect()
		{
			IProtocol protocol = currentProtocol;
			cancelSetuplProtocol = true;
			if (protocol != null)
			{
				connectionStatus = MultiplayCoreConst.ConnectionStatus.Disconnecting;
				protocol.Disconnect();
			}
		}

		public virtual void GetRoomMembers()
		{
			if (InRoom)
			{
				string roomId = room.RoomId;
				currentProtocol.Send(1u, 600u, global::System.Text.Encoding.UTF8.GetBytes(roomId));
			}
		}

		private void OnServerConnectionError(string err)
		{
			global::CP.LogUtility.LogError("HTTP Error: {0} {1}", err, connectRetry);
			int num = connectRetry;
			connectionStatus = MultiplayCoreConst.ConnectionStatus.Disconnected;
			connectRetry = num + 1;
			if (num + 1 > 3)
			{
				authCallback?.Invoke(obj: false);
			}
			else
			{
				ConnectAuth();
			}
		}

		private void OnServerConnected(string res)
		{
			authCallback?.Invoke(obj: true);
			SetupProtocol(global::CP.JsonSerializer.FromJson<ConnectResponse>(res));
		}

		protected void SetupProtocol(ConnectResponse info)
		{
			if (!cancelSetuplProtocol)
			{
				connectionStatus = MultiplayCoreConst.ConnectionStatus.ConnectToProtocol;
				ConnectInfo connectInfo = ParseConnectInfo(info.UDP);
				ConnectInfo connectInfo2 = ParseConnectInfo(info.TCP);
				if (connectInfo.IsValid)
				{
					udp = new Udp(16, 5000, CmdVersion);
					currentProtocol = udp;
					udp.SetClientKey(clientKey);
					udp.SetEchoTimeout(clientTimeout);
					string sid = info.sid;
					udp.SetEncryptionKeys(this.ConvertHexToBytes(sid), this.ConvertHexToBytes(info.encryptionKey), this.ConvertHexToBytes(info.encryptionIV), this.ConvertHexToBytes(info.encryptionMacKey));
					udp.OnResponse += OnProtocolResponse;
					udp.OnPush += OnProtocolPush;
					udp.OnException += OnProtocolException;
					udp.OnConnect += OnProtocolConnected;
					udp.OnDisconnect += OnProtocolDisconnected;
					udp.OnOffline += OnProtocolOffline;
					udp.ConnectDualMode(connectInfo.address, connectInfo.port);
					SetupCommon();
					SetupRoom();
					SetupGroup();
				}
				else if (connectInfo2.IsValid)
				{
					tcp = new Tcp(5000, CmdVersion);
					currentProtocol = tcp;
					tcp.SetClientKey(clientKey);
					string sid2 = info.sid;
					tcp.SetEncryptionKeys(this.ConvertHexToBytes(sid2), this.ConvertHexToBytes(info.encryptionKey), this.ConvertHexToBytes(info.encryptionIV), this.ConvertHexToBytes(info.encryptionMacKey));
					tcp.OnResponse += OnProtocolResponse;
					tcp.OnPush += OnProtocolPush;
					tcp.OnException += OnProtocolException;
					tcp.OnConnect += OnProtocolConnected;
					tcp.OnDisconnect += OnProtocolDisconnected;
					tcp.OnOffline += OnProtocolOffline;
					tcp.ConnectDualMode(connectInfo2.address, connectInfo2.port);
					SetupCommon();
					SetupRoom();
					SetupGroup();
				}
				else
				{
					global::CP.LogUtility.LogError("Protocol is not valid.");
				}
			}
		}

		protected void SetupCommon()
		{
			CommonMessage commonMessage = this.commonMessage;
			IsOffline = false;
			if (commonMessage != null)
			{
				commonMessage.Setup(currentProtocol, uid, this, CmdVersion);
				this.commonMessage.OnReceiveOnlineStatus = (bool isOnline) =>
				{
					global::System.Action<bool> action = OnOnlineStatus;
					IsOffline = !isOnline;
					action?.Invoke(isOnline);
				};
			}
		}

		protected void SetupRoom()
		{
			room?.Setup(currentProtocol, uid, this, CmdVersion);
		}

		public void SetupGroup()
		{
			using global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Group>.ValueCollection.Enumerator enumerator = groups.Values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Setup(currentProtocol, cmdVersion: CmdVersion, uid: uid, executor: this);
			}
		}

		public void SetupGroup(string groupName)
		{
			if (groups.ContainsKey(groupName))
			{
				groups[groupName].Setup(cmdVersion: CmdVersion, uid: uid, protocol: currentProtocol, executor: this);
			}
		}

		protected void ClearProtocol()
		{
			IProtocol protocol = currentProtocol;
			if (protocol != null)
			{
				switch (protocol.ProtocolType)
				{
				case ProtocolType.Udp:
					udp = null;
					break;
				case ProtocolType.Tcp:
					tcp = null;
					break;
				}
			}
		}

		public void RequestOnlineStatus()
		{
			commonMessage.GetOnlineStatus();
		}

		public void DestoryRoom()
		{
			room?.DestroyRoom();
		}

		protected void ResetRoom()
		{
			room?.Reset();
		}

		public void ResetGroup()
		{
			foreach (Group value in groups.Values)
			{
				value.Reset();
			}
		}

		public void DestoryGroup()
		{
			foreach (Group value in groups.Values)
			{
				value.DestroyGroup();
			}
		}

		public void DestroyModules()
		{
			room?.DestroyRoom();
			DestoryGroup();
		}

		protected internal byte[] ConvertHexToBytes(string hex)
		{
			int length = hex.Length;
			byte[] array;
			if (length != 0)
			{
				array = new byte[(int)((uint)((length < 0) ? (length + 1) : length) >> 1 << 1) >> 1];
				if (length >= 1)
				{
					int num = 0;
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						array[(nint)num2] = global::System.Convert.ToByte(hex.Substring(num, 2), 16);
						if (num + 2 >= length)
						{
							break;
						}
						num += 2;
						num2 = (uint)(num3 + 1);
						num3++;
					}
				}
			}
			else
			{
				array = null;
			}
			return array;
		}

		protected ConnectInfo ParseConnectInfo(string addressPort)
		{
			string empty = string.Empty;
			ConnectInfo connectInfo = default;
			connectInfo = new ConnectInfo(empty, 0);
			string address;
			int port;
			try
			{
				ConnectInfo connectInfo2 = connectInfo;
				if (!string.IsNullOrEmpty(addressPort))
				{
					connectInfo2 = connectInfo;
					connectInfo2 = connectInfo;
					string[] array = addressPort.Split(':');
					connectInfo2 = connectInfo;
					connectInfo2 = connectInfo;
					address = array[0];
					connectInfo2 = new ConnectInfo
					{
						address = address,
						port = connectInfo.port
					};
					connectInfo2 = new ConnectInfo
					{
						address = address,
						port = connectInfo.port
					};
					string s = array[1];
					connectInfo2 = new ConnectInfo
					{
						address = address,
						port = connectInfo.port
					};
					port = int.Parse(s);
					goto IL_0194;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				connectInfo = new ConnectInfo(string.Empty, 0);
			}
			return connectInfo;
			IL_0194:
			connectInfo = new ConnectInfo
			{
				address = address,
				port = port
			};
			return connectInfo;
		}

		protected void Update()
		{
			currentProtocol?.Update();
		}

		protected new void OnDestroy()
		{
			IProtocol protocol = currentProtocol;
			if (protocol != null && connectionStatus == MultiplayCoreConst.ConnectionStatus.Connected)
			{
				protocol.Disconnect();
			}
		}

		protected virtual void OnProtocolConnected(int status, bool reconnected)
		{
			if (status != 0)
			{
				Disconnect();
				OnConnectFailed?.Invoke();
				object[] array = new object[3] { status, reconnected, null };
				object obj = global::UnityEngine.Time.realtimeSinceStartup;
				if (obj != null)
				{
					array[2] = obj;
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "OnConnect status:{0} reconnected {1} Time:{2}", array);
				}
				else
				{
					array[2] = obj;
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "OnConnect status:{0} reconnected {1} Time:{2}", array);
				}
			}
			else
			{
				connectionStatus = MultiplayCoreConst.ConnectionStatus.Connected;
				if (!reconnected)
				{
					ExecutePostConnect();
				}
			}
		}

		private void ExecutePostConnect()
		{
			commonMessage.OnFinishedSendInitUserData = OnPostConnectFinished;
			OnPostConnectFinished(isSuccess: true);
		}

		private void OnPostConnectFinished(bool isSuccess)
		{
			commonMessage.OnFinishedSendInitUserData = null;
			global::System.Action action;
			if (isSuccess)
			{
				action = OnConnected;
				if (action == null)
				{
					return;
				}
			}
			else
			{
				Disconnect();
				action = OnConnectFailed;
				if (action == null)
				{
					return;
				}
			}
			action();
		}

		protected virtual void OnProtocolDisconnected(bool reconnecting)
		{
			if (global::UnityEngine.Application.internetReachability == global::UnityEngine.NetworkReachability.NotReachable)
			{
				global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[* Core *]OnProtocolDisconnected通信切断");
				if (room != null)
				{
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[* Core *]Join RoomId {0}", room.RoomId);
					global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player> players = room.Players;
					if (players != null)
					{
						foreach (global::System.Collections.Generic.KeyValuePair<string, global::CP.Realtime.Player> item in players)
						{
							object[] array = new object[1];
							string text;
							if (item.Value != null)
							{
								text = item.Value.UserId;
								if (text == null)
								{
									text = null;
								}
							}
							else
							{
								text = null;
							}
							array[0] = text;
							global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[* Core *]Join PlayerId {0}", array);
						}
					}
				}
			}
			IProtocol protocol = currentProtocol;
			if (protocol == null || reconnecting)
			{
				return;
			}
			if (protocol.ProtocolType == ProtocolType.Udp)
			{
				int disconnectionReason = (currentProtocol as Udp).GetDisconnectionReason();
				if (disconnectionReason == 3)
				{
					return;
				}
				ClearProtocol();
				DestroyModules();
				if (disconnectionReason == 0)
				{
					goto IL_043f;
				}
				if ((uint)(disconnectionReason + -1) > 1u)
				{
					connectionStatus = MultiplayCoreConst.ConnectionStatus.Disconnected;
					currentProtocol = null;
					return;
				}
				object[] array2 = new object[1];
				object obj = disconnectionReason;
				if (obj != null)
				{
					array2[0] = obj;
					global::CP.LogUtility.LogErrorNoPrefix(global::CP.LogReportType.Diarkis, "[* Core *]エラー切断 理由:{0}", array2);
				}
				else
				{
					array2[0] = obj;
					global::CP.LogUtility.LogErrorNoPrefix(global::CP.LogReportType.Diarkis, "[* Core *]エラー切断 理由:{0}", array2);
				}
			}
			else
			{
				ClearProtocol();
				DestroyModules();
				if (connectionStatus == MultiplayCoreConst.ConnectionStatus.Disconnecting)
				{
					goto IL_043f;
				}
			}
			global::System.Action action = OnErrorDisconnected;
			if (action != null)
			{
				goto IL_04bc;
			}
			connectionStatus = MultiplayCoreConst.ConnectionStatus.Disconnected;
			currentProtocol = null;
			return;
			IL_043f:
			action = OnDisconnected;
			if (action == null)
			{
				connectionStatus = MultiplayCoreConst.ConnectionStatus.Disconnected;
				currentProtocol = null;
				return;
			}
			IL_04bc:
			action();
			connectionStatus = MultiplayCoreConst.ConnectionStatus.Disconnected;
			currentProtocol = null;
		}

		protected virtual void OnProtocolOffline()
		{
			global::System.Action action = OnOffline;
			IsOffline = true;
			action?.Invoke();
		}

		protected virtual void OnProtocolResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
		{
			if (currentProtocol != null)
			{
				commonMessage?.ExecuteResponse(ver, cmd, status, payload);
				responseCount++;
			}
		}

		protected virtual void OnProtocolPush(uint ver, uint cmd, byte[] payload, bool reliable)
		{
			pushCount++;
		}

		protected virtual void OnProtocolException(int errCode, string errMsg)
		{
			if (errMsg.StartsWith("ForceTerminationByServer"))
			{
				OnErrorForceTermination?.Invoke();
				return;
			}
			ProtocolExceptionCode = errCode;
			global::UnityEngine.NetworkReachability internetReachability = global::UnityEngine.Application.internetReachability;
			MultiplayCoreConst.ExceptionStatus exceptionStatus;
			if (errCode != 10051 && internetReachability != global::UnityEngine.NetworkReachability.NotReachable)
			{
				exceptionStatus = MultiplayCoreConst.ExceptionStatus.Exception;
			}
			else
			{
				global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[* Core *]OnErrorDisconnected(Exception) NetworkReachability.NotReachable errCode:{0} errMsg:{1}", errCode, errMsg);
				if (room != null)
				{
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[* Core *]Join RoomId {0}", room.RoomId);
					global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player> players = room.Players;
					if (players != null)
					{
						using (global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Player>.Enumerator enumerator = players.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								global::System.Collections.Generic.KeyValuePair<string, global::CP.Realtime.Player> current = enumerator.Current;
								object[] array = new object[1];
								string text;
								if (current.Value != null)
								{
									text = current.Value.UserId;
									if (text == null)
									{
										text = null;
									}
								}
								else
								{
									text = null;
								}
								array[0] = text;
								global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "[* Core *]Join PlayerId {0}", array);
							}
							exceptionStatus = MultiplayCoreConst.ExceptionStatus.NetworkError;
						}
						goto IL_03a6;
					}
				}
				exceptionStatus = MultiplayCoreConst.ExceptionStatus.NetworkError;
			}
			IL_03a6:
			if (errCode != 10051)
			{
				global::CP.LogUtility.LogErrorNoPrefix(global::CP.LogReportType.Diarkis, "[* Core *]OnErrorDisconnected(Exception) Code:{0} status:{1} msg:{2}", errCode, exceptionStatus, errMsg);
			}
			OnException?.Invoke(exceptionStatus);
			currentProtocol = null;
			connectionStatus = MultiplayCoreConst.ConnectionStatus.Disconnected;
		}

		public void ForceShutdown()
		{
			Disconnect();
			DestroyModules();
			connectionStatus = MultiplayCoreConst.ConnectionStatus.Disconnected;
		}

		private void AddRoomIDToMatching(string roomID)
		{
			string url = string.Format("http://{0}/matching/addroom/{1}", host, "matching-room-1");
			global::Diarkis.Http http = new global::Diarkis.Http();
			http.Post();
			http.Add("roomID", roomID);
			http.Add("rating", "1");
			http.Url(url);
			http.OnError += (string err) =>
			{
				object[] array = new object[1];
				if (err != null)
				{
					if (!(err is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = err;
					global::CP.LogUtility.LogError("Room matching error {0}", array);
				}
				else
				{
					array[0] = err;
					global::CP.LogUtility.LogError("Room matching error {0}", array);
				}
			};
			http.OnResponse += (string res) =>
			{
			};
			http.Send();
		}
	}
}
