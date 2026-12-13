using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Diarkis.Lib;

namespace Diarkis.Modules
{
	public class Room
	{
		public delegate void CreateHandler(bool success, string roomID, uint roomCreatedTime);

		public delegate void JoinHandler(bool success, uint roomCreatedTime);

		public delegate void LeaveHandler(bool success);

		public delegate void MessageHandler(byte[] message);

		public delegate void UpdatePropsHandler(bool success);

		public delegate void GetPropsHandler(bool success, global::System.Collections.Generic.Dictionary<string, byte[]> props);

		public delegate void GetOwnerIDHandler(bool success, string ownerID);

		public delegate void IncrPropHandler(bool success, long numProp);

		public delegate void GetMemberIDsHandler(bool success, string ownerID, string[] memberIDs);

		public delegate void IncrPropertySyncHandler(long numProp);

		public delegate void GetNumberOfMembersHandler(bool success, string roomID, int number, int maxnumber);

		public delegate void ResponseHandler(bool success, byte[] msg);

		public delegate void FindRoomsHandler(bool success, global::System.Collections.Generic.List<global::Diarkis.Modules.Room.RoomListItem> rooms);

		public delegate void ChatHandler(RoomChatData chatData);

		public delegate void ChatLogHandler(bool success, global::System.Collections.Generic.List<global::Diarkis.Modules.Room.RoomChatData> chatLog, byte[] payload);

		public delegate void P2PSyncHandler(bool success, global::Diarkis.Lib.Packet.P2PClientAddr[] p2pClientAddrs);

		public delegate void ObjUpdateHandler(byte mode, string name, global::System.Collections.Generic.Dictionary<string, double> obj);

		public delegate void ObjSyncHandler(bool success, global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, double>> objects);

		public delegate void PropertySyncHandler(bool success, global::System.Collections.Generic.Dictionary<string, byte[]> props);

		private delegate void _onCustomMessagePushHandler(uint ver, uint cmd, byte[] payload);

		public class RoomListItem
		{
			private string _id;

			private string _name;

			private string _metadata;

			public RoomListItem(string id, string name, string metadata)
			{
				_id = id;
				_name = name;
				_metadata = metadata;
			}

			public string GetID()
			{
				return _id;
			}

			public string GetName()
			{
				return _name;
			}

			public string GetMetadata()
			{
				return _metadata;
			}
		}

		public class RoomChatData
		{
			public string SenderUID;

			public long Timestamp;

			public string Message;
		}

		public const byte OBJ_INC_MODE = 1;

		public const byte OBJ_SET_MODE = 2;

		public const byte OBJ_DEL_MODE = 3;

		protected const uint BUILTIN_CMD_VER = 1u;

		protected const uint CREATE_CMD = 100u;

		protected const uint JOIN_CMD = 101u;

		protected const uint LEAVE_CMD = 102u;

		protected const uint BROADCAST_CMD = 103u;

		protected const uint MESSAGE_CMD = 104u;

		protected const uint UPDATE_PROP_CMD = 107u;

		protected const uint GET_PROP_CMD = 108u;

		protected const uint GET_OWNER_CMD = 109u;

		protected const uint INCR_PROP_CMD = 10u;

		protected const uint GET_MEMBERS_CMD = 11u;

		protected const uint REG_ROOM_CMD = 115u;

		protected const uint FIND_ROOMS_CMD = 116u;

		protected const uint RESERVE_CMD = 117u;

		protected const uint CANCEL_RES_CMD = 118u;

		protected const uint MIGRATE_CMD = 12u;

		protected const uint GET_NUM_OF_MEMBERS_CMD = 13u;

		protected const uint OWNER_CHANGE_CMD = 14u;

		protected const uint CHAT_CMD = 125u;

		protected const uint CHAT_LOG_CMD = 126u;

		protected const uint OBJ_SYNC_CMD = 128u;

		protected const uint OBJ_UPDATE_CMD = 129u;

		protected const uint PROP_SYNC_CMD = 130u;

		protected const uint RELAY_CMD = 18u;

		protected const uint RELAY_PROFILE_CMD = 19u;

		protected const uint STATUS_OK = 1u;

		protected const uint RAND_CREATE_CMD = 105u;

		protected const uint RAND_JOIN_CMD = 106u;

		private const uint P2P_INIT_CMD = 127u;

		public byte[] _exclusiveHeader = new byte[4] { 12, 10, 15, 14 };

		private LeaveHandler _onLeaveForJoin;

		private JoinHandler _onJoinForMove;

		protected string _roomID;

		protected uint _createdTime;

		protected string _lastErrMessage = "";

		protected byte[] _lastErrBytes = new byte[0];

		private global::Diarkis.Tcp _tcp;

		private global::Diarkis.Udp _udp;

		private byte[] _trueByte = new byte[1] { 1 };

		private byte[] _falseByte = new byte[1];

		private global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>> _customMessagePushCallbacks;

		public event MessageHandler OnRelay;

		public event MessageHandler OnRelayProfile;

		public virtual event CreateHandler OnCreate;

		public virtual event JoinHandler OnJoin;

		public virtual event LeaveHandler OnLeave;

		public virtual event MessageHandler OnMemberJoin;

		public virtual event MessageHandler OnMemberLeave;

		public virtual event MessageHandler OnMemberBroadcast;

		public virtual event MessageHandler OnMemberMessage;

		public virtual event UpdatePropsHandler OnUpdateProperties;

		public event GetPropsHandler OnUpdatePropertySync;

		public virtual event GetPropsHandler OnGetProperties;

		public virtual event GetOwnerIDHandler OnGetOwnerID;

		public virtual event IncrPropHandler OnIncrProperty;

		public virtual event IncrPropertySyncHandler OnIncrPropertySync;

		public virtual event GetMemberIDsHandler OnGetMemberIDs;

		public virtual event ResponseHandler OnRegister;

		public virtual event FindRoomsHandler OnFindRoomsByType;

		public virtual event ResponseHandler OnReserve;

