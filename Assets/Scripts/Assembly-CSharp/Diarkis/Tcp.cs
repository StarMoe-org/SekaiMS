using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Timers;
using Diarkis.Lib;

namespace Diarkis
{
	public class Tcp : Core
	{
		public delegate void HeartbeatHandler();

		public delegate void OfflineHandler();

		public delegate void ExceptionHandler(int errCode, string errMsg);

		public delegate void ConnectHandler(int status, bool reconnected);

		public delegate void DisconnectHandler(bool reconnecting);

		public delegate void PushHandler(uint ver, uint cmd, byte[] payload, bool notused);

		public delegate void ResponseHandler(uint ver, uint cmd, uint status, byte[] payload, bool notused);

		public delegate void ResetHandler();

		public delegate void NotificationHandler(uint ver, uint cmd, byte[] message);

		public const uint STATUS_OK = 1u;

		public const uint STATUS_BAD = 4u;

		public const uint STATUS_ERR = 5u;

		private const long SEND_INTERVAL = 250L;

		private const int THREAD_SLEEP_TIME = 20;

		private const uint UTIL_VER = 0u;

		private const uint HEARTBEAT_CMD = 1u;

		private const uint RECONN_CMD = 2u;

		private const uint CLIENT_KEY_CMD = 4u;

		private const uint RECONN_W_TYPE_CMD = 5u;

		private const uint NOTIFICATION_CMD = 400u;

		private string _clientKey;

		private bool _connected;

		private long _currentTicks = global::System.DateTime.Now.Ticks;

		private bool _enableHeartbeat = true;

		private long _heartbeatCounter;

		private int _heartbeatInterval;

		private global::System.Net.Sockets.NetworkStream _stream;

		private global::System.Collections.Generic.List<byte[]> _sendBuffer = new global::System.Collections.Generic.List<byte[]>();

		private byte[] _rcvBuffer;

		private byte[] _heartbeatPayload;

		private global::Diarkis.Lib.Packet.Header _rcvHeader;

		private string _addr;

		private int _port;

		private global::System.Threading.Thread _networkThread;

		private global::Diarkis.Lib.EventManager _em;

		private byte[] _sid;

		private byte[] _encKey;

		private byte[] _encIV;

		private byte[] _encMacKey;

		private bool _reconnected;

		private string _reconnAddr;

		private int _reconnectPort;

		private ConnectHandler _pendingOnReconnectCallback;

		private ResponseHandler _pendingResponse;

		private const int CATCH_RECONN_WAIT = 1000;

		private bool _connecting;

		private double _connTimeout;

		private double _connTimeoutCnt;

		public event HeartbeatHandler OnHeartbeat;

		public event OfflineHandler OnOffline;

		public event ExceptionHandler OnException;

		public event ConnectHandler OnConnect;

		public event DisconnectHandler OnDisconnect;

		public event PushHandler OnPush;

		public event ResponseHandler OnResponse;

		public event ResetHandler OnReset;

		public event NotificationHandler OnNotification;

		public Tcp(int heartbeatInterval = 5000)
		{
			_heartbeatInterval = heartbeatInterval;
			_em = new global::Diarkis.Lib.EventManager();
			_heartbeatPayload = new byte[0];
		}

		public void SetNoDelay(bool noDelay)
		{
			SetTCPNoDelay(noDelay);
		}

		public void SetEncryptionKeys(byte[] sid, byte[] key, byte[] iv, byte[] mackey)
		{
			_sid = sid;
			_encKey = key;
			_encIV = iv;
			_encMacKey = mackey;
		}

		public void SetClientKey(string clientKey)
		{
			_clientKey = clientKey;
		}

		public string GetServerEndPoint()
		{
			return string.Format("{0}:{1}", _addr, _port);
		}

		public bool IsConnected()
		{
			return _connected;
		}

		public void Connect(string addr, int port, double timeout = 1000.0)
		{
			Connect_(addr, port, isDualMode: false, timeout);
		}

