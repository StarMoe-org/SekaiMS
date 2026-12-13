using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace Diarkis.Modules
{
	public class WsField : Field
	{
		private global::Diarkis.Ws _ws;

		public override event ResponseHandler OnResponseSyncInit;

		public override event SyncHandler OnSync;

		public override event DisappearHandler OnDisappear;

		public override event ReconnectHandler OnReconnect;

		public override event ServerSyncHandler OnServerSync;

		public bool Setup(global::Diarkis.Ws ws)
		{
			global::Diarkis.Ws ws2 = _ws;
			if (ws2 == null)
			{
				_ws = ws;
				SetupListeners_();
			}
			return ws2 == null;
		}

		public override void Disappear()
		{
			_ws?.Send(1u, 123u, "{}");
		}

		public override void SyncInit(long x, long y, long z, uint syncLimit, uint customFilterID, byte[] msg)
		{
			Sync_(120u, x, y, z, syncLimit, customFilterID, msg);
		}

		public override void Sync(long x, long y, long z, uint syncLimit, uint customFilterID, byte[] msg, bool notUsed = true)
		{
			Sync_(121u, x, y, z, syncLimit, customFilterID, msg);
		}

		private void Sync_(uint cmd, long x, long y, long z, uint syncLimit, uint customFilterID, byte[] msg)
		{
			if (_ws != null)
			{
				string data = string.Format("{0}{1}{2}", "{", $"\"x\":{x},\"y\":{y},\"z\":{z},\"syncLimit\":{syncLimit},\"customFilterID\":{customFilterID},\"msg\":\"{(global::System.Convert.ToBase64String(msg))}\"", "}");
				_ws?.Send(1u, cmd, data);
			}
		}

		private void Send_(uint ver, uint cmd, string payload)
		{
			_ws?.Send(ver, cmd, payload);
		}

		private void OnConnect_(bool success, bool reconnected)
		{
			if (reconnected)
			{
				OnReconnect?.Invoke(success);
			}
		}

		private void OnReset_()
		{
			OnReconnect = null;
			OnSync = null;
			OnDisappear = null;
		}

		private void OnMessage_(uint ver, uint cmd, string data)
		{
			if (ver != 1)
			{
				return;
			}
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (dataFromJSON == "")
			{
				return;
			}
			switch (cmd)
			{
			case 120u:
			{
				if (OnResponseSyncInit == null)
				{
					break;
				}
				string text = FromBase64ToJSON_(dataFromJSON);
				if (text.IndexOf("[") + 1 == text.IndexOf("]"))
				{
					OnResponseSyncInit(new global::System.Collections.Generic.List<byte[]>());
					break;
				}
				int num = text.IndexOf("[");
				string[] array = text.Substring(num + 1, text.IndexOf("]") - (num + 1)).Split(',');
				global::System.Collections.Generic.List<byte[]> list = new global::System.Collections.Generic.List<byte[]>();
				if (array.Length >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						string text2 = array[(nint)num2];
						string encoded = text2.Substring(1, text2.Length + -2);
						list.Add(_ws.GetBytesFromEncodedString(encoded));
						if (num3 + 1 >= array.Length)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
					OnResponseSyncInit(list);
				}
				else
				{
					OnResponseSyncInit(list);
				}
				break;
			}
			case 121u:
				if (OnSync != null)
				{
					string json2 = FromBase64ToJSON_(dataFromJSON);
					string encoded2 = _ws.FindStringValueByKeyFromJSON(json2, "message");
					byte[] bytesFromEncodedString = _ws.GetBytesFromEncodedString(encoded2);
					OnSync(bytesFromEncodedString);
				}
				break;
			case 123u:
				if (OnDisappear != null)
				{
					string json = global::System.Text.Encoding.UTF8.GetString(_ws.GetBytesFromEncodedString(dataFromJSON));
					string uid = _ws.FindStringValueByKeyFromJSON(json, "userID");
					OnDisappear(uid);
				}
				break;
			}
		}

		private string FromBase64ToJSON_(string b64)
		{
			try
			{
				byte[] bytes = global::System.Convert.FromBase64String(b64);
				return global::System.Text.Encoding.UTF8.GetString(bytes);
			}
			catch (global::System.Exception ex)
			{
				if (ex is object)
				{
					return b64;
				}
				throw ex;
			}
		}

		private void SetupListeners_()
		{
			global::Diarkis.Ws ws = _ws;
			if (ws != null)
			{
				ws.OnConnect += OnConnect_;
				_ws.OnMessage += OnMessage_;
			}
		}
	}
}
