using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Diarkis.Lib;

namespace Diarkis.Modules
{
	public class WsMatchMaker : MatchMaker
	{
		protected global::Diarkis.Ws _ws;

		public override event ResponseHandler OnKickResponse;

		public override event ResponseRoomIDHandler OnHostMatchmakingResponse;

		public override event ResponseRoomIDHandler OnHostTeamMatchmakingResponse;

		public override event ResponseHandler OnAbortMatchmakingResponse;

		public override event SyncHandler OnDisbandMatchmaking;

		public override event SyncHandler OnMemberLeave;

		public override event SyncHandler OnMemberJoin;

		public override event SyncHandler OnMemberSync;

		public override event JoinResponseHandler OnJoinResponse;

		public override event ResponseHandler OnLeaveResponse;

		public override event NotificationHandler OnComplete;

		public override event IDSyncHandler OnKick;

		public override event JoinResponseHandler OnSearchResponse;

		public override event JoinResponseHandler OnTeamSearchResponse;

		public override event ResultsHandler OnResultsResponse;

		public override event ResultsHandler OnTeamResultsResponse;

		public override event ResponseHandler OnBackfillStartResponse;

		public override event ResponseHandler OnCommitResponse;

		public override event JoinResponseHandler OnCompleteCommit;

		public override event ResponseHandler OnTicketComplete;

		public override event IDSyncHandler OnHostChange;

		public override event ResponseHandler OnCancelTicket;

		public bool Setup(global::Diarkis.Ws ws)
		{
			global::Diarkis.Ws ws2 = _ws;
			if (ws2 == null)
			{
				_ws = ws;
				Setup_();
			}
			return ws2 == null;
		}

		public override void IssueTicket(byte ticketType)
		{
			string data = string.Format("{0}\"ticketType\":{1}{2}", "{", ticketType, "}");
			_ws?.Send(1u, 218u, data);
		}

		public override void CancelTicket(byte ticketType)
		{
			string data = string.Format("{0}\"ticketType\":{1}{2}", "{", ticketType, "}");
			_ws?.Send(1u, 222u, data);
		}

		public override bool HostMatchmaking()
		{
			if (_team)
			{
				return false;
			}
			return HostMatchmaking_();
		}

		public override bool HostTeamMatchmaking()
		{
			if (_roomID == "")
			{
				return false;
			}
			_waiting = false;
			_team = true;
			return HostMatchmaking_();
		}

		private bool HostMatchmaking_()
		{
			if (!_waiting)
			{
				if (_mmID == "")
				{
					return false;
				}
				if (_uid == "")
				{
					return false;
				}
				if (_props.Count == 0)
				{
					return false;
				}
				if (_ttl == 0)
				{
					return false;
				}
				if ((uint)_maxMembers < 2u)
				{
					return false;
				}
				string uid = _uid;
				byte[] metadata = _metadata;
				_waiting = true;
				string data = PackForAddWS_(uid, metadata);
				bool team = _team;
				object[] list = global::System.Array.Empty<object>();
				if (team)
				{
					global::Diarkis.Logger.Verbose("MatchMaker Hosting a team matchmaking - Started", list);
					global::Diarkis.Ws ws = _ws;
					if (ws != null)
					{
						ws.Send(1u, 209u, data);
						return true;
					}
				}
				else
				{
					global::Diarkis.Logger.Verbose("MatchMaker Hosting a matchmaking - Started", list);
					global::Diarkis.Ws ws = _ws;
					if (ws != null)
					{
						ws.Send(1u, 200u, data);
						return true;
					}
				}
				return true;
			}
			return false;
		}

		public override void ClearMatchmaking()
		{
			ClearWS_(abortMessage: new byte[0], cmd: 202u, uid: _uid, halt: true);
		}

		public override void DisbandMatchmaking(byte[] message)
		{
			ClearWS_(202u, _uid, halt: false, message);
		}

		public override void Kick(string userID)
		{
			string data = string.Format("{0}{1}{2}", "{", $"\"userID\":\"{userID}\"", "}");
			_ws?.Send(1u, 217u, data);
		}

		public override void ClaimReservedMatchmaking(byte[] message)
		{
			if (!(_reservedRoomID == ""))
			{
				string data = string.Format("{0}{1}{2}", "{", string.Format(arg1: global::System.Convert.ToBase64String(message), format: "\"RoomID\":\"{0}\",\"Message\":{1}", arg0: _reservedRoomID), "}");
				_ws?.Send(1u, 205u, data);
			}
		}