		public void ConnectDualMode(string addr, int port, double timeout = 1000.0)
		{
			Connect_(addr, port, isDualMode: true, timeout);
		}

		private void Connect_(string tcpAddr, int tcpPort, bool isDualMode, double timeout)
		{
			if (_connected)
			{
				return;
			}
			try
			{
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
				double totalMilliseconds = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds;
				_rcvHeader = null;
				_connTimeoutCnt = totalMilliseconds;
				_reconnected = false;
				_enableHeartbeat = true;
				if (_reconnAddr != "" && _reconnectPort != 0)
				{
					_reconnected = true;
				}
				_reconnAddr = "";
				_reconnectPort = 0;
				_sendBuffer = new global::System.Collections.Generic.List<byte[]>();
				_rcvBuffer = new byte[0];
				_addr = tcpAddr;
				_port = tcpPort;
				if (isDualMode)
				{
					NewTCPDualMode(tcpAddr, tcpPort);
				}
				else
				{
					NewTCP(tcpAddr, tcpPort);
				}
				StartNetworkThread_();
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.Net.Sockets.SocketException)
				{
					if (_connecting)
					{
						ConnectHandler connectHandler = this.OnConnect;
						_connecting = false;
						connectHandler?.Invoke(-2, _reconnected);
					}
					else
					{
						OnException_(ex);
					}
					return;
				}
				throw ex;
			}
		}

