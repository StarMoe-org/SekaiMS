using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Diarkis.Modules;
using MessagePack;
using UnityEngine;

namespace CP.Realtime
{
	public class Group : Diarkis.Modules.Group
	{
		public delegate void GroupMessageReceiverHandler(string channelName, ref GroupMessagePacketData packetData);

		public enum JoinStatus
		{
			None,
			Joining,
			Joined,
			Leaving,
			Failed
		}

		public enum JoinFailedCause
		{
			None,
			NotFound,
			AlreadyInRoom
		}

		public const string DEFAULT_CHANNEL_NAME = "PublicChannel";

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<uint, global::System.Type>> RequestEntries = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<uint, global::System.Type>>();

		private static readonly global::System.Collections.Generic.List<byte[]> BOOL_BYTES = new global::System.Collections.Generic.List<byte[]>
		{
			new byte[1],
			new byte[1] { 1 }
		};

		public const byte GROUP_ID_LENGTH = 52;

		private const int SERIALIZE_BUFFER_SIZE = 32768;

		private const uint CUSTOM_MATCHING_JOIN_CMD = 1570u;

		private const uint CUSTOM_JOIN_CMD = 1610u;

		private const uint CUSTOM_LEAVE_JOIN_CMD = 1580u;

		private const uint ADD_MATCHMAKE_CMD = 5023u;

		private const uint FIND_MATCHING_GROUP_ID_CMD = 5024u;

		private const uint JOIN_VERIFY_GROUP_CMD = 5025u;

		private const uint STATIC_JOIN_CMD = 7040u;

		protected IProtocol protocol;

		protected string myUserId = string.Empty;

		protected int rpcSendBufferSize = 16;

		protected int rpcSendBufferIndex;

		protected GroupMessagePacketData[] rpcSendBuffer;

		protected global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Channel> channels;

		protected global::UnityEngine.MonoBehaviour executor;

		protected global::CP.ExpandableBuffer sendBuffer = new global::CP.ExpandableBuffer(1300);

		protected byte[] serializeBuffer = new byte[32768];

		protected byte[] messagePacketData = new byte[32768];

		private global::CP.BitConverterBuffer bitConverterBuffer = new global::CP.BitConverterBuffer();

		protected global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Group.GroupMessageReceiverHandler> messageReceiver;

		protected IChannelGenerator channelGenerator;

		protected byte[] emptyPayload = new byte[1] { 1 };

		public JoinStatus CurrentJoinStatus { get; protected set; }

		public uint CmdVersion { get; protected set; }

		public bool IsActive { get; protected set; }

		public bool IsJoined
		{
			get
			{
				if (CurrentJoinStatus == JoinStatus.Joined)
				{
					if (channels.Count < 1)
					{
						return false;
					}
					global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Channel>.KeyCollection.Enumerator enumerator = channels.Keys.GetEnumerator();
					int num;
					while (true)
					{
						try
						{
							if (enumerator.MoveNext())
							{
								if (string.IsNullOrEmpty(enumerator.Current))
								{
									num = 7;
									goto IL_018b;
								}
								if (enumerator.Current == null)
								{
									throw new global::System.NullReferenceException();
								}
								goto IL_013f;
							}
						}
						catch (global::System.Exception ex)
						{
							enumerator.Dispose();
							if (ex == null)
							{
								num = 0;
								break;
							}
							throw;
						}
						num = 8;
						IL_018b:
						enumerator.Dispose();
						break;
						IL_013f:
						if (enumerator.Current.Length == 52)
						{
							continue;
						}
						num = 7;
						goto IL_018b;
					}
					return num != 7;
				}
				return false;
			}
		}

		public string PrimaryGroupId
		{
			get
			{
				int count = channels.Count;
				global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Channel> dictionary = channels;
				object source;
				if (count == 1)
				{
					source = dictionary.Keys;
				}
				else
				{
					if (dictionary.Count < 2)
					{
						return string.Empty;
					}
					source = channels.Keys.OrderBy((string x) => x);
				}
				return ((global::System.Collections.Generic.IEnumerable<string>)source).FirstOrDefault();
			}
		}