		public virtual event ResponseHandler OnCancelReservation;

		public virtual event GetNumberOfMembersHandler OnGetNumberOfMembers;

		public virtual event ResponseHandler OnChatSyncResponse;

		public virtual event ChatHandler OnChatSync;

		public virtual event ChatLogHandler OnChatLog;

		public virtual event P2PSyncHandler OnStartP2PSync;

		public virtual event ObjUpdateHandler OnObjectUpdate;

		public virtual event PropertySyncHandler OnPropertySync;

		public virtual event ObjSyncHandler OnObjectSync;

		public virtual event GetOwnerIDHandler OnOwnerChange;

		public virtual event MessageHandler OnMemberExclusiveBroadcast;

		public virtual event MessageHandler OnMemberExclusiveMessage;

		private event _onCustomMessagePushHandler _onCustomMessagePush;

		public bool SetupAsTcp(global::Diarkis.Tcp tcp)
		{
			if (_tcp == null)
			{
				if (_udp != null)
				{
					return false;
				}
				_tcp = tcp;
				_roomID = "";
				SetupListners_();
				return true;
			}
			return false;
		}

		public bool SetupAsUdp(global::Diarkis.Udp udp)
		{
			if (_tcp == null)
			{
				if (_udp != null)
				{
					return false;
				}
				_udp = udp;
				_roomID = "";
				SetupListners_();
				return true;
			}
			return false;
		}

		public bool SetTcp(global::Diarkis.Tcp tcp)
		{
			if (_tcp != null)
			{
				if (_udp != null)
				{
					return false;
				}
				_tcp = tcp;
				return true;
			}
			return false;
		}

		public bool SetUdp(global::Diarkis.Udp udp)
		{
			if (_tcp == null)
			{
				if (_udp == null)
				{
					return false;
				}
				_udp = udp;
				return true;
			}
			return false;
		}

		public virtual void Destroy()
		{
			global::Diarkis.Tcp tcp = _tcp;
			if (tcp != null)
			{
				tcp.OnResponse -= OnResponse_;
				_tcp.OnPush -= OnPush_;
				_tcp.OnReset -= OnReset_;
			}
			global::Diarkis.Udp udp = _udp;
			if (udp != null)
			{
				udp.OnResponse -= OnResponse_;
				_udp.OnPush -= OnPush_;
				_udp.OnReset -= OnReset_;
			}
			_tcp = null;
			_udp = null;
			_roomID = "";
			_createdTime = 0u;
			this.OnCreate = null;
			this.OnJoin = null;
			this.OnMemberJoin = null;
			this.OnMemberLeave = null;
			this.OnMemberBroadcast = null;
			this.OnMemberMessage = null;
			this.OnMemberExclusiveBroadcast = null;
			this.OnMemberExclusiveMessage = null;
			this.OnUpdateProperties = null;
			this.OnGetProperties = null;
			this.OnObjectUpdate = null;
			this.OnObjectSync = null;
			this._onCustomMessagePush = null;
		}

		public string GetLastErrorMessage()
		{
			return _lastErrMessage;
		}

		public byte[] GetLastErrorBytes()
		{
			return _lastErrBytes;
		}

		public bool StartP2PSync(byte linkedClients = 0)
		{
			global::Diarkis.Udp udp = _udp;
			if (udp != null)
			{
				udp.RSend(1u, 127u, new byte[1] { linkedClients });
			}
			else
			{
				global::Diarkis.Logger.Error("[Room] P2P supports UDP only and the room must be setup as UDP");
			}
			return udp != null;
		}

		public virtual void SyncProperties()
		{
			if (!(_roomID == ""))
			{
				Send_(1u, 130u, new byte[0], reliable: true);
			}
		}

		public virtual void SyncObjects()
		{
			if (!(_roomID == ""))
			{
				Send_(1u, 128u, new byte[0], reliable: true);
			}
		}

		public virtual void UpdateObject(byte mode, string name, global::System.Collections.Generic.Dictionary<string, double> obj, bool reliable)
		{
			if (!(_roomID == ""))
			{
				byte[] buf = new byte[2]
				{
					(byte)(reliable ? 1 : 2),
					mode
				};
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(name);
				byte[] array = global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(buf, new byte[1] { (byte)(bytes.Length & 0xFF) }), bytes);
				if (obj != null)
				{
					array = global::Diarkis.Lib.Packet.Combine(array, global::Diarkis.Lib.Packet.DictionaryToBytes(obj));
				}
				Send_(1u, 129u, array, reliable);
			}
		}

		public virtual void UpdateProperties(string roomID, global::System.Collections.Generic.Dictionary<string, byte[]> props, bool sync)
		{
			byte[] buf = new byte[1] { (byte)((!sync) ? 1 : 2) };
			global::System.Collections.Generic.List<byte[]> list = new global::System.Collections.Generic.List<byte[]>();
			foreach (global::System.Collections.Generic.KeyValuePair<string, byte[]> prop in props)
			{
				list.Add(global::System.Text.Encoding.UTF8.GetBytes(prop.Key));
				list.Add(prop.Value);
			}
			Send_(1u, 107u, global::Diarkis.Lib.Packet.Combine(buf, global::Diarkis.Lib.Packet.Combine(packet: global::Diarkis.Lib.Packet.BytesListToBytes(list), buf: global::System.Text.Encoding.UTF8.GetBytes(roomID))), reliable: true);
		}

		public virtual void GetProperties(string roomID, global::System.Collections.Generic.List<string> propNames)
		{
			Send_(1u, 108u, global::Diarkis.Lib.Packet.Combine(packet: global::Diarkis.Lib.Packet.StringListToBytes(propNames), buf: global::System.Text.Encoding.UTF8.GetBytes(roomID)), reliable: true);
		}

		public virtual void GetOwnerID()
		{
			if (_roomID.Length != 0)
			{
				Send_(1u, 109u, _trueByte, reliable: true);
			}
			else
			{
				this.OnGetOwnerID?.Invoke(success: false, "");
			}
		}

