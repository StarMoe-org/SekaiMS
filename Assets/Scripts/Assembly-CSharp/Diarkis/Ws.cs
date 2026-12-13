using System;
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Timers;
using Diarkis.Lib;

namespace Diarkis
{
	public class Ws : Core
	{
		public delegate void OnConnectHandler(bool success, bool reconnected);

		public delegate void OnDisconnectHandler(bool reconnecting);

		public delegate void OnMessageHandler(uint ver, uint cmd, string data);

		public delegate void OnHeartbeatHandler();

		public delegate void OnOfflineHandler();

		public delegate void OnResetHandler();

		public delegate void OnExceptionHandler(int errCode, string errMessage);

		protected int maxMessageSize = 6000;

		protected int networkThreadSleepTime = 10;

		private const uint UTIL_VER = 0u;

		private const uint FIN_CMD = 0u;

		private const uint HEARTBEAT_CMD = 1u;

		private const uint RECONN_CMD = 2u;

		private const uint CLIENT_KEY_CMD = 4u;

		private const int CATCH_RECONN_WAIT = 1000;

		private bool _waitForRead;

		private bool _clientKeyHandled;

		private bool _connected;

		private bool _reconnected;

		private bool _closing;

		private string _addr;

		private int _port;

		private string _uri;

		private string _reconnAddr;

		private int _reconnPort;

		private int _hbInterval;

		private global::System.Net.WebSockets.ClientWebSocket _ws;

		private byte[] _sid;

		private byte[] _encKey;

		private byte[] _encIV;

		private string _sidString;

		private string _clientKey = "";

		private string _endpoint;

		private string msg = "\"sid\":\"{0}\",\"ver\":{1},\"cmd\":{2},\"data\":{3}";

		private string encmsg = "\"encrypted\":{0}";

		private string encmsgBody = "\"ciphertext\":\"{0}\",\"size\":{1}";

		private global::System.Collections.Generic.List<global::System.ArraySegment<byte>> _sendqueue;

		private OnConnectHandler _pendingOnReconnectCallback;

		private OnMessageHandler _pendingOnResponse;

		private byte[] _buff;

		private global::System.ArraySegment<byte> _seg;

		private global::System.IO.MemoryStream _ms;

		private long _heartbeatTicks;

		public event OnConnectHandler OnConnect;

		public event OnDisconnectHandler OnDisconnect;

		public event OnMessageHandler OnMessage;

		public event OnHeartbeatHandler OnHeartbeat;

		public event OnOfflineHandler OnOffline;

		public event OnResetHandler OnReset;

		public event OnExceptionHandler OnException;

		public Ws(int hbInterval = 5000)
		{
			_hbInterval = hbInterval;
		}

		public void Update()
		{
			HandleSend_();
			HandleRcv_();
		}

		public void SetEncryptionKeys(byte[] sid, byte[] key, byte[] iv, byte[] mackey)
		{
			_sid = sid;
			_sidString = global::System.BitConverter.ToString(_sid);
			_sidString = _sidString.Replace("-", "");
			_sidString = _sidString.ToLower();
			_encKey = key;
			_encIV = iv;
		}

		public void SetClientKey(string clientKey)
		{
			_clientKey = clientKey;
		}

		public bool IsConnected()
		{
			return _connected;
		}

		public void Connect(string addr, int port, string uri)
		{
			if (!_connected)
			{
				if (this.OnDisconnect != null)
				{
					OnDisconnect -= OnDisconnectForReconnect_;
				}
				OnDisconnect += OnDisconnectForReconnect_;
				_addr = addr;
				_port = port;
				_uri = uri;
				_endpoint = $"ws://{addr}:{port}/{uri}";
				if (_reconnAddr != "" && _reconnPort != 0)
				{
					_reconnected = true;
				}
				_reconnAddr = "";
				_reconnPort = 0;
				_ws = new global::System.Net.WebSockets.ClientWebSocket();
				_ws.Options.SetRequestHeader("Origin", _endpoint);
				Logger.Info("WebSocket is connecting to the server {0}", _endpoint);
				InitializeNetwork_();
				StartConnection_();
			}
		}

		public void Disconnect()
		{
			object[] array = new object[1];
			string endpoint = _endpoint;
			if (endpoint != null)
			{
				array[0] = endpoint;
				Logger.Info("WebSocket is disconnecting from {0}", array);
				_closing = true;
			}
			else
			{
				array[0] = endpoint;
				Logger.Info("WebSocket is disconnecting from {0}", array);
				_closing = true;
			}
		}

		public void Migrate()
		{
			Send(0u, 2u, "");
		}

