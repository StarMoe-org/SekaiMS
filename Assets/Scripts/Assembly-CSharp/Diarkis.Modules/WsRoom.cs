using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Diarkis.Lib;

namespace Diarkis.Modules
{
	public class WsRoom : Room
	{
		private global::Diarkis.Ws _ws;

		public override event CreateHandler OnCreate;

		public override event JoinHandler OnJoin;

		public override event LeaveHandler OnLeave;

		public override event MessageHandler OnMemberJoin;

		public override event MessageHandler OnMemberLeave;

		public override event MessageHandler OnMemberBroadcast;

		public override event MessageHandler OnMemberMessage;

		public override event UpdatePropsHandler OnUpdateProperties;

		public override event GetPropsHandler OnGetProperties;

		public override event GetOwnerIDHandler OnGetOwnerID;

		public override event IncrPropHandler OnIncrProperty;

		public override event IncrPropertySyncHandler OnIncrPropertySync;

		public override event GetMemberIDsHandler OnGetMemberIDs;

		public override event ResponseHandler OnRegister;

		public override event FindRoomsHandler OnFindRoomsByType;

		public override event ResponseHandler OnReserve;

		public override event ResponseHandler OnCancelReservation;

		public override event ObjUpdateHandler OnObjectUpdate;

		public override event ObjSyncHandler OnObjectSync;

		public override event PropertySyncHandler OnPropertySync;

		public bool Setup(global::Diarkis.Ws ws)
		{
			global::Diarkis.Ws ws2 = _ws;
			if (ws2 == null)
			{
				_ws = ws;
				_roomID = "";
				SetupListeners_();
			}
			return ws2 == null;
		}

		public override void Destroy()
		{
			if (_ws != null)
			{
				_ws = null;
			}
			_createdTime = 0u;
			OnCreate = null;
			OnJoin = null;
			OnMemberJoin = null;
			OnMemberLeave = null;
			OnMemberBroadcast = null;
			OnMemberMessage = null;
			OnUpdateProperties = null;
			OnGetProperties = null;
			OnObjectUpdate = null;
			OnObjectSync = null;
		}

		public override void Create(ushort maxMembers, bool allowEmpty, bool join, ushort ttl, uint interval = 200u)
		{
			if (!allowEmpty && !join)
			{
				OnCreate?.Invoke(success: false, "", 0u);
				return;
			}
			object[] array = new object[5] { maxMembers, null, null, null, null };
			if (((!allowEmpty) ? "false" : "true") != null && !(((!allowEmpty) ? "false" : "true") is object))
			{
				throw new global::System.ArrayTypeMismatchException();
			}
			array[1] = ((!allowEmpty) ? "false" : "true");
			if (((!join) ? "false" : "true") != null && !(((!join) ? "false" : "true") is object))
			{
				throw new global::System.ArrayTypeMismatchException();
			}
			array[2] = ((!join) ? "false" : "true");
			array[3] = ttl;
			array[4] = interval;
			string s = string.Format("{0}{1}{2}", "{", string.Format("\"maxMembers\":{0},\"allowEmpty\":{1},\"join\":{2},\"ttl\":{3},\"interval\":{4}", array), "}");
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
			if (bytes == null)
			{
				throw new global::System.NullReferenceException();
			}
			Send_(1u, 100u, bytes, 0);
		}

		public override void Register(uint roomType, string roomName, string roomMetadata)
		{
			if (_ws != null)
			{
				string s = string.Format("{0}{1}{2}", "{", $"\"roomID\":\"{_roomID}\",\"roomType\":{roomType},\"roomName\":\"{roomName}\",\"roomMetadata\":\"{roomMetadata}\"", "}");
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
				if (bytes == null)
				{
					throw new global::System.NullReferenceException();
				}
				Send_(1u, 115u, bytes, 0);
			}
		}

		public override void FindRoomsByType(uint roomType, uint limit)
		{
			if (_ws != null)
			{
				string s = string.Format("{0}{1}{2}", "{", $"\"roomType\":{roomType},\"limit\":{limit}", "}");
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
				if (bytes == null)
				{
					throw new global::System.NullReferenceException();
				}
				Send_(1u, 116u, bytes, 0);
			}
		}