		public virtual void IncrProperty(string propName, long delta, bool sync)
		{
			if (_roomID.Length != 0)
			{
				byte[] bytes = global::System.BitConverter.GetBytes(delta);
				global::System.Array.Reverse(bytes);
				byte[] packet = new byte[1] { (byte)(sync ? 1 : 0) };
				Send_(1u, 10u, global::Diarkis.Lib.Packet.Combine(packet: global::System.Text.Encoding.UTF8.GetBytes(propName), buf: global::Diarkis.Lib.Packet.Combine(bytes, packet)), reliable: true);
			}
			else
			{
				this.OnIncrProperty?.Invoke(success: false, 0L);
			}
		}

		public virtual void GetMemberIDs()
		{
			if (_roomID.Length != 0)
			{
				Send_(1u, 11u, new byte[0], reliable: true);
			}
			else
			{
				this.OnGetMemberIDs?.Invoke(success: false, "", new string[0]);
			}
		}

		public virtual void GetNumberOfMembers(string roomID)
		{
			this.OnGetNumberOfMembers?.Invoke(success: false, "", 0, 0);
			Send_(1u, 13u, global::System.Text.Encoding.UTF8.GetBytes(roomID), reliable: true);
		}

		public virtual void Create(ushort maxMembers, bool allowEmpty, bool join, ushort ttl, uint interval = 200u)
		{
			if (!allowEmpty && !join)
			{
				this.OnCreate?.Invoke(success: false, "", 0u);
				return;
			}
			byte[] array = new byte[12];
			byte[] bytes = global::System.BitConverter.GetBytes(maxMembers);
			global::System.Array.Reverse(bytes);
			global::System.Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
			int num = array.Length;
			array[2] = (allowEmpty ? ((byte)1) : ((byte)0));
			array[3] = (join ? ((byte)1) : ((byte)0));
			byte[] bytes2 = global::System.BitConverter.GetBytes(ttl);
			global::System.Array.Reverse(bytes2);
			global::System.Buffer.BlockCopy(bytes2, 0, array, 4, bytes2.Length);
			byte[] bytes3 = global::System.BitConverter.GetBytes(interval);
			global::System.Array.Reverse(bytes3);
			global::System.Buffer.BlockCopy(bytes3, 0, array, 8, bytes3.Length);
			Send_(1u, 100u, array, reliable: true);
		}

