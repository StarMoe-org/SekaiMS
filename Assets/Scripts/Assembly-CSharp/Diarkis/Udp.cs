using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Timers;
using Diarkis.Lib;

namespace Diarkis
{
	public class Udp : Core
	{
		public delegate void OfflineHandler();

		public delegate void PacketHandler(byte[] packet, string senderAddress);

		public delegate void ResponseHandler(uint ver, uint cmd, uint status, byte[] payload, bool reliable);

		public delegate void PushHandler(uint ver, uint cmd, byte[] payload, bool reliable);

		public delegate void EchoHandler(double echoTime, string myAddress);

		public delegate void PingHandler(double pingTime, string myAddress);

		public delegate void ConnectHandler(int status, bool reconnected);

		public delegate void DisconnectHandler(bool reconnecting);

		public delegate void ExceptionHandler(int errCode, string errMsg);

		public delegate void ResetHandler();

		public delegate void AddressChangeHandler(string oldAddr, string newAddr);

		public delegate void NotificationHandler(uint ver, uint cmd, byte[] message);

		private class Retry_
		{
			public uint Seq;

			public byte[] Bytes;

			public long Time;

			public int Count;
		}

		public const uint STATUS_OK = 1u;

		public const uint STATUS_BAD = 4u;

		public const uint STATUS_ERR = 5u;

		public const int MAX_PACKET_SIZE = 1300;

		public const int DISCONN_INIT = -1;

		public const int DISCONN_EXPECTED = 0;

		public const int DISCONN_NO_RESPONSE = 1;

		public const int DISCONN_RETRY_TIMEOUT = 2;

		public const int DISCONN_FORCED = 3;

		private const int MAX_PACKET_SIZE_IN = 1400;

		private const int RCV_POLL_TIME = 10000;

		private const double ECHO_SEND_GIVEUP_COUNT = 5.0;

		private const uint UTIL_VER = 0u;

		private const uint ECHO_CMD = 1u;

		private const uint RECONN_CMD = 2u;

		private const uint PING_CMD = 3u;

		private const uint CLIENT_KEY_CMD = 4u;

		private const uint RECONN_W_TYPE_CMD = 5u;

		private const uint NOTIFICATION_CMD = 400u;

		private const int MAX_RETRY_TIMEOUT = 2;

		private const int MAX_FORCE_TERM = 3;

		private const int CATCH_RECONN_WAIT = 1000;

		private const int MIN_SEND_INTERVAL = 10;

		protected double EchoGiveUpCount = 5.0;

		private bool _reconnecting;

		private int _disconnReason = -1;

		private string _myAddr;

		private byte[] _localAddrBytes;

		private byte[] _echoPayload;

		private long _currentEchoTricks = global::System.DateTime.Now.Ticks;

		private long _echoCounter;

		private bool _enableEcho = true;

		private string _clientKey;

		private bool _clientKeySent;

		private int _serverResponseCount;

		private long _echoInterval;

		private int _sendInterval;

		private byte[] _rcvBytes;

		private global::System.Collections.Generic.List<byte[]> _sendBuffer = new global::System.Collections.Generic.List<byte[]>();

		private int _sendBufferIndex;

		private global::System.Threading.Thread _sendThread;

		private global::System.Threading.Thread _rcvThread;

		private bool _connected;

		private global::Diarkis.Lib.EventManager _em;

		private byte[] _sid;

		private byte[] _encKey;

		private byte[] _encIV;

		private byte[] _encMacKey;

		private byte[] _echoTimeBytes;

		private byte[] _emptyBytes;

		private global::System.Collections.Generic.List<byte[]> _rudpOuts = new global::System.Collections.Generic.List<byte[]>();

		private global::System.Collections.Generic.List<uint> _rudpAcks = new global::System.Collections.Generic.List<uint>();

		private global::System.Collections.Generic.List<uint> _rudpEcks = new global::System.Collections.Generic.List<uint>();

		private global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Udp.Retry_> _rudpRetries = new global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Udp.Retry_>();

		private global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Lib.Packet.UDPPacket> _rudpIns = new global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Lib.Packet.UDPPacket>();

		private global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket> _splitPackets = new global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket>();

		private short _splitPacketOutID;

		private uint _rudpInSeq;

		private long _rudpAckInterval = 400L;

		private long _rudpRetryInterval = 1000L;

		private int _rudpMaxRetry = 10;

		private long _rudpAckTicks;

		private long _rudpEckTicks;

		private long _rudpCurrentRetry;

		private uint _rudpSeq;

		private bool _syn;

		private bool _disconnect;

		private string _addr;

		private int Port_;

		private string _reconnAddr;

		private int _reconnPort;

		private int _retryTimeoutCount;

		private ConnectHandler _pendingOnReconnectCallback;

		private ResponseHandler _pendingOnResponse;

		private int _forceTermCnt;

		private bool _sendImmediate;

		private bool _connecting;

		private double _connTimeout;

		private double _connTimeoutCnt;

		private bool _ensureSendFin;

		private bool _enableSplitPacketLegacyCode;

		public event OfflineHandler OnOffline;

		public event PacketHandler OnPacket;

		public event ResponseHandler OnResponse;

		public event EchoHandler OnEcho;

		public event PingHandler OnPing;

		public event PushHandler OnPush;

		public event ConnectHandler OnConnect;

		public event DisconnectHandler OnDisconnect;

		public event ExceptionHandler OnException;

		public event ResetHandler OnReset;

		public event AddressChangeHandler OnAddressChange;

		public event NotificationHandler OnNotification;

		public Udp(int sendInterval = 0, int echoInterval = 5000)
		{
			_rcvBytes = new byte[1400];
			_sendInterval = sendInterval;
			if (sendInterval <= 9)
			{
				_sendInterval = 10;
				_sendImmediate = true;
			}
			_echoInterval = echoInterval;
			_em = new global::Diarkis.Lib.EventManager();
			_emptyBytes = new byte[0];
		}

		public void EnableSendImmediate()
		{
			_sendImmediate = true;
		}

		public string GetServerEndPoint()
		{
			return string.Format("{0}:{1}", _addr, Port_);
		}

		public int GetDisconnectionReason()
		{
			return _disconnReason;
		}

		public void SetClientKey(string clientKey)
		{
			_clientKey = clientKey;
		}

		public void SetEchoTimeout(double timeoutInMilliseconds)
		{
			long echoInterval = _echoInterval;
			if (!((double)echoInterval > timeoutInMilliseconds))
			{
				EchoGiveUpCount = timeoutInMilliseconds / (double)echoInterval;
				return;
			}
			throw new global::System.Exception("EchoTimeOutMustBeGreaterThanEchoInterval");
		}

		public void SetEncryptionKeys(byte[] sid, byte[] key, byte[] iv, byte[] mackey)
		{
			_sid = sid;
			_encKey = key;
			_encIV = iv;
			_encMacKey = mackey;
			object[] array = new object[4]
			{
				global::Diarkis.Lib.Util.BytesToHexString(sid),
				global::Diarkis.Lib.Util.BytesToHexString(key),
				global::Diarkis.Lib.Util.BytesToHexString(iv),
				null
			};
			string text = global::Diarkis.Lib.Util.BytesToHexString(mackey);
			if (text != null)
			{
				array[3] = text;
				Logger.Info("SetEncryptionKeys\n SID=Ox{0}\n encKey=Ox{1}\n encIv=Ox{2}\n encMacKey=Ox{3}", array);
			}
			else
			{
				array[3] = text;
				Logger.Info("SetEncryptionKeys\n SID=Ox{0}\n encKey=Ox{1}\n encIv=Ox{2}\n encMacKey=Ox{3}", array);
			}
		}

		public bool IsConnected()
		{
			if (_connected)
			{
				return _syn;
			}
			return false;
		}

		public void Connect(string addr, int port, double timeout = 1000.0)
		{
			Connect_(addr, port, dualMode: false, timeout);
		}

