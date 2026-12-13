using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Diarkis.Lib;

namespace Diarkis.Modules
{
	public class Group
	{
		public delegate void CreateHandler(bool success, string groupID, byte[] payload);

		public delegate void ResponseHandler(bool success, string groupID, byte[] payload);

		public delegate void MessageHandler(byte[] message);

		protected const uint BUILTIN_CMD_VER = 1u;

		protected const uint CREATE_CMD = 110u;

		protected const uint JOIN_CMD = 111u;

		protected const uint LEAVE_CMD = 112u;

		protected const uint BROADCAST_CMD = 113u;

		protected const uint STATUS_OK = 1u;

		protected const uint RAND_JOIN_CMD = 114u;

		protected global::System.Collections.Generic.List<string> _groupIDs;

		protected string _lastErrMessage = "";

		private global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>> _customBroadcastCallbacks;

		private global::Diarkis.Tcp _tcp;

		private global::Diarkis.Udp _udp;

		private byte[] _trueByte;

		private byte[] _falseByte;

		private byte[] _lastErrBytes = new byte[0];

		public virtual event CreateHandler OnCreate;

		public virtual event ResponseHandler OnJoin;

		public virtual event ResponseHandler OnLeave;

		public virtual event MessageHandler OnMemberJoin;

		public virtual event MessageHandler OnMemberLeave;

		public virtual event MessageHandler OnMemberBroadcast;

		public bool SetupAsTcp(global::Diarkis.Tcp tcp)
		{
			if (_tcp == null)
			{
				if (_udp != null)
				{
					return false;
				}
				_tcp = tcp;
				_trueByte = new byte[1] { 1 };
				_falseByte = new byte[1];
				SetupListeners_();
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
				_trueByte = new byte[1] { 1 };
				_falseByte = new byte[1];
				SetupListeners_();
				return true;
			}
			return false;
		}

		public bool SetUdp(global::Diarkis.Tcp tcp)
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
			this.OnCreate = null;
			this.OnJoin = null;
			this.OnLeave = null;
			this.OnMemberJoin = null;
			this.OnMemberLeave = null;
			this.OnMemberBroadcast = null;
			_customBroadcastCallbacks = null;
			_groupIDs = null;
		}

		public string GetLastErrorMessage()
		{
			return _lastErrMessage;
		}

		public byte[] GetLastErrorBytes()
		{
			return _lastErrBytes;
		}

		public global::System.Collections.Generic.List<string> GetGroupIDs()
		{
			return _groupIDs;
		}

		public virtual void Create(bool allowEmpty, bool join, ushort ttl)
		{
			byte[] array = new byte[5];
			int num = array.Length;
			array[0] = (allowEmpty ? ((byte)1) : ((byte)0));
			array[1] = (join ? ((byte)1) : ((byte)0));
			byte[] bytes = global::System.BitConverter.GetBytes(ttl);
			global::System.Array.Reverse(bytes);
			global::System.Buffer.BlockCopy(bytes, 0, array, 2, bytes.Length);
			Send_(1u, 110u, array, reliable: true);
		}