		public override void Reserve(global::System.Collections.Generic.List<string> userIDs)
		{
			if (_ws == null)
			{
				return;
			}
			string[] array = new string[userIDs.Count];
			if (userIDs.Count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = $"\"{userIDs[num]}\"";
					if (num2 + 1L >= userIDs.Count)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			string s = string.Format("{0}{1}{2}", "{", string.Format("\"memberIDs\":[{0}]", string.Join(",", array)), "}");
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
			if (bytes == null)
			{
				throw new global::System.NullReferenceException();
			}
			Send_(1u, 117u, bytes, 0);
		}

		public override void CancelReservation(global::System.Collections.Generic.List<string> userIDs)
		{
			if (_ws == null)
			{
				return;
			}
			string[] array = new string[userIDs.Count];
			if (userIDs.Count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = $"\"{userIDs[num]}\"";
					if (num2 + 1L >= userIDs.Count)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			string s = string.Format("{0}{1}{2}", "{", string.Format("\"memberIDs\":[{0}]", string.Join(",", array)), "}");
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
			if (bytes == null)
			{
				throw new global::System.NullReferenceException();
			}
			Send_(1u, 118u, bytes, 0);
		}

		public override void UpdateProperties(string roomID, global::System.Collections.Generic.Dictionary<string, byte[]> props, bool sync)
		{
			string text = string.Format("\"sync\":{0}", (!sync) ? "false" : "true");
			string text2 = $"\"roomID\":\"{roomID}\"";
			string[] array = new string[props.Count];
			global::System.Collections.Generic.Dictionary<string, byte[]>.Enumerator enumerator = props.GetEnumerator();
			long num = 0L;
			int num2 = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<string, byte[]> current = enumerator.Current;
					array[(nint)num] = string.Format(arg1: global::System.Convert.ToBase64String(current.Value), format: "\"{0}\":\"{1}\"", arg0: current.Key);
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			object[] array2 = new object[7];
			string text3;
			if ("{" != null)
			{
				if (!("{" is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				text3 = "{";
			}
			else
			{
				text3 = null;
			}
			array2[0] = text3;
			array2[1] = text;
			array2[2] = text2;
			string text4;
			if ("{" != null)
			{
				if (!("{" is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				text4 = "{";
			}
			else
			{
				text4 = null;
			}
			array2[3] = text4;
			array2[4] = string.Join(",", array);
			string text5;
			if ("}" != null)
			{
				if (!("}" is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				text5 = "}";
			}
			else
			{
				text5 = null;
			}
			array2[5] = text5;
			string text6;
			if ("}" != null)
			{
				if (!("}" is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				text6 = "}";
			}
			else
			{
				text6 = null;
			}
			array2[6] = text6;
			string text7 = string.Format("{0}{1},{2},\"props\":{3}{4}{5}{6}", array2);
			global::System.Console.WriteLine("JSON > {0}", text7);
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(text7);
			if (bytes == null)
			{
				throw new global::System.NullReferenceException();
			}
			Send_(1u, 107u, bytes, 0);
			return;
		}

		public override void SyncProperties()
		{
			if (!(_roomID == ""))
			{
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes("{}");
				if (bytes == null)
				{
					throw new global::System.NullReferenceException();
				}
				Send_(1u, 130u, bytes, 0);
			}
		}

		public override void Join(string roomID, byte[] message)
		{
			if (_ws != null)
			{
				string s = string.Format("{0}{1}{2}", "{", $"\"roomID\":\"{roomID}\",\"message\":\"{(global::System.Convert.ToBase64String(message))}\"", "}");
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
				if (bytes == null)
				{
					throw new global::System.NullReferenceException();
				}
				Send_(1u, 101u, bytes, 0);
			}
		}

		public override void JoinRandom(ushort maxMembers, ushort ttl, byte[] message, bool allowEmpty = false, uint interval = 200u)
		{
			if (_ws != null)
			{
				object[] array = new object[6] { maxMembers, null, null, null, null, null };
				if (((!allowEmpty) ? "false" : "true") != null && !(((!allowEmpty) ? "false" : "true") is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[1] = ((!allowEmpty) ? "false" : "true");
				if ("true" != null && !("true" is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[2] = "true";
				array[3] = ttl;
				array[4] = interval;
				array[5] = global::System.Convert.ToBase64String(message);
				string s = string.Format("{0}{1}{2}", "{", string.Format("\"maxMembers\":{0},\"allowEmpty\":{1},\"join\":{2},\"ttl\":{3},\"interval\":{4},\"message\":\"{5}\"", array), "}");
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
				if (bytes == null)
				{
					throw new global::System.NullReferenceException();
				}
				Send_(1u, 106u, bytes, 0);
			}
		}

		public override void Leave(string roomID, byte[] message)
		{
			if (_ws != null)
			{
				string s = string.Format("{0}{1}{2}", "{", $"\"roomID\":\"{roomID}\",\"message\":\"{(global::System.Convert.ToBase64String(message))}\"", "}");
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
				if (bytes == null)
				{
					throw new global::System.NullReferenceException();
				}
				Send_(1u, 102u, bytes, 0);
			}
		}

		public override void BroadcastTo(string roomID, byte[] message, bool reliable = true)
		{
			if (_ws != null)
			{
				string s = string.Format("{0}{1}{2}", "{", $"\"roomID\":\"{roomID}\",\"message\":\"{(global::System.Convert.ToBase64String(message))}\"", "}");
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
				if (bytes == null)
				{
					throw new global::System.NullReferenceException();
				}
				Send_(1u, 103u, bytes, 0);
			}
		}

		public override void MessageTo(string roomID, global::System.Collections.Generic.List<string> memberIDs, byte[] message, bool reliable = true)
		{
			if (_ws == null)
			{
				return;
			}
			string[] array = new string[memberIDs.Count];
			if (memberIDs.Count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = $"\"{memberIDs[num]}\"";
					if (num2 + 1L >= memberIDs.Count)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			string s = string.Format("{0}{1}{2}", "{", string.Format("\"roomID\":\"{0}\",\"memberIDs\":[{1}],\"message\":\"{2}\"", roomID, string.Join(",", array), global::System.Convert.ToBase64String(message)), "}");
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
			if (bytes == null)
			{
				throw new global::System.NullReferenceException();
			}
			Send_(1u, 104u, bytes, 0);
		}

		public override void MessageTo(global::System.Collections.Generic.List<string> memberIDs, byte[] message, bool reliable = true)
		{
			MessageTo(_roomID, memberIDs, message, reliable);
		}

		public override void IncrProperty(string propName, long delta, bool sync)
		{
			if (_ws != null)
			{
				string s = string.Format("{0}{1}{2}", "{", string.Format("\"propName\":\"{0}\",\"delta\":{1},\"sync\":{2}", propName, delta, (!sync) ? "false" : "true"), "}");
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
				if (bytes == null)
				{
					throw new global::System.NullReferenceException();
				}
				Send_(1u, 10u, bytes, 0);
			}
		}

		public override void SyncObjects()
		{
			if (!(_roomID == ""))
			{
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes("{}");
				if (bytes == null)
				{
					throw new global::System.NullReferenceException();
				}
				Send_(1u, 128u, bytes, 0);
			}
		}

		public override void UpdateObject(byte mode, string name, global::System.Collections.Generic.Dictionary<string, double> obj, bool reliable)
		{
			if (_roomID == "")
			{
				return;
			}
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (global::System.Collections.Generic.KeyValuePair<string, double> item in obj)
			{
				list.Add(string.Format(arg1: item.Value, format: "\"{0}\":{1}", arg0: item.Key));
			}
			string arg = string.Format("\"mode\":{0},\"name\":\"{1}\",\"obj\":{2}", mode, name, string.Format("{0}{1}{2}", "{", string.Join(",", list.ToArray()), "}"));
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(string.Format("{0}{1}{2}", "{", arg, "}"));
			if (bytes == null)
			{
				throw new global::System.NullReferenceException();
			}
			Send_(1u, 129u, bytes, 0);
		}

		public override void GetMemberIDs()
		{
			if (_ws != null)
			{
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes("{}");
				if (bytes == null)
				{
					throw new global::System.NullReferenceException();
				}
				Send_(1u, 11u, bytes, 0);
			}
		}

		public override void Migrate()
		{
			if (_ws != null)
			{
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes("{}");
				if (bytes == null)
				{
					throw new global::System.NullReferenceException();
				}
				Send_(1u, 12u, bytes, 0);
			}
		}

		private void SetRoomID_(string roomID)
		{
			_roomID = roomID;
		}

		private void Send_(uint ver, uint cmd, byte[] payload)
		{
			if (payload == null)
			{
				throw new global::System.NullReferenceException();
			}
			Send_(ver, cmd, payload, 0);
		}

		private void Send_(uint ver, uint cmd, byte[] payload, int payloadLength)
		{
			_ws?.Send(ver, cmd, global::System.Text.Encoding.UTF8.GetString(payload));
		}

		private void SetupListeners_()
		{
			global::Diarkis.Ws ws = _ws;
			if (ws != null)
			{
				ws.OnMessage += OnMessage_;
			}
		}

		private void OnMessage_(uint ver, uint cmd, string data)
		{
			if (ver != 1)
			{
				return;
			}
			if ((int)cmd > 99)
			{
				if ((uint)((int)cmd + -100) <= 30u)
				{
					switch ((int)cmd + -100)
					{
					case 5:
						break;
					case 10:
						break;
					case 11:
						break;
					case 12:
						break;
					case 13:
						break;
					case 14:
						break;
					case 19:
						break;
					case 20:
						break;
					case 21:
						break;
					case 22:
						break;
					case 23:
						break;
					case 24:
						break;
					case 25:
						break;
					case 26:
						break;
					case 27:
						break;
					case 29:
						DispatchOnObjectUpdateWs_(data);
						break;
					case 28:
						DispatchOnObjectSyncWs_(data);
						break;
					case 18:
						OnCancelResWs_(ver, cmd, data);
						break;
					case 17:
						OnReserveWs_(ver, cmd, data);
						break;
					case 16:
						OnFindRoomByTypesWs_(ver, cmd, data);
						break;
					case 15:
						OnRegisterWs_(ver, cmd, data);
						break;
					case 9:
						OnOwnerIDWs_(ver, cmd, data);
						break;
					case 8:
						OnGetPropsWs_(ver, cmd, data);
						break;
					case 7:
					case 30:
						OnUpdatePropertiesWs_(data);
						break;
					case 6:
						OnRandomJoinWs_(ver, cmd, data);
						break;
					case 4:
						OnMessageWs_(ver, cmd, data);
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
			else
			{
				switch (cmd)
				{
				case 12u:
					OnMigrateWs_(ver, cmd, data);
					break;
				case 11u:
					OnGetMemberIDsWs_(ver, cmd, data);
					break;
				case 10u:
					OnIncrPropWs_(ver, cmd, data);
					break;
				}
			}
		}

		private void DispatchOnObjectUpdateWs_(string data)
		{
			if (OnObjectUpdate != null)
			{
				byte[] array = global::System.Convert.FromBase64String(data);
				switch (array.Length)
				{
				case 0:
					throw new global::System.IndexOutOfRangeException();
				case 1:
					throw new global::System.IndexOutOfRangeException();
				}
				byte mode = array[0];
				byte b = array[1];
				string name = global::System.Text.Encoding.UTF8.GetString(global::Diarkis.Lib.Packet.Slice(array, 2, b));
				global::System.Collections.Generic.Dictionary<string, double> obj = global::Diarkis.Lib.Packet.ToDictionary(global::Diarkis.Lib.Packet.Slice(array, b + 2, array.Length - (b + 2)));
				OnObjectUpdate(mode, name, obj);
			}
		}

		private void DispatchOnObjectSyncWs_(string data)
		{
			if (OnObjectSync == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, double>> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, double>>();
			string text = _ws.FindStringValueByKeyFromJSON(data, "data");
			if (text.Length != 0)
			{
				byte[] array = global::System.Convert.FromBase64String(text);
				if (array.Length < 1)
				{
					OnObjectSync(success: true, dictionary);
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					int num3 = num2 + 1;
					byte b = array[(nint)num];
					byte[] bytes = global::Diarkis.Lib.Packet.Slice(array, num3, b);
					num3 += b;
					string key = global::System.Text.Encoding.UTF8.GetString(bytes);
					byte[] array2 = global::Diarkis.Lib.Packet.Slice(array, num3, 2);
					num3 += 2;
					global::System.Array.Reverse(array2);
					ushort num4 = global::System.BitConverter.ToUInt16(array2, 0);
					byte[] bytes2 = global::Diarkis.Lib.Packet.Slice(array, num3, num4);
					num3 += num4;
					dictionary[key] = global::Diarkis.Lib.Packet.ToDictionary(bytes2);
					if (num3 >= array.Length)
					{
						break;
					}
					num = (uint)num3;
					num2 = num3;
				}
				OnObjectSync(success: true, dictionary);
			}
			else
			{
				OnObjectSync(success: true, dictionary);
			}
		}

		private void OnUpdatePropertiesWs_(string data)
		{
			if (_ws.FindBoolValueByKeyFromJSON(data, "self"))
			{
				if (OnUpdateProperties != null)
				{
					string text = _ws.FindStringValueByKeyFromJSON(data, "result");
					OnUpdateProperties(text.Length == 0);
				}
			}
			else
			{
				if (OnPropertySync == null)
				{
					return;
				}
				byte[] array = global::System.Convert.FromBase64String(_ws.FindStringValueByKeyFromJSON(data, "props"));
				global::System.Collections.Generic.Dictionary<string, byte[]> dictionary = new global::System.Collections.Generic.Dictionary<string, byte[]>();
				for (int num = array.Length; num != 0; num = array.Length)
				{
					if (num == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b = array[0];
					byte[] bytes = global::Diarkis.Lib.Packet.Slice(array, 1, b);
					string key = global::System.Text.Encoding.UTF8.GetString(bytes);
					byte[] array2 = global::Diarkis.Lib.Packet.Slice(array, b + 1, array.Length - (b + 1));
					byte[] array3 = global::Diarkis.Lib.Packet.Slice(array2, 0, 2);
					global::System.Array.Reverse(array3);
					ushort num2 = global::System.BitConverter.ToUInt16(array3, 0);
					byte[] value = global::Diarkis.Lib.Packet.Slice(array2, 2, num2);
					array = global::Diarkis.Lib.Packet.Slice(array2, num2 + 2, array2.Length - (num2 + 2));
					dictionary.Add(key, value);
				}
				OnPropertySync(success: true, dictionary);
			}
		}

		private void DispatchOnPropertySync_(string data)
		{
			if (OnPropertySync == null)
			{
				return;
			}
			if (_ws.FindStringValueByKeyFromJSON(data, "error").Length >= 1)
			{
				OnPropertySync(success: false, new global::System.Collections.Generic.Dictionary<string, byte[]>());
				return;
			}
			byte[] array = global::System.Convert.FromBase64String(_ws.FindStringValueByKeyFromJSON(data, "props"));
			global::System.Collections.Generic.Dictionary<string, byte[]> dictionary = new global::System.Collections.Generic.Dictionary<string, byte[]>();
			for (int num = array.Length; num != 0; num = array.Length)
			{
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte b = array[0];
				byte[] bytes = global::Diarkis.Lib.Packet.Slice(array, 1, b);
				string key = global::System.Text.Encoding.UTF8.GetString(bytes);
				byte[] array2 = global::Diarkis.Lib.Packet.Slice(array, b + 1, array.Length - (b + 1));
				byte[] array3 = global::Diarkis.Lib.Packet.Slice(array2, 0, 2);
				global::System.Array.Reverse(array3);
				ushort num2 = global::System.BitConverter.ToUInt16(array3, 0);
				byte[] value = global::Diarkis.Lib.Packet.Slice(array2, 2, num2);
				array = global::Diarkis.Lib.Packet.Slice(array2, num2 + 2, array2.Length - (num2 + 2));
				dictionary.Add(key, value);
			}
			OnPropertySync(success: true, dictionary);
		}

		private void OnCreateWs_(uint ver, uint cmd, string data)
		{
			if (OnCreate != null)
			{
				string dataFromJSON = _ws.GetDataFromJSON(data);
				int num = _ws.FindNumericValueByKeyFromJSON(dataFromJSON, "createdTime");
				global::Diarkis.Ws ws = _ws;
				if (num != -1)
				{
					_roomID = ws.FindStringValueByKeyFromJSON(dataFromJSON, "roomID");
					OnCreate(success: true, _roomID, (uint)num);
				}
				else
				{
					_lastErrMessage = ws.FindStringValueByKeyFromJSON(dataFromJSON, "error");
					OnCreate(success: false, "", 0u);
				}
			}
		}

		private void OnJoinWs_(uint ver, uint cmd, string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				int num = _ws.FindNumericValueByKeyFromJSON(dataFromJSON, "createdTime");
				global::Diarkis.Ws ws = _ws;
				if (num != -1)
				{
					_roomID = ws.FindStringValueByKeyFromJSON(dataFromJSON, "roomID");
					_createdTime = (uint)num;
					return;
				}
				string text = ws.FindStringValueByKeyFromJSON(dataFromJSON, "error");
				if (text != "")
				{
					_lastErrMessage = text;
					OnJoin?.Invoke(success: false, 0u);
				}
			}
			else
			{
				byte[] message = global::System.Convert.FromBase64String(dataFromJSON);
				OnMemberJoin?.Invoke(message);
			}
		}

		private void OnLeaveWs_(uint ver, uint cmd, string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				string text = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error");
				if (text != "")
				{
					_lastErrMessage = text;
					OnLeave?.Invoke(success: false);
				}
				else
				{
					OnLeave?.Invoke(success: true);
				}
			}
			else if (OnMemberLeave != null)
			{
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(dataFromJSON);
				OnMemberLeave(bytes);
			}
		}

		private void OnBroadcastWs_(uint ver, uint cmd, string data)
		{
			if (OnMemberBroadcast != null)
			{
				string dataFromJSON = _ws.GetDataFromJSON(data);
				string encoded = global::System.Text.Encoding.UTF8.GetString(global::System.Convert.FromBase64String(dataFromJSON));
				byte[] bytesFromEncodedString = _ws.GetBytesFromEncodedString(encoded);
				OnMemberBroadcast(bytesFromEncodedString);
			}
		}

		private void OnMessageWs_(uint ver, uint cmd, string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			string encoded = global::System.Text.Encoding.UTF8.GetString(global::System.Convert.FromBase64String(dataFromJSON));
			byte[] bytesFromEncodedString = _ws.GetBytesFromEncodedString(encoded);
			OnMemberMessage?.Invoke(bytesFromEncodedString);
		}

		private void OnOwnerIDWs_(uint ver, uint cmd, string data)
		{
			if (OnGetOwnerID != null)
			{
				string dataFromJSON = _ws.GetDataFromJSON(data);
				string text = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error");
				if (text != "")
				{
					OnGetOwnerID(success: false, text);
					return;
				}
				string ownerID = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "ownerID");
				OnGetOwnerID(success: true, ownerID);
			}
		}

		private void OnIncrPropWs_(uint ver, uint cmd, string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindStringValueByKeyFromJSON(dataFromJSON, "error") != "")
			{
				OnIncrProperty?.Invoke(success: false, 0L);
				return;
			}
			int num = _ws.FindNumericValueByKeyFromJSON(dataFromJSON, "value");
			if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				OnIncrProperty?.Invoke(success: true, num);
			}
			OnIncrPropertySync?.Invoke(num);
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
					OnCreate?.Invoke(success: false, text, 0u);
				}
				else
				{
					OnJoin?.Invoke(success: false, 0u);
				}
				return;
			}
			_roomID = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "roomID");
			int roomCreatedTime = (int)(_createdTime = (uint)_ws.FindNumericValueByKeyFromJSON(dataFromJSON, "createdTime"));
			if (flag)
			{
				OnCreate?.Invoke(success: true, _roomID, (uint)roomCreatedTime);
			}
		}

		private void OnGetPropsWs_(uint ver, uint cmd, string data)
		{
			if (OnGetProperties == null)
			{
				return;
			}
			string dataFromJSON = _ws.GetDataFromJSON(data);
			string text = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error");
			if (text != "")
			{
				_lastErrMessage = text;
				OnGetProperties(success: false, new global::System.Collections.Generic.Dictionary<string, byte[]>());
				return;
			}
			string text2 = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "result");
			global::System.Collections.Generic.Dictionary<string, byte[]> dictionary = new global::System.Collections.Generic.Dictionary<string, byte[]>();
			string[] array = text2.Substring(1, text2.Length + -2).Split(',');
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					string text3 = array[(nint)num];
					string key = text3.Substring(2, text3.IndexOf("\":") + -2);
					dictionary.Add(key, global::System.Convert.FromBase64String(_ws.FindStringValueByKeyFromJSON(text3, key)));
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				OnGetProperties(success: true, dictionary);
			}
			else
			{
				OnGetProperties(success: true, dictionary);
			}
		}

		private void OnRegisterWs_(uint ver, uint cmd, string data)
		{
			if (OnRegister != null)
			{
				string dataFromJSON = _ws.GetDataFromJSON(data);
				string text = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error");
				if (text != "")
				{
					_lastErrMessage = text;
					global::Diarkis.Ws ws = _ws;
					OnRegister(success: false, ws.GetBytesFromEncodedString(data));
				}
				else
				{
					global::Diarkis.Ws ws2 = _ws;
					OnRegister(success: true, ws2.GetBytesFromEncodedString(dataFromJSON));
				}
			}
		}

		private void OnFindRoomByTypesWs_(uint ver, uint cmd, string data)
		{
			if (OnFindRoomsByType == null)
			{
				return;
			}
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindStringValueByKeyFromJSON(dataFromJSON, "error") != "")
			{
				OnFindRoomsByType(success: false, new global::System.Collections.Generic.List<global::Diarkis.Modules.Room.RoomListItem>());
				return;
			}
			string text = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "results");
			string[] array = text.Substring(1, text.Length + -2).Split(']');
			global::System.Collections.Generic.List<global::Diarkis.Modules.Room.RoomListItem> list = new global::System.Collections.Generic.List<global::Diarkis.Modules.Room.RoomListItem>();
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Diarkis.Ws ws = _ws;
					if (ws == null)
					{
						throw new global::System.NullReferenceException();
					}
					string json = array[(nint)num2];
					list.Add(new RoomListItem(ws.FindStringValueByKeyFromJSON(json, "roomID"), _ws.FindStringValueByKeyFromJSON(json, "name"), _ws.FindStringValueByKeyFromJSON(json, "metadata")));
					int num4 = array.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				OnFindRoomsByType(success: true, list);
			}
			else
			{
				OnFindRoomsByType(success: true, list);
			}
		}

		private void OnReserveWs_(uint ver, uint cmd, string data)
		{
			if (OnReserve != null)
			{
				string dataFromJSON = _ws.GetDataFromJSON(data);
				string text = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error");
				bool flag = text != "";
				global::Diarkis.Ws ws = _ws;
				ResponseHandler responseHandler = OnReserve;
				if (flag)
				{
					responseHandler(success: false, ws.GetBytesFromEncodedString(text));
				}
				else
				{
					responseHandler(success: true, ws.GetBytesFromEncodedString(dataFromJSON));
				}
			}
		}

		private void OnMigrateWs_(uint ver, uint cmd, string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			string roomID = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "newRoomID");
			byte[] array = new byte[0];
			Move(roomID, array, array);
		}

		private void OnCancelResWs_(uint ver, uint cmd, string data)
		{
			if (OnCancelReservation != null)
			{
				string dataFromJSON = _ws.GetDataFromJSON(data);
				string text = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error");
				bool flag = text != "";
				global::Diarkis.Ws ws = _ws;
				ResponseHandler responseHandler = OnCancelReservation;
				if (flag)
				{
					responseHandler(success: false, ws.GetBytesFromEncodedString(text));
				}
				else
				{
					responseHandler(success: true, ws.GetBytesFromEncodedString(dataFromJSON));
				}
			}
		}

		private void OnGetMemberIDsWs_(uint ver, uint cmd, string data)
		{
			if (OnGetMemberIDs == null)
			{
				return;
			}
			string dataFromJSON = _ws.GetDataFromJSON(data);
			string text = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error");
			if (text != "")
			{
				OnGetMemberIDs(success: false, text, new string[0]);
				return;
			}
			string text2 = _ws.FindArrayValueByKeyFromJSON(dataFromJSON, "result");
			string[] array = text2.Substring(1, text2.Length + -2).Split(',');
			int num = 0;
			long num2 = 0L;
			int num3;
			while (true)
			{
				num3 = array.Length;
				if (num >= num3)
				{
					break;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				string text3 = array[(nint)num2];
				string text4 = text3.Substring(1, text3.Length + -2);
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = text4;
				num++;
				num2++;
			}
			if (num3 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			string ownerID = array[num3 + -1];
			global::System.Array.Resize(ref array, num3 + -1);
			OnGetMemberIDs(success: true, ownerID, array);
		}
	}
}
