using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Diarkis.Lib;

namespace Diarkis.Modules
{
	public class Field
	{
		public delegate void ResponseHandler(global::System.Collections.Generic.List<byte[]> remoteMsgList);

		public delegate void SyncHandler(byte[] payload);

		public delegate void DisappearHandler(string uid);

		public delegate void ReconnectHandler(bool success);

		public delegate void ServerSyncHandler(bool inSight, byte[] payload);

		private delegate void _onCustomMessagePushHandler(uint ver, uint cmd, byte[] payload);

		public const uint STATUS_OK = 1u;

		public const uint BUILTIN_CMD_VER = 1u;

		public const uint SYNC_INIT_CMD = 120u;

		public const uint SYNC_CMD = 121u;

		public const uint DISAPPEAR_CMD = 123u;

		public const uint SERVER_SYNC_CMD = 124u;

		private global::Diarkis.Tcp _tcp;

		private global::Diarkis.Udp _udp;

		private byte[] _trueByte = new byte[1] { 1 };

		private byte[] _falseByte = new byte[1];

		private global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>> _customMessagePushCallbacks;

		public virtual event ResponseHandler OnResponseSyncInit;

		public virtual event SyncHandler OnSync;

		public virtual event DisappearHandler OnDisappear;

		public virtual event ReconnectHandler OnReconnect;

		public virtual event ServerSyncHandler OnServerSync;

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
				SetupListeners_();
				return true;
			}
			return false;
		}

		public virtual void Disappear()
		{
			Send_(1u, 123u, new byte[0], reliable: true);
		}

		public virtual void SyncInit(long x, long y, long z, uint syncLimit, uint customFilterID, byte[] msg)
		{
			Sync_(120u, x, y, z, syncLimit, customFilterID, msg);
		}

		public virtual void Sync(long x, long y, long z, uint syncLimit, uint customFilterID, byte[] msg, bool reliable = true)
		{
			Sync_(121u, x, y, z, syncLimit, customFilterID, msg, reliable);
		}

		public void OnCustomBroadcast(uint ver, uint cmd, global::System.Action<byte[]> callback)
		{
			if (this._onCustomMessagePush == null)
			{
				_onCustomMessagePush += OnCustomBroadcastCallback_;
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

		private void OnCustomBroadcastCallback_(uint ver, uint cmd, byte[] payload)
		{
			global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>> customMessagePushCallbacks = _customMessagePushCallbacks;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(customMessagePushCallbacks, ref lockTaken);
				if (_customMessagePushCallbacks.ContainsKey(ver) && _customMessagePushCallbacks[ver].ContainsKey(cmd))
				{
					global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>> customMessagePushCallbacks2 = _customMessagePushCallbacks;
					for (int num = 0; num < customMessagePushCallbacks2[ver][cmd].Count; num++)
					{
						_customMessagePushCallbacks[ver][cmd][num](payload);
						customMessagePushCallbacks2 = _customMessagePushCallbacks;
					}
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

		private void Sync_(uint cmd, long x, long y, long z, uint syncLimit, uint customFilterID, byte[] msg, bool reliable = true)
		{
			byte[] bytes = global::System.BitConverter.GetBytes(x);
			byte[] bytes2 = global::System.BitConverter.GetBytes(y);
			byte[] bytes3 = global::System.BitConverter.GetBytes(z);
			byte[] bytes4 = global::System.BitConverter.GetBytes((short)(ushort)(syncLimit & 0xFFFF));
			byte[] packet = new byte[1] { (byte)(customFilterID & 0xFF) };
			global::System.Array.Reverse(bytes);
			global::System.Array.Reverse(bytes2);
			global::System.Array.Reverse(bytes3);
			global::System.Array.Reverse(bytes4);
			Send_(1u, cmd, global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(bytes, bytes2), bytes3), bytes4), packet), (!reliable) ? _falseByte : _trueByte), msg), reliable);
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
			if (cmd == 120 && ver == 1 && status == 1 && this.OnResponseSyncInit != null && !global::Diarkis.Lib.Packet.IsReconnectPayload(payload))
			{
				global::System.Collections.Generic.List<byte[]> remoteMsgList = global::Diarkis.Lib.Packet.ToBytesList(payload);
				this.OnResponseSyncInit(remoteMsgList);
			}
		}

		private void OnPush_(uint ver, uint cmd, byte[] payload, bool reliable = true)
		{
			if (ver != 1)
			{
				return;
			}
			switch (cmd)
			{
			case 121u:
				this.OnSync?.Invoke(payload);
				break;
			case 123u:
				this.OnDisappear?.Invoke(global::System.Text.Encoding.UTF8.GetString(payload));
				break;
			case 124u:
			{
				ServerSyncHandler serverSyncHandler = this.OnServerSync;
				if (serverSyncHandler != null)
				{
					serverSyncHandler(payload: global::Diarkis.Lib.Packet.Slice(payload, 1, payload.Length + -1), inSight: payload[0] != 0);
				}
				break;
			}
			}
		}

		private void OnConnect_(int status, bool reconnected)
		{
			if (reconnected)
			{
				this.OnReconnect?.Invoke(status == 0);
			}
		}

		private void OnReset_()
		{
			this.OnReconnect = null;
			this.OnSync = null;
			this.OnDisappear = null;
		}

		private void SetupListeners_()
		{
			global::Diarkis.Tcp tcp = _tcp;
			if (tcp != null)
			{
				tcp.OnConnect += OnConnect_;
				_tcp.OnResponse += OnResponse_;
				_tcp.OnPush += OnPush_;
				_tcp.OnReset += OnReset_;
			}
			global::Diarkis.Udp udp = _udp;
			if (udp != null)
			{
				udp.OnConnect += OnConnect_;
				_udp.OnResponse += OnResponse_;
				_udp.OnPush += OnPush_;
				_udp.OnReset += OnReset_;
			}
			_customMessagePushCallbacks = new global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::System.Action<byte[]>>>>();
		}
	}
}