		public virtual void Join(string groupID, byte[] message)
		{
			Send_(1u, 111u, global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(groupID), message), reliable: true);
		}

		public virtual void JoinRandom(ushort ttl, byte[] message, bool allowEmpty = false, uint interval = 200u)
		{
			byte[] array = new byte[10];
			int num = array.Length;
			array[0] = (allowEmpty ? ((byte)1) : ((byte)0));
			array[1] = 1;
			byte[] bytes = global::System.BitConverter.GetBytes(ttl);
			global::System.Array.Reverse(bytes);
			global::System.Buffer.BlockCopy(bytes, 0, array, 2, bytes.Length);
			byte[] bytes2 = global::System.BitConverter.GetBytes(interval);
			global::System.Array.Reverse(bytes2);
			global::System.Buffer.BlockCopy(bytes2, 0, array, 6, bytes2.Length);
			Send_(1u, 114u, global::Diarkis.Lib.Packet.Combine(array, message), reliable: true);
		}

		public virtual void Leave(string groupID, byte[] message)
		{
			Send_(1u, 112u, global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(groupID), message), reliable: true);
		}

		public virtual void BroadcastTo(string groupID, byte[] message, bool reliable = true)
		{
			Send_(1u, 113u, global::Diarkis.Lib.Packet.Combine(packet: global::Diarkis.Lib.Packet.Combine(global::System.Text.Encoding.UTF8.GetBytes(groupID), message), buf: (!reliable) ? _falseByte : _trueByte), reliable);
		}

		public void OnCustomBroadcast(uint ver, uint cmd, global::System.Action<byte[]> callback)
		{
			if (!_customBroadcastCallbacks.ContainsKey(ver))
			{
				_customBroadcastCallbacks[ver] = new global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>();
			}
			if (!_customBroadcastCallbacks[cmd].ContainsKey(cmd))
			{
				_customBroadcastCallbacks[ver][cmd] = new global::System.Collections.Generic.List<global::System.Action<byte[]>>();
			}
			_customBroadcastCallbacks[ver][cmd].Add(callback);
		}

		private void Send_(uint ver, uint cmd, byte[] payload, bool reliable)
		{
			global::Diarkis.Tcp tcp = _tcp;
			if (tcp != null)
			{
				tcp.Send(ver, cmd, payload);
				return;
			}
			global::Diarkis.Udp udp = _udp;
			if (udp != null)
			{
				if (reliable)
				{
					udp.RSend(ver, cmd, payload);
				}
				else
				{
					udp.Send(ver, cmd, payload);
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
			if ((uint)((int)cmd + -110) > 4u)
			{
				return;
			}
			switch ((int)cmd + -110)
			{
			case 3:
				return;
			case 4:
			{
				byte[] array = global::Diarkis.Lib.Packet.Slice(payload, 0, 1);
				string text;
				if (status != 1)
				{
					text = "";
				}
				else
				{
					text = global::System.Text.Encoding.UTF8.GetString(global::Diarkis.Lib.Packet.Slice(payload, 1, payload.Length + -1));
					global::System.Collections.Generic.List<string> groupIDs = _groupIDs;
					bool lockTaken = default;
					try
					{
						lockTaken = false;
						global::System.Threading.Monitor.Enter(groupIDs, ref lockTaken);
						_groupIDs.Add(text);
					}
					finally
					{
						if (lockTaken)
						{
							global::System.Threading.Monitor.Exit(groupIDs);
						}
					}
				}
				if (array[0] != 0)
				{
					this.OnJoin?.Invoke(status == 1, text, payload);
				}
				else
				{
					this.OnCreate?.Invoke(status == 1, text, payload);
				}
				return;
			}
			case 2:
			{
				ResponseHandler responseHandler2 = this.OnLeave;
				if (responseHandler2 == null)
				{
					return;
				}
				if (status == 1)
				{
					string text3 = global::System.Text.Encoding.UTF8.GetString(payload);
					global::System.Collections.Generic.List<string> groupIDs3 = _groupIDs;
					bool lockTaken3 = default;
					try
					{
						lockTaken3 = false;
						global::System.Threading.Monitor.Enter(groupIDs3, ref lockTaken3);
						bool flag = _groupIDs.Remove(text3);
					}
					finally
					{
						if (lockTaken3)
						{
							global::System.Threading.Monitor.Exit(groupIDs3);
						}
					}
					this.OnLeave(success: true, text3, payload);
				}
				else
				{
					responseHandler2(success: false, "", payload);
				}
				return;
			}
			case 1:
			{
				ResponseHandler responseHandler = this.OnJoin;
				if (responseHandler == null)
				{
					return;
				}
				if (status == 1)
				{
					string text2 = global::System.Text.Encoding.UTF8.GetString(payload);
					global::System.Collections.Generic.List<string> groupIDs2 = _groupIDs;
					bool lockTaken2 = default;
					try
					{
						lockTaken2 = false;
						global::System.Threading.Monitor.Enter(groupIDs2, ref lockTaken2);
						_groupIDs.Add(text2);
					}
					finally
					{
						if (lockTaken2)
						{
							global::System.Threading.Monitor.Exit(groupIDs2);
						}
					}
					this.OnJoin(success: true, text2, payload);
				}
				else
				{
					responseHandler(success: false, "", payload);
				}
				return;
			}
			}
			CreateHandler createHandler = this.OnCreate;
			if (createHandler == null)
			{
				return;
			}
			if (status == 1)
			{
				string text4 = global::System.Text.Encoding.UTF8.GetString(payload);
				global::System.Collections.Generic.List<string> groupIDs4 = _groupIDs;
				bool lockTaken4 = default;
				try
				{
					lockTaken4 = false;
					global::System.Threading.Monitor.Enter(groupIDs4, ref lockTaken4);
					_groupIDs.Add(text4);
				}
				finally
				{
					if (lockTaken4)
					{
						global::System.Threading.Monitor.Exit(groupIDs4);
					}
				}
				this.OnCreate(success: true, text4, payload);
			}
			else
			{
				createHandler(success: false, "", payload);
			}
		}

		private void OnPush_(uint ver, uint cmd, byte[] payload, bool reliable = true)
		{
			if (ver == 1)
			{
				MessageHandler handler;
				switch (cmd)
				{
				default:
					return;
				case 111u:
					handler = this.OnMemberJoin;
					break;
				case 112u:
					handler = this.OnMemberLeave;
					break;
				case 113u:
					handler = this.OnMemberBroadcast;
					break;
				}
				DispatchMultipleEvents(payload, handler);
			}
		}

		private void DispatchMultipleEvents(byte[] payload, MessageHandler handler)
		{
			if (handler == null)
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
				handler(list[num]);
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
			SetupListeners_();
		}

		private void SetupListeners_()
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
			_customBroadcastCallbacks = new global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>>();
			_groupIDs = new global::System.Collections.Generic.List<string>();
		}
	}
}