		public void Reconnect(string addr, int port)
		{
			if (!(addr == _addr) || _port != port)
			{
				Logger.Info("WebSocket is reconnect from {0}:{1} to {2}:{3}", _addr, _port, addr, port);
				_reconnAddr = addr;
				_reconnPort = port;
				Disconnect();
			}
		}

		public void CatchOnReconnect(global::System.Action<bool> action, uint ver, uint cmd)
		{
			if (_pendingOnReconnectCallback != null)
			{
				return;
			}
			bool responseOrConnectCalled = false;
			System.Timers.Timer wait = new System.Timers.Timer();
			wait.Enabled = true;
			wait.Interval = 1000.0;
			global::System.Func<int> reset = () =>
			{
				Ws ws = this;
				ws.OnConnect -= ws._pendingOnReconnectCallback;
				Ws ws2 = this;
				ws2.OnMessage -= ws2._pendingOnResponse;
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
					Logger.Verbose("WS client catch on reconnect - no reconnect");
					action(obj: true);
				}
			};
			_pendingOnResponse = (uint version, uint command, string data) =>
			{
				if (FindStringValueByKeyFromJSON(data, "error").Length >= 1)
				{
					if (ver == version && cmd == command)
					{
						int num = reset();
						object[] array = new object[2];
						object obj = version;
						if (obj != null && !(obj is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[0] = obj;
						object obj2 = command;
						if (obj2 != null)
						{
							if (!(obj2 is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[1] = obj2;
							Logger.Verbose("WS client catch on reconnect - error response ver:{0} cmd:{1}", array);
						}
						else
						{
							array[1] = obj2;
							Logger.Verbose("WS client catch on reconnect - error response ver:{0} cmd:{1}", array);
						}
					}
				}
				else if (responseOrConnectCalled)
				{
					int num2 = reset();
					object[] array2 = new object[2];
					object obj4 = version;
					if (obj4 != null && !(obj4 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[0] = obj4;
					object obj5 = command;
					if (obj5 != null && !(obj5 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[1] = obj5;
					Logger.Verbose("WS client catch on reconnect - response ver:{0} cmd:{1}", array2);
					action(obj: true);
				}
				else
				{
					wait.Start();
					if (ver == version && cmd == command)
					{
						responseOrConnectCalled = true;
					}
				}
			};
			_pendingOnReconnectCallback = (bool success, bool reconnected) =>
			{
				bool flag = responseOrConnectCalled;
				if (reconnected && flag)
				{
					wait?.Stop();
					int num = reset();
					Logger.Verbose("WS client catch on reconnect - on reconnect");
					action(success);
				}
				else
				{
					responseOrConnectCalled = true;
				}
			};
			OnMessage += _pendingOnResponse;
			OnConnect += _pendingOnReconnectCallback;
		}

		public void Reset()
		{
			if (!_connected)
			{
				this.OnConnect = null;
				this.OnDisconnect = null;
				this.OnMessage = null;
				this.OnOffline = null;
				this.OnException = null;
				this.OnReset?.Invoke();
				this.OnReset = null;
			}
		}

		private void OnDisconnectForReconnect_(bool reconnecting)
		{
			if (reconnecting)
			{
				Connect(_reconnAddr, _reconnPort, _uri);
			}
		}

		public void Send(uint ver, uint cmd, string data)
		{
			if (!_connected)
			{
				return;
			}
			global::System.Collections.Generic.List<global::System.ArraySegment<byte>> sendqueue = _sendqueue;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(sendqueue, ref lockTaken);
				byte[] array = CreateMessage_(ver, cmd, data);
				global::System.ArraySegment<byte> arraySegment = default;
				arraySegment = new global::System.ArraySegment<byte>(array);
				_sendqueue.Add(arraySegment);
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(sendqueue);
				}
			}
			object[] array2 = new object[3] { ver, cmd, null };
			if (data != null)
			{
				array2[2] = data;
				Logger.Verbose("WebSocket - Send ver:{0} cmd:{1} - {2}", array2);
			}
			else
			{
				array2[2] = data;
				Logger.Verbose("WebSocket - Send ver:{0} cmd:{1} - {2}", array2);
			}
		}

		private async void Send_(global::System.ArraySegment<byte> pkt)
		{
			if (_connected)
			{
				await _ws.SendAsync(pkt, global::System.Net.WebSockets.WebSocketMessageType.Text, endOfMessage: true, global::System.Threading.CancellationToken.None);
			}
		}

		private byte[] CreateMessage_(uint ver, uint cmd, string data)
		{
			bool flag = data == "";
			string text;
			if (_encKey == null)
			{
				text = ((!flag) ? data : "{}");
			}
			else if (ver == 0)
			{
				text = ((!flag) ? data : "{}");
			}
			else if (cmd == 1)
			{
				text = ((!flag) ? data : "{}");
			}
			else
			{
				string text2 = global::System.Convert.ToBase64String(global::System.Text.Encoding.UTF8.GetBytes((!flag) ? data : "{}"));
				text = string.Format("{0}{1}{2}", "{", string.Format(arg0: string.Format("{0}{1}{2}", "{", string.Format(arg0: global::System.Convert.ToBase64String(global::Diarkis.Lib.Encryption.Encrypt(payload: global::System.Text.Encoding.UTF8.GetBytes(text2), key: _encKey, iv: _encIV, payloadLength: text2.Length)), format: encmsgBody, arg1: text2.Length), "}"), format: encmsg), "}");
			}
			string s = string.Format("{0}{1}{2}", "{", string.Format(msg, _sidString, ver, cmd, text), "}");
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
			byte[] bytes2 = global::System.BitConverter.GetBytes((ushort)bytes.Length);
			global::System.Array.Reverse(bytes2);
			return global::Diarkis.Lib.Packet.Combine(bytes2, bytes);
		}

		private bool IsOnline_()
		{
			if (_connected)
			{
				global::System.Net.WebSockets.ClientWebSocket ws = _ws;
				if (ws == null)
				{
					return false;
				}
				return ws.State == global::System.Net.WebSockets.WebSocketState.Open;
			}
			return false;
		}

		private void HandleNetwork_()
		{
			HandleSend_();
			HandleRcv_();
		}

		private void InitializeNetwork_()
		{
			_buff = new byte[maxMessageSize];
			byte[] buff = _buff;
			global::System.ArraySegment<byte> arraySegment = default;
			_seg = new global::System.ArraySegment<byte>(buff);
			_ms = new global::System.IO.MemoryStream();
			_heartbeatTicks = 0L;
			_sendqueue = new global::System.Collections.Generic.List<global::System.ArraySegment<byte>>();
		}

		private async void StartConnection_()
		{
			Logger.Info("WebSocket connection is starting");
			try
			{
				await _ws.ConnectAsync(new global::System.Uri(_endpoint), global::System.Threading.CancellationToken.None);
			}
			catch (global::System.Exception exception)
			{
				OnException_(exception);
			}
			global::System.Net.WebSockets.ClientWebSocket ws = _ws;
			_connected = true;
			if (ws != null && ws.State == global::System.Net.WebSockets.WebSocketState.Open)
			{
				HandleOnConnect_();
				return;
			}
			Logger.Error("WebSocket failed to connect to the server {0} - receive thread terminated", _endpoint);
			OnException_(new global::System.Exception("Connection failed"));
		}

		private async void HandleRcv_()
		{
			if (_connected && !_waitForRead)
			{
				_waitForRead = true;
				global::System.Net.WebSockets.WebSocketReceiveResult webSocketReceiveResult = await _ws.ReceiveAsync(_seg, global::System.Threading.CancellationToken.None);
				_ms.Write(_buff, 0, webSocketReceiveResult.Count);
				if (webSocketReceiveResult.EndOfMessage)
				{
					global::System.IO.MemoryStream ms = _ms;
					_waitForRead = false;
					byte[] buffer = ms.GetBuffer();
					_ms.Close();
					_ms = new global::System.IO.MemoryStream();
					Logger.Verbose("WebSocket - Message received {0} <= {1}", global::System.Text.Encoding.UTF8.GetString(buffer), string.Join(" ", buffer));
					ParseRcvMessageAndDispatch_(global::System.Text.Encoding.UTF8.GetString(buffer));
				}
			}
		}

		private void ParseRcvMessageAndDispatch_(string json)
		{
			if (json == "")
			{
				return;
			}
			int num = FindNumericValueByKeyFromJSON(json, "ver");
			int num2 = FindNumericValueByKeyFromJSON(json, "cmd");
			string data_ = GetData_(json);
			Logger.Verbose("WebSocket Message => ver:{0} cmd:{1} payload:{2}", (uint)num, (uint)num2, json);
			if (num == 0 && (uint)(num2 + -1) <= 1u)
			{
				if (num2 == 1)
				{
					HandleOnHeartbeat_(data_);
				}
				ReconnectCommand_(0u, (uint)num2, data_);
			}
			else
			{
				this.OnMessage?.Invoke((uint)num, (uint)num2, data_);
			}
		}

		private void HandleSend_()
		{
			if (_connected)
			{
				SendMessages_();
				HandleDisconnect_();
				_heartbeatTicks = HandleHeartbeat_(_heartbeatTicks);
			}
		}

		private void HandleOnConnect_()
		{
			if (this.OnConnect != null)
			{
				SendClientKey_();
				this.OnConnect?.Invoke(_connected, _reconnected);
			}
		}

		private void SendClientKey_()
		{
			if (_clientKey == "")
			{
				_clientKeyHandled = true;
				return;
			}
			Send(0u, 4u, string.Format("{0}{1}{2}", "{", $"\"clientKey\":\"{_clientKey}\"", "}"));
			object[] array = new object[1];
			string clientKey = _clientKey;
			if (clientKey != null)
			{
				array[0] = clientKey;
				Logger.Info("Client key sent to the server {0}", array);
			}
			else
			{
				array[0] = clientKey;
				Logger.Info("Client key sent to the server {0}", array);
			}
		}

		private string GetData_(string json)
		{
			string text;
			try
			{
				text = FindStringValueByKeyFromJSON(json, "data");
			}
			catch (global::System.Exception)
			{
				try
				{
					text = FindObjectValueByKeyFromJSON(json, "data");
					string text2 = FindObjectValueByKeyFromJSON(text, "encrypted");
					if (text2 != "{}" && _encKey != null)
					{
						string s = FindStringValueByKeyFromJSON(text2, "ciphertext");
						byte[] bytes = global::Diarkis.Lib.Encryption.Decrypt(size: FindNumericValueByKeyFromJSON(text2, "size"), payload: global::System.Convert.FromBase64String(s), key: _encKey, iv: _encIV);
						string s2 = global::System.Text.Encoding.UTF8.GetString(bytes);
						text = global::System.Text.Encoding.UTF8.GetString(global::System.Convert.FromBase64String(s2));
					}
				}
				catch (global::System.Exception exception)
				{
					OnException_(exception);
					return "";
				}
			}
			return text;
		}

		private void HandleOnHeartbeat_(string data)
		{
			byte b = global::System.Convert.FromBase64String(data)[0];
			if (b != 2)
			{
				if (b == 1)
				{
					this.OnHeartbeat?.Invoke();
				}
			}
			else
			{
				this.OnOffline?.Invoke();
			}
		}

		private void ReconnectCommand_(uint ver, uint cmd, string msg)
		{
			if (ver == 0 && cmd == 2)
			{
				byte[] bytes = global::System.Convert.FromBase64String(msg);
				string text = FindStringValueByKeyFromJSON(global::System.Text.Encoding.UTF8.GetString(bytes), "endpoint");
				if (!(text == ""))
				{
					Reconnect(text.Substring(0, text.IndexOf(":")), int.Parse(text.Substring(text.IndexOf(":") + 1)));
				}
			}
		}

		private void OnMessage_(uint ver, uint cmd, string data)
		{
			this.OnMessage?.Invoke(ver, cmd, data);
		}

		private void SendMessages_()
		{
			if (!_connected)
			{
				return;
			}
			if (_closing)
			{
				Send(0u, 0u, "");
			}
			global::System.Collections.Generic.List<global::System.ArraySegment<byte>> sendqueue = _sendqueue;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(sendqueue, ref lockTaken);
				global::System.Collections.Generic.List<global::System.ArraySegment<byte>> sendqueue2 = _sendqueue;
				if (sendqueue2.Count != 0)
				{
					global::System.ArraySegment<byte> pkt = sendqueue2[0];
					_sendqueue.RemoveAt(0);
					Send_(pkt);
					if (!_clientKeyHandled)
					{
						_clientKeyHandled = true;
					}
				}
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(sendqueue);
				}
			}
		}

		private async void HandleDisconnect_()
		{
			if (_closing)
			{
				_connected = false;
				_closing = false;
				await _ws.CloseAsync(global::System.Net.WebSockets.WebSocketCloseStatus.NormalClosure, "Done", global::System.Threading.CancellationToken.None);
				Logger.Info("WebSocket connection to {0} closed", _endpoint);
				Clean_();
			}
		}

		private void Clean_()
		{
			this.OnDisconnect?.Invoke(_reconnAddr != "" && _reconnPort != 0);
		}

		private long HandleHeartbeat_(long heartbeatTicks)
		{
			long ticks = global::System.DateTime.Now.Ticks;
			int hbInterval = _hbInterval;
			long result;
			if ((ticks - heartbeatTicks) / 10000L < hbInterval)
			{
				result = heartbeatTicks;
			}
			else
			{
				result = global::System.DateTime.Now.Ticks;
				Send(0u, 1u, "");
				Logger.Verbose("WebSocket is sending heartbeat to the server");
			}
			return result;
		}

		private void OnException_(global::System.Exception exception = null)
		{
			if (exception != null && this.OnException != null)
			{
				string text = $"{exception.Message} trace: {exception.StackTrace}";
				Logger.Error("WebSocket client exception code:{0} {1}", 0, text);
				this.OnException(0, text);
			}
		}

		public bool FindBoolValueByKeyFromJSON(string json, string key)
		{
			int indexFromJSON_ = GetIndexFromJSON_(json, key);
			if (indexFromJSON_ != -1)
			{
				string text = json.Substring(indexFromJSON_, json.Length - indexFromJSON_);
				int num = text.IndexOf(",");
				if (num == -1)
				{
					num = text.IndexOf("}");
				}
				return text.Substring(0, num) == "true";
			}
			return false;
		}

		public int FindNumericValueByKeyFromJSON(string json, string key)
		{
			int indexFromJSON_ = GetIndexFromJSON_(json, key);
			if (indexFromJSON_ != -1)
			{
				string text = json.Substring(indexFromJSON_, json.Length - indexFromJSON_);
				int num = text.IndexOf(",");
				if (num == -1)
				{
					num = text.IndexOf("}");
				}
				return int.Parse(text.Substring(0, num));
			}
			return indexFromJSON_;
		}

		public string FindStringValueByKeyFromJSON(string json, string key)
		{
			int indexFromJSON_ = GetIndexFromJSON_(json, key);
			if (indexFromJSON_ != -1)
			{
				if (!(json.Substring(indexFromJSON_, 1) != "\""))
				{
					string text = json.Substring(indexFromJSON_, json.Length - indexFromJSON_);
					int num = text.IndexOf("\",");
					if (num == -1)
					{
						num = text.IndexOf("\"}");
					}
					return text.Substring(1, num + -1).Replace("\"", "");
				}
				throw new global::System.Exception($"Not String => {json} <= {key}");
			}
			return "";
		}

		public string FindObjectValueByKeyFromJSON(string json, string key)
		{
			int indexFromJSON_ = GetIndexFromJSON_(json, key);
			if (indexFromJSON_ != -1)
			{
				if (!(json.Substring(indexFromJSON_, 1) != "{"))
				{
					string text = json.Substring(indexFromJSON_, json.Length - indexFromJSON_);
					int num = text.Split('{').Length;
					if (num + -1 >= 1)
					{
						int startIndex = 1;
						int num2 = num + -1;
						int num3;
						while (true)
						{
							num3 = text.IndexOf("}", startIndex);
							if (num2 == 1)
							{
								break;
							}
							startIndex = num3 + 1;
							num2 += -1;
						}
						return text.Substring(0, num3 + 1);
					}
					return text.Substring(0, 1);
				}
				throw new global::System.Exception($"Not Object => {json} <= {key}");
			}
			return "{}";
		}

		public string FindArrayValueByKeyFromJSON(string json, string key)
		{
			int indexFromJSON_ = GetIndexFromJSON_(json, key);
			if (indexFromJSON_ != -1)
			{
				if (!(json.Substring(indexFromJSON_, 1) != "["))
				{
					string text = json.Substring(indexFromJSON_, json.Length - indexFromJSON_);
					int num = text.IndexOf("],");
					if (num == -1)
					{
						num = text.IndexOf("]}");
					}
					return text.Substring(0, num + 1);
				}
				throw new global::System.Exception($"Not Array => {json} <= {key}");
			}
			return "[]";
		}

		private int GetIndexFromJSON_(string json, string key)
		{
			string text = $"\"{key}\":";
			int num = json.IndexOf(text);
			if (num != -1)
			{
				num = text.Length + num;
			}
			return num;
		}

		public string GetDataFromJSON(string data)
		{
			string text = FindStringValueByKeyFromJSON(data, "data");
			if (text.Length <= 0)
			{
				text = FindStringValueByKeyFromJSON(data, "message");
				if (text.Length >= 1)
				{
					return DecodePayload_(text);
				}
				return data;
			}
			return DecodePayload_(text);
		}

		private string DecodePayload_(string message)
		{
			try
			{
				byte[] bytes = global::System.Convert.FromBase64String(message);
				return global::System.Text.Encoding.UTF8.GetString(bytes);
			}
			catch (global::System.Exception)
			{
				return message;
			}
		}

		public byte[] GetBytesFromEncodedString(string encoded)
		{
			try
			{
				return global::System.Convert.FromBase64String(encoded);
			}
			catch (global::System.Exception)
			{
				return global::System.Text.Encoding.UTF8.GetBytes(encoded);
			}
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
