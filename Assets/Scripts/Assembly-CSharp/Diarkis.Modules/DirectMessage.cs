using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Diarkis.Lib;

namespace Diarkis.Modules
{
	public class DirectMessage
	{
		public delegate void MessageHandler(string senderUID, byte[] message);

		public delegate void ResponseHandler(bool success, byte[] message);

		protected const uint STATUS_OK = 1u;

		protected const uint VER = 1u;

		protected const uint DISCONN_CMD = 700u;

		protected const uint SEND_CMD = 701u;

		protected const uint CONN_CMD = 702u;

		private global::Diarkis.Udp _udp;

		private global::Diarkis.Tcp _tcp;

		public virtual event MessageHandler OnMessage;

		public virtual event MessageHandler OnDisconnect;

		public virtual event MessageHandler OnConnect;

		public virtual event ResponseHandler OnMessageResponse;

		public virtual event ResponseHandler OnDisconnectResponse;

		public bool SetupAsUdp(global::Diarkis.Udp udp)
		{
			if (_udp == null)
			{
				if (_tcp != null)
				{
					return false;
				}
				_udp = udp;
				_udp.OnPush += OnPush_;
				_udp.OnResponse += OnResponse_;
				return true;
			}
			return false;
		}

		public bool SetupAsTcp(global::Diarkis.Tcp tcp)
		{
			if (_udp == null)
			{
				if (_tcp != null)
				{
					return false;
				}
				_tcp = tcp;
				_tcp.OnPush += OnPush_;
				return true;
			}
			return false;
		}

		public virtual void Send(string uid, byte[] message)
		{
			byte[] payload = global::Diarkis.Lib.Packet.Combine(new byte[1] { 0 }, CreateSendPayload_(uid, message));
			global::Diarkis.Udp udp = _udp;
			if (udp != null)
			{
				udp.Send(1u, 701u, payload);
			}
			else
			{
				_tcp?.Send(1u, 701u, payload);
			}
		}

		public virtual void RSend(string uid, byte[] message)
		{
			byte[] payload = global::Diarkis.Lib.Packet.Combine(new byte[1] { 1 }, CreateSendPayload_(uid, message));
			global::Diarkis.Udp udp = _udp;
			if (udp != null)
			{
				udp.RSend(1u, 701u, payload);
			}
			else
			{
				_tcp?.Send(1u, 701u, payload);
			}
		}

		public virtual void Disconnect(string uid, byte[] message)
		{
			byte[] payload = CreateSendPayload_(uid, message);
			global::Diarkis.Udp udp = _udp;
			if (udp != null)
			{
				udp.RSend(1u, 700u, payload);
			}
			else
			{
				_tcp?.Send(1u, 700u, payload);
			}
		}

		private byte[] CreateSendPayload_(string uid, byte[] message)
		{
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(uid);
			global::System.Collections.Generic.List<byte[]> list = new global::System.Collections.Generic.List<byte[]>();
			list.Add(bytes);
			list.Add(message);
			return global::Diarkis.Lib.Packet.BytesListToBytes(list);
		}

		private void OnPush_(uint ver, uint cmd, byte[] payload, bool reliable)
		{
			if (ver == 1)
			{
				MessageHandler callback;
				switch (cmd)
				{
				default:
					return;
				case 701u:
					callback = this.OnMessage;
					break;
				case 702u:
					callback = this.OnConnect;
					break;
				case 700u:
					callback = this.OnDisconnect;
					break;
				}
				DispatchEvent_(payload, callback);
			}
		}

		private void OnResponse_(uint ver, uint cmd, uint status, byte[] payload, bool reliable = true)
		{
			if (ver != 1)
			{
				return;
			}
			ResponseHandler responseHandler;
			switch (cmd)
			{
			default:
				return;
			case 701u:
				responseHandler = this.OnMessageResponse;
				if (responseHandler == null)
				{
					return;
				}
				break;
			case 700u:
				responseHandler = this.OnDisconnectResponse;
				if (responseHandler != null)
				{
					break;
				}
				return;
			}
			responseHandler(status == 1, payload);
		}

		protected void DispatchEvent_(byte[] payload, MessageHandler callback)
		{
			if (callback != null)
			{
				global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.Packet.ToBytesList(payload);
				callback(global::System.Text.Encoding.UTF8.GetString(list[0]), list[1]);
			}
		}
	}
}