		public void ConnectDualMode(string addr, int port, double timeout = 1000.0)
		{
			Connect_(addr, port, dualMode: true, timeout);
		}

		private void Connect_(string addr, int port, bool dualMode, double timeout)
		{
			if (_connected)
			{
				return;
			}
			Logger.Verbose("UDP client Connect initialization started");
			if (this.OnDisconnect != null)
			{
				OnDisconnect -= OnDisconnectForReconnect_;
			}
			OnDisconnect += OnDisconnectForReconnect_;
			if (this.OnPush != null)
			{
				OnPush -= ReconnPush_;
			}
			OnPush += ReconnPush_;
			if (this.OnResponse != null)
			{
				OnResponse -= ReconnResponse_;
			}
			OnResponse += ReconnResponse_;
			_connTimeout = timeout;
			_connecting = true;
			global::System.DateTime utcNow = global::System.DateTime.UtcNow;
			global::System.DateTime dateTime = default;
			_connTimeoutCnt = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds;
			_localAddrBytes = new byte[0];
			_enableEcho = true;
			_forceTermCnt = 0;
			_disconnReason = -1;
			_serverResponseCount = 0;
			_echoTimeBytes = new byte[8];
			_rudpOuts = new global::System.Collections.Generic.List<byte[]>();
			_rudpAcks = new global::System.Collections.Generic.List<uint>();
			_rudpEcks = new global::System.Collections.Generic.List<uint>();
			_rudpRetries = new global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Udp.Retry_>();
			_rudpIns = new global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Lib.Packet.UDPPacket>();
			_rudpInSeq = 0u;
			_splitPackets = new global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket>();
			_splitPacketOutID = 0;
			_syn = false;
			_disconnect = false;
			_connected = true;
			_retryTimeoutCount = 0;
			Logger.Verbose("UDP client Connect initialization completed");
			try
			{
				Logger.Info("UDP client start connecting {0} {1}", addr, port);
				if (dualMode)
				{
					ConnectUDPDualMode(addr, port);
				}
				else
				{
					ConnectUDP(addr, port);
				}
				global::System.Collections.Generic.List<byte[]> sendBuffer = _sendBuffer;
				int count = sendBuffer.Count;
				sendBuffer.Clear();
				_sendBufferIndex = 0;
				StartSendThread_();
				StartRcvThread_();
				_addr = addr;
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.Net.Sockets.SocketException)
				{
					OnException_(ex);
					goto IL_04b5;
				}
				throw ex;
			}
			Port_ = port;
			IL_04b5:
			_rudpSeq = 0u;
		}

		public void Reset()
		{
			if (!_connected)
			{
				_localAddrBytes = new byte[0];
				this.OnOffline = null;
				this.OnResponse = null;
				this.OnEcho = null;
				this.OnPing = null;
				this.OnPush = null;
				this.OnNotification = null;
				this.OnConnect = null;
				this.OnDisconnect = null;
				this.OnException = null;
				this.OnReset?.Invoke();
				this.OnReset = null;
				Logger.Verbose("UDP client resetted");
			}
		}