		public void Reset()
		{
			if (!_connected)
			{
				this.OnHeartbeat = null;
				this.OnOffline = null;
				this.OnException = null;
				this.OnConnect = null;
				this.OnDisconnect = null;
				this.OnPush = null;
				this.OnResponse = null;
				this.OnReset?.Invoke();
				this.OnReset = null;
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
				Tcp tcp = this;
				tcp.OnConnect -= tcp._pendingOnReconnectCallback;
				Tcp tcp2 = this;
				tcp2.OnResponse -= tcp2._pendingResponse;
				_pendingResponse = null;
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
					Logger.Verbose("TCP client catch on reconnect - no reconnect");
					_em?.Add(() =>
					{
						action(obj: true);
					});
				}
			};
			_pendingResponse = (uint version, uint command, uint status, byte[] payload, bool notused) =>
			{
				uint numLocal2 = ver;
				if (status == 1 && numLocal2 == version)
				{
					if (cmd == command)
					{
						if (responseOrConnectCalled)
						{
							int num2 = reset();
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
					reset();
				}
			};
			_pendingOnReconnectCallback = (int status, bool reconnected) =>
			{
				bool flag = responseOrConnectCalled;
				if (reconnected && flag)
				{
					wait?.Stop();
					int numLocal3 = reset();
					action(status == 0);
				}
				else
				{
					responseOrConnectCalled = true;
				}
			};
			OnResponse += _pendingResponse;
			OnConnect += _pendingOnReconnectCallback;
		}

		public void Reconnect(string tcpAddr, int tcpPort)
		{
			if (!(_addr == tcpAddr) || _port != tcpPort)
			{
				_enableHeartbeat = false;
				_reconnAddr = tcpAddr;
				_reconnectPort = tcpPort;
				Disconnect();
			}
		}

		public void Disconnect()
		{
			if (_connected)
			{
				global::Diarkis.Lib.EventManager em = _em;
				_connected = false;
				em?.Reset();
				CloseTCP();
				global::System.Threading.Thread networkThread = _networkThread;
				if (networkThread != null)
				{
					networkThread.Join();
					_networkThread = null;
				}
				this.OnDisconnect?.Invoke(_reconnAddr != "" && _reconnectPort != 0);
			}
		}

		public void Send(uint ver, uint cmd, byte[] payload)
		{
			Send(ver, cmd, payload, payload.Length);
		}

		public void Send(uint ver, uint cmd, byte[] payload, int payloadLength)
		{
			byte[] item = global::Diarkis.Lib.Packet.Create(ver, cmd, global::Diarkis.Lib.Packet.CreateSecurePayload(_sid, _encKey, _encIV, _encMacKey, payload, payloadLength));
			global::System.Collections.Generic.List<byte[]> sendBuffer = _sendBuffer;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(sendBuffer, ref lockTaken);
				_sendBuffer.Add(item);
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(sendBuffer);
				}
			}
		}

		public void Heartbeat()
		{
			if (_enableHeartbeat)
			{
				Send(0u, 1u, _heartbeatPayload);
			}
		}

		public void Migrate()
		{
			Send(0u, 2u, new byte[0], 0);
		}

		public void Migrate(string serverType)
		{
			Send(0u, 5u, global::System.Text.Encoding.UTF8.GetBytes(serverType), 0);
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
			if (_connected)
			{
				_connecting = false;
				_connTimeoutCnt = 0.0;
				Logger.Info("[TCP] Connected");
				return false;
			}
			global::System.DateTime utcNow = global::System.DateTime.UtcNow;
			global::System.DateTime dateTime = default;
			double totalMilliseconds = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds;
			double connTimeout = _connTimeout;
			double connTimeoutCnt = _connTimeoutCnt;
			if (!(totalMilliseconds - connTimeoutCnt >= connTimeout))
			{
				object[] array = new object[2] { _connTimeout, null };
				object obj = totalMilliseconds - connTimeoutCnt;
				if (obj != null)
				{
					array[1] = obj;
					Logger.Info("[TCP Connecting => {0} {1}", array);
					return false;
				}
				array[1] = obj;
				Logger.Info("[TCP Connecting => {0} {1}", array);
				return false;
			}
			_connecting = false;
			Logger.Error("[TCP] Connection timeout => {0}", _connTimeout);
			this.OnConnect?.Invoke(-1, _reconnected);
			return true;
		}

		private void OnDisconnectForReconnect_(bool reconnecting)
		{
			if (reconnecting)
			{
				Connect_(_reconnAddr, _reconnectPort, IsDualMode, _connTimeout);
			}
		}

		private void ReconnResponse_(uint ver, uint cmd, uint status, byte[] payload, bool notused)
		{
			if (status == 1)
			{
				ReconnectCommand_(ver, cmd, payload);
			}
		}

		private void ReconnPush_(uint ver, uint cmd, byte[] payload, bool notused)
		{
			ReconnectCommand_(ver, cmd, payload);
		}

		private void ReconnectCommand_(uint ver, uint cmd, byte[] payload)
		{
			if (ver == 0 && cmd == 2)
			{
				string text = global::Diarkis.Lib.Packet.ParseReconnectPayload(payload);
				if (!(text == ""))
				{
					Reconnect(text.Substring(0, text.IndexOf(":")), int.Parse(text.Substring(text.IndexOf(":") + 1)));
				}
			}
		}

		private void StartNetworkThread_()
		{
			_networkThread = new global::System.Threading.Thread(HandleRcvAndSend_);
			_networkThread.IsBackground = true;
			_networkThread.Start();
		}

		private void HandleRcvAndSend_()
		{
			string addr = _addr;
			int port = _port;
			try
			{
				ConnectTCP(addr, port);
				_stream = GetTCPStream();
				byte[] headerBytes = new byte[11];
				if (_clientKey != null)
				{
					_em.Add(() =>
					{
						Send(0u, 4u, global::System.Text.Encoding.UTF8.GetBytes(_clientKey));
					});
				}
				_connecting = false;
				_connected = true;
				_em.Add(() =>
				{
					this.OnConnect?.Invoke(0, _reconnected);
				});
				int payloadSize = 0;
				while (IsTCPConnected() && _connected)
				{
					HandleRcv_(ref headerBytes, ref payloadSize);
					HandleSend_();
					global::System.Threading.Thread.Sleep(20);
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.Net.Sockets.SocketException)
				{
					OnException_(null, (global::System.Net.Sockets.SocketException)ex);
					if (_connecting)
					{
						this.OnConnect?.Invoke(-2, _reconnected);
						return;
					}
					global::Diarkis.Lib.EventManager em = _em;
					if (em != null && this.OnDisconnect != null)
					{
						em.Add(() =>
						{
							this.OnDisconnect(reconnecting: false);
						});
					}
				}
				else
				{
					OnException_(ex);
				}
			}
		}

		private void HandleRcv_(ref byte[] headerBytes, ref int payloadSize)
		{
			if (!IsTCPConnected() || GetTCPAvailable() < 1)
			{
				return;
			}
			if (payloadSize == 0)
			{
				ReadRcvHeader_(ref headerBytes);
				if (headerBytes.Length == 0)
				{
					return;
				}
			}
			global::Diarkis.Lib.Packet.Header rcvHeader = _rcvHeader;
			if (rcvHeader == null)
			{
				return;
			}
			byte[] array = new byte[payloadSize = rcvHeader.PayloadSize];
			_rcvBuffer = global::Diarkis.Lib.Packet.Combine(_rcvBuffer, global::Diarkis.Lib.Packet.Slice(array, 0, _stream.Read(array, 0, payloadSize)));
			byte[] rcvBuffer = _rcvBuffer;
			int num = payloadSize;
			int num2 = rcvBuffer.Length;
			if (num <= num2)
			{
				byte[] array2 = new byte[num2];
				byte[] rcvBuffer2 = _rcvBuffer;
				global::System.Buffer.BlockCopy(rcvBuffer2, 0, array2, 0, rcvBuffer2.Length);
				byte[] payload = global::Diarkis.Lib.Packet.DecryptSecurePayload(_encKey, _encIV, _encMacKey, array2);
				global::Diarkis.Lib.Packet.Header rcvHeader2 = _rcvHeader;
				uint ver = rcvHeader2.Ver;
				uint cmd = rcvHeader2.Cmd;
				uint status = rcvHeader2.Status;
				_rcvHeader = null;
				payloadSize = 0;
				_rcvBuffer = new byte[0];
				if (!HandleHeartbeat_(ver, cmd, payload) && !HandlePush_(ver, cmd, status, payload))
				{
					HandleResponse_(ver, cmd, status, payload);
				}
			}
		}

		private bool HandleHeartbeat_(uint ver, uint cmd, byte[] payload)
		{
			if (ver != 0)
			{
				return false;
			}
			if (cmd != 1)
			{
				return false;
			}
			if (payload[0] == 2 && this.OnOffline != null)
			{
				_em.Add(() =>
				{
					this.OnOffline?.Invoke();
				});
				return true;
			}
			_em.Add(() =>
			{
				this.OnHeartbeat?.Invoke();
			});
			byte[] array = global::Diarkis.Lib.Packet.ExtractAdditionalDataFromKeepAlive(payload);
			if (array.Length == 0)
			{
				return true;
			}
			global::Diarkis.Lib.Packet.Notification[] array2 = global::Diarkis.Lib.Packet.ExtractNotifications(array);
			if (array2.Length < 1)
			{
				return true;
			}
			long num = 0L;
			while (true)
			{
				global::Diarkis.Lib.Packet.Notification n = array2[(nint)num];
				if (this.OnPush != null)
				{
					_em?.Add(() =>
					{
						PushHandler pushHandler = this.OnPush;
						if (pushHandler != null)
						{
							global::Diarkis.Lib.Packet.Notification notification2 = n;
							pushHandler(notification2.Ver, notification2.Cmd, notification2.Message, notused: true);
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
				if (num + 1L >= array2.Length)
				{
					break;
				}
				num++;
			}
			return true;
		}

		private bool HandlePush_(uint ver, uint cmd, uint status, byte[] payload)
		{
			if (status == 255)
			{
				if (this.OnPush != null)
				{
					global::Diarkis.Lib.EventManager em = _em;
					if (em == null)
					{
						return true;
					}
					em.Add(() =>
					{
						this.OnPush?.Invoke(ver, cmd, payload, notused: true);
					});
					return true;
				}
				return true;
			}
			return false;
		}

		private void HandleResponse_(uint ver, uint cmd, uint status, byte[] payload)
		{
			if (this.OnResponse != null)
			{
				_em?.Add(() =>
				{
					this.OnResponse?.Invoke(ver, cmd, status, payload, notused: true);
				});
			}
		}

		private void ReadRcvHeader_(ref byte[] headerBytes)
		{
			if (IsTCPConnected() && GetTCPAvailable() < 11)
			{
				return;
			}
			if (_stream.Read(headerBytes, 0, 11) == 11)
			{
				byte[] packet = headerBytes;
				try
				{
					_rcvHeader = global::Diarkis.Lib.Packet.ParseHeader(packet);
					return;
				}
				catch (global::System.Exception exception)
				{
					OnException_(exception);
					return;
				}
			}
			_em?.Add(() =>
			{
				Disconnect();
			});
		}

		private void HandleSend_()
		{
			long ticks = global::System.DateTime.Now.Ticks;
			long currentTicks = _currentTicks;
			if (ticks - currentTicks < 2500000L)
			{
				return;
			}
			long heartbeatCounter = _heartbeatCounter;
			if (heartbeatCounter >= _heartbeatInterval)
			{
				byte[] heartbeatPayload = _heartbeatPayload;
				_heartbeatCounter = 0L;
				Send(0u, 1u, heartbeatPayload);
				heartbeatCounter = _heartbeatCounter;
			}
			_heartbeatCounter = heartbeatCounter + (ticks - currentTicks) / 10000L;
			long ticks2 = global::System.DateTime.Now.Ticks;
			global::System.Collections.Generic.List<byte[]> sendBuffer = _sendBuffer;
			_currentTicks = ticks2;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(sendBuffer, ref lockTaken);
				global::System.Collections.Generic.List<byte[]> sendBuffer2 = _sendBuffer;
				int count = sendBuffer2.Count;
				if (count == 0 || _stream == null)
				{
					return;
				}
				if (count >= 1)
				{
					bool flag = false;
					int num = 0;
					while (true)
					{
						if (flag)
						{
							throw new global::System.NullReferenceException();
						}
						byte[] array = sendBuffer2[num];
						_stream.Write(array, 0, array.Length);
						sendBuffer2 = _sendBuffer;
						if (count == num + 1)
						{
							break;
						}
						bool flag2 = sendBuffer2 == null;
						num++;
						flag = flag2;
					}
				}
				int count2 = sendBuffer2.Count;
				sendBuffer2.Clear();
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(sendBuffer);
				}
			}
		}

		private void OnException_(global::System.Exception exception = null, global::System.Net.Sockets.SocketException socketException = null)
		{
			if (_em == null)
			{
				return;
			}
			string errMsg;
			global::Diarkis.Lib.EventManager em;
			global::System.Action action;
			if (exception != null && this.OnException != null)
			{
				errMsg = $"{exception.Message} trace: {exception.StackTrace}";
				em = _em;
				action = () =>
				{
					this.OnException(0, errMsg);
				};
			}
			else
			{
				global::System.Net.Sockets.SocketException ex = socketException;
				if (ex == null || this.OnException == null)
				{
					return;
				}
				errMsg = $"{ex.Message} trace: {socketException.StackTrace}";
				if (this.OnException == null)
				{
					return;
				}
				em = _em;
				action = () =>
				{
					Tcp tcp = this;
					global::System.Net.Sockets.SocketException ex2 = socketException;
					tcp.OnException(ex2.ErrorCode, errMsg);
				};
			}
			em.Add(action);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				Disconnect();
			}
			base.Dispose(disposing);
		}
	}
}
