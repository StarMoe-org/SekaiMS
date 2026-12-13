using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Diarkis.Lib;

namespace Diarkis.Modules
{
	public class P2P
	{
		public delegate void ReadyHandler(string addr, int port, double holePunchTimeInMilliseconds);

		public delegate void TerminateHandler(string addr, int port);

		public delegate void MessageHandler(string addr, int port, byte[] packet);

		public delegate void ExceptionHandler(int errCode, string errMsg);

		private struct Peer
		{
			public global::System.Net.IPEndPoint Ip;

			public global::System.Threading.Thread hpThread;

			public bool Running;

			public bool Ready;

			public bool Locked;

			public global::System.Collections.Generic.List<string> PeerAddressCandidateList;

			public int PeerAddressIndex;

			public global::System.Collections.Generic.List<global::System.Net.IPEndPoint> EndpointCandidateList;

			public global::System.Collections.Generic.List<byte[]> OwnAddressDataList;

			public global::System.Collections.Generic.List<byte[]> PeerAddressDataList;

			public string Address;

			public string Addr;

			public int Port;

			public byte[] PeerAddressBytes;

			public byte[] OwnAddressBytes;
		}

		private class RUDPMessage
		{
			public byte[] Packet;

			public double Time;
		}

		public string UID;

		private const double KEEPALIVE_INTERVAL = 5000.0;

		private const uint BUILTIN_CMD_VER = 1u;

		private const uint SUCCESS_CMD = 301u;

		private global::Diarkis.Udp _udp;

		private Peer _peer;

		private global::Diarkis.Lib.EventManager _em = new global::Diarkis.Lib.EventManager();

		private string _selfAddress = "";

		private byte[] _empty = new byte[0];

		private byte[] _header = new byte[4] { 13, 14, 10, 15 };

		private byte[] _holePunchHeader = new byte[4] { 12, 10, 15, 14 };

		private byte[] _holePunchResponse;

		private byte[] _disconnectHeader;

		private byte[] _plain;

		private byte[] _rudp;

		private byte[] _ack;

		private double _keepAliveTick;

		private bool _isLocalMode;

		private global::System.Collections.Generic.Dictionary<ushort, byte[]> _rcvQueue;

		private global::System.Collections.Generic.Dictionary<ushort, global::Diarkis.Modules.P2P.RUDPMessage> _sendQueue;

		private ushort _outseq;

		private ushort _inseq;

		private double _resendTime;

		private bool _secure;

		private byte[] _key;

		private byte[] _iv;

		private byte[] _mk;

		public event ReadyHandler OnReady;

		public event TerminateHandler OnFail;

		public event MessageHandler OnMessage;

		public event MessageHandler OnReliableMessage;

		public event ExceptionHandler OnException;

		public event TerminateHandler OnDisconnect;

		public P2P(global::Diarkis.Udp udp)
		{
			byte[] array = new byte[2];
			int num = array.Length;
			array[0] = 15;
			array[1] = 15;
			_holePunchResponse = array;
			_disconnectHeader = new byte[4] { 11, 14, 14, 13 };
			_plain = new byte[1] { 1 };
			_rudp = new byte[1] { 2 };
			_ack = new byte[1] { 3 };
			_resendTime = 1000.0;
			_udp = udp;
			_udp.OnAddressChange += Reconnect_;
			OnFail += OnFail_;
			_selfAddress = _udp.GetAddress();
			_peer = default;
			global::System.DateTime utcNow = global::System.DateTime.UtcNow;
			global::System.DateTime dateTime = default;
			_keepAliveTick = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds;
		}

		public void SetEncryptionKeys(byte[] key, byte[] iv, byte[] mackey)
		{
			_key = key;
			_iv = iv;
			_mk = mackey;
			_secure = true;
			global::Diarkis.Logger.Info("Packet encryption enabled");
		}

		public void SetResendTime(ushort resendTime)
		{
			if (resendTime != 0)
			{
				_resendTime = resendTime;
			}
		}