		public override void JoinMatchmakingFromResult(ResultItem result, byte[] message)
		{
			setupOnReconnEventWS(1u, 205u, OnJoinResponse);
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(result.RoomID);
			byte[] bytes2 = global::System.BitConverter.GetBytes((ushort)bytes.Length);
			global::System.Array.Reverse(bytes2);
			global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(bytes2, bytes), message);
		}

		public override void LeaveMatchmaking(byte[] message)
		{
			string data = string.Format("{0}{1}{2}", "{", $"\"message\":\"{(global::System.Convert.ToBase64String(message))}\"", "}");
			_ws?.Send(1u, 203u, data);
		}

		public override void Sync(byte[] message)
		{
			string data = string.Format("{0}{1}{2}", "{", $"\"message\":\"{(global::System.Convert.ToBase64String(message))}\"", "}");
			_ws?.Send(1u, 204u, data);
		}

		public override void NotifyMatchmakingCompletion()
		{
			string data = string.Format("{0}{1}{2}", "{", $"\"HaltFlag\":false,\"ID\":\"{_mmID}\",\"UIDs\":[\"{_uid}\"],\"Message\":\"\"", "}");
			_ws?.Send(1u, 206u, data);
		}

		public override void Search(global::System.Collections.Generic.List<string> profileIDs, string tag, global::System.Collections.Generic.Dictionary<string, uint> props, bool joinFlag, ushort howmany, byte[] message)
		{
			if (!_team)
			{
				Search_(profileIDs, tag, props, joinFlag, howmany, message);
			}
		}

		public override void TeamSearch(global::System.Collections.Generic.List<string> profileIDs, string tag, global::System.Collections.Generic.Dictionary<string, uint> props, bool joinFlag, ushort howmany, byte[] message)
		{
			if (!(_roomID == ""))
			{
				_team = true;
				Search_(profileIDs, tag, props, joinFlag, howmany, message);
			}
		}

		private void Search_(global::System.Collections.Generic.List<string> profileIDs, string tag, global::System.Collections.Generic.Dictionary<string, uint> props, bool joinFlag, ushort howmany, byte[] message)
		{
			string data = PackForSearchWS_(profileIDs, tag, props, joinFlag, howmany, message);
			global::Diarkis.Ws ws;
			uint cmd;
			if (_team)
			{
				setupOnReconnEventWS(1u, 214u, OnTeamSearchResponse);
				ws = _ws;
				if (ws == null)
				{
					return;
				}
				cmd = 214u;
			}
			else
			{
				setupOnReconnEventWS(1u, 201u, OnSearchResponse);
				ws = _ws;
				if (ws == null)
				{
					return;
				}
				cmd = 201u;
			}
			ws.Send(1u, cmd, data);
		}

		public override void Commit()
		{
			if (_team)
			{
				if (!(_roomID == "") && !(_teamRoomID == ""))
				{
					string text = string.Format("{0}{1}{2}", "{", $"\"teamID\":\"{_teamRoomID}\"", "}");
					global::System.Console.WriteLine("Commit >>>> {0}", text);
					_ws?.Send(1u, 215u, text);
				}
				else
				{
					OnCommitResponse?.Invoke(success: false, new byte[0]);
				}
			}
		}

		private void CompleteCommitWS_(string currentRoomID, string newRoomID)
		{
			setupOnReconnEventWS(1u, 216u, OnCompleteCommit);
			string text = string.Format("{0}{1}{2}", "{", $"\"currentRoomID\":\"{currentRoomID}\",\"newRoomID\":\"{newRoomID}\"", "}");
			global::System.Console.WriteLine("Complete commit > {0}", text);
			_ws?.Send(1u, 216u, text);
		}

		public override bool StartBackfill(string roomID)
		{
			if (_waiting)
			{
				return false;
			}
			_waiting = true;
			string data = PackForAddWS_(roomID, global::System.Text.Encoding.UTF8.GetBytes(roomID));
			global::Diarkis.Ws ws = _ws;
			if (ws != null)
			{
				ws.Send(1u, 211u, data);
				return true;
			}
			return true;
		}