		public IChannelGenerator ChannelGenerator
		{
			get
			{
				IChannelGenerator channelGenerator = this.channelGenerator;
				if (channelGenerator == null)
				{
					this.channelGenerator = new ChannelGenerator();
					channelGenerator = this.channelGenerator;
				}
				return channelGenerator;
			}
			protected set
			{
				channelGenerator = value;
			}
		}

		public event global::System.Action<string> OnJoinGroupHandler;

		public event global::System.Action<global::CP.Realtime.Group.JoinFailedCause> OnJoinGroupFailedHandler;

		public event global::System.Action<string> OnLeaveGroupHandler;

		public event global::System.Action<global::CP.Realtime.Group.JoinFailedCause> OnLeaveGroupFailedHandler;

		public event global::System.Action<string> OnCreateGroupHandler;

		public event global::System.Action OnCreateGroupFailedHandler;

		public event global::System.Action<string[]> OnFindGroupIdHandler;

		public event global::System.Action<global::CP.Realtime.JoinVerifyPayload> OnVerifyGroupJoinHandler;

		public event global::System.Action OnVerifyGroupJoinFailedHandler;

		public Group()
		{
			Initialize();
		}

		public virtual void Initialize()
		{
			CurrentJoinStatus = JoinStatus.None;
			channels = new global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Channel>();
			messageReceiver = new global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Group.GroupMessageReceiverHandler>();
		}

		public void Setup(IProtocol protocol, string uid, global::UnityEngine.MonoBehaviour executor, uint cmdVersion)
		{
			if (IsActive || protocol == null)
			{
				return;
			}
			this.protocol = protocol;
			this.executor = executor;
			CmdVersion = cmdVersion;
			myUserId = uid;
			RemoveListeners();
			Destroy();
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
			rpcSendBuffer = new GroupMessagePacketData[rpcSendBufferSize];
			GroupMessagePacketData[] array = rpcSendBuffer;
			long num = 0L;
			while (true)
			{
				int num2 = array.Length;
				if (num >= num2)
				{
					break;
				}
				if ((uint)num >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num] = default;
				array = rpcSendBuffer;
				num++;
			}
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Channel> dictionary = channels;
			rpcSendBufferIndex = 0;
			dictionary.Clear();
			ClearEvent();
			SetupListeners();
			CurrentJoinStatus = JoinStatus.None;
			IsActive = true;
		}

		public void SetUserId(string userId)
		{
			myUserId = userId;
		}