		public virtual void Join(string roomID, byte[] message)
		{
			Send_(1u, 101u, global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(roomID), message), reliable: true);
		}

		public virtual void Migrate()
		{
			Send_(1u, 12u, new byte[0], reliable: true);
		}

		public void Move(string roomID, byte[] leaveMessage, byte[] joinMessage, global::System.Action<bool, uint> callback = null)
		{
			if (_onLeaveForJoin != null)
			{
				return;
			}
			JoinHandler joinHandler2 = default;
			_onLeaveForJoin = (bool success) =>
			{
				Room room = this;
				room.OnLeave -= room._onLeaveForJoin;
				_onLeaveForJoin = null;
				if (success)
				{
					JoinHandler joinHandler = joinHandler2;
					Room room2 = this;
					if (joinHandler == null)
					{
						joinHandler = (joinHandler2 = (bool joinSuccess, uint timestamp) =>
						{
							Room room4 = this;
							room4.OnJoin -= room4._onJoinForMove;
							_onJoinForMove = null;
							callback?.Invoke(joinSuccess, timestamp);
						});
					}
					room2._onJoinForMove = joinHandler;
					Room room3 = this;
					room3.OnJoin += room3._onJoinForMove;
					Join(roomID, joinMessage);
				}
				else
				{
					callback?.Invoke(arg1: false, 0u);
				}
			};
			OnLeave += _onLeaveForJoin;
			Leave(_roomID, leaveMessage);
		}

		public virtual void Register(uint roomType, string roomName, string roomMetadata)
		{
			byte[] bytes = global::System.BitConverter.GetBytes(roomType);
			global::System.Array.Reverse(bytes);
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(_roomID);
			list.Add(roomName);
			list.Add(roomMetadata);
			Send_(1u, 115u, global::Diarkis.Lib.Packet.Combine(bytes, global::Diarkis.Lib.Packet.StringListToBytes(list)), reliable: true);
		}

		public virtual void FindRoomsByType(uint roomType, uint limit)
		{
			byte[] bytes = global::System.BitConverter.GetBytes(roomType);
			global::System.Array.Reverse(bytes);
			byte[] bytes2 = global::System.BitConverter.GetBytes(limit);
			global::System.Array.Reverse(bytes2);
			Send_(1u, 116u, global::Diarkis.Lib.Packet.Combine(bytes, bytes2), reliable: true);
		}

		public virtual void Reserve(global::System.Collections.Generic.List<string> userIDs)
		{
			Send_(1u, 117u, global::Diarkis.Lib.Packet.StringListToBytes(userIDs), reliable: true);
		}

		public virtual void CancelReservation(global::System.Collections.Generic.List<string> userIDs)
		{
			userIDs.Insert(0, _roomID);
			Send_(1u, 118u, global::Diarkis.Lib.Packet.StringListToBytes(userIDs), reliable: true);
		}

		public virtual void CancelReservation(string roomID, global::System.Collections.Generic.List<string> userIDs)
		{
			userIDs.Insert(0, roomID);
			Send_(1u, 118u, global::Diarkis.Lib.Packet.StringListToBytes(userIDs), reliable: true);
		}

		protected void setRoomID(string roomID)
		{
			_roomID = roomID;
		}

		protected void setCreatedTime(uint createdTime)
		{
			_createdTime = createdTime;
		}

		public virtual void JoinRandom(ushort maxMembers, ushort ttl, byte[] message, bool allowEmpty = false, uint interval = 200u)
		{
			byte[] array = new byte[12];
			byte[] bytes = global::System.BitConverter.GetBytes(maxMembers);
			global::System.Array.Reverse(bytes);
			global::System.Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
			int num = array.Length;
			array[2] = (allowEmpty ? ((byte)1) : ((byte)0));
			array[3] = 1;
			byte[] bytes2 = global::System.BitConverter.GetBytes(ttl);
			global::System.Array.Reverse(bytes2);
			global::System.Buffer.BlockCopy(bytes2, 0, array, 4, bytes2.Length);
			byte[] bytes3 = global::System.BitConverter.GetBytes(interval);
			global::System.Array.Reverse(bytes3);
			global::System.Buffer.BlockCopy(bytes3, 0, array, 8, bytes3.Length);
			Send_(1u, 106u, global::Diarkis.Lib.Packet.Combine(array, message), reliable: true);
		}

		public virtual void Leave(byte[] message)
		{
			Send_(1u, 102u, global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(_roomID), message), reliable: true);
		}

		public virtual void Leave(string roomID, byte[] message)
		{
			Send_(1u, 102u, global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(roomID), message), reliable: true);
		}

		public virtual void Broadcast(byte[] message, bool reliable = true)
		{
			Send_(1u, 103u, global::Diarkis.Lib.Packet.Combine(packet: global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(_roomID), message), buf: (!reliable) ? _falseByte : _trueByte), reliable);
		}

		public virtual void BroadcastTo(string roomID, byte[] message, bool reliable = true)
		{
			Send_(1u, 103u, global::Diarkis.Lib.Packet.Combine(packet: global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(roomID), message), buf: (!reliable) ? _falseByte : _trueByte), reliable);
		}

		public void ExclusiveBroadcastTo(string roomID, byte[] message, bool reliable = true)
		{
			Send_(1u, 103u, global::Diarkis.Lib.Packet.Combine(packet: global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(roomID), global::Diarkis.Lib.Packet.Combine(_exclusiveHeader, message)), buf: (!reliable) ? _falseByte : _trueByte), reliable);
		}

		public void ExclusiveMessageTo(string roomID, global::System.Collections.Generic.List<string> memberIDs, byte[] message, bool reliable = true)
		{
			byte[] array = global::Diarkis.Lib.Packet.StringListToBytes(memberIDs);
			byte[] bytes = global::System.BitConverter.GetBytes(array.Length);
			global::System.Array.Reverse(bytes);
			Send_(1u, 104u, global::Diarkis.Lib.Packet.Combine(packet: global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(roomID), bytes), array), global::Diarkis.Lib.Packet.Combine(_exclusiveHeader, message)), buf: (!reliable) ? _falseByte : _trueByte), reliable);
		}

		public virtual void MessageTo(global::System.Collections.Generic.List<string> memberIDs, byte[] message, bool reliable = true)
		{
			byte[] array = global::Diarkis.Lib.Packet.StringListToBytes(memberIDs);
			byte[] bytes = global::System.BitConverter.GetBytes(array.Length);
			global::System.Array.Reverse(bytes);
			Send_(1u, 104u, global::Diarkis.Lib.Packet.Combine(packet: global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(_roomID), bytes), array), message), buf: (!reliable) ? _falseByte : _trueByte), reliable);
		}

		public virtual void MessageTo(string roomID, global::System.Collections.Generic.List<string> memberIDs, byte[] message, bool reliable = true)
		{
			byte[] array = global::Diarkis.Lib.Packet.StringListToBytes(memberIDs);
			byte[] bytes = global::System.BitConverter.GetBytes(array.Length);
			global::System.Array.Reverse(bytes);
			Send_(1u, 104u, global::Diarkis.Lib.Packet.Combine(packet: global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(roomID), bytes), array), message), buf: (!reliable) ? _falseByte : _trueByte), reliable);
		}

		public void Relay(byte[] message, bool reliable = false)
		{
			byte[] array = new byte[message.Length + 1];
			array[0] = (reliable ? ((byte)1) : ((byte)0));
			global::System.Buffer.BlockCopy(message, 0, array, 1, message.Length);
			Send_(1u, 18u, array, array.Length, reliable);
		}

		public void RelayProfile(byte[] message, bool reliable = false)
		{
			byte[] array = new byte[message.Length + 1];
			array[0] = (reliable ? ((byte)1) : ((byte)0));
			global::System.Buffer.BlockCopy(message, 0, array, 1, message.Length);
			Send_(1u, 19u, array, array.Length, reliable);
		}

		public virtual void SendChatMessage(string message)
		{
			Send_(1u, 125u, global::System.Text.Encoding.UTF8.GetBytes(message), reliable: true);
		}

		public virtual void GetChatLog()
		{
			if (_roomID.Length != 0)
			{
				Send_(1u, 126u, new byte[0], reliable: true);
			}
			else
			{
				this.OnChatLog?.Invoke(success: false, new global::System.Collections.Generic.List<global::Diarkis.Modules.Room.RoomChatData>(), new byte[0]);
			}
		}

		public string GetRoomID()
		{
			return _roomID;
		}

		public void SetRoomID(string roomID)
		{
			_roomID = roomID;
		}

		public void OnCustomMessagePush(uint ver, uint cmd, global::System.Action<byte[]> callback)
		{
			if (this._onCustomMessagePush == null)
			{
				_onCustomMessagePush += OnCustomMessagePushCallback_;
			}
			global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>> customMessagePushCallbacks = _customMessagePushCallbacks;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(customMessagePushCallbacks, ref lockTaken);
				if (!_customMessagePushCallbacks.ContainsKey(ver))
				{
					_customMessagePushCallbacks[ver] = new global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>();
				}
				if (!_customMessagePushCallbacks[ver].ContainsKey(cmd))
				{
					_customMessagePushCallbacks[ver][cmd] = new global::System.Collections.Generic.List<global::System.Action<byte[]>>();
				}
				_customMessagePushCallbacks[ver][cmd].Add(callback);
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(customMessagePushCallbacks);
				}
			}
		}

		private void OnCustomMessagePushCallback_(uint ver, uint cmd, byte[] payload)
		{
			global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>> customMessagePushCallbacks = _customMessagePushCallbacks;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(customMessagePushCallbacks, ref lockTaken);
				if (!_customMessagePushCallbacks.ContainsKey(ver) || !_customMessagePushCallbacks[ver].ContainsKey(cmd))
				{
					return;
				}
				global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.Packet.ToBytesList(payload);
				if (list.Count < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>> customMessagePushCallbacks2 = _customMessagePushCallbacks;
					for (int num2 = 0; num2 < customMessagePushCallbacks2[ver][cmd].Count; num2++)
					{
						_customMessagePushCallbacks[ver][cmd][num2](list[num]);
						customMessagePushCallbacks2 = _customMessagePushCallbacks;
					}
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(customMessagePushCallbacks);
				}
			}
		}

		private void Send_(uint ver, uint cmd, byte[] payload, bool reliable)
		{
			Send_(ver, cmd, payload, payload.Length, reliable);
		}

		private void Send_(uint ver, uint cmd, byte[] payload, int payloadLength, bool reliable)
		{
			global::Diarkis.Tcp tcp = _tcp;
			if (tcp != null)
			{
				tcp.Send(ver, cmd, payload, payloadLength);
				return;
			}
			global::Diarkis.Udp udp = _udp;
			if (udp != null)
			{
				if (reliable)
				{
					udp.RSend(ver, cmd, payload, payloadLength);
				}
				else
				{
					udp.Send(ver, cmd, payload, payloadLength);
				}
			}
		}

		private void OnResponse_(uint ver, uint cmd, uint status, byte[] payload, bool reliable = true)
		{
			if (ver != 1)
			{
				return;
			}
			_lastErrMessage = "";
			_lastErrBytes = new byte[0];
			if (status != 1)
			{
				_lastErrMessage = global::System.Text.Encoding.UTF8.GetString(payload);
				_lastErrBytes = payload;
			}
			if ((int)cmd > 99)
			{
				if ((uint)((int)cmd + -100) > 30u)
				{
					return;
				}
				ResponseHandler responseHandler;
				JoinHandler joinHandler;
				switch ((int)cmd + -100)
				{
				case 3:
					break;
				case 4:
					break;
				case 5:
					break;
				case 10:
					break;
				case 11:
					break;
				case 12:
					break;
				case 13:
					break;
				case 14:
					break;
				case 19:
					break;
				case 20:
					break;
				case 21:
					break;
				case 22:
					break;
				case 23:
					break;
				case 24:
					break;
				case 29:
					break;
				case 30:
					DispatchOnPropertySync_(status == 1, payload);
					break;
				case 28:
					DispatchOnObjectSync_(status == 1, payload);
					break;
				case 27:
				{
					P2PSyncHandler p2PSyncHandler = this.OnStartP2PSync;
					if (p2PSyncHandler != null && status != 1)
					{
						p2PSyncHandler(success: false, null);
					}
					break;
				}
				case 26:
				{
					ChatLogHandler chatLogHandler = this.OnChatLog;
					if (chatLogHandler == null)
					{
						break;
					}
					global::System.Collections.Generic.List<global::Diarkis.Modules.Room.RoomChatData> list2 = new global::System.Collections.Generic.List<global::Diarkis.Modules.Room.RoomChatData>();
					if (status == 1)
					{
						global::System.Collections.Generic.List<byte[]> list3 = global::Diarkis.Lib.Packet.ToBytesList(payload);
						if (list3.Count >= 1)
						{
							int num2 = 0;
							while (true)
							{
								string[] array3 = global::Diarkis.Lib.Packet.ToStringList(list3[num2]);
								RoomChatData roomChatData = new RoomChatData();
								roomChatData.SenderUID = array3[0];
								roomChatData.Timestamp = global::System.Convert.ToInt64(array3[1]);
								roomChatData.Message = array3[2];
								list2.Add(roomChatData);
								if (num2 + 1 >= list3.Count)
								{
									break;
								}
								num2++;
							}
							this.OnChatLog(success: true, list2, payload);
						}
						else
						{
							this.OnChatLog(success: true, list2, payload);
						}
					}
					else
					{
						chatLogHandler(success: false, list2, payload);
					}
					break;
				}
				case 25:
					responseHandler = this.OnChatSyncResponse;
					if (responseHandler != null)
					{
						goto IL_076e;
					}
					break;
				case 18:
					responseHandler = this.OnCancelReservation;
					if (responseHandler == null)
					{
						break;
					}
					goto IL_076e;
				case 17:
					responseHandler = this.OnReserve;
					if (responseHandler == null)
					{
						break;
					}
					goto IL_076e;
				case 16:
				{
					FindRoomsHandler findRoomsHandler = this.OnFindRoomsByType;
					if (findRoomsHandler == null)
					{
						break;
					}
					if (status == 1)
					{
						string[] array6 = global::Diarkis.Lib.Packet.ToStringList(payload);
						global::System.Collections.Generic.List<global::Diarkis.Modules.Room.RoomListItem> list5 = new global::System.Collections.Generic.List<global::Diarkis.Modules.Room.RoomListItem>();
						int num3 = array6.Length;
						if (num3 >= 1)
						{
							int num4 = 2;
							long num5 = 2L;
							while (true)
							{
								if ((uint)(num4 + -2) >= (uint)num3)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num4 + -1) >= (uint)num3)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num4 >= (uint)num3)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								list5.Add(new RoomListItem(array6[num4 + -2], array6[num4 + -1], array6[(nint)num5]));
								num3 = array6.Length;
								if (num4 + 1 >= num3)
								{
									break;
								}
								num5 = (uint)(num4 + 3);
								num4 += 3;
							}
							this.OnFindRoomsByType(success: true, list5);
						}
						else
						{
							this.OnFindRoomsByType(success: true, list5);
						}
					}
					else
					{
						findRoomsHandler(success: false, new global::System.Collections.Generic.List<global::Diarkis.Modules.Room.RoomListItem>());
					}
					break;
				}
				case 15:
					responseHandler = this.OnRegister;
					if (responseHandler == null)
					{
						break;
					}
					goto IL_076e;
				case 9:
					this.OnGetOwnerID?.Invoke(status == 1, global::System.Text.Encoding.UTF8.GetString(payload));
					break;
				case 8:
				{
					if (this.OnGetProperties == null)
					{
						break;
					}
					global::System.Collections.Generic.Dictionary<string, byte[]> dictionary = new global::System.Collections.Generic.Dictionary<string, byte[]>();
					global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.Packet.ToBytesList(payload);
					if (list.Count >= 1)
					{
						string key = "";
						int num = 0;
						bool flag = false;
						while (true)
						{
							if (!flag)
							{
								key = global::System.Text.Encoding.UTF8.GetString(list[num]);
							}
							else
							{
								dictionary.Add(key, list[num]);
							}
							if (num + 1 >= list.Count)
							{
								break;
							}
							bool flag2 = !flag;
							num++;
							flag = flag2;
						}
						this.OnGetProperties(status == 1, dictionary);
					}
					else
					{
						this.OnGetProperties(status == 1, dictionary);
					}
					break;
				}
				case 7:
					this.OnUpdateProperties?.Invoke(status == 1);
					break;
				case 6:
				{
					byte[] array4 = global::Diarkis.Lib.Packet.Slice(payload, 0, 1);
					byte[] array5 = global::Diarkis.Lib.Packet.Slice(payload, 1, 4);
					global::System.Array.Reverse(array5);
					_createdTime = global::System.BitConverter.ToUInt32(array5, 0);
					if (status == 1)
					{
						_roomID = global::System.Text.Encoding.UTF8.GetString(global::Diarkis.Lib.Packet.Slice(payload, 5, payload.Length + -5));
					}
					byte b = array4[0];
					object[] list4 = new object[1] { _roomID };
					if (b != 0)
					{
						global::Diarkis.Logger.Verbose("[Room] Room random join - join response called roomID:{0}", list4);
						joinHandler = this.OnJoin;
						if (joinHandler == null || status == 1)
						{
							break;
						}
						goto IL_0de9;
					}
					global::Diarkis.Logger.Verbose("[Room] Room random join - create response called roomID:{0}", list4);
					CreateHandler createHandler = this.OnCreate;
					if (createHandler != null)
					{
						createHandler(status == 1, _roomID, _createdTime);
					}
					break;
				}
				case 2:
					_createdTime = 0u;
					_roomID = "";
					this.OnLeave?.Invoke(status == 1);
					break;
				case 1:
					if (status == 1)
					{
						byte[] array2 = global::Diarkis.Lib.Packet.Slice(payload, 0, 4);
						global::System.Array.Reverse(array2);
						_createdTime = global::System.BitConverter.ToUInt32(array2, 0);
						_roomID = global::System.Text.Encoding.UTF8.GetString(global::Diarkis.Lib.Packet.Slice(payload, 4, payload.Length + -4));
						global::Diarkis.Logger.Verbose("[Room] Room join response received - room ID:{0}", _roomID);
						this.OnJoin?.Invoke(success: true, _createdTime);
						break;
					}
					joinHandler = this.OnJoin;
					if (joinHandler != null)
					{
						goto IL_0de9;
					}
					break;
				default:
					{
						if (this.OnCreate != null)
						{
							byte[] array = global::Diarkis.Lib.Packet.Slice(payload, 0, 4);
							global::System.Array.Reverse(array);
							uint roomCreatedTime = global::System.BitConverter.ToUInt32(array, 0);
							byte[] bytes = global::Diarkis.Lib.Packet.Slice(payload, 4, payload.Length + -4);
							_roomID = global::System.Text.Encoding.UTF8.GetString(bytes);
							this.OnCreate(status == 1, _roomID, roomCreatedTime);
						}
						break;
					}
					IL_076e:
					responseHandler(status == 1, payload);
					break;
					IL_0de9:
					joinHandler(success: false, 0u);
					break;
				}
				return;
			}
			switch (cmd)
			{
			case 13u:
			{
				GetNumberOfMembersHandler getNumberOfMembersHandler = this.OnGetNumberOfMembers;
				if (getNumberOfMembersHandler != null)
				{
					string roomID;
					int number;
					int maxnumber;
					if (status == 1)
					{
						byte[] array7 = global::Diarkis.Lib.Packet.Slice(payload, 0, 2);
						global::System.Array.Reverse(array7);
						ushort num6 = global::System.BitConverter.ToUInt16(array7, 0);
						byte[] array8 = global::Diarkis.Lib.Packet.Slice(payload, 2, 2);
						global::System.Array.Reverse(array8);
						ushort num7 = global::System.BitConverter.ToUInt16(array8, 0);
						roomID = global::System.Text.Encoding.UTF8.GetString(global::Diarkis.Lib.Packet.Slice(payload, 4, payload.Length + -4));
						getNumberOfMembersHandler = this.OnGetNumberOfMembers;
						number = num6;
						maxnumber = num7;
					}
					else
					{
						maxnumber = 0;
						number = 0;
						roomID = "";
					}
					getNumberOfMembersHandler(status == 1, roomID, number, maxnumber);
				}
				break;
			}
			case 11u:
			{
				GetMemberIDsHandler getMemberIDsHandler = this.OnGetMemberIDs;
				if (getMemberIDsHandler == null)
				{
					break;
				}
				if (status == 1)
				{
					string[] array9 = global::Diarkis.Lib.Packet.ToStringList(payload);
					int num8 = array9.Length;
					if (num8 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string ownerID = array9[num8 + -1];
					global::System.Array.Resize(ref array9, num8 + -1);
					this.OnGetMemberIDs(success: true, ownerID, array9);
				}
				else
				{
					getMemberIDsHandler(success: false, "", new string[0]);
				}
				break;
			}
			case 10u:
			{
				IncrPropHandler incrPropHandler = this.OnIncrProperty;
				if (incrPropHandler != null)
				{
					if (status == 1)
					{
						global::System.Array.Reverse(payload);
						this.OnIncrProperty(success: true, global::System.BitConverter.ToInt64(payload, 0));
					}
					else
					{
						incrPropHandler(success: false, 0L);
					}
				}
				break;
			}
			}
		}

		private void OnPush_(uint ver, uint cmd, byte[] payload, bool reliable = true)
		{
			MessageHandler messageHandler;
			if (cmd <= 18)
			{
				if (cmd == 10)
				{
					if (this.OnIncrPropertySync != null)
					{
						global::System.Array.Reverse(payload);
						this.OnIncrPropertySync(global::System.BitConverter.ToInt64(payload, 0));
					}
					return;
				}
				if (cmd == 14)
				{
					if (this.OnOwnerChange != null)
					{
						byte[] bytes = global::Diarkis.Lib.Packet.Slice(payload, 4, payload.Length + -4);
						this.OnOwnerChange(success: true, global::System.Text.Encoding.UTF8.GetString(bytes));
					}
					return;
				}
				if (cmd == 18)
				{
					messageHandler = this.OnRelay;
					if (messageHandler == null)
					{
						return;
					}
					goto IL_0573;
				}
				if (ver == 1 && cmd == 12)
				{
					global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.Packet.ToBytesList(payload);
					string roomID = global::System.Text.Encoding.UTF8.GetString(list[0]);
					byte[] array = new byte[0];
					Move(roomID, array, array);
					return;
				}
			}
			else if ((int)cmd <= 124)
			{
				if ((uint)((int)cmd + -101) <= 6u)
				{
					MessageHandler exclusiveHandler;
					MessageHandler handler;
					switch ((int)cmd + -101)
					{
					case 6:
						DispatchOnUpdatePropertySync_(payload);
						return;
					case 3:
						if (ver != 1)
						{
							return;
						}
						exclusiveHandler = this.OnMemberExclusiveMessage;
						handler = this.OnMemberMessage;
						goto IL_0332;
					case 2:
						if (ver != 1)
						{
							return;
						}
						exclusiveHandler = this.OnMemberExclusiveBroadcast;
						handler = this.OnMemberBroadcast;
						goto IL_0332;
					case 1:
					{
						if (ver != 1 || this.OnMemberLeave == null)
						{
							return;
						}
						global::System.Collections.Generic.List<byte[]> list3 = global::Diarkis.Lib.Packet.ToBytesList(payload);
						if (list3.Count < 1)
						{
							return;
						}
						int num2 = 0;
						while (true)
						{
							this.OnMemberLeave(list3[num2]);
							if (num2 + 1 >= list3.Count)
							{
								break;
							}
							num2++;
						}
						return;
					}
					default:
					{
						if (ver != 1 || this.OnMemberJoin == null)
						{
							return;
						}
						global::System.Collections.Generic.List<byte[]> list2 = global::Diarkis.Lib.Packet.ToBytesList(payload);
						if (list2.Count < 1)
						{
							return;
						}
						int num = 0;
						while (true)
						{
							this.OnMemberJoin(list2[num]);
							if (num + 1 >= list2.Count)
							{
								break;
							}
							num++;
						}
						return;
					}
					case 4:
					case 5:
						break;
						IL_0332:
						DispatchOnMessage_(payload, exclusiveHandler, handler);
						return;
					}
				}
				else if (cmd == 19)
				{
					messageHandler = this.OnRelayProfile;
					if (messageHandler != null)
					{
						goto IL_0573;
					}
					return;
				}
			}
			else
			{
				switch (cmd)
				{
				case 129u:
					DispatchOnObjectUpdate_(payload);
					return;
				case 127u:
					if (this.OnStartP2PSync != null)
					{
						DispatchOnStartP2PSync_(payload);
					}
					return;
				case 125u:
				{
					if (this.OnChatSync == null)
					{
						return;
					}
					global::System.Collections.Generic.List<byte[]> list4 = global::Diarkis.Lib.Packet.ToBytesList(payload);
					if (list4.Count < 1)
					{
						return;
					}
					int num3 = 0;
					while (true)
					{
						string[] array2 = global::Diarkis.Lib.Packet.ToStringList(list4[num3]);
						RoomChatData roomChatData = new RoomChatData();
						roomChatData.SenderUID = array2[0];
						roomChatData.Timestamp = global::System.Convert.ToInt64(array2[1]);
						roomChatData.Message = array2[2];
						this.OnChatSync(roomChatData);
						if (num3 + 1 >= list4.Count)
						{
							break;
						}
						num3++;
					}
					return;
				}
				}
			}
			this._onCustomMessagePush?.Invoke(ver, cmd, payload);
			return;
			IL_0573:
			messageHandler(payload);
		}

		private void DispatchOnUpdatePropertySync_(byte[] payload)
		{
			if (this.OnUpdatePropertySync == null)
			{
				return;
			}
			global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.Packet.ToBytesList(global::Diarkis.Lib.Packet.Slice(payload, 4, payload.Length + -4));
			global::System.Collections.Generic.Dictionary<string, byte[]> dictionary = new global::System.Collections.Generic.Dictionary<string, byte[]>();
			if (list.Count >= 1)
			{
				string key = "";
				int num = 0;
				bool flag = false;
				while (true)
				{
					if (!flag)
					{
						key = global::System.Text.Encoding.UTF8.GetString(list[num]);
					}
					else
					{
						dictionary.Add(key, list[num]);
					}
					if (num + 1 >= list.Count)
					{
						break;
					}
					bool flag2 = !flag;
					num++;
					flag = flag2;
				}
				this.OnUpdatePropertySync(success: true, dictionary);
			}
			else
			{
				this.OnUpdatePropertySync(success: true, dictionary);
			}
		}

		private void DispatchOnPropertySync_(bool success, byte[] payload)
		{
			if (this.OnPropertySync == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<string, byte[]> dictionary = new global::System.Collections.Generic.Dictionary<string, byte[]>();
			if (success)
			{
				int num = payload.Length;
				byte[] array = payload;
				while (num != 0)
				{
					if (num == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b = array[0];
					byte[] bytes = global::Diarkis.Lib.Packet.Slice(array, 1, b);
					string key = global::System.Text.Encoding.UTF8.GetString(bytes);
					byte[] array2 = global::Diarkis.Lib.Packet.Slice(array, b + 1, array.Length - (b + 1));
					byte[] array3 = global::Diarkis.Lib.Packet.Slice(array2, 0, 2);
					global::System.Array.Reverse(array3);
					ushort num2 = global::System.BitConverter.ToUInt16(array3, 0);
					byte[] value = global::Diarkis.Lib.Packet.Slice(array2, 2, num2);
					array = global::Diarkis.Lib.Packet.Slice(array2, num2 + 2, array2.Length - (num2 + 2));
					dictionary.Add(key, value);
					num = array.Length;
				}
				this.OnPropertySync(success: true, dictionary);
			}
			else
			{
				this.OnPropertySync(success: false, dictionary);
			}
		}

		private void DispatchOnObjectUpdate_(byte[] payload)
		{
			if (this.OnObjectUpdate == null)
			{
				return;
			}
			global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.Packet.BytesToBytesListMin(payload);
			if (list.Count < 1)
			{
				return;
			}
			bool flag = true;
			int num = 0;
			while (true)
			{
				if (!flag)
				{
					byte[] array = list[num];
					switch (array.Length)
					{
					case 0:
						throw new global::System.IndexOutOfRangeException();
					case 1:
						throw new global::System.IndexOutOfRangeException();
					}
					byte mode = array[0];
					byte b = array[1];
					string name = global::System.Text.Encoding.UTF8.GetString(global::Diarkis.Lib.Packet.Slice(array, 2, b));
					global::System.Collections.Generic.Dictionary<string, double> obj = global::Diarkis.Lib.Packet.ToDictionary(global::Diarkis.Lib.Packet.Slice(array, b + 2, array.Length - (b + 2)));
					this.OnObjectUpdate(mode, name, obj);
				}
				if (num + 1 >= list.Count)
				{
					break;
				}
				bool flag2 = !flag;
				num++;
				flag = flag2;
			}
		}

		private void DispatchOnObjectSync_(bool success, byte[] payload)
		{
			if (this.OnObjectSync == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, double>> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, double>>();
			if (success)
			{
				if (payload.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						int num3 = num2 + 1;
						byte b = payload[(nint)num];
						byte[] bytes = global::Diarkis.Lib.Packet.Slice(payload, num3, b);
						num3 += b;
						string key = global::System.Text.Encoding.UTF8.GetString(bytes);
						byte[] array = global::Diarkis.Lib.Packet.Slice(payload, num3, 2);
						num3 += 2;
						global::System.Array.Reverse(array);
						ushort num4 = global::System.BitConverter.ToUInt16(array, 0);
						byte[] bytes2 = global::Diarkis.Lib.Packet.Slice(payload, num3, num4);
						num3 += num4;
						dictionary[key] = global::Diarkis.Lib.Packet.ToDictionary(bytes2);
						if (num3 >= payload.Length)
						{
							break;
						}
						num = (uint)num3;
						num2 = num3;
					}
					this.OnObjectSync(success: true, dictionary);
				}
				else
				{
					this.OnObjectSync(success: true, dictionary);
				}
			}
			else
			{
				this.OnObjectSync(success: false, dictionary);
			}
		}

		private void DispatchOnStartP2PSync_(byte[] payload)
		{
			global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.Packet.ToBytesList(payload);
			if (list.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (_udp != null)
				{
					global::Diarkis.Lib.Packet.P2PClientAddr[] p2PClientAddrs = global::Diarkis.Lib.Packet.GetP2PClientAddrs(list[num], _udp.GetAddress());
					this.OnStartP2PSync(success: true, p2PClientAddrs);
				}
				if (num + 1 >= list.Count)
				{
					break;
				}
				num++;
			}
		}

		private void DispatchOnMessage_(byte[] payload, MessageHandler exclusiveHandler, MessageHandler handler)
		{
			global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.Packet.ToBytesList(payload);
			if (list.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				byte[] array = list[num];
				if (exclusiveHandler != null)
				{
					int num2 = array.Length;
					if (num2 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte[] exclusiveHeader = _exclusiveHeader;
					int num3 = exclusiveHeader.Length;
					if (num3 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array[0] == exclusiveHeader[0])
					{
						if (1u >= (uint)num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (1u >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (array[1] == exclusiveHeader[1])
						{
							if (2u >= (uint)num2)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (2u >= (uint)num3)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (array[2] == exclusiveHeader[2])
							{
								if (3u >= (uint)num2)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (3u >= (uint)num3)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (array[3] == exclusiveHeader[3])
								{
									exclusiveHandler(array);
									goto IL_02b8;
								}
							}
						}
					}
				}
				handler?.Invoke(array);
				IL_02b8:
				if (num + 1 >= list.Count)
				{
					break;
				}
				num++;
			}
		}

		private void OnReset_()
		{
			this.OnCreate = null;
			this.OnJoin = null;
			this.OnMemberJoin = null;
			this.OnMemberLeave = null;
			this.OnMemberBroadcast = null;
			this.OnMemberMessage = null;
			this.OnMemberExclusiveBroadcast = null;
			this.OnMemberExclusiveMessage = null;
			this.OnUpdateProperties = null;
			this.OnGetProperties = null;
			this._onCustomMessagePush = null;
			SetupListners_();
		}

		private void SetupListners_()
		{
			global::Diarkis.Tcp tcp = _tcp;
			if (tcp != null)
			{
				tcp.OnResponse += OnResponse_;
				_tcp.OnPush += OnPush_;
				_tcp.OnReset += OnReset_;
			}
			global::Diarkis.Udp udp = _udp;
			if (udp != null)
			{
				udp.OnResponse += OnResponse_;
				_udp.OnPush += OnPush_;
				_udp.OnReset += OnReset_;
			}
			_customMessagePushCallbacks = new global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>>();
		}
	}
}