		protected void setupOnReconnEventWS(uint ver, uint cmd, JoinResponseHandler callback)
		{
			_ws?.CatchOnReconnect(delegate
			{
				callback?.Invoke(success: true, _memberIDs, new byte[0]);
			}, ver, cmd);
		}

		protected void ClearMatchmakingWS_(bool halt, byte[] abortMessage)
		{
			ClearWS_(202u, _uid, halt, abortMessage);
		}

		protected void ClearWS_(uint cmd, string uid, bool halt, byte[] abortMessage)
		{
			string text = global::System.Convert.ToBase64String(abortMessage);
			object[] array = new object[4];
			if (((!halt) ? "false" : "true") == null || ((!halt) ? "false" : "true") is object)
			{
				array[0] = ((!halt) ? "false" : "true");
				array[1] = _mmID;
				array[2] = uid;
				array[3] = text;
				string data = string.Format("{0}{1}{2}", "{", string.Format("\"HaltFlag\":{0},\"ID\":\"{1}\",\"UIDs\":[\"{2}\"],\"Message\":\"{3}\"", array), "}");
				_ws?.Send(1u, cmd, data);
				return;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		protected void SendWS_(uint cmd, string pkt)
		{
			_ws?.Send(1u, cmd, pkt);
		}

		private void Setup_()
		{
			global::Diarkis.Ws ws = _ws;
			if (ws != null)
			{
				ws.OnMessage += OnMessage_;
			}
		}

		private void Reset_()
		{
			_roomID = "";
			_reservedRoomID = "";
			_teamRoomID = "";
			_team = false;
		}

		private void OnMessage_(uint ver, uint cmd, string data)
		{
			global::System.Console.WriteLine("OnMessage => ver:{0} cmd:{1} data:{2}", ver, cmd, data);
			if (ver == 1 && (uint)((int)cmd + -200) <= 22u)
			{
				switch ((int)cmd + -200)
				{
				case 5:
					break;
				case 8:
					break;
				case 10:
					break;
				case 12:
					break;
				case 13:
					break;
				case 18:
					break;
				case 22:
					DispatchTicketCancel_(data);
					break;
				case 21:
					DispatchOnHostChange_(data);
					break;
				case 20:
					DispatchTicketCompleteSuccess_(data);
					break;
				case 19:
					DispatchTicketErr_(data);
					break;
				case 17:
					DispatchKickCallback_(data);
					break;
				case 16:
					DispatchCompleteCommitCallback_(data);
					break;
				case 15:
					DispatchCommitCallback_(data);
					break;
				case 14:
					DispatchTeamSearchCallback_(data);
					break;
				case 11:
					DispatchOnBackfillStartResponse_(data);
					break;
				case 9:
					DispatchOnHostTeamMatchmakingResponse_(data);
					break;
				case 7:
					DispatchResultsCallback_(data);
					break;
				case 6:
					OnComplete?.Invoke();
					break;
				case 4:
					DispatchOnMemberSync_(data);
					break;
				case 3:
					DispatchLeaveCallback_(data);
					break;
				case 2:
					DispatchRemoveCallback_(data);
					break;
				case 1:
					DispatchSearchCallback_(data);
					break;
				default:
					DispatchOnHostMatchmakingResponse_(data);
					break;
				}
			}
		}

		private void DispatchOnHostMatchmakingResponse_(string data)
		{
			if (OnHostMatchmakingResponse == null)
			{
				return;
			}
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindStringValueByKeyFromJSON(dataFromJSON, "error").Length >= 1)
			{
				OnHostMatchmakingResponse(success: false, "", global::System.Text.Encoding.UTF8.GetBytes(data));
				return;
			}
			global::Diarkis.Ws ws = _ws;
			bool reserveOnly = _reserveOnly;
			string text = ws.FindStringValueByKeyFromJSON(dataFromJSON, "roomID");
			if (reserveOnly)
			{
				_reservedRoomID = text;
			}
			else
			{
				_roomID = text;
			}
			OnHostMatchmakingResponse(success: true, _roomID, global::System.Text.Encoding.UTF8.GetBytes(data));
		}

		private void DispatchRemoveCallback_(string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				ResponseHandler responseHandler = OnAbortMatchmakingResponse;
				_waiting = false;
				if (responseHandler != null)
				{
					int length = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error").Length;
					OnAbortMatchmakingResponse(length < 1, global::System.Text.Encoding.UTF8.GetBytes(data));
				}
			}
			else
			{
				Reset_();
				OnDisbandMatchmaking?.Invoke(global::System.Convert.FromBase64String(data));
			}
		}

