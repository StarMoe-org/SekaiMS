using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Diarkis.Modules
{
	public class WsDirectMessage : DirectMessage
	{
		private global::Diarkis.Ws _ws;

		public override event MessageHandler OnMessage;

		public override event MessageHandler OnDisconnect;

		public override event MessageHandler OnConnect;

		public bool Setup(global::Diarkis.Ws ws)
		{
			global::Diarkis.Ws ws2 = _ws;
			if (ws2 == null)
			{
				_ws = ws;
				_ws.OnMessage += OnMessage_;
			}
			return ws2 == null;
		}

		public override void Send(string uid, byte[] message)
		{
			string data = string.Format("{0}{1}{2}", "{", $"\"uid\":\"{uid}\",\"message\":\"{(global::System.Convert.ToBase64String(message))}\"", "}");
			_ws?.Send(1u, 701u, data);
		}

		public override void Disconnect(string uid, byte[] message)
		{
			string data = string.Format("{0}{1}{2}", "{", $"\"uid\":\"{uid}\",\"message\":\"{(global::System.Convert.ToBase64String(message))}\"", "}");
			_ws?.Send(1u, 700u, data);
		}

		private void OnMessage_(uint ver, uint cmd, string data)
		{
			if (ver == 1)
			{
				byte[] bytesFromEncodedString = _ws.GetBytesFromEncodedString(data);
				MessageHandler callback;
				switch (cmd)
				{
				default:
					return;
				case 701u:
					callback = OnMessage;
					break;
				case 702u:
					callback = OnConnect;
					break;
				case 700u:
					callback = OnDisconnect;
					break;
				}
				DispatchEvent_(bytesFromEncodedString, callback);
			}
		}
	}
}