		public void RegisterMessageReceiver(int messageId, GroupMessageReceiverHandler reveiver)
		{
			bool flag = messageReceiver.ContainsKey(messageId);
			global::System.Collections.Generic.Dictionary<int, global::CP.Realtime.Group.GroupMessageReceiverHandler> dictionary = messageReceiver;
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

		public void Create(GroupCreateOption option)
		{
			Create(option.allowEmpty, join: true, (ushort)(option.groupTtl & 0xFFFF));
			CurrentJoinStatus = JoinStatus.Joining;
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<uint, global::System.Type>> requestEntries = RequestEntries;
			global::System.Type type = GetType();
			global::System.Collections.Generic.KeyValuePair<uint, global::System.Type> keyValuePair = default;
			requestEntries.Add(new global::System.Collections.Generic.KeyValuePair<uint, global::System.Type>(1u, type));
		}

		public void DirectJoin(string groupId, string matchingName, global::System.Collections.Generic.Dictionary<string, int> matchingProps)
		{
			byte[] array = global::CP.BinarySerializer.Serialize(new GroupIdPayload
			{
				groupId = groupId
			});
			RSendEntry(CmdVersion, 1610u, array, array.Length);
			CurrentJoinStatus = JoinStatus.Joining;
		}

		public void StaticJoin(string groupName)
		{
			byte[] array = global::CP.BinarySerializer.Serialize(new GroupNamePayload
			{
				groupName = groupName
			});
			RSendEntry(CmdVersion, 7040u, array, array.Length);
			CurrentJoinStatus = JoinStatus.Joining;
		}

		public void StaticJoinSerial(string groupName)
		{
			byte[] array = global::CP.BinarySerializer.Serialize(new GroupNamePayload
			{
				groupName = groupName
			});
			int length = array.Length;
			global::UnityEngine.Coroutine coroutine = executor.StartCoroutine(RSendEntrySerial(7040u, array, length));
			CurrentJoinStatus = JoinStatus.Joining;
		}

		public void MatchingJoinOrCreate(string matchingName, int scheduleId, int channelNo)
		{
			try
			{
				CustomMatchingJoin(global::CP.BinarySerializer.Serialize(new MatchingGroupPayload
				{
					matchingName = matchingName,
					scheduleId = scheduleId,
					channelNo = channelNo
				}));
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			CurrentJoinStatus = JoinStatus.Joining;
		}

		protected void CustomMatchingJoin(byte[] message)
		{
			RSendEntry(CmdVersion, 1570u, message, message.Length);
		}

		public void LeaveByName(string channelName)
		{
			Channel channelByName = GetChannelByName(channelName);
			if (channelByName != null)
			{
				CustomLeave(channelByName.GroupId);
			}
		}

		public void LeaveById(string groupId)
		{
			CustomLeave(groupId);
		}

		private void CustomLeave(string groupId)
		{
			try
			{
				byte[] array = global::CP.BinarySerializer.Serialize(new GroupIdPayload
				{
					groupId = groupId
				});
				RSendEntry(CmdVersion, 1580u, array, array.Length);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void AddMatchmake(string groupId, GroupMatchmakeEntryCondition entryCondition)
		{
			try
			{
				byte[] array = global::CP.BinarySerializer.Serialize(new AddMatchingForGroupPayload
				{
					groupId = groupId,
					entryCondition = entryCondition
				});
				RSendEntry(CmdVersion, 5023u, array, array.Length);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void FindGroupId(string matchingName, global::System.Collections.Generic.Dictionary<string, int> conditions)
		{
			try
			{
				byte[] array = global::CP.BinarySerializer.Serialize(new SearchGroupPayload
				{
					matchingName = matchingName,
					searchProps = conditions
				});
				RSendEntry(CmdVersion, 5024u, array, array.Length);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void VerifyGroupJoin(string groupId)
		{
			try
			{
				byte[] array = global::CP.BinarySerializer.Serialize(new GroupIdPayload
				{
					groupId = groupId
				});
				RSendEntry(CmdVersion, 5025u, array, array.Length);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void SendMessage<T>(string groupId, int msgId, T message, bool reliable = true)
		{
			SendMessage(payloadSize: global::CP.MessagePackSerializerEx.Serialize(message, serializeBuffer), groupId: groupId, msgId: msgId, payload: serializeBuffer, reliable: reliable);
		}

		public void SendMessage(string groupId, int msgId, byte[] bytes, bool reliable = true)
		{
			SendMessage(groupId, msgId, bytes, bytes.Length, reliable);
		}

		public void SendMessage(string groupId, int msgId, int message, bool reliable = true)
		{
			byte[] bytes = global::CP.CustomBitConverter.GetBytes(message, bitConverterBuffer);
			SendMessage(groupId, msgId, bytes, bytes.Length, reliable);
		}

		public void SendMessage(string groupId, int msgId, string message, bool reliable = true)
		{
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(message);
			SendMessage(groupId, msgId, bytes, bytes.Length, reliable);
		}

		public void SendMessage(string groupId, int msgId, float message, bool reliable = true)
		{
			byte[] bytes = global::CP.CustomBitConverter.GetBytes(message, bitConverterBuffer);
			SendMessage(groupId, msgId, bytes, bytes.Length, reliable);
		}

		protected void SendMessage(string groupId, int msgId, byte[] payload, int payloadSize, bool reliable = true)
		{
			try
			{
				Channel channel = GetChannel(groupId);
				if (channel != null)
				{
					SendToAll(messageLength: CreateMessagePacketData(channel.GroupId, msgId, payload, payloadSize, messagePacketData), groupIdBytes: channel.GroupIdBytes, message: messagePacketData, reliable: reliable);
					return;
				}
				global::CP.LogUtility.LogError("チャンネルに参加していません。" + groupId);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private int CreateMessagePacketData(string groupId, int msgId, byte[] payload, int payloadLength, byte[] messagePacketData)
		{
			byte[] bytes = messagePacketData;
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, 0, 4);
			int num2 = global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, msgId) + num;
			num2 += global::MessagePack.MessagePackBinary.WriteString(ref bytes, num2, myUserId);
			num2 += global::MessagePack.MessagePackBinary.WriteString(ref bytes, num2, groupId);
			return global::MessagePack.MessagePackBinary.WriteBytes(ref bytes, num2, payload, 0, payloadLength) + num2;
		}

		protected void SendToAll(byte[] groupIdBytes, byte[] message, int messageLength, bool reliable = true)
		{
			global::CP.TExpandableBuffer<byte> tExpandableBuffer = sendBuffer.Rewind().Append(BOOL_BYTES[reliable ? 1 : 0]).Append(groupIdBytes)
				.Append(message, messageLength);
			global::CP.ExpandableBuffer expandableBuffer = sendBuffer;
			SendTo(1u, 113u, expandableBuffer.Buffer, expandableBuffer.Position, reliable);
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

		protected virtual void SetupListeners()
		{
			switch (this.protocol.ProtocolType)
			{
			case ProtocolType.Tcp:
			{
				IProtocol protocol2 = this.protocol;
				Tcp tcp = ((protocol2 == null) ? null : (protocol2 as Tcp));
				tcp.OnResponse += OnResponse;
				tcp.OnPush += OnPush;
				tcp.OnReset += OnReset;
				break;
			}
			case ProtocolType.Udp:
			{
				IProtocol protocol = this.protocol;
				Udp udp = ((protocol == null) ? null : (protocol as Udp));
				udp.OnResponse += OnResponse;
				udp.OnPush += OnPush;
				udp.OnReset += OnReset;
				break;
			}
			}
			OnMemberBroadcast += OnMemberBroadcastInternal;
			OnJoinGroupHandler += OnJoinGroup;
			OnJoinGroupFailedHandler += OnJoinGroupFailed;
			OnLeaveGroupHandler += OnLeaveGroup;
			OnLeaveGroupFailedHandler += OnLeaveGroupFailed;
			OnFindGroupIdHandler += OnFindGroupId;
			OnVerifyGroupJoinHandler += OnVerifyGroupJoin;
			OnVerifyGroupJoinFailedHandler += OnVerifyGroupJoinFailed;
		}

		protected virtual void RemoveListeners()
		{
			IProtocol protocol = this.protocol;
			if (protocol != null)
			{
				ProtocolType protocolType = protocol.ProtocolType;
				ProtocolType? protocolType2 = null;
				protocolType2 = protocolType;
				if (protocolType2.HasValue)
				{
					if (protocolType2 != ProtocolType.Udp)
					{
						if (protocolType2.GetValueOrDefault() == ProtocolType.Tcp)
						{
							IProtocol protocol2 = this.protocol;
							Tcp tcp = ((protocol2 == null) ? null : (protocol2 as Tcp));
							tcp.OnResponse -= OnResponse;
							tcp.OnPush -= OnPush;
							tcp.OnReset -= OnReset;
						}
					}
					else
					{
						IProtocol protocol3 = this.protocol;
						Udp udp = ((protocol3 == null) ? null : (protocol3 as Udp));
						udp.OnResponse -= OnResponse;
						udp.OnPush -= OnPush;
						udp.OnReset -= OnReset;
					}
				}
			}
			OnMemberBroadcast -= OnMemberBroadcastInternal;
			OnJoinGroupHandler -= OnJoinGroup;
			OnJoinGroupFailedHandler -= OnJoinGroupFailed;
			OnLeaveGroupHandler -= OnLeaveGroup;
			OnLeaveGroupFailedHandler -= OnLeaveGroupFailed;
			OnFindGroupIdHandler -= OnFindGroupId;
			OnVerifyGroupJoinHandler -= OnVerifyGroupJoin;
			OnVerifyGroupJoinFailedHandler -= OnVerifyGroupJoinFailed;
			ClearEvent();
		}

		protected void RegisterChannel(ref JoinGroupPayload joinData)
		{
			Channel value = new Channel(channelName: ChannelGenerator.GenerateName(ref joinData), groupId: joinData.groupId);
			bool flag = channels.ContainsKey(joinData.groupId);
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Channel> dictionary = channels;
			string groupId = joinData.groupId;
			if (flag)
			{
				dictionary[groupId] = value;
			}
			else
			{
				dictionary.Add(groupId, value);
			}
		}

		protected void RegisterChannel(string groupId)
		{
			Channel value = new Channel(groupId, "PublicChannel");
			bool flag = channels.ContainsKey(groupId);
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.Channel> dictionary = channels;
			if (flag)
			{
				dictionary[groupId] = value;
			}
			else
			{
				dictionary.Add(groupId, value);
			}
		}

		protected void UnregisterChannel(string groupId)
		{
			if (channels.ContainsKey(groupId))
			{
				channels.Remove(groupId);
			}
		}

		protected void UnregisterChannelAll()
		{
			channels.Clear();
		}

		protected void RSendEntry(uint ver, uint cmd, byte[] payload, int payloadLength)
		{
			protocol.RSend(ver, cmd, payload, payloadLength);
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<uint, global::System.Type>> requestEntries = RequestEntries;
			global::System.Type type = GetType();
			global::System.Collections.Generic.KeyValuePair<uint, global::System.Type> keyValuePair = default;
			requestEntries.Add(new global::System.Collections.Generic.KeyValuePair<uint, global::System.Type>(cmd, type));
		}

		protected global::System.Collections.IEnumerator RSendEntrySerial(uint cmd, byte[] payload, int length, float timeout = 10f)
		{
			float start = global::UnityEngine.Time.realtimeSinceStartup;
			while (RequestEntries.Any((global::System.Collections.Generic.KeyValuePair<uint, global::System.Type> x) => cmd == x.Key) && !(global::UnityEngine.Time.realtimeSinceStartup - start >= timeout))
			{
				yield return null;
			}
			RSendEntry(CmdVersion, cmd, payload, length);
		}

		public Channel GetChannelByName(string channelName)
		{
			Channel channel = channels.Values.FirstOrDefault((Channel x) => x.ChannelName == channelName);
			if (channel == null)
			{
				object[] array = new object[1];
				string text = channelName;
				if (text != null)
				{
					array[0] = text;
					global::CP.LogUtility.LogError("チャンネルが見つかりませんでした。channelName:{0}", array);
				}
				else
				{
					array[0] = text;
					global::CP.LogUtility.LogError("チャンネルが見つかりませんでした。channelName:{0}", array);
				}
			}
			return channel;
		}

		public Channel GetChannel(string groupId)
		{
			if (channels.ContainsKey(groupId))
			{
				return channels[groupId];
			}
			return null;
		}

		protected virtual void OnJoinGroup(string groupId)
		{
		}

		protected virtual void OnJoinGroupFailed(JoinFailedCause cause)
		{
		}

		protected virtual void OnLeaveGroup(string groupId)
		{
		}

		protected virtual void OnLeaveGroupFailed(JoinFailedCause cause)
		{
		}

		protected virtual void OnFindGroupId(string[] groupIds)
		{
		}

		protected virtual void OnVerifyGroupJoin(JoinVerifyPayload joinVerifyData)
		{
		}

		protected virtual void OnVerifyGroupJoinFailed()
		{
		}

		private void OnMemberBroadcastInternal(byte[] msg)
		{
			GroupMessagePacketData receiveData = global::CP.BinarySerializer.Deserialize<GroupMessagePacketData>(msg);
			Channel channel = GetChannel(receiveData.groupId);
			if (channel != null)
			{
				OnReceiveMessage(channel, receiveData);
			}
		}

		protected virtual void OnReceiveMessage(Channel channel, GroupMessagePacketData receiveData)
		{
			if (messageReceiver.ContainsKey(receiveData.id))
			{
				GroupMessageReceiverHandler groupMessageReceiverHandler = messageReceiver[receiveData.id];
				if (groupMessageReceiverHandler != null)
				{
					string channelName = channel.ChannelName;
					GroupMessagePacketData packetData = receiveData;
					groupMessageReceiverHandler(channelName, ref packetData);
				}
			}
		}

		protected virtual void ClearEvent()
		{
			this.OnJoinGroupHandler = null;
			this.OnJoinGroupFailedHandler = null;
			this.OnLeaveGroupHandler = null;
			this.OnLeaveGroupFailedHandler = null;
			this.OnCreateGroupHandler = null;
			this.OnCreateGroupFailedHandler = null;
			this.OnFindGroupIdHandler = null;
			this.OnVerifyGroupJoinHandler = null;
			this.OnVerifyGroupJoinFailedHandler = null;
		}

		protected void InvokeJoinGroup(string groupId)
		{
			this.OnJoinGroupHandler?.Invoke(groupId);
		}

		protected void InvokeJoinGroupFailed()
		{
			this.OnJoinGroupFailedHandler?.Invoke(JoinFailedCause.None);
			CurrentJoinStatus = (JoinStatus)((((channels.Count > 0) ? 1 : 0) & 1) << 1);
		}

		protected virtual void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
		{
			if (ver < 2)
			{
				return;
			}
			global::System.Collections.Generic.KeyValuePair<uint, global::System.Type> requestEntry = default;
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<uint, global::System.Type>> requestEntries = RequestEntries;
			try
			{
				requestEntry = requestEntries.FirstOrDefault((global::System.Collections.Generic.KeyValuePair<uint, global::System.Type> x) =>
				{
					if (cmd == x.Key)
					{
						Group obj2 = this;
						return ((global::System.Collections.Generic.KeyValuePair<uint, global::System.Type>)requestEntry).Value != obj2.GetType();
					}
					return false;
				});
				if (requestEntry.Equals(default(global::System.Collections.Generic.KeyValuePair<uint, global::System.Type>)) || ((global::System.Collections.Generic.KeyValuePair<uint, global::System.Type>)requestEntry).Value != GetType())
				{
					return;
				}
				bool flag = RequestEntries.Remove(requestEntry);
				uint num = cmd;
				if (num < 1581)
				{
					switch (num)
					{
					default:
						return;
					case 1580u:
						if (status == 1)
						{
							GroupIdPayload groupIdPayload = global::CP.BinarySerializer.Deserialize<GroupIdPayload>(payload);
							UnregisterChannel(groupIdPayload.groupId);
							if (channels.Count <= 0)
							{
								CurrentJoinStatus = JoinStatus.None;
							}
							this.OnLeaveGroupHandler?.Invoke(groupIdPayload.groupId);
						}
						else
						{
							this.OnLeaveGroupFailedHandler?.Invoke(JoinFailedCause.None);
						}
						return;
					case 1570u:
						break;
					}
				}
				else
				{
					switch (num)
					{
					default:
						return;
					case 5024u:
					{
						GroupIdListPayload groupIdListPayload = global::CP.BinarySerializer.Deserialize<GroupIdListPayload>(payload);
						this.OnFindGroupIdHandler?.Invoke(groupIdListPayload.groupIDs);
						return;
					}
					case 1610u:
						break;
					case 7040u:
						if (status == 1)
						{
							GroupIdPayload groupIdPayload2 = global::CP.BinarySerializer.Deserialize<GroupIdPayload>(payload);
							RegisterChannel(groupIdPayload2.groupId);
							global::System.Action<string> action = this.OnJoinGroupHandler;
							CurrentJoinStatus = JoinStatus.Joined;
							action?.Invoke(groupIdPayload2.groupId);
						}
						else
						{
							InvokeJoinGroupFailed();
						}
						return;
					case 5025u:
						if (status == 1)
						{
							JoinVerifyPayload obj = global::CP.BinarySerializer.Deserialize<JoinVerifyPayload>(payload);
							this.OnVerifyGroupJoinHandler?.Invoke(obj);
						}
						else
						{
							this.OnVerifyGroupJoinFailedHandler?.Invoke();
						}
						return;
					}
				}
				if (status == 1)
				{
					GroupIdPayload groupIdPayload3 = global::CP.BinarySerializer.Deserialize<GroupIdPayload>(payload);
					RegisterChannel(groupIdPayload3.groupId);
					global::System.Action<string> action2 = this.OnJoinGroupHandler;
					CurrentJoinStatus = JoinStatus.Joined;
					action2?.Invoke(groupIdPayload3.groupId);
				}
				else
				{
					InvokeJoinGroupFailed();
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected virtual void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)
		{
		}

		private void OnReset()
		{
			ClearEvent();
			SetupListeners();
			UnregisterChannelAll();
		}

		public virtual void Reset()
		{
			CurrentJoinStatus = JoinStatus.None;
			UnregisterChannelAll();
		}

		public void DestroyGroup()
		{
			Reset();
			RemoveListeners();
			IsActive = false;
		}
	}
}