		private void DispatchKickCallback_(string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				if (OnKickResponse != null)
				{
					int length = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error").Length;
					OnKickResponse(length < 1, global::System.Text.Encoding.UTF8.GetBytes(data));
				}
			}
			else
			{
				OnKick?.Invoke(global::System.Text.Encoding.UTF8.GetString(global::System.Convert.FromBase64String(data)));
			}
		}

		private void DispatchSearchCallback_(string data)
		{
			if (_team)
			{
				return;
			}
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				if (OnSearchResponse == null)
				{
					return;
				}
				if (_ws.FindStringValueByKeyFromJSON(dataFromJSON, "error").Length >= 1)
				{
					OnSearchResponse(success: false, new string[0], global::System.Text.Encoding.UTF8.GetBytes(data));
					return;
				}
				string text = _ws.FindArrayValueByKeyFromJSON(dataFromJSON, "results");
				string[] array = text.Substring(1, text.Length + -2).Split(',');
				_memberIDs = new string[array.Length + -1];
				_roomID = array[0].Replace("\"", "");
				int num = array.Length;
				if (num < 2)
				{
					return;
				}
				long num2 = 5L;
				uint num3 = (uint)num;
				long num4 = 0L;
				while (true)
				{
					if ((uint)(num2 + -4L) >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string[] memberIDs = _memberIDs;
					if ((uint)(num2 + -5L) >= (uint)memberIDs.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					memberIDs[(nint)num4] = array[(nint)(num2 + -4L)];
					int num5 = array.Length;
					if (num2 + -3L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
					num4++;
				}
			}
			else
			{
				OnMemberJoin?.Invoke(global::System.Convert.FromBase64String(data));
			}
		}

		private void DispatchOnMemberSync_(string data)
		{
			if (OnMemberSync != null)
			{
				string dataFromJSON = _ws.GetDataFromJSON(data);
				if (!_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
				{
					byte[] message = global::System.Convert.FromBase64String(data);
					OnMemberSync(message);
				}
			}
		}

		private void DispatchLeaveCallback_(string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				if (OnLeaveResponse != null)
				{
					int length = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error").Length;
					OnLeaveResponse(length < 1, global::System.Text.Encoding.UTF8.GetBytes(data));
				}
			}
			else if (OnMemberLeave != null)
			{
				byte[] message = global::System.Convert.FromBase64String(data);
				OnMemberLeave(message);
			}
		}

		private void DispatchOnHostTeamMatchmakingResponse_(string data)
		{
			if (OnHostTeamMatchmakingResponse != null)
			{
				string dataFromJSON = _ws.GetDataFromJSON(data);
				if (_ws.FindStringValueByKeyFromJSON(dataFromJSON, "error").Length >= 1)
				{
					OnHostTeamMatchmakingResponse(success: false, "", global::System.Text.Encoding.UTF8.GetBytes(data));
					return;
				}
				_teamRoomID = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "teamRoomID").Replace("\"", "");
				OnHostTeamMatchmakingResponse(success: true, _roomID, global::System.Text.Encoding.UTF8.GetBytes(data));
			}
		}

		private void DispatchTeamSearchCallback_(string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				if (!_team || OnTeamSearchResponse == null)
				{
					return;
				}
				if (_ws.FindStringValueByKeyFromJSON(dataFromJSON, "error").Length >= 1)
				{
					OnTeamSearchResponse(success: false, new string[0], global::System.Text.Encoding.UTF8.GetBytes(data));
					return;
				}
				string text = _ws.FindArrayValueByKeyFromJSON(dataFromJSON, "results");
				string[] array = text.Substring(1, text.Length + -2).Split(',');
				_memberIDs = new string[array.Length + -1];
				_teamRoomID = array[0].Replace("\"", "");
				int num = array.Length;
				if (num < 2)
				{
					return;
				}
				long num2 = 5L;
				uint num3 = (uint)num;
				long num4 = 0L;
				while (true)
				{
					if ((uint)(num2 + -4L) >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string[] memberIDs = _memberIDs;
					if ((uint)(num2 + -5L) >= (uint)memberIDs.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					memberIDs[(nint)num4] = array[(nint)(num2 + -4L)];
					int num5 = array.Length;
					if (num2 + -3L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
					num4++;
				}
			}
			else
			{
				OnMemberJoin?.Invoke(global::System.Convert.FromBase64String(data));
			}
		}

		private void DispatchCommitCallback_(string data)
		{
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindBoolValueByKeyFromJSON(dataFromJSON, "self"))
			{
				if (_team)
				{
					global::System.Console.WriteLine("Commit accepted");
					if (OnCommitResponse != null)
					{
						int length = _ws.FindStringValueByKeyFromJSON(dataFromJSON, "error").Length;
						OnCommitResponse(length < 1, global::System.Text.Encoding.UTF8.GetBytes(data));
					}
				}
			}
			else
			{
				global::System.Console.WriteLine("Instructed to commit {0}", dataFromJSON);
				string[] array = global::Diarkis.Lib.Packet.ToStringList(global::System.Convert.FromBase64String(data));
				if (array.Length == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CompleteCommitWS_(array[0], array[1]);
			}
		}

		private void DispatchCompleteCommitCallback_(string data)
		{
			if (!_team || OnCompleteCommit == null)
			{
				return;
			}
			string dataFromJSON = _ws.GetDataFromJSON(data);
			if (_ws.FindStringValueByKeyFromJSON(dataFromJSON, "error").Length >= 1)
			{
				OnCompleteCommit(success: false, new string[0], global::System.Text.Encoding.UTF8.GetBytes(data));
				return;
			}
			string text = _ws.FindArrayValueByKeyFromJSON(dataFromJSON, "results");
			string[] array = text.Substring(1, text.Length + -2).Split(',');
			_memberIDs = new string[array.Length + -1];
			_teamRoomID = array[0].Replace("\"", "");
			int num = array.Length;
			if (num < 2)
			{
				return;
			}
			long num2 = 5L;
			uint num3 = (uint)num;
			long num4 = 0L;
			while (true)
			{
				if ((uint)(num2 + -4L) >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				string[] memberIDs = _memberIDs;
				if ((uint)(num2 + -5L) >= (uint)memberIDs.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				memberIDs[(nint)num4] = array[(nint)(num2 + -4L)];
				int num5 = array.Length;
				if (num2 + -3L >= num5)
				{
					break;
				}
				num2++;
				num3 = (uint)num5;
				num4++;
			}
		}

		private void DispatchResultsCallback_(string data)
		{
			int length = _ws.FindStringValueByKeyFromJSON(data, "error").Length;
			ResultItem[] results;
			if (length > 0)
			{
				results = new ResultItem[0];
			}
			else
			{
				string text = _ws.FindArrayValueByKeyFromJSON(data, "results");
				string[] array = text.Substring(2, text.Length + -4).Split(',');
				global::System.Collections.Generic.List<global::Diarkis.Modules.MatchMaker.ResultItem> list = new global::System.Collections.Generic.List<global::Diarkis.Modules.MatchMaker.ResultItem>();
				int num = array.Length;
				if (num >= 1)
				{
					int num2 = 2;
					long num3 = 2L;
					while (true)
					{
						if ((uint)(num2 + -2) >= (uint)num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num2 + -1) >= (uint)num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						list.Add(new ResultItem(maxMembers: (ushort)short.Parse(array[(nint)num3]), id: array[num2 + -2], roomID: array[num2 + -1]));
						num = array.Length;
						if (num2 + 1 >= num)
						{
							break;
						}
						num3 = (uint)(num2 + 3);
						num2 += 3;
					}
					results = list.ToArray();
				}
				else
				{
					results = list.ToArray();
				}
			}
			ResultsHandler resultsHandler;
			if (_team)
			{
				resultsHandler = OnTeamResultsResponse;
				if (resultsHandler == null)
				{
					return;
				}
			}
			else
			{
				resultsHandler = OnResultsResponse;
				if (resultsHandler == null)
				{
					return;
				}
			}
			resultsHandler(length < 1, results, global::System.Text.Encoding.UTF8.GetBytes(data));
		}

		private void DispatchOnComplete_(string data)
		{
			OnComplete?.Invoke();
		}

		private void DispatchOnBackfillStartResponse_(string data)
		{
			if (OnBackfillStartResponse != null)
			{
				int length = _ws.FindStringValueByKeyFromJSON(data, "err").Length;
				OnBackfillStartResponse(length < 1, global::System.Text.Encoding.UTF8.GetBytes(data));
			}
		}

		private void DispatchTicketCompleteSuccess_(string data)
		{
			OnTicketComplete?.Invoke(success: true, global::System.Convert.FromBase64String(data));
		}

		private void DispatchTicketErr_(string data)
		{
			OnTicketComplete?.Invoke(success: false, global::System.Convert.FromBase64String(data));
		}

		private void DispatchTicketCancel_(string data)
		{
			if (OnCancelTicket != null)
			{
				int length = _ws.FindStringValueByKeyFromJSON(data, "error").Length;
				OnCancelTicket(length < 1, global::System.Text.Encoding.UTF8.GetBytes(data));
			}
		}

		private void DispatchOnHostChange_(string data)
		{
			OnHostChange?.Invoke(global::System.Text.Encoding.UTF8.GetString(global::System.Convert.FromBase64String(data)));
		}

		private string PackForAddWS_(string uid, byte[] metadata)
		{
			string[] array = new string[_props.Count];
			global::System.Collections.Generic.Dictionary<string, uint>.Enumerator enumerator = _props.GetEnumerator();
			long num = 0L;
			int num2 = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<string, uint> current = enumerator.Current;
					array[(nint)num] = string.Format(arg1: current.Value, format: "\"{0}\":{1}", arg0: current.Key);
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			string text = string.Format("{0}{1}{2}", "{", string.Join(",", array), "}");
			string text2 = global::System.Convert.ToBase64String(metadata);
			object[] array2 = new object[8] { _ttl, _mmID, uid, _tag, text, text2, _maxMembers, null };
			string text3 = (_reserveOnly ? "true" : "false");
			if (text3 != null)
			{
				array2[7] = text3;
				return string.Format("{0}{1}{2}", "{", string.Format("\"TTL\":{0},\"ID\":\"{1}\",\"UID\":\"{2}\",\"Tag\":\"{3}\",\"Props\":{4},\"Metadata\":\"{5}\",\"MaxMembers\":{6},\"ReserveOnly\":{7}", array2), "}");
			}
			array2[7] = text3;
			return string.Format("{0}{1}{2}", "{", string.Format("\"TTL\":{0},\"ID\":\"{1}\",\"UID\":\"{2}\",\"Tag\":\"{3}\",\"Props\":{4},\"Metadata\":\"{5}\",\"MaxMembers\":{6},\"ReserveOnly\":{7}", array2), "}");
		}

		private string PackForSearchWS_(global::System.Collections.Generic.List<string> profileIDs, string tag, global::System.Collections.Generic.Dictionary<string, uint> props, bool joinFlag, int howmany, byte[] message)
		{
			string[] array = new string[profileIDs.Count];
			if (array.Length >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = $"\"{profileIDs[num]}\"";
					if (num2 + 1L >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			string text = string.Format("[{0}]", string.Join(",", array));
			string[] array2 = new string[props.Count];
			global::System.Collections.Generic.Dictionary<string, uint>.Enumerator enumerator = props.GetEnumerator();
			long num3 = 0L;
			int num4 = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<string, uint> current = enumerator.Current;
					array2[(nint)num3] = string.Format(arg1: current.Value, format: "\"{0}\":{1}", arg0: current.Key);
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			string text2 = string.Format("{0}{1}{2}", "{", string.Join(",", array2), "}");
			string text3 = global::System.Convert.ToBase64String(message);
			object[] array3 = new object[6] { howmany, null, null, null, null, null };
			if (((!joinFlag) ? "false" : "true") != null && !(((!joinFlag) ? "false" : "true") is object))
			{
				throw new global::System.ArrayTypeMismatchException();
			}
			array3[1] = ((!joinFlag) ? "false" : "true");
			array3[2] = text;
			array3[3] = tag;
			array3[4] = text2;
			if (text3 != null)
			{
				array3[5] = text3;
				return string.Format("{0}{1}{2}", "{", string.Format("\"HowMany\":{0},\"Join\":{1},\"IDs\":{2},\"Tag\":\"{3}\",\"Props\":{4},\"Message\":\"{5}\"", array3), "}");
			}
			array3[5] = text3;
			return string.Format("{0}{1}{2}", "{", string.Format("\"HowMany\":{0},\"Join\":{1},\"IDs\":{2},\"Tag\":\"{3}\",\"Props\":{4},\"Message\":\"{5}\"", array3), "}");
		}
	}
}