		public void Update()
		{
			_em?.Dispatch();
			if (_peer.Ready)
			{
				global::System.DateTime utcNow = global::System.DateTime.UtcNow;
				global::System.DateTime dateTime = default;
				double totalMilliseconds = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds;
				if (totalMilliseconds - _keepAliveTick >= 5000.0)
				{
					Send(_empty);
					_keepAliveTick = totalMilliseconds;
				}
				HandleRUDPResend_(totalMilliseconds);
				HandleRUDPRcv_();
			}
		}

		private void HandleEventDispatch_()
		{
			_em?.Dispatch();
		}

		private void HandleKeepAlive_(double now)
		{
			if (now - _keepAliveTick >= 5000.0)
			{
				Send(_empty);
				_keepAliveTick = now;
			}
		}

		private void HandleRUDPResend_(double now)
		{
			if (_sendQueue == null)
			{
				return;
			}
			global::System.Collections.Generic.List<byte[]> list = new global::System.Collections.Generic.List<byte[]>();
			global::System.Collections.Generic.Dictionary<ushort, global::Diarkis.Modules.P2P.RUDPMessage> sendQueue = _sendQueue;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(sendQueue, ref lockTaken);
				foreach (global::System.Collections.Generic.KeyValuePair<ushort, global::Diarkis.Modules.P2P.RUDPMessage> item in _sendQueue)
				{
					if (!(now - item.Value.Time < _resendTime))
					{
						global::Diarkis.Logger.Verbose("RSend resend => seq {0}", item.Key);
						item.Value.Time = now;
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						list.Add(item.Value.Packet);
					}
				}
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(sendQueue);
				}
			}
			if (list.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				Send_(_peer.Ip, list[num]);
				if (num + 1 >= list.Count)
				{
					break;
				}
				num++;
			}
		}

		private void HandleRUDPRcv_()
		{
			global::System.Collections.Generic.Dictionary<ushort, byte[]> rcvQueue = _rcvQueue;
			if (rcvQueue == null)
			{
				return;
			}
			bool lockTaken = default;
			byte[] array;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(rcvQueue, ref lockTaken);
				if (!_rcvQueue.ContainsKey(_inseq))
				{
					array = null;
					return;
				}
				global::Diarkis.Logger.Verbose("RSend receive dispatch => seq {0}", _inseq);
				array = _rcvQueue[_inseq];
				_inseq++;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(rcvQueue);
				}
			}
			if (array != null)
			{
				MessageHandler messageHandler = this.OnReliableMessage;
				if (messageHandler != null)
				{
					messageHandler(_peer.Addr, _peer.Port, array);
				}
			}
		}

		public bool IsConnected()
		{
			return _peer.Ready;
		}

		public string GetPeerAddress()
		{
			return _peer.Address;
		}

		public bool IsSamePeer(string addr, int port)
		{
			if (addr == _peer.Addr)
			{
				return _peer.Port == port;
			}
			return false;
		}

		private bool UpdatePeerAddress_(string ownAddress, string peerAddress, global::System.Net.IPEndPoint peerIp = null)
		{
			int num = peerAddress.IndexOf(":");
			string text = peerAddress.Substring(0, num);
			int length = text.Length;
			int port = int.Parse(peerAddress.Substring(num + 1, peerAddress.Length + ~length));
			global::System.Net.IPEndPoint ip = ((peerIp == null) ? new global::System.Net.IPEndPoint((!global::System.Net.IPAddress.TryParse(text, out var address)) ? global::System.Net.Dns.GetHostEntry(text).AddressList[0] : address, port) : peerIp);
			global::Diarkis.Logger.Info("[P2P] Peer address set => {0}", peerAddress);
			global::Diarkis.Logger.Info("[P2P] Own address set => {0}", ownAddress);
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(peerAddress);
			byte[] bytes2 = global::System.BitConverter.GetBytes((ushort)bytes.Length);
			global::System.Array.Reverse(bytes2);
			byte[] peerAddressBytes = global::Diarkis.Lib.Packet.Combine(bytes2, bytes);
			byte[] bytes3 = global::System.Text.Encoding.UTF8.GetBytes(ownAddress);
			byte[] bytes4 = global::System.BitConverter.GetBytes((ushort)bytes3.Length);
			global::System.Array.Reverse(bytes4);
			byte[] ownAddressBytes = global::Diarkis.Lib.Packet.Combine(bytes4, bytes3);
			_selfAddress = ownAddress;
			_peer.Ip = ip;
			_peer.Address = peerAddress;
			_peer.Addr = text;
			_peer.Port = port;
			_peer.PeerAddressBytes = peerAddressBytes;
			_peer.OwnAddressBytes = ownAddressBytes;
			return true;
		}

		public void Connect(string publicAddress, string[] localAddresses, ushort timeoutInMilliseconds = 3000)
		{
			if (_udp == null || _peer.Locked || _peer.Running)
			{
				return;
			}
			global::Diarkis.Logger.Info("[P2P] Connect => Public:{0} Local:{1}", publicAddress, string.Join(",", localAddresses));
			string address = _udp.GetAddress();
			bool flag = address.Substring(0, address.IndexOf(":")) == publicAddress.Substring(0, publicAddress.IndexOf(":"));
			if (flag)
			{
				global::Diarkis.Logger.Info("[P2P] In local address mode");
				if (localAddresses.Length == 0)
				{
					TerminateHandler terminateHandler = this.OnFail;
					if (terminateHandler != null)
					{
						terminateHandler(_peer.Addr, _peer.Port);
					}
					return;
				}
			}
			global::System.Collections.Generic.List<string> peerAddressCandidateList = new global::System.Collections.Generic.List<string>();
			_peer.PeerAddressCandidateList = peerAddressCandidateList;
			global::System.Collections.Generic.List<global::System.Net.IPEndPoint> endpointCandidateList = new global::System.Collections.Generic.List<global::System.Net.IPEndPoint>();
			_peer.EndpointCandidateList = endpointCandidateList;
			global::System.Collections.Generic.List<byte[]> ownAddressDataList = new global::System.Collections.Generic.List<byte[]>();
			_peer.OwnAddressDataList = ownAddressDataList;
			global::System.Collections.Generic.List<byte[]> peerAddressDataList = new global::System.Collections.Generic.List<byte[]>();
			_peer.PeerAddressDataList = peerAddressDataList;
			_peer.PeerAddressCandidateList.AddRange(localAddresses);
			global::Diarkis.Udp udp = _udp;
			_peer.PeerAddressIndex = 0;
			global::System.Collections.Generic.List<string> localAddress = udp.GetLocalAddress();
			if (!flag)
			{
				localAddress.Insert(0, _udp.GetAddress());
				_peer.PeerAddressCandidateList.Insert(0, publicAddress);
			}
			global::System.Collections.Generic.List<string> peerAddressCandidateList2 = _peer.PeerAddressCandidateList;
			for (int num = 0; num < peerAddressCandidateList2.Count; num++)
			{
				int num2 = peerAddressCandidateList2[num].IndexOf(":");
				string text = _peer.PeerAddressCandidateList[num].Substring(0, num2);
				string text2 = _peer.PeerAddressCandidateList[num];
				string text3 = _peer.PeerAddressCandidateList[num];
				int length = text.Length;
				int port = int.Parse(text2.Substring(num2 + 1, text3.Length + ~length));
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(_peer.PeerAddressCandidateList[num]);
				byte[] bytes2 = global::System.BitConverter.GetBytes((ushort)bytes.Length);
				global::System.Array.Reverse(bytes2);
				_peer.PeerAddressDataList.Add(global::Diarkis.Lib.Packet.Combine(bytes2, bytes));
				global::Diarkis.Logger.Info("[P2P] Peer address set => {0}", _peer.PeerAddressCandidateList[num]);
				global::System.Net.IPEndPoint item = new global::System.Net.IPEndPoint((!global::System.Net.IPAddress.TryParse(text, out var address2)) ? global::System.Net.Dns.GetHostEntry(text).AddressList[0] : address2, port);
				_peer.EndpointCandidateList.Add(item);
				peerAddressCandidateList2 = _peer.PeerAddressCandidateList;
			}
			if (localAddress.Count >= 1)
			{
				int num3 = 0;
				while (true)
				{
					byte[] bytes3 = global::System.Text.Encoding.UTF8.GetBytes(localAddress[num3]);
					byte[] bytes4 = global::System.BitConverter.GetBytes((ushort)bytes3.Length);
					global::System.Array.Reverse(bytes4);
					global::Diarkis.Logger.Info("[P2P] Own address set => {0}", localAddress[num3]);
					_peer.OwnAddressDataList.Add(global::Diarkis.Lib.Packet.Combine(bytes4, bytes3));
					if (num3 + 1 >= localAddress.Count)
					{
						break;
					}
					num3++;
				}
			}
			_peer.Running = true;
			_peer.Ready = false;
			_rcvQueue = new global::System.Collections.Generic.Dictionary<ushort, byte[]>();
			_sendQueue = new global::System.Collections.Generic.Dictionary<ushort, global::Diarkis.Modules.P2P.RUDPMessage>();
			_outseq = 0;
			_inseq = 0;
			global::System.Threading.Thread hpThread = new global::System.Threading.Thread(() =>
			{
				HolePunchThread_(timeoutInMilliseconds);
			});
			_peer.hpThread = hpThread;
			_udp.OnPacket += HandleRcv_;
			global::Diarkis.Logger.Info("[P2P] Connecting => timeout is {0}ms [global:{1}]", timeoutInMilliseconds, !flag);
			_peer.hpThread.Start();
		}

		public void Disconnect()
		{
			if (_peer.Ready)
			{
				byte[] empty = _empty;
				Send_(packet: CreatePacket_(_disconnectHeader, _peer.OwnAddressBytes, _peer.PeerAddressBytes, empty, empty), peerEndPoint: _peer.Ip);
				Disconnect_();
			}
			else
			{
				global::Diarkis.Logger.Info("[P2P] Already Disconnect");
			}
		}

		private void Disconnect_()
		{
			_peer.Running = false;
			_peer.Ready = false;
			_peer.Locked = false;
			_udp.OnPacket -= HandleRcv_;
			Clean_();
		}

		public void Send(byte[] msg)
		{
			if (_peer.Running && _peer.Ready)
			{
				byte[] packet = CreatePacket_(_header, _peer.OwnAddressBytes, _peer.PeerAddressBytes, _plain, msg);
				global::Diarkis.Logger.Info("[P2P] Send to {0} {1}", _peer.Addr, _peer.Port);
				Send_(_peer.Ip, packet);
			}
		}

		private void HolePunchSend_(byte[] fromAddress, byte[] toAddress, global::System.Net.IPEndPoint peerEndPoint, byte[] msg = null)
		{
			global::Diarkis.Logger.Info("[P2P] Send hole punch message => response:{0} to {1}", msg != null, peerEndPoint);
			byte[] empty = _empty;
			Send_(peerEndPoint, CreatePacket_(_holePunchHeader, fromAddress, toAddress, empty, (msg != null) ? msg : empty));
		}

		public void RSend(byte[] msg)
		{
			if (!_peer.Running || !_peer.Ready)
			{
				return;
			}
			byte[] bytes = global::System.BitConverter.GetBytes(_outseq);
			global::System.Array.Reverse(bytes);
			byte[] packet = CreatePacket_(msg: global::Diarkis.Lib.Packet.Combine(bytes, msg), header: _header, toAddress: _peer.PeerAddressBytes, fromAddress: _peer.OwnAddressBytes, mode: _rudp);
			RUDPMessage rUDPMessage = new RUDPMessage();
			rUDPMessage.Packet = packet;
			global::System.DateTime utcNow = global::System.DateTime.UtcNow;
			global::System.DateTime dateTime = default;
			rUDPMessage.Time = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds;
			global::System.Collections.Generic.Dictionary<ushort, global::Diarkis.Modules.P2P.RUDPMessage> sendQueue = _sendQueue;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(sendQueue, ref lockTaken);
				_sendQueue[_outseq] = rUDPMessage;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(sendQueue);
				}
			}
			global::Diarkis.Logger.Verbose("RSend => seq {0}", _outseq);
			ushort outseq = _outseq;
			_outseq = (ushort)(outseq + (ushort)1);
			if ((ushort)(~(ushort)(outseq + (ushort)1)) == 0)
			{
				_outseq = 0;
			}
			Send_(_peer.Ip, packet);
		}

		private void Reconnect_(string oldAddress, string newAddress)
		{
			if (_peer.Running)
			{
				global::Diarkis.Logger.Info("[P2P] Public address has changed from {0} to {1} => perform hole punching with the peer again", oldAddress, newAddress);
				global::System.Threading.Thread hpThread = new global::System.Threading.Thread(() =>
				{
					HolePunchThread_(3000);
				});
				_peer.hpThread = hpThread;
				_peer.hpThread.Start();
			}
		}

		private void Send_(global::System.Net.IPEndPoint peerEndPoint, byte[] packet)
		{
			if (!_peer.Running)
			{
				return;
			}
			try
			{
				_udp.SendTo(packet, peerEndPoint);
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
			}
		}

		private byte[] CreatePacket_(byte[] header, byte[] fromAddress, byte[] toAddress, byte[] mode, byte[] msg)
		{
			byte[] packet;
			byte[] buf;
			if (_secure)
			{
				packet = global::Diarkis.Lib.Encryption.EncryptAndSign(payload: global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(fromAddress, toAddress), mode), msg), key: _key, iv: _iv, macKey: _mk);
				buf = header;
			}
			else
			{
				buf = global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(header, fromAddress), toAddress), mode);
				packet = msg;
			}
			return global::Diarkis.Lib.Packet.Combine(buf, packet);
		}

		private void HolePunchThread_(int timeoutInMilliseconds)
		{
			global::System.DateTime utcNow = global::System.DateTime.UtcNow;
			global::System.DateTime dateTime = default;
			double totalMilliseconds = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds;
			global::Diarkis.Logger.Info("[P2P] Start hole punching with {0}", _peer.Ip);
			if (!_peer.Ready)
			{
				int num = 0;
				int num2 = 0;
				uint num3 = (uint)((int)(((long)((ulong)(timeoutInMilliseconds * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(timeoutInMilliseconds * 1717986919L) >> 63));
				while (true)
				{
					global::System.Collections.Generic.List<global::System.Net.IPEndPoint> endpointCandidateList = _peer.EndpointCandidateList;
					int count = endpointCandidateList.Count;
					int count2 = _peer.OwnAddressDataList.Count;
					global::System.Net.IPEndPoint peerEndPoint = endpointCandidateList[(((num >= count) ? (num2 + 1) : num2) < count2 && num < count) ? num : 0];
					string text = _peer.PeerAddressCandidateList[(((num >= count) ? (num2 + 1) : num2) < count2 && num < count) ? num : 0];
					byte[] toAddress = _peer.PeerAddressDataList[(((num >= count) ? (num2 + 1) : num2) < count2 && num < count) ? num : 0];
					byte[] fromAddress = _peer.OwnAddressDataList[(((num >= count) ? (num2 + 1) : num2) < count2) ? ((num >= count) ? (num2 + 1) : num2) : 0];
					global::Diarkis.Logger.Info("[P2P] Try Hole punching connect to {0} peerIdx {1} localIdx {2}", text, (((num >= count) ? (num2 + 1) : num2) < count2 && num < count) ? num : 0, (((num >= count) ? (num2 + 1) : num2) < count2) ? ((num >= count) ? (num2 + 1) : num2) : 0);
					HolePunchSend_(fromAddress, toAddress, peerEndPoint);
					if (num3 == 1)
					{
						break;
					}
					global::System.Threading.Thread.Sleep(10);
					if (!_peer.Ready)
					{
						int num4 = ((((num >= count) ? (num2 + 1) : num2) < count2 && num < count) ? num : 0) + 1;
						int num5 = ((((num >= count) ? (num2 + 1) : num2) < count2) ? ((num >= count) ? (num2 + 1) : num2) : 0);
						num3 += uint.MaxValue;
						num2 = num5;
						num = num4;
						continue;
					}
					global::Diarkis.Logger.Info("[P2P] Hole punch successful");
					CompleteHolePunch_(totalMilliseconds);
					return;
				}
				global::Diarkis.Logger.Info("[P2P] Hole punching timeout");
				global::Diarkis.Lib.EventManager em = _em;
				if (em != null && this.OnFail != null)
				{
					em.Add(() =>
					{
						this.OnFail?.Invoke(_peer.Addr, _peer.Port);
					});
				}
			}
			else
			{
				global::Diarkis.Logger.Info("[P2P] Hole punch successful");
				CompleteHolePunch_(totalMilliseconds);
			}
		}

		private void CompleteHolePunch_(double startTime)
		{
			_peer.Locked = true;
			global::Diarkis.Logger.Info("[P2P] Hole punching successful => {0}:{1} [self:{2}] [local:{3}]", _peer.Addr, _peer.Port, _selfAddress, _isLocalMode);
			_em?.Add(() =>
			{
				Clean_();
			});
			_udp.RSend(1u, 301u, new byte[0]);
			global::Diarkis.Lib.EventManager em = _em;
			if (em == null || this.OnReady == null)
			{
				return;
			}
			em.Add(() =>
			{
				if (this.OnReady != null)
				{
					global::System.DateTime utcNow = global::System.DateTime.UtcNow;
					global::System.DateTime dateTime = default;
					double totalMilliseconds = utcNow.Subtract(new global::System.DateTime(1970, 1, 1)).TotalMilliseconds;
					P2P p2P = this;
					ReadyHandler readyHandler = p2P.OnReady;
					double num = startTime;
					readyHandler(p2P._peer.Addr, p2P._peer.Port, totalMilliseconds - num);
				}
			});
		}

		private void Clean_()
		{
			global::System.Threading.Thread hpThread = _peer.hpThread;
			if (hpThread != null)
			{
				hpThread.Join();
				_peer.hpThread = null;
			}
		}

		private void HandleRcv_(byte[] packet, string senderAddress)
		{
			if (!HandleMessage_(packet))
			{
				HandleHolePunch_(packet, senderAddress);
			}
		}

		private bool HandleMessage_(byte[] packet)
		{
			if (_peer.Ready)
			{
				byte[] header = _header;
				if (packet.Length < header.Length)
				{
					return false;
				}
				if (!global::Diarkis.Lib.Packet.Equal(packet, 0, 3, header, 0, 3))
				{
					return false;
				}
				byte[] array = SliceBytes_(packet, 4, packet.Length + -4);
				if (_secure)
				{
					array = global::Diarkis.Lib.Encryption.AuthAndDecrypt(_key, _iv, _mk, array);
				}
				byte[] array2 = SliceBytes_(array, 0, 2);
				global::System.Array.Reverse(array2);
				short num = global::System.BitConverter.ToInt16(array2, 0);
				int offset = num + 4;
				string text = global::System.Text.Encoding.UTF8.GetString(SliceBytes_(array, 2, num));
				byte[] array3 = SliceBytes_(array, num + 2, 2);
				global::System.Array.Reverse(array3);
				short num2 = global::System.BitConverter.ToInt16(array3, 0);
				string text2 = global::System.Text.Encoding.UTF8.GetString(SliceBytes_(array, offset, num2));
				global::Diarkis.Logger.Info("[P2P] HandleMessage Recive Packet from:{0} to :{1} self peer:{2} own:{3}", text, text2, _peer.Address, _selfAddress);
				if (text != _peer.Address)
				{
					object[] array4 = new object[2] { text, null };
					string address = _peer.Address;
					if (address != null)
					{
						array4[1] = address;
						global::Diarkis.Logger.Info("[P2P] HandleMessage_() IsValidPeer_ from:{0} _peer.Address:{1}", array4);
					}
					else
					{
						array4[1] = address;
						global::Diarkis.Logger.Info("[P2P] HandleMessage_() IsValidPeer_ from:{0} _peer.Address:{1}", array4);
					}
					return true;
				}
				int num3 = num + 4 + num2;
				if (HandleRUDP_(num3, array))
				{
					return true;
				}
				num3++;
				byte[] msg = SliceBytes_(array, num3, array.Length - num3);
				if (msg.Length == 0)
				{
					return true;
				}
				global::Diarkis.Lib.EventManager em = _em;
				if (em == null)
				{
					return true;
				}
				if (this.OnMessage == null)
				{
					return true;
				}
				em.Add(() =>
				{
					if (this.OnMessage != null)
					{
						object[] array5 = new object[2];
						string addr = _peer.Addr;
						if (addr != null && !(addr is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array5[0] = addr;
						object obj = _peer.Port;
						if (obj != null && !(obj is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array5[1] = obj;
						global::Diarkis.Logger.Info("[P2P] HandleMessage_() Call OnMessage {0} {1}", array5);
						P2P p2P = this;
						p2P.OnMessage(p2P._peer.Addr, p2P._peer.Port, msg);
					}
				});
				return true;
			}
			return false;
		}

		private void HandleHolePunch_(byte[] packet, string senderAddress)
		{
			byte[] holePunchHeader = _holePunchHeader;
			if (packet.Length < holePunchHeader.Length || !global::Diarkis.Lib.Packet.Equal(packet, 0, 3, holePunchHeader, 0, 3))
			{
				return;
			}
			int num = _holePunchHeader.Length;
			byte[] array = SliceBytes_(packet, num, packet.Length - num);
			if (_secure)
			{
				array = global::Diarkis.Lib.Encryption.AuthAndDecrypt(_key, _iv, _mk, array);
			}
			byte[] array2 = SliceBytes_(array, 0, 2);
			global::System.Array.Reverse(array2);
			short num2 = global::System.BitConverter.ToInt16(array2, 0);
			string text = global::System.Text.Encoding.UTF8.GetString(SliceBytes_(array, 2, num2));
			byte[] array3 = SliceBytes_(array, num2 + 2, 2);
			global::System.Array.Reverse(array3);
			short num3 = global::System.BitConverter.ToInt16(array3, 0);
			string text2 = global::System.Text.Encoding.UTF8.GetString(SliceBytes_(array, num2 + 4, num3));
			byte[] holePunchResponse = _holePunchResponse;
			int num4 = holePunchResponse.Length;
			int num5 = array.Length;
			bool flag;
			bool flag2;
			if (num2 + 4 + (int)(num3 & 0xFFFFFFFFL) + num4 == num5)
			{
				if ((uint)(num2 + 4 + (int)(num3 & 0xFFFFFFFFL)) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (num4 == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array[num2 + 4 + (int)(num3 & 0xFFFFFFFFL)] != holePunchResponse[0])
				{
					flag = false;
					flag2 = false;
				}
				else
				{
					if ((uint)(num2 + 4 + (int)(num3 & 0xFFFFFFFFL) + 1) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (1u >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b = array[(nint)((long)num2 + (long)num3 + 5L)];
					byte b2 = holePunchResponse[1];
					bool flag3 = b == b2;
					flag2 = b == b2;
					flag = flag3;
				}
			}
			else
			{
				flag = false;
				flag2 = false;
			}
			object[] array4 = new object[4] { text, text2, flag, null };
			string address = _peer.Address;
			global::System.Collections.Generic.List<string> peerAddressCandidateList;
			int num6;
			bool flag4;
			if (address != null)
			{
				array4[3] = address;
				global::Diarkis.Logger.Info("[P2P] Hole punch message received from {0} to {1} response:{2} => hole punching against {3}", array4);
				peerAddressCandidateList = _peer.PeerAddressCandidateList;
				num6 = 0;
				flag4 = false;
			}
			else
			{
				array4[3] = address;
				global::Diarkis.Logger.Info("[P2P] Hole punch message received from {0} to {1} response:{2} => hole punching against {3}", array4);
				peerAddressCandidateList = _peer.PeerAddressCandidateList;
				num6 = 0;
				flag4 = false;
			}
			while (num6 < peerAddressCandidateList.Count)
			{
				if (text == peerAddressCandidateList[num6])
				{
					bool flag5 = UpdatePeerAddress_(text2, text);
					flag4 = true;
				}
				peerAddressCandidateList = _peer.PeerAddressCandidateList;
				num6++;
			}
			if (flag4)
			{
				_peer.Ready = true;
				if (!flag2)
				{
					_em?.Add(() =>
					{
						HolePunchSend_(_peer.OwnAddressBytes, _peer.PeerAddressBytes, _peer.Ip, _holePunchResponse);
					});
				}
			}
			else
			{
				global::Diarkis.Logger.Info("[P2P] Skip the call because the address is different.");
			}
		}

		private void HandleDisconnect_(byte[] packet)
		{
			byte[] disconnectHeader = _disconnectHeader;
			if (packet.Length >= disconnectHeader.Length && global::Diarkis.Lib.Packet.Equal(packet, 0, 3, disconnectHeader, 0, 3))
			{
				_em.Add(() =>
				{
					this.OnDisconnect?.Invoke(_peer.Addr, _peer.Port);
				});
				Disconnect_();
			}
		}

		private bool HandleRUDP_(int offset, byte[] payload)
		{
			if (global::Diarkis.Lib.Packet.Equal(payload, offset, 1, _plain, 0, 1))
			{
				return false;
			}
			if (global::Diarkis.Lib.Packet.Equal(payload, offset, 1, _rudp, 0, 1))
			{
				byte[] array = global::Diarkis.Lib.Packet.Slice(payload, offset + 1, 2);
				global::System.Array.Reverse(array);
				short num = global::System.BitConverter.ToInt16(array, 0);
				global::System.Collections.Generic.Dictionary<ushort, byte[]> rcvQueue = _rcvQueue;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(rcvQueue, ref lockTaken);
					global::Diarkis.Logger.Verbose("RSend receive queue => seq {0}", (ushort)num);
					int num2 = payload.Length;
					_rcvQueue[(ushort)num] = global::Diarkis.Lib.Packet.Slice(payload, offset + 3, num2 - (offset + 3));
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(rcvQueue);
					}
				}
				global::System.Array.Reverse(array);
				byte[] packet = CreatePacket_(_header, _peer.OwnAddressBytes, _peer.PeerAddressBytes, _ack, array);
				global::Diarkis.Logger.Verbose("RSend ACK => seq {0}", (ushort)num);
				Send_(_peer.Ip, packet);
				return true;
			}
			if (!global::Diarkis.Lib.Packet.Equal(payload, offset, 1, _ack, 0, 1))
			{
				return false;
			}
			byte[] array2 = global::Diarkis.Lib.Packet.Slice(payload, offset + 1, 2);
			global::System.Array.Reverse(array2);
			short num3 = global::System.BitConverter.ToInt16(array2, 0);
			global::System.Collections.Generic.Dictionary<ushort, global::Diarkis.Modules.P2P.RUDPMessage> sendQueue = _sendQueue;
			bool lockTaken2 = default;
			global::System.Exception ex2;
			try
			{
				lockTaken2 = false;
				global::System.Threading.Monitor.Enter(sendQueue, ref lockTaken2);
				if (_sendQueue.ContainsKey((ushort)num3))
				{
					global::Diarkis.Logger.Verbose("RSend ACK revceived => seq {0}", (ushort)num3);
					bool flag = _sendQueue.Remove((ushort)num3);
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_04aa;
			}
			ex2 = null;
			IL_04aa:
			if (lockTaken2)
			{
				global::System.Threading.Monitor.Exit(sendQueue);
			}
			if (ex2 == null)
			{
				return true;
			}
			throw ex2;
		}

		private void OnFail_(string ip, int port)
		{
			Disconnect();
			Clean_();
		}

		private byte[] SliceBytes_(byte[] bytes, int offset, int size)
		{
			byte[] array = new byte[size];
			global::System.Buffer.BlockCopy(bytes, offset, array, 0, size);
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
					P2P p2P = this;
					global::System.Net.Sockets.SocketException ex = socketException;
					p2P.OnException(ex.ErrorCode, errMsg);
				};
			}
			em.Add(action);
		}
	}
}