		public void CatchOnReconnect(global::System.Action<bool> action, uint ver, uint cmd, uint timeout = 1000u)
		{
			if (_pendingOnReconnectCallback != null)
			{
				return;
			}
			Logger.Verbose("CatchOnReconnect timeout => {0}ms", timeout);
			bool responseOrConnectCalled = false;
			System.Timers.Timer wait = new System.Timers.Timer();
			wait.Enabled = true;
			wait.Interval = (int)timeout;
			global::System.Func<int> reset = () =>
			{
				Udp udp = this;
				udp.OnConnect -= udp._pendingOnReconnectCallback;
				Udp udp2 = this;
				udp2.OnResponse -= udp2._pendingOnResponse;
				_pendingOnResponse = null;
				_pendingOnReconnectCallback = null;
				System.Timers.Timer timer = wait;
				responseOrConnectCalled = false;
				timer?.Stop();
				return 0;
			};
			wait.Elapsed += delegate
			{
				if (responseOrConnectCalled)
				{
					int num = reset();
					Logger.Verbose("UDP client catch on reconnect - no reconnect");
					_em?.Add(() =>
					{
						action(obj: true);
					});
				}
			};
			_pendingOnResponse = (uint version, uint command, uint status, byte[] payload, bool reliable) =>
			{
				uint numLocal2 = ver;
				if (status == 1 && numLocal2 == version)
				{
					if (cmd == command)
					{
						if (responseOrConnectCalled)
						{
							int num2 = reset();
							object[] array = new object[2];
							object obj = version;
							if (obj != null && !(obj is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[0] = obj;
							object obj2 = command;
							if (obj2 != null && !(obj2 is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[1] = obj2;
							Logger.Verbose("UDP client catch on reconnect - response ver:{0} cmd:{1}", array);
							action(obj: true);
						}
						else
						{
							wait.Start();
							responseOrConnectCalled = true;
						}
						return;
					}
				}
				else if (numLocal2 != version)
				{
					return;
				}
				if (cmd == command)
				{
					int num3 = reset();
					object[] array2 = new object[2];
					object obj3 = version;
					if (obj3 != null && !(obj3 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[0] = obj3;
					object obj4 = command;
					if (obj4 != null)
					{
						if (!(obj4 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array2[1] = obj4;
						Logger.Verbose("UDP client catch on reconnect - error response ver:{0} cmd:{1}", array2);
					}
					else
					{
						array2[1] = obj4;
						Logger.Verbose("UDP client catch on reconnect - error response ver:{0} cmd:{1}", array2);
					}
				}
			};
			_pendingOnReconnectCallback = (int status, bool reconnected) =>
			{
				bool flag = responseOrConnectCalled;
				if (reconnected && flag)
				{
					wait?.Stop();
					int numLocal3 = reset();
					Logger.Verbose("UDP client catch on reconnect - on reconnect");
					action(status == 0);
				}
				else
				{
					responseOrConnectCalled = true;
				}
			};
			OnResponse += _pendingOnResponse;
			OnConnect += _pendingOnReconnectCallback;
		}

		public void Reconnect(string addr, int port)
		{
			if (!(_addr == addr) || Port_ != port)
			{
				_enableEcho = false;
				_reconnecting = true;
				_reconnAddr = addr;
				_reconnPort = port;
				object[] array = new object[2] { addr, null };
				object obj = port;
				if (obj != null)
				{
					array[1] = obj;
					Logger.Info("UDP client reconnect to {0} {1}", array);
					Disconnect();
				}
				else
				{
					array[1] = obj;
					Logger.Info("UDP client reconnect to {0} {1}", array);
					Disconnect();
				}
			}
		}

		public void Disconnect()
		{
			if (_connected)
			{
				_disconnect = true;
				Logger.Info("UDP client disconnecting - reconnect");
			}
		}

		private void ExecuteDisconnect_(bool reconn)
		{
			if (_connected && _disconnect)
			{
				Logger.Verbose("UDP client Executing disconnect");
				global::Diarkis.Lib.EventManager em = _em;
				_connected = false;
				em?.Reset();
				global::System.Threading.Thread sendThread = _sendThread;
				if (sendThread != null)
				{
					sendThread.Join();
					_sendThread = null;
					Logger.Verbose("UDP client network send thread has terminated");
				}
				global::System.Threading.Thread rcvThread = _rcvThread;
				if (rcvThread != null)
				{
					rcvThread.Join();
					_rcvThread = null;
					Logger.Verbose("UDP client network receive thread has terminated");
				}
				CloseUDP();
				Logger.Info("UDP client Disconnect execution completed");
				DisconnectHandler disconnectHandler = this.OnDisconnect;
				_syn = false;
				_clientKeySent = false;
				disconnectHandler?.Invoke(reconn);
			}
		}

		public string GetAddress()
		{
			return _myAddr;
		}

		public global::System.Collections.Generic.List<string> GetLocalAddress()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			global::System.Net.IPAddress[] addressList = global::System.Net.Dns.GetHostEntry(global::System.Net.Dns.GetHostName()).AddressList;
			if (addressList.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					string text = FindLocalAddress(addressList[(nint)num]);
					if (!(text == ""))
					{
						list.Add(text);
					}
					if (num + 1L >= addressList.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public void RSend(uint ver, uint cmd, byte[] payload)
		{
			RSend(ver, cmd, payload, payload.Length);
		}

		public void RSend(uint ver, uint cmd, byte[] payload, int payloadLength)
		{
			if (!_connected)
			{
				return;
			}
			byte[] array = global::Diarkis.Lib.Packet.Create(ver, cmd, global::Diarkis.Lib.Packet.CreateSecurePayload(_sid, _encKey, _encIV, _encMacKey, payload, payloadLength));
			global::System.Collections.Generic.List<byte[]> rudpOuts = _rudpOuts;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(rudpOuts, ref lockTaken);
				if (array.Length < 1301)
				{
					Logger.Verbose("UDP client RUDP outbound packet queuing ver:{0} cmd:{1} - payload length {2}", ver, cmd, array.Length);
					_rudpOuts.Add(array);
					return;
				}
				global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.SplitPacket.Create(_splitPacketOutID, array, 1300);
				short splitPacketOutID = _splitPacketOutID;
				_splitPacketOutID = (short)(ushort)(((32767 != (ushort)(short)((ushort)splitPacketOutID + (ushort)1)) ? ((ushort)splitPacketOutID + 1) : 0) & 0xFFFF);
				if (list.Count < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					byte[] item = global::Diarkis.Lib.Packet.Create(ver, cmd, global::Diarkis.Lib.Packet.Combine(_sid, list[num]));
					_rudpOuts.Add(item);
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
					global::System.Threading.Monitor.Exit(rudpOuts);
				}
			}
		}

		public void Send(uint ver, uint cmd, byte[] payload)
		{
			Send(ver, cmd, payload, payload.Length);
		}

		public void Send(uint ver, uint cmd, byte[] payload, int payloadLength)
		{
			if (!_connected)
			{
				return;
			}
			byte[] array = global::Diarkis.Lib.Packet.CreateUDPPacket(1u, 0u, global::Diarkis.Lib.Packet.Create(ver, cmd, global::Diarkis.Lib.Packet.CreateSecurePayload(_sid, _encKey, _encIV, _encMacKey, payload, payloadLength)));
			if (array.Length < 1301)
			{
				if (_sendImmediate)
				{
					SendTo_(array);
					return;
				}
				object[] array2 = new object[3] { ver, cmd, null };
				object obj = array.Length;
				if (obj != null)
				{
					array2[2] = obj;
					Logger.Verbose("UDP client queuing a UDP message ver:{0} cmd:{1} - length:{2}", array2);
					QueueBuffer_(array);
				}
				else
				{
					array2[2] = obj;
					Logger.Verbose("UDP client queuing a UDP message ver:{0} cmd:{1} - length:{2}", array2);
					QueueBuffer_(array);
				}
			}
			else
			{
				OnException_(new global::System.Exception("Exceeds max message size of a UDP packet"));
			}
		}

		public void Migrate()
		{
			RSend(0u, 2u, new byte[0], 0);
		}

		public void Migrate(string serverType)
		{
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(serverType);
			RSend(0u, 5u, bytes, bytes.Length);
		}

		public void Echo()
		{
			SendEchoInternal_(checkCounters: false);
		}

		public void EnableGracefulDisconnect(bool enable)
		{
			object[] array = new object[1];
			object obj = enable;
			if (obj != null)
			{
				array[0] = obj;
				Logger.Info("[EnableGracefulDisconnect] enable={0}", array);
				_ensureSendFin = enable;
			}
			else
			{
				array[0] = obj;
				Logger.Info("[EnableGracefulDisconnect] enable={0}", array);
				_ensureSendFin = enable;
			}
		}

		public void EnableSplitPacketLegacyCode(bool enable)
		{
			object[] array = new object[1];
			object obj = enable;
			if (obj != null)
			{
				array[0] = obj;
				Logger.Info("[EnableGracefulDisconnect] enable={0}", array);
				_enableSplitPacketLegacyCode = enable;
			}
			else
			{
				array[0] = obj;
				Logger.Info("[EnableGracefulDisconnect] enable={0}", array);
				_enableSplitPacketLegacyCode = enable;
			}
		}

		private void SendEchoInternal_(bool checkCounters = true)
		{
			if (!_syn || !_enableEcho)
			{
				return;
			}
			if (checkCounters)
			{
				int serverResponseCount = _serverResponseCount;
				if (EchoGiveUpCount <= (double)serverResponseCount)
				{
					Logger.Error("UDP client has not seen an echo response from the server for a while");
					_em?.Add(() =>
					{
						if (_disconnReason != -1)
						{
							Disconnect();
						}
						else
						{
							_disconnReason = 1;
							Disconnect();
						}
					});
					_serverResponseCount = 0;
					return;
				}
				_serverResponseCount = serverResponseCount + 1;
			}
			Logger.Verbose("UDP client send an echo to the server");
			global::System.DateTime utcNow = global::System.DateTime.UtcNow;
			global::System.DateTime dateTime = default;
			_echoPayload = global::System.BitConverter.GetBytes(utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds);
			byte[] packet = new byte[0];
			byte[] localAddrBytes = _localAddrBytes;
			if (localAddrBytes == null || localAddrBytes.Length == 0)
			{
				global::System.Collections.Generic.List<string> localAddress = GetLocalAddress();
				Logger.Info("UDP local address list {0}", string.Join(" ", localAddress.ToArray()));
				_localAddrBytes = global::Diarkis.Lib.Packet.StringListToBytes(localAddress);
				packet = _localAddrBytes;
			}
			RSend(0u, 1u, global::Diarkis.Lib.Packet.Combine(_echoPayload, packet));
		}

		private void SetDisconnReason_(int reason)
		{
			if (_disconnReason == -1)
			{
				_disconnReason = reason;
			}
		}

		public void Ping()
		{
			global::System.DateTime utcNow = global::System.DateTime.UtcNow;
			global::System.DateTime dateTime = default;
			Send(0u, 3u, global::System.BitConverter.GetBytes(utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds));
		}

		public void Update()
		{
			if (!_connecting || !IsConnectionTimeout_())
			{
				_em?.Dispatch();
			}
		}

		private bool IsConnectionTimeout_()
		{
			if (_connected && _syn)
			{
				_connecting = false;
				_connTimeoutCnt = 0.0;
				Logger.Info("[UDP] Connected");
				return false;
			}
			global::System.DateTime utcNow = global::System.DateTime.UtcNow;
			global::System.DateTime dateTime = default;
			double totalMilliseconds = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds;
			double connTimeoutCnt = _connTimeoutCnt;
			if (!(totalMilliseconds - connTimeoutCnt >= _connTimeout))
			{
				object[] array = new object[2] { _connTimeout, null };
				object obj = totalMilliseconds - connTimeoutCnt;
				if (obj != null)
				{
					array[1] = obj;
					Logger.Info("[UDP] Connecting => {0} {1}", array);
					return false;
				}
				array[1] = obj;
				Logger.Info("[UDP] Connecting => {0} {1}", array);
				return false;
			}
			_connecting = false;
			Logger.Error("[UDP] Connection timeout => {0}", _connTimeout);
			this.OnConnect?.Invoke(-1, _reconnAddr != "" && _reconnPort != 0);
			return true;
		}

		public void SendTo(byte[] msg, global::System.Net.IPEndPoint ip)
		{
			int num = msg.Length;
			if (num < 1301)
			{
				SendUDPTo(msg, num, ip);
			}
			else
			{
				OnException_(new global::System.Exception("Exceeds max message size of a UDP packet"));
			}
		}

		private void QueueBuffer_(byte[] packet)
		{
			if (packet.Length < 1301)
			{
				global::System.Collections.Generic.List<byte[]> sendBuffer = _sendBuffer;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(sendBuffer, ref lockTaken);
					global::System.Collections.Generic.List<byte[]> sendBuffer2 = _sendBuffer;
					if (sendBuffer2.Count != 0)
					{
						int num = sendBuffer2[_sendBufferIndex].Length;
						if (packet.Length + num < 1300)
						{
							global::System.Collections.Generic.List<byte[]> sendBuffer3 = _sendBuffer;
							int sendBufferIndex = _sendBufferIndex;
							sendBuffer3[sendBufferIndex] = global::Diarkis.Lib.Packet.Combine(sendBuffer3[sendBufferIndex], packet);
						}
						else
						{
							int sendBufferIndex2 = _sendBufferIndex;
							global::System.Collections.Generic.List<byte[]> sendBuffer4 = _sendBuffer;
							_sendBufferIndex = sendBufferIndex2 + 1;
							sendBuffer4.Add(packet);
						}
					}
					else
					{
						sendBuffer2.Add(packet);
					}
					return;
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(sendBuffer);
					}
				}
			}
			OnException_(new global::System.Exception("Exceeds max message size of a UDP packet"));
		}

		private void OnDisconnectForReconnect_(bool reconnecting)
		{
			if (reconnecting)
			{
				Logger.Verbose("UDP client reconnecting {0} {1}", _reconnAddr, _reconnPort);
				Connect_(_reconnAddr, _reconnPort, IsDualMode, _connTimeout);
			}
		}

		private void ReconnResponse_(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
		{
			if (status == 1)
			{
				ReconnectCommand_(ver, cmd, payload);
			}
		}

		private void ReconnPush_(uint ver, uint cmd, byte[] payload, bool reliable)
		{
			ReconnectCommand_(ver, cmd, payload);
		}

		private void ReconnectCommand_(uint ver, uint cmd, byte[] payload)
		{
			if (ver != 0 || cmd != 2)
			{
				return;
			}
			string text = global::Diarkis.Lib.Packet.ParseReconnectPayload(payload);
			if (!(text == ""))
			{
				string text2 = text.Substring(0, text.IndexOf(":"));
				int num = int.Parse(text.Substring(text.IndexOf(":") + 1));
				object[] array = new object[2] { text2, null };
				object obj = num;
				if (obj != null)
				{
					array[1] = obj;
					Logger.Verbose("UDP client received a reconnect instruction {0} {1}", array);
					Reconnect(text2, num);
				}
				else
				{
					array[1] = obj;
					Logger.Verbose("UDP client received a reconnect instruction {0} {1}", array);
					Reconnect(text2, num);
				}
			}
		}

		private void ConnectRudp_()
		{
			_rudpSeq = 0u;
		}

		private void StartSendThread_()
		{
			_sendThread = new global::System.Threading.Thread(SendThreadLoop_);
			_sendThread.IsBackground = true;
			_sendThread.Start();
			Logger.Verbose("UDP client network send thread started");
		}

		private void StartRcvThread_()
		{
			_rcvThread = new global::System.Threading.Thread(RcvThreadLoop_);
			_rcvThread.IsBackground = true;
			_rcvThread.Start();
			Logger.Verbose("UDP client network receive thread started");
		}

		private void SendThreadLoop_()
		{
			while (true)
			{
				try
				{
					if (_connected)
					{
						SendSyn_();
						SendFin_();
						SendClientKey_();
						SendEcho_();
						Send_();
						SendAck_();
						SendEack_();
						RudpRetry_();
						RSend_();
						if (IsDisconnecting_())
						{
							goto IL_009c;
						}
						global::System.Threading.Thread.Sleep(_sendInterval);
						goto end_IL_0006;
					}
					IL_009c:
					if (_ensureSendFin)
					{
						SendFin_();
					}
					break;
					end_IL_0006:;
				}
				catch (global::System.Exception ex)
				{
					global::System.Exception exception;
					if (ex is global::System.Net.Sockets.SocketException)
					{
						exception = null;
					}
					else
					{
						exception = ex;
						ex = null;
					}
					OnException_(exception, (global::System.Net.Sockets.SocketException)ex);
					break;
				}
			}
		}

		private bool IsDisconnecting_()
		{
			if (_disconnect)
			{
				global::Diarkis.Lib.EventManager em = _em;
				if (em == null)
				{
					return false;
				}
				bool reconn = _reconnecting;
				em.Add(() =>
				{
					SetDisconnReason_(0);
					ExecuteDisconnect_(reconn);
				});
				return true;
			}
			return false;
		}

		private void SendSyn_()
		{
			if (!_syn)
			{
				SendTo_(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.CreateUDPPacket(2u, _rudpSeq, _emptyBytes), _sid));
			}
		}

		private void SendClientKey_()
		{
			if (_clientKey != null && !_clientKeySent && _syn)
			{
				_clientKeySent = true;
				_em.Add(() =>
				{
					RSend(0u, 4u, global::System.Text.Encoding.UTF8.GetBytes(_clientKey));
				});
			}
		}

		private void SendEcho_()
		{
			if (_echoCounter < _echoInterval)
			{
				long ticks = global::System.DateTime.Now.Ticks;
				long currentEchoTricks = _currentEchoTricks;
				long echoCounter = _echoCounter;
				_echoCounter = (ticks - currentEchoTricks) / 10000L + echoCounter;
				_currentEchoTricks = global::System.DateTime.Now.Ticks;
			}
			else
			{
				_echoCounter = 0L;
				_em.Add(() =>
				{
					SendEchoInternal_();
				});
			}
		}

		private void Send_()
		{
			global::System.Collections.Generic.List<byte[]> sendBuffer = _sendBuffer;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(sendBuffer, ref lockTaken);
				global::System.Collections.Generic.List<byte[]> sendBuffer2 = _sendBuffer;
				int count = sendBuffer2.Count;
				if (count == 0)
				{
					return;
				}
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						Logger.Verbose("UDP client send a UDP message length:{0}", _sendBuffer[num].Length);
						SendTo_(_sendBuffer[num]);
						if (count == num + 1)
						{
							break;
						}
						num++;
					}
					sendBuffer2 = _sendBuffer;
				}
				int count2 = sendBuffer2.Count;
				sendBuffer2.Clear();
				_sendBufferIndex = 0;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(sendBuffer);
				}
			}
		}

		private void SendAck_()
		{
			long ticks = global::System.DateTime.Now.Ticks;
			long rudpAckTicks = _rudpAckTicks;
			long rudpAckInterval = _rudpAckInterval;
			if ((ticks - rudpAckTicks) / 10000L < rudpAckInterval)
			{
				return;
			}
			_rudpAckTicks = global::System.DateTime.Now.Ticks;
			global::System.Collections.Generic.List<byte[]> list = new global::System.Collections.Generic.List<byte[]>();
			global::System.Collections.Generic.List<uint> rudpAcks = _rudpAcks;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(rudpAcks, ref lockTaken);
				if (_rudpAcks.Count == 0)
				{
					return;
				}
				list.Insert(0, new byte[0]);
				global::System.Collections.Generic.List<uint> rudpAcks2 = _rudpAcks;
				int num = 0;
				int num2 = 0;
				while (num < rudpAcks2.Count)
				{
					byte[] array = global::Diarkis.Lib.Packet.CreateUDPPacket(4u, rudpAcks2[num], _emptyBytes);
					int num3 = list[num2].Length;
					if (array.Length + num3 >= 1301)
					{
						list.Insert(num2 + 1, new byte[0]);
						num2++;
					}
					list[num2] = global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(list[num2], array), _sid);
					rudpAcks2 = _rudpAcks;
					num++;
				}
				_rudpAcks = new global::System.Collections.Generic.List<uint>();
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(rudpAcks);
				}
			}
			if (list.Count < 1)
			{
				return;
			}
			int num4 = 0;
			while (true)
			{
				SendTo_(list[num4]);
				if (num4 + 1 >= list.Count)
				{
					break;
				}
				num4++;
			}
		}

