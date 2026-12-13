using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace Diarkis.Modules
{
	public class WsGroup : Group
	{
		private global::Diarkis.Ws _ws;

		public override event CreateHandler OnCreate;

		public override event ResponseHandler OnJoin;

		public override event ResponseHandler OnLeave;

		public override event MessageHandler OnMemberJoin;

		public override event MessageHandler OnMemberLeave;

		public override event MessageHandler OnMemberBroadcast;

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

		public override void Destroy()
		{
			global::Diarkis.Ws ws = _ws;
			if (ws != null)
			{
				ws.OnMessage -= OnMessage_;
			}
			_ws = null;
			OnCreate = null;
			OnJoin = null;
			OnLeave = null;
			OnMemberJoin = null;
			OnMemberLeave = null;
			OnMemberBroadcast = null;
			_groupIDs = null;
		}

		public override void Create(bool allowEmpty, bool join, ushort ttl)
		{
			if (_ws != null)
			{
				if (!allowEmpty && !join)
				{
					OnCreate?.Invoke(success: false, "", new byte[0]);
					return;
				}
				string s = string.Format("{0}{1}{2}", "{", string.Format("\"allowEmpty\":{0},\"join\":{1},\"ttl\":{2}", (!allowEmpty) ? "false" : "true", (!join) ? "false" : "true", ttl), "}");
				Send_(1u, 110u, global::System.Text.Encoding.UTF8.GetBytes(s));
			}
		}

		public override void Join(string groupID, byte[] message)
		{
			if (_ws != null)
			{
				string s = string.Format("{0}{1}{2}", "{", $"\"groupID\":\"{groupID}\",\"message\":\"{(global::System.Convert.ToBase64String(message))}\"", "}");
				Send_(1u, 111u, global::System.Text.Encoding.UTF8.GetBytes(s));
			}
		}

		public override void JoinRandom(ushort ttl, byte[] message, bool allowEmpty = false, uint interval = 200u)
		{
			if (_ws != null)
			{
				string s = string.Format("{0}{1}{2}", "{", string.Format("\"allowEmpty\":{0},\"join\":true,\"ttl\":{1},\"interval\":{1},\"message\":\"{3}\"", allowEmpty, ttl, interval, global::System.Convert.ToBase64String(message)), "}");
				Send_(1u, 114u, global::System.Text.Encoding.UTF8.GetBytes(s));
			}
		}

		public override void Leave(string groupID, byte[] message)
		{
			if (_ws != null)
			{
				string s = string.Format("{0}{1}{2}", "{", $"\"groupID\":\"{groupID}\",\"message\":\"{(global::System.Convert.ToBase64String(message))}\"", "}");
				Send_(1u, 112u, global::System.Text.Encoding.UTF8.GetBytes(s));
			}
		}

		public override void BroadcastTo(string groupID, byte[] message, bool reliable = true)
		{
			if (_ws != null)
			{
				string s = string.Format("{0}{1}{2}", "{", $"\"groupID\":\"{groupID}\",\"message\":\"{(global::System.Convert.ToBase64String(message))}\"", "}");
				Send_(1u, 113u, global::System.Text.Encoding.UTF8.GetBytes(s));
			}
		}

		private void Send_(uint ver, uint cmd, byte[] payload)
		{
			_ws?.Send(ver, cmd, global::System.Text.Encoding.UTF8.GetString(payload));
		}

		private void OnMessage_(uint ver, uint cmd, string data)
		{
			if (ver == 1 && (uint)((int)cmd + -110) <= 4u)
			{
				switch ((int)cmd + -110)
				{
				case 4:
					OnRandomJoinWs_(ver, cmd, data);
					break;
				case 3:
					OnBroadcastWs_(ver, cmd, data);
					break;
				case 2:
					OnLeaveWs_(ver, cmd, data);
					break;
				case 1:
					OnJoinWs_(ver, cmd, data);
					break;
				default:
					OnCreateWs_(ver, cmd, data);
					break;
				}
			}
		}

		private void OnCreateWs_(uint ver, uint cmd, string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			string text = _ws.FindStringValueByKeyFromJSON(data, "error");
			if (text != "")
			{
				_lastErrMessage = text;
				OnCreate?.Invoke(success: false, "", _ws.GetBytesFromEncodedString(text));
				return;
			}
			string text2 = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "groupID");
			global::System.Collections.Generic.List<string> groupIDs = _groupIDs;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(groupIDs, ref lockTaken);
				_groupIDs.Add(text2);
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(groupIDs);
				}
			}
			OnCreate(success: true, text2, new byte[0]);
		}

		private void OnJoinWs_(uint ver, uint cmd, string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			string text = _ws.FindStringValueByKeyFromJSON(data, "error");
			if (text != "")
			{
				_lastErrMessage = text;
				OnJoin?.Invoke(success: false, "", _ws.GetBytesFromEncodedString(text));
				return;
			}
			string text2 = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "groupID");
			if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				global::System.Collections.Generic.List<string> groupIDs = _groupIDs;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(groupIDs, ref lockTaken);
					_groupIDs.Add(text2);
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(groupIDs);
					}
				}
				OnJoin(success: true, text2, new byte[0]);
			}
			else if (OnMemberJoin != null)
			{
				global::Diarkis.Ws ws = _ws;
				byte[] bytesFromEncodedString = ws.GetBytesFromEncodedString(ws.FindStringValueByKeyFromJSON(dataFromJSON, "message"));
				OnMemberJoin(bytesFromEncodedString);
			}
		}

		private void OnLeaveWs_(uint ver, uint cmd, string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			string text = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error");
			if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				if (text != "")
				{
					_lastErrMessage = text;
					OnLeave?.Invoke(success: false, "", _ws.GetBytesFromEncodedString(text));
					return;
				}
				string text2 = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "groupID");
				global::System.Collections.Generic.List<string> groupIDs = _groupIDs;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(groupIDs, ref lockTaken);
					global::System.Collections.Generic.List<string> groupIDs2 = _groupIDs;
					int num = 0;
					while (num < groupIDs2.Count)
					{
						if (!(groupIDs2[num] == text2))
						{
							groupIDs2 = _groupIDs;
							num++;
							continue;
						}
						_groupIDs.RemoveAt(num);
						break;
					}
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(groupIDs);
					}
				}
				OnLeave?.Invoke(success: true, text2, new byte[0]);
			}
			else if (OnMemberLeave != null)
			{
				global::Diarkis.Ws ws = _ws;
				byte[] bytesFromEncodedString = ws.GetBytesFromEncodedString(ws.FindStringValueByKeyFromJSON(dataFromJSON, "message"));
				OnMemberLeave(bytesFromEncodedString);
			}
		}

		private void OnBroadcastWs_(uint ver, uint cmd, string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (OnMemberBroadcast != null)
			{
				global::Diarkis.Ws ws = _ws;
				byte[] bytesFromEncodedString = ws.GetBytesFromEncodedString(ws.FindStringValueByKeyFromJSON(dataFromJSON, "message"));
				OnMemberBroadcast(bytesFromEncodedString);
			}
		}

		private void OnRandomJoinWs_(uint ver, uint cmd, string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			bool flag = _ws.FindBoolValueByKeyFromJSON(dataFromJSON, "isCreated");
			string text = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error");
			if (text != "")
			{
				_lastErrMessage = text;
				if (flag)
				{
					OnCreate?.Invoke(success: false, "", _ws.GetBytesFromEncodedString(text));
				}
				else
				{
					OnJoin?.Invoke(success: false, "", _ws.GetBytesFromEncodedString(text));
				}
			}
			else if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				if (OnJoin != null)
				{
					string groupID = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "groupID");
					OnJoin(success: true, groupID, new byte[0]);
				}
			}
			else
			{
				OnMemberJoin?.Invoke(_ws.GetBytesFromEncodedString(dataFromJSON));
			}
		}

		private void OnReset_()
		{
			OnCreate = null;
			OnJoin = null;
			OnLeave = null;
			OnMemberJoin = null;
			OnMemberLeave = null;
			OnMemberBroadcast = null;
			SetupListeners_();
		}

		private void SetupListeners_()
		{
			global::Diarkis.Ws ws = _ws;
			if (ws != null)
			{
				ws.OnMessage += OnMessage_;
			}
			_groupIDs = new global::System.Collections.Generic.List<string>();
		}
	}
}