		private void SendEack_()
		{
			long ticks = global::System.DateTime.Now.Ticks;
			long rudpEckTicks = _rudpEckTicks;
			long rudpAckInterval = _rudpAckInterval;
			if ((ticks - rudpEckTicks) / 10000L < rudpAckInterval)
			{
				return;
			}
			_rudpEckTicks = global::System.DateTime.Now.Ticks;
			global::System.Collections.Generic.List<byte[]> list = new global::System.Collections.Generic.List<byte[]>();
			global::System.Collections.Generic.List<uint> rudpEcks = _rudpEcks;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(rudpEcks, ref lockTaken);
				if (_rudpEcks.Count == 0)
				{
					return;
				}
				list.Insert(0, new byte[0]);
				global::System.Collections.Generic.List<uint> rudpEcks2 = _rudpEcks;
				int num = 0;
				int num2 = 0;
				while (num < rudpEcks2.Count)
				{
					byte[] array = global::Diarkis.Lib.Packet.CreateUDPPacket(6u, rudpEcks2[num], _emptyBytes);
					int num3 = list[num2].Length;
					if (array.Length + num3 >= 1301)
					{
						list.Insert(num2 + 1, new byte[0]);
						num2++;
					}
					list[num2] = global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(list[num2], array), _sid);
					rudpEcks2 = _rudpEcks;
					num++;
				}
				_rudpEcks = new global::System.Collections.Generic.List<uint>();
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(rudpEcks);
				}
			}
			if (list.Count < 1)
			{
				return;
			}
			int num4 = 0;
			while (true)
			{
				SendTo_(list[num4]);
				if (num4 + 1 >= list.Count)
				{
					break;
				}
				num4++;
			}
		}

		private void RudpRetry_()
		{
			global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Udp.Retry_> rudpRetries = _rudpRetries;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(rudpRetries, ref lockTaken);
				if (_rudpRetries.Count == 0)
				{
					return;
				}
				long ticks = global::System.DateTime.Now.Ticks;
				long rudpCurrentRetry = _rudpCurrentRetry;
				long rudpRetryInterval = _rudpRetryInterval;
				if ((ticks - rudpCurrentRetry) / 10000L < rudpRetryInterval)
				{
					return;
				}
				long ticks2 = global::System.DateTime.Now.Ticks;
				global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Udp.Retry_> rudpRetries2 = _rudpRetries;
				_rudpCurrentRetry = ticks2;
				int count = rudpRetries2.Count;
				global::System.Collections.Generic.List<uint> list = new global::System.Collections.Generic.List<uint>();
				foreach (global::System.Collections.Generic.KeyValuePair<uint, global::Diarkis.Udp.Retry_> rudpRetry in _rudpRetries)
				{
					if (_udpClient == null)
					{
						break;
					}
					long ticks3 = global::System.DateTime.Now.Ticks;
					long time = rudpRetry.Value.Time;
					long rudpRetryInterval2 = _rudpRetryInterval;
					if ((ticks3 - time) / 10000L < rudpRetryInterval2)
					{
						continue;
					}
					int count2 = rudpRetry.Value.Count;
					if (count2 == _rudpMaxRetry)
					{
						if (_disconnect && _em != null)
						{
							if (_disconnReason == -1)
							{
								_disconnReason = 1;
							}
							Disconnect();
							return;
						}
						list.Add(rudpRetry.Key);
						int retryTimeoutCount = _retryTimeoutCount;
						_retryTimeoutCount = retryTimeoutCount + 1;
						if (retryTimeoutCount + 1 != 2)
						{
							continue;
						}
						global::Diarkis.Lib.EventManager em = _em;
						if (em == null)
						{
							continue;
						}
						em.Add(() =>
						{
							if (_disconnReason != -1)
							{
								Disconnect();
							}
							else
							{
								_disconnReason = 2;
								Disconnect();
							}
						});
						return;
					}
					byte[] bytes = rudpRetry.Value.Bytes;
					rudpRetry.Value.Count = count2 + 1;
					SendTo_(bytes);
				}
				if (list.Count < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					bool flag = _rudpRetries.Remove(list[num]);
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
					global::System.Threading.Monitor.Exit(rudpRetries);
				}
			}
		}

		private void RSend_()
		{
			global::System.Collections.Generic.List<global::Diarkis.Udp.Retry_> list = new global::System.Collections.Generic.List<global::Diarkis.Udp.Retry_>();
			global::System.Collections.Generic.List<byte[]> rudpOuts = _rudpOuts;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(rudpOuts, ref lockTaken);
				global::System.Collections.Generic.List<byte[]> rudpOuts2 = _rudpOuts;
				if (rudpOuts2.Count == 0)
				{
					return;
				}
				byte[] array = rudpOuts2[0];
				byte[] bytes = global::Diarkis.Lib.Packet.CreateUDPPacket(3u, _rudpSeq, array);
				Logger.Verbose("UDP client sending an RUDP message seq:{0} payload:{1}", _rudpSeq, array.Length);
				SendTo_(bytes);
				Retry_ retry_ = new Retry_();
				retry_.Seq = _rudpSeq;
				retry_.Time = global::System.DateTime.Now.Ticks;
				retry_.Count = 0;
				retry_.Bytes = global::Diarkis.Lib.Packet.CreateUDPPacket(5u, _rudpSeq, array);
				list.Add(retry_);
				uint rudpSeq = _rudpSeq;
				global::System.Collections.Generic.List<byte[]> rudpOuts3 = _rudpOuts;
				_rudpSeq = rudpSeq + 1;
				rudpOuts3.RemoveAt(0);
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(rudpOuts);
				}
			}
			global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Udp.Retry_> rudpRetries = _rudpRetries;
			bool lockTaken2 = default;
			try
			{
				lockTaken2 = false;
				global::System.Threading.Monitor.Enter(rudpRetries, ref lockTaken2);
				if (list.Count < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					_rudpRetries.Add(list[num].Seq, list[num]);
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
			}
			finally
			{
				if (lockTaken2)
				{
					global::System.Threading.Monitor.Exit(rudpRetries);
				}
			}
		}

		private void SendTo_(byte[] bytes)
		{
			Logger.Verbose("UDP client send packet => {0} bytes", bytes.Length);
			SendUDPTo(ip: GetRemoteIP(), msg: bytes, length: bytes.Length);
		}

		private void SendFin_()
		{
			if (_udpClient != null && _disconnect)
			{
				Logger.Verbose("Send FIN packet seq={0}", _rudpSeq);
				SendTo_(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.CreateUDPPacket(7u, _rudpSeq, _emptyBytes), _sid));
			}
		}

		private void RcvThreadLoop_()
		{
			global::System.Net.EndPoint endpoint = GetConnetedUDPEndPoint();
			while (_connected)
			{
				try
				{
					PollRcv_(ref endpoint);
					RcvRudpPackets_();
				}
				catch (global::System.Exception ex)
				{
					global::System.Exception exception;
					if (ex is global::System.Net.Sockets.SocketException)
					{
						exception = null;
					}
					else
					{
						exception = ex;
						ex = null;
					}
					OnException_(exception, (global::System.Net.Sockets.SocketException)ex);
					break;
				}
			}
		}

		private void PollRcv_(ref global::System.Net.EndPoint endpoint)
		{
			if (!_connected)
			{
				return;
			}
			while (_udpClient != null && UDPPolling(10000))
			{
				HandleRcv_(ref endpoint);
				if (!_connected)
				{
					break;
				}
			}
		}

		private void HandleRcv_(ref global::System.Net.EndPoint endpoint)
		{
			if (!_connected)
			{
				return;
			}
			while (GetUDPAvailable() > 0)
			{
				byte[] rcvBytes = _rcvBytes;
				_serverResponseCount = 0;
				int num = UDPRcvFrom(rcvBytes, ref endpoint);
				Logger.Verbose("UDP client a message received packet length - {0}", num);
				byte[] array = _rcvBytes;
				if (num < array.Length)
				{
					array = SliceRcvBytes_(num);
				}
				this.OnPacket?.Invoke(array, endpoint.ToString());
				if (array.Length == 4 && array[0] == 13 && array[1] == 14 && array[2] == 10 && array[3] == 13)
				{
					int forceTermCnt = _forceTermCnt;
					_forceTermCnt = forceTermCnt + 1;
					if (forceTermCnt + 1 >= 3)
					{
						_forceTermCnt = 0;
						OnException_(new global::System.Exception("ForceTerminationByServer"));
					}
					break;
				}
				global::Diarkis.Lib.Packet.UDPPacket uDPPacket = DetectRcvPacket_(array);
				if (!uDPPacket.Invalid && !uDPPacket.IsRUDP && uDPPacket.Packet.Length != 0)
				{
					try
					{
						HandleRcvPacket_(uDPPacket.Packet);
					}
					catch (global::System.Exception exception)
					{
						OnException_(exception);
					}
				}
				if (!_connected)
				{
					break;
				}
			}
		}

		private global::Diarkis.Lib.Packet.UDPPacket DetectRcvPacket_(byte[] packet)
		{
			global::Diarkis.Lib.Packet.UDPPacket uDPPacket = global::Diarkis.Lib.Packet.ParseUDPPacket(packet);
			uint flag;
			if (uDPPacket.Invalid)
			{
				flag = uDPPacket.Flag;
			}
			else if ((uint)((int)uDPPacket.Flag + -2) > 5u)
			{
				flag = uDPPacket.Flag;
			}
			else
			{
				switch ((int)uDPPacket.Flag + -2)
				{
				case 5:
					Disconnect();
					QueueAck_(_rudpInSeq);
					flag = 7u;
					break;
				case 4:
					HandleEack_(uDPPacket.Seq);
					flag = 6u;
					break;
				case 3:
					QueueEack_(uDPPacket.Seq);
					HandleRst_(new global::Diarkis.Lib.Packet.UDPPacket
					{
						Invalid = uDPPacket.Invalid,
						Flag = 5u,
						Seq = uDPPacket.Seq,
						Packet = uDPPacket.Packet,
						IsRUDP = uDPPacket.IsRUDP
					});
					flag = 5u;
					break;
				case 2:
					HandleAck_(uDPPacket.Seq);
					flag = 4u;
					break;
				case 1:
					QueueAck_(uDPPacket.Seq);
					HandleDat_(new global::Diarkis.Lib.Packet.UDPPacket
					{
						Invalid = uDPPacket.Invalid,
						Flag = 3u,
						Seq = uDPPacket.Seq,
						Packet = uDPPacket.Packet,
						IsRUDP = uDPPacket.IsRUDP
					});
					flag = 3u;
					break;
				default:
					HandleSyn_(uDPPacket.Seq);
					flag = 2u;
					break;
				}
			}
			return new global::Diarkis.Lib.Packet.UDPPacket
			{
				Invalid = uDPPacket.Invalid,
				Flag = flag,
				Seq = uDPPacket.Seq,
				Packet = uDPPacket.Packet,
				IsRUDP = uDPPacket.IsRUDP
			};
		}

		private void RcvRudpPackets_()
		{
			global::System.Collections.Generic.List<byte[]> list = new global::System.Collections.Generic.List<byte[]>();
			global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Lib.Packet.UDPPacket> rudpIns = _rudpIns;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(rudpIns, ref lockTaken);
				while (_rudpIns.ContainsKey(_rudpInSeq))
				{
					global::Diarkis.Lib.Packet.UDPPacket uDPPacket = _rudpIns[_rudpInSeq];
					bool flag = _rudpIns.Remove(_rudpInSeq);
					_rudpInSeq++;
					if (uDPPacket.Packet.Length == 0)
					{
						continue;
					}
					list.Add(uDPPacket.Packet);
					break;
				}
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(rudpIns);
				}
			}
			try
			{
				int count = list.Count;
				if (count < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					byte[] array = list[num];
					if (array.Length != 0)
					{
						HandleRcvPacket_(array, reliable: true);
					}
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
			}
			catch (global::System.Exception exception)
			{
				OnException_(exception);
			}
		}

		private void HandleSyn_(uint seq)
		{
			if (!_syn)
			{
				InitConn_(seq);
				QueueAck_(seq);
			}
		}

		private void HandleAck_(uint seq)
		{
			if (!_syn)
			{
				InitConn_(seq);
			}
			DeleteRetry_(seq);
		}

		private void HandleEack_(uint seq)
		{
			if (!_syn)
			{
				InitConn_(seq);
			}
			_retryTimeoutCount = 0;
			DeleteRetry_(seq);
		}

		private void InitConn_(uint seq)
		{
			Logger.Verbose("UDP client initialize connection - reconnected? {0}", _reconnAddr != "" && _reconnPort != 0);
			global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Lib.Packet.UDPPacket> rudpIns = _rudpIns;
			_syn = true;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(rudpIns, ref lockTaken);
				_rudpInSeq = seq;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(rudpIns);
				}
			}
			_em.Add(() =>
			{
				SendEchoInternal_();
			});
			bool reconned;
			if (_reconnAddr != "")
			{
				if (_reconnPort == 0)
				{
					reconned = false;
				}
				else
				{
					_reconnAddr = "";
					_reconnPort = 0;
					_reconnecting = false;
					reconned = true;
				}
			}
			else
			{
				reconned = false;
			}
			RaiseOnConnectEvent_(reconned);
		}

		private void RaiseOnConnectEvent_(bool reconned)
		{
			global::Diarkis.Lib.EventManager em = _em;
			if (em != null && this.OnConnect != null)
			{
				em.Add(() =>
				{
					this.OnConnect?.Invoke(0, reconned);
				});
			}
		}

		private void DeleteRetry_(uint seq)
		{
			global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Udp.Retry_> rudpRetries = _rudpRetries;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(rudpRetries, ref lockTaken);
				if (_rudpRetries.ContainsKey(seq))
				{
					bool flag = _rudpRetries.Remove(seq);
				}
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(rudpRetries);
				}
			}
		}

		private void HandleDat_(global::Diarkis.Lib.Packet.UDPPacket udpPacket)
		{
			bool isRUDP;
			byte[] packet2;
			if (!global::Diarkis.Lib.SplitPacket.IsSplitPacket(udpPacket.Packet))
			{
				byte[] packet = udpPacket.Packet;
				isRUDP = udpPacket.IsRUDP;
				packet2 = packet;
			}
			else
			{
				global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket> splitPackets = _splitPackets;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					global::System.Threading.Monitor.Enter(splitPackets, ref lockTaken);
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					short splitPacketID = global::Diarkis.Lib.SplitPacket.GetSplitPacketID(udpPacket.Packet);
					global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket> splitPackets2 = _splitPackets;
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					global::Diarkis.Lib.SplitPacket splitPacket;
					if (splitPackets2.ContainsKey(splitPacketID))
					{
						global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket> splitPackets3 = _splitPackets;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						splitPacket = splitPackets3[splitPacketID];
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						splitPacket.Add(udpPacket.Packet);
					}
					else
					{
						bool enableSplitPacketLegacyCode = _enableSplitPacketLegacyCode;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						splitPacket = new global::Diarkis.Lib.SplitPacket(udpPacket.Packet, enableSplitPacketLegacyCode);
						global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket> splitPackets4 = _splitPackets;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						splitPackets4[splitPacketID] = splitPacket;
					}
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					byte[] bytes = splitPacket.GetBytes();
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					if (bytes.Length != 0)
					{
						packet2 = bytes;
						isRUDP = udpPacket.IsRUDP;
						global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket> splitPackets5 = _splitPackets;
						packet2 = bytes;
						isRUDP = udpPacket.IsRUDP;
						packet2 = bytes;
						isRUDP = udpPacket.IsRUDP;
						bool flag = splitPackets5.Remove(splitPacketID);
						isRUDP = udpPacket.IsRUDP;
						packet2 = bytes;
					}
					else
					{
						packet2 = _emptyBytes;
						isRUDP = udpPacket.IsRUDP;
						isRUDP = udpPacket.IsRUDP;
					}
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(splitPackets);
					}
				}
			}
			global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Lib.Packet.UDPPacket> rudpIns = _rudpIns;
			bool lockTaken2 = default;
			try
			{
				lockTaken2 = false;
				global::System.Threading.Monitor.Enter(rudpIns, ref lockTaken2);
				global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Lib.Packet.UDPPacket> rudpIns2 = _rudpIns;
				if (rudpIns2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				rudpIns2[udpPacket.Seq] = new global::Diarkis.Lib.Packet.UDPPacket
				{
					Invalid = udpPacket.Invalid,
					Flag = udpPacket.Flag,
					Seq = udpPacket.Seq,
					Packet = packet2,
					IsRUDP = isRUDP
				};
			}
			finally
			{
				if (lockTaken2)
				{
					global::System.Threading.Monitor.Exit(rudpIns);
				}
			}
		}

		private void HandleRst_(global::Diarkis.Lib.Packet.UDPPacket udpPacket)
		{
			bool isRUDP;
			byte[] packet2;
			if (!global::Diarkis.Lib.SplitPacket.IsSplitPacket(udpPacket.Packet))
			{
				byte[] packet = udpPacket.Packet;
				isRUDP = udpPacket.IsRUDP;
				packet2 = packet;
			}
			else
			{
				global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket> splitPackets = _splitPackets;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					global::System.Threading.Monitor.Enter(splitPackets, ref lockTaken);
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					short splitPacketID = global::Diarkis.Lib.SplitPacket.GetSplitPacketID(udpPacket.Packet);
					global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket> splitPackets2 = _splitPackets;
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					global::Diarkis.Lib.SplitPacket splitPacket;
					if (splitPackets2.ContainsKey(splitPacketID))
					{
						global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket> splitPackets3 = _splitPackets;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						splitPacket = splitPackets3[splitPacketID];
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						splitPacket.Add(udpPacket.Packet);
					}
					else
					{
						bool enableSplitPacketLegacyCode = _enableSplitPacketLegacyCode;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						splitPacket = new global::Diarkis.Lib.SplitPacket(udpPacket.Packet, enableSplitPacketLegacyCode);
						global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket> splitPackets4 = _splitPackets;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						packet2 = udpPacket.Packet;
						isRUDP = udpPacket.IsRUDP;
						splitPackets4[splitPacketID] = splitPacket;
					}
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					byte[] bytes = splitPacket.GetBytes();
					packet2 = udpPacket.Packet;
					isRUDP = udpPacket.IsRUDP;
					if (bytes.Length != 0)
					{
						packet2 = bytes;
						isRUDP = udpPacket.IsRUDP;
						global::System.Collections.Generic.Dictionary<short, global::Diarkis.Lib.SplitPacket> splitPackets5 = _splitPackets;
						packet2 = bytes;
						isRUDP = udpPacket.IsRUDP;
						packet2 = bytes;
						isRUDP = udpPacket.IsRUDP;
						bool flag = splitPackets5.Remove(splitPacketID);
						isRUDP = udpPacket.IsRUDP;
						packet2 = bytes;
					}
					else
					{
						packet2 = _emptyBytes;
						isRUDP = udpPacket.IsRUDP;
						isRUDP = udpPacket.IsRUDP;
					}
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(splitPackets);
					}
				}
			}
			global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Lib.Packet.UDPPacket> rudpIns = _rudpIns;
			bool lockTaken2 = default;
			try
			{
				lockTaken2 = false;
				global::System.Threading.Monitor.Enter(rudpIns, ref lockTaken2);
				global::System.Collections.Generic.Dictionary<uint, global::Diarkis.Lib.Packet.UDPPacket> rudpIns2 = _rudpIns;
				if (rudpIns2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				rudpIns2[udpPacket.Seq] = new global::Diarkis.Lib.Packet.UDPPacket
				{
					Invalid = udpPacket.Invalid,
					Flag = udpPacket.Flag,
					Seq = udpPacket.Seq,
					Packet = packet2,
					IsRUDP = isRUDP
				};
			}
			finally
			{
				if (lockTaken2)
				{
					global::System.Threading.Monitor.Exit(rudpIns);
				}
			}
		}

		private void HandleFin_()
		{
			Disconnect();
			QueueAck_(_rudpInSeq);
		}

		private void QueueAck_(uint seq)
		{
			global::System.Collections.Generic.List<uint> rudpAcks = _rudpAcks;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(rudpAcks, ref lockTaken);
				_rudpAcks.Add(seq);
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(rudpAcks);
				}
			}
		}

		private void QueueEack_(uint seq)
		{
			global::System.Collections.Generic.List<uint> rudpEcks = _rudpEcks;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(rudpEcks, ref lockTaken);
				_rudpEcks.Add(seq);
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(rudpEcks);
				}
			}
		}

		private void HandleRcvPacket_(byte[] packet, bool reliable = false)
		{
			try
			{
				global::Diarkis.Lib.Packet.Parsed parsed = global::Diarkis.Lib.Packet.Parse(packet);
				if (parsed.Invalid)
				{
					return;
				}
				byte[] payload = global::Diarkis.Lib.Packet.DecryptSecurePayload(_encKey, _encIV, _encMacKey, parsed.Payload);
				if (parsed.Header.Status == 255)
				{
					HandlePush_(new global::Diarkis.Lib.Packet.Parsed
					{
						Invalid = parsed.Invalid,
						Header = parsed.Header,
						Payload = payload,
						ConsumedSize = parsed.ConsumedSize
					}, reliable);
				}
				else
				{
					HandleResponse_(new global::Diarkis.Lib.Packet.Parsed
					{
						Invalid = parsed.Invalid,
						Header = parsed.Header,
						Payload = payload,
						ConsumedSize = parsed.ConsumedSize
					}, reliable);
				}
				int num = packet.Length;
				if (parsed.ConsumedSize < num)
				{
					byte[] array = new byte[num - parsed.ConsumedSize];
					global::System.Buffer.BlockCopy(count: array.Length, src: packet, srcOffset: parsed.ConsumedSize, dst: array, dstOffset: 0);
					global::Diarkis.Lib.Packet.UDPPacket uDPPacket = DetectRcvPacket_(array);
					if (!uDPPacket.Invalid && !uDPPacket.IsRUDP && uDPPacket.Packet.Length != 0)
					{
						HandleRcvPacket_(uDPPacket.Packet, reliable);
					}
				}
			}
			catch (global::System.Exception exception)
			{
				OnException_(exception);
			}
		}

		private void HandlePush_(global::Diarkis.Lib.Packet.Parsed parsed, bool reliable)
		{
			if (this.OnPush == null)
			{
				return;
			}
			_em?.Add(() =>
			{
				PushHandler pushHandler = this.OnPush;
				if (pushHandler != null)
				{
					global::Diarkis.Lib.Packet.Header header = parsed.Header;
					pushHandler(header.Ver, header.Cmd, parsed.Payload, reliable);
				}
			});
		}

		private void HandleResponse_(global::Diarkis.Lib.Packet.Parsed parsed, bool reliable)
		{
			global::Diarkis.Lib.Packet.Header header = parsed.Header;
			bool reliable2 = reliable;
			if (header.Ver == 0)
			{
				switch (header.Cmd)
				{
				case 1u:
					HandleEchoEvent_(parsed.Payload);
					return;
				case 3u:
					HandlePingEvent_(parsed.Payload);
					return;
				}
			}
			if (this.OnResponse == null)
			{
				return;
			}
			_em?.Add(() =>
			{
				ResponseHandler responseHandler = this.OnResponse;
				if (responseHandler != null)
				{
					global::Diarkis.Lib.Packet.Header header2 = parsed.Header;
					responseHandler(header2.Ver, header2.Cmd, header2.Status, parsed.Payload, reliable2);
				}
			});
		}

		private void HandleEchoEvent_(byte[] payload)
		{
			byte[] array = payload;
			if (array[0] == 2 && this.OnOffline != null)
			{
				_em.Add(() =>
				{
					this.OnOffline?.Invoke();
				});
				array = payload;
			}
			string myAddr = global::Diarkis.Lib.Packet.ExtractClientAddressFromKeepAlive(array);
			string oldMyAddr = "";
			if (_myAddr != "")
			{
				if (!(_myAddr != myAddr))
				{
					_myAddr = myAddr;
				}
				else
				{
					oldMyAddr = _myAddr;
					_myAddr = myAddr;
					if (this.OnAddressChange != null)
					{
						_em.Add(() =>
						{
							this.OnAddressChange?.Invoke(oldMyAddr, myAddr);
						});
					}
				}
			}
			else
			{
				_myAddr = myAddr;
			}
			if (this.OnEcho != null)
			{
				_em.Add(() =>
				{
					if (this.OnEcho != null)
					{
						global::System.DateTime utcNow = global::System.DateTime.UtcNow;
						global::System.DateTime dateTime = default;
						double totalMilliseconds = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds;
						byte[] echoTimeBytes = _echoTimeBytes;
						global::System.Buffer.BlockCopy(payload, 1, echoTimeBytes, 0, echoTimeBytes.Length);
						double num2 = global::System.BitConverter.ToDouble(_echoTimeBytes, 0);
						EchoHandler echoHandler = this.OnEcho;
						string myAddress = myAddr;
						double num3 = totalMilliseconds - num2;
						double num4 = 0.0;
						double num5 = num3;
						ulong num6 = (ulong)global::System.BitConverter.DoubleToInt64Bits(num5);
						ulong num7 = (ulong)global::System.BitConverter.DoubleToInt64Bits(num4);
						echoHandler((num5 == num4) ? global::System.BitConverter.Int64BitsToDouble((long)(num6 & num7)) : (((num6 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L && (num6 & 0x8000000000000L) == 0L) ? global::System.BitConverter.Int64BitsToDouble((long)(num6 | 0x8000000000000L)) : (((num7 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L && (num7 & 0x8000000000000L) == 0L) ? global::System.BitConverter.Int64BitsToDouble((long)(num7 | 0x8000000000000L)) : (((num6 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L) ? global::System.BitConverter.Int64BitsToDouble((long)(num6 | 0x8000000000000L)) : (((num7 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L) ? global::System.BitConverter.Int64BitsToDouble((long)(num7 | 0x8000000000000L)) : ((!(num5 > num4)) ? num4 : num5))))), myAddress);
					}
				});
			}
			byte[] array2 = global::Diarkis.Lib.Packet.ExtractAdditionalDataFromKeepAlive(payload);
			if (array2.Length == 0)
			{
				return;
			}
			global::Diarkis.Lib.Packet.Notification[] array3 = global::Diarkis.Lib.Packet.ExtractNotifications(array2);
			if (array3.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::Diarkis.Lib.Packet.Notification n = array3[(nint)num];
				if (this.OnPush != null)
				{
					_em?.Add(() =>
					{
						PushHandler pushHandler = this.OnPush;
						if (pushHandler != null)
						{
							global::Diarkis.Lib.Packet.Notification notification2 = n;
							pushHandler(notification2.Ver, notification2.Cmd, notification2.Message, reliable: true);
						}
					});
				}
				global::Diarkis.Lib.Packet.Notification notification = n;
				if (notification.Ver == 0 && notification.Cmd == 400 && this.OnNotification != null)
				{
					_em?.Add(() =>
					{
						NotificationHandler notificationHandler = this.OnNotification;
						if (notificationHandler != null)
						{
							global::Diarkis.Lib.Packet.Notification notification2 = n;
							notificationHandler(notification2.Ver, notification2.Cmd, notification2.Message);
						}
					});
				}
				if (num + 1L >= array3.Length)
				{
					break;
				}
				num++;
			}
		}

		private void HandlePingEvent_(byte[] payload)
		{
			byte[] array = new byte[payload.Length + -9];
			global::System.Buffer.BlockCopy(payload, 9, array, 0, array.Length);
			string myAddr = global::System.Text.Encoding.UTF8.GetString(array);
			_myAddr = myAddr;
			if (this.OnPing == null)
			{
				return;
			}
			_em.Add(() =>
			{
				if (this.OnPing != null)
				{
					global::System.DateTime utcNow = global::System.DateTime.UtcNow;
					global::System.DateTime dateTime = default;
					double totalMilliseconds = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds;
					byte[] echoTimeBytes = _echoTimeBytes;
					global::System.Buffer.BlockCopy(payload, 1, echoTimeBytes, 0, echoTimeBytes.Length);
					double num = global::System.BitConverter.ToDouble(_echoTimeBytes, 0);
					PingHandler pingHandler = this.OnPing;
					string myAddress = myAddr;
					double num2 = totalMilliseconds - num;
					double num3 = 0.0;
					double num4 = num2;
					ulong num5 = (ulong)global::System.BitConverter.DoubleToInt64Bits(num4);
					ulong num6 = (ulong)global::System.BitConverter.DoubleToInt64Bits(num3);
					pingHandler((num4 == num3) ? global::System.BitConverter.Int64BitsToDouble((long)(num5 & num6)) : (((num5 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L && (num5 & 0x8000000000000L) == 0L) ? global::System.BitConverter.Int64BitsToDouble((long)(num5 | 0x8000000000000L)) : (((num6 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L && (num6 & 0x8000000000000L) == 0L) ? global::System.BitConverter.Int64BitsToDouble((long)(num6 | 0x8000000000000L)) : (((num5 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L) ? global::System.BitConverter.Int64BitsToDouble((long)(num5 | 0x8000000000000L)) : (((num6 & 0x7FFFFFFFFFFFFFFFL) > 9218868437227405312L) ? global::System.BitConverter.Int64BitsToDouble((long)(num6 | 0x8000000000000L)) : ((!(num4 > num3)) ? num3 : num4))))), myAddress);
				}
			});
		}

		private byte[] SliceRcvBytes_(int readSize)
		{
			byte[] array = new byte[readSize];
			global::System.Buffer.BlockCopy(_rcvBytes, 0, array, 0, readSize);
			return array;
		}

		private void OnException_(global::System.Exception exception = null, global::System.Net.Sockets.SocketException socketException = null)
		{
			global::Diarkis.Lib.EventManager em;
			global::System.Action action;
			string errMsg;
			if (exception != null && this.OnException != null)
			{
				em = _em;
				action = () =>
				{
					errMsg = $"{exception.Message} trace: {exception.StackTrace}";
					object[] array = new object[2];
					object obj = 0;
					if (obj != null && !(obj is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj;
					string text = errMsg;
					if (text != null && !(text is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = text;
					Logger.Error("UDP client exception code:{0} {1}", array);
					this.OnException(0, errMsg);
				};
			}
			else
			{
				if (socketException == null || this.OnException == null)
				{
					return;
				}
				em = _em;
				action = () =>
				{
					errMsg = $"{socketException.Message} trace: {socketException.StackTrace}";
					object[] array = new object[2];
					object obj = socketException.ErrorCode;
					if (obj != null && !(obj is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj;
					string text = errMsg;
					if (text != null && !(text is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = text;
					Logger.Error("UDP client exception code:{0} {1}", array);
					Udp udp = this;
					global::System.Net.Sockets.SocketException ex = socketException;
					udp.OnException(ex.ErrorCode, errMsg);
				};
			}
			em.Add(action);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				Disconnect();
				ExecuteDisconnect_(reconn: false);
			}
			base.Dispose(disposing);
		}
	}
}
