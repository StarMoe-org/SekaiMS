using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Diarkis.Lib;

namespace Diarkis.Modules
{
	public class MatchMaker
	{
		public delegate void ResponseRoomIDHandler(bool success, string roomID, byte[] payload);

		public delegate void ResponseHandler(bool success, byte[] message);

		public delegate void JoinResponseHandler(bool success, string[] memberIDs, byte[] payload);

		public delegate void SyncHandler(byte[] message);

		public delegate void ResultsHandler(bool success, ResultItem[] results, byte[] payload);

		public delegate void P2PHandler(global::Diarkis.Lib.Packet.P2PClientAddr[] clients);

		public delegate void IDSyncHandler(string id);

		public delegate void NotificationHandler();

		public class ResultItem
		{
			private string _id;

			private string _roomID;

			private ushort _maxMembers;

			public string ID => _id;

			public string RoomID => _roomID;

			public ushort MaxMembers => _maxMembers;

			public ResultItem(string id, string roomID, ushort maxMembers)
			{
				_id = id;
				_roomID = roomID;
				_maxMembers = maxMembers;
			}
		}

		protected const uint STATUS_OK = 1u;

		protected const uint BUILTIN_CMD_VER = 1u;

		protected const uint WAIT_CMD = 200u;

		protected const uint SEARCH_CMD = 201u;

		protected const uint REMOVE_CMD = 202u;

		protected const uint LEAVE_CMD = 203u;

		protected const uint SYNC_CMD = 204u;

		protected const uint CLAIM_CMD = 205u;

		protected const uint COMPLETE_CMD = 206u;

		protected const uint RESULTS_CMD = 207u;

		protected const uint P2P_CMD = 208u;

		public const uint NEW_TEAM_CMD = 209u;

		protected const uint BACKFILL_CMD = 211u;

		public const uint TEAM_SEARCH_CMD = 214u;

		public const uint COMMIT_CMD = 215u;

		public const uint COMP_COMMIT_CMD = 216u;

		protected const uint KICK_CMD = 217u;

		protected const uint TICKET_CMD = 218u;

		protected const uint TICKET_ERR = 219u;

		protected const uint TICKET_COMP = 220u;

		protected const uint HOST_CHANGE = 221u;

		protected const uint TICKET_CANCEL_CMD = 222u;

		protected const uint TICKET_MATCH = 223u;

		protected const uint TICKET_BROADCAST = 224u;

		protected bool _team;

		protected string _roomID = "";

		protected string _reservedRoomID = "";

		protected string _teamRoomID = "";

		protected string _mmID = "";

		protected string _uid = "";

		protected string _tag = "";

		protected global::System.Collections.Generic.Dictionary<string, uint> _props = new global::System.Collections.Generic.Dictionary<string, uint>();

		protected byte[] _metadata = new byte[0];

		protected ushort _ttl = 60;

		protected ushort _maxMembers;

		protected bool _reserveOnly;

		protected bool _waiting;

		protected global::Diarkis.Tcp _tcp;

		protected global::Diarkis.Udp _udp;

		protected string[] _memberIDs;

		public string RoomID => _roomID;

		public string TeamRoomID => _teamRoomID;

		public string MatchmakingProfileID
		{
			get
			{
				return _mmID;
			}
			set
			{
				_mmID = value;
			}
		}

		public string UID
		{
			get
			{
				return _uid;
			}
			set
			{
				_uid = value;
			}
		}

		public global::System.Collections.Generic.Dictionary<string, uint> Properties
		{
			get
			{
				return _props;
			}
			set
			{
				_props = value;
			}
		}

		public byte[] Metadata
		{
			get
			{
				return _metadata;
			}
			set
			{
				_metadata = value;
			}
		}

		public ushort Time
		{
			get
			{
				return _ttl;
			}
			set
			{
				_ttl = value;
			}
		}

		public ushort MaxMatchMembers
		{
			get
			{
				return _maxMembers;
			}
			set
			{
				_maxMembers = value;
			}
		}

		public bool ReserveOnly
		{
			get
			{
				return _reserveOnly;
			}
			set
			{
				_reserveOnly = value;
			}
		}

		public string Tag
		{
			get
			{
				return _tag;
			}
			set
			{
				_tag = value;
			}
		}

		public virtual event ResponseHandler OnTicketBroadcastResponse;

		public virtual event SyncHandler OnTicketBroadcast;

		public virtual event ResponseHandler OnKickResponse;

		public virtual event ResponseRoomIDHandler OnHostMatchmakingResponse;

		public virtual event ResponseRoomIDHandler OnHostTeamMatchmakingResponse;

		public virtual event ResponseHandler OnAbortMatchmakingResponse;

		public virtual event SyncHandler OnDisbandMatchmaking;

		public virtual event SyncHandler OnMemberLeave;

		public virtual event SyncHandler OnMemberJoin;

		public virtual event SyncHandler OnMemberSync;

		public virtual event JoinResponseHandler OnJoinResponse;

		public virtual event ResponseHandler OnLeaveResponse;

		public virtual event NotificationHandler OnComplete;

		public virtual event IDSyncHandler OnKick;

		public virtual event JoinResponseHandler OnSearchResponse;

		public virtual event JoinResponseHandler OnTeamSearchResponse;

		public virtual event ResultsHandler OnResultsResponse;

		public virtual event ResultsHandler OnTeamResultsResponse;

		public virtual event P2PHandler OnP2PAddressSync;

		public virtual event ResponseHandler OnP2PAddressSyncResponse;

		public virtual event ResponseHandler OnBackfillStartResponse;

		public virtual event ResponseHandler OnCommitResponse;

		public virtual event JoinResponseHandler OnCompleteCommit;

		public virtual event ResponseHandler OnTicketComplete;

		public virtual event IDSyncHandler OnHostChange;

		public virtual event ResponseHandler OnCancelTicket;

		public bool SetupAsTcp(global::Diarkis.Tcp tcp)
		{
			if (_tcp == null)
			{
				if (_udp != null)
				{
					return false;
				}
				_tcp = tcp;
				Setup_();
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
				Setup_();
				return true;
			}
			return false;
		}

		public bool IsTeamMatchmaking()
		{
			return _team;
		}

		public virtual void IssueTicket(byte ticketType = 0)
		{
			Send_(218u, new byte[1] { ticketType });
		}

		public virtual void CancelTicket(byte ticketType = 0)
		{
			Send_(222u, new byte[1] { ticketType });
		}

		public virtual void TicketBroadcast(byte ticketType, byte[] message)
		{
			byte[] array = new byte[message.Length + 1];
			array[0] = ticketType;
			global::System.Buffer.BlockCopy(message, 0, array, 1, message.Length);
			Send_(224u, array);
		}

		public virtual bool HostMatchmaking()
		{
			if (_team)
			{
				return false;
			}
			return HostMatchmaking_();
		}

		public virtual bool HostTeamMatchmaking()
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
				int count = _props.Count;
				if (count == 0)
				{
					return (byte)(count & 0xFF) != 0;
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
				byte[] pkt = PackForAdd_(uid, metadata);
				bool team = _team;
				object[] list = global::System.Array.Empty<object>();
				uint cmd;
				if (team)
				{
					global::Diarkis.Logger.Verbose("MatchMaker Hosting a team matchmaking - Started", list);
					cmd = 209u;
				}
				else
				{
					global::Diarkis.Logger.Verbose("MatchMaker Hosting a matchmaking - Started", list);
					cmd = 200u;
				}
				Send_(cmd, pkt);
				return true;
			}
			return false;
		}

		public virtual void ClearMatchmaking()
		{
			Clear_(abortMessage: new byte[0], cmd: 202u, uid: _uid, halt: true);
		}

		public virtual void DisbandMatchmaking(byte[] message)
		{
			Clear_(202u, _uid, halt: false, message);
		}

		public virtual void Kick(string userID)
		{
			Send_(217u, global::System.Text.Encoding.UTF8.GetBytes(userID));
		}

		public virtual void ClaimReservedMatchmaking(byte[] message)
		{
			if (!(_reservedRoomID == ""))
			{
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(_reservedRoomID);
				byte[] bytes2 = global::System.BitConverter.GetBytes((ushort)bytes.Length);
				global::System.Array.Reverse(bytes2);
				Send_(205u, global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(bytes2, bytes), message));
			}
		}

		public virtual void JoinMatchmakingFromResult(ResultItem result, byte[] message)
		{
			setupOnReconnEvent(1u, 205u, this.OnJoinResponse);
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(result.RoomID);
			byte[] bytes2 = global::System.BitConverter.GetBytes((ushort)bytes.Length);
			global::System.Array.Reverse(bytes2);
			Send_(205u, global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(bytes2, bytes), message));
		}

		public virtual void LeaveMatchmaking(byte[] message)
		{
			Send_(203u, message);
		}

		public virtual void Sync(byte[] message)
		{
			Send_(204u, message);
		}

		public virtual void NotifyMatchmakingCompletion()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(_mmID);
			list.Add(_uid);
			list.Add("");
			Send_(206u, global::Diarkis.Lib.Packet.Combine(new byte[1], global::Diarkis.Lib.Packet.StringListToBytes(list)));
		}

		public virtual void P2PAddressSync(byte linkedClientNum = 0)
		{
			Send_(208u, new byte[1] { linkedClientNum });
		}

		public virtual void Search(global::System.Collections.Generic.List<string> profileIDs, string tag, global::System.Collections.Generic.Dictionary<string, uint> props, bool joinFlag, ushort howmany, byte[] message)
		{
			if (!_team)
			{
				Search_(profileIDs, tag, props, joinFlag, howmany, message);
			}
		}

		public virtual void TeamSearch(global::System.Collections.Generic.List<string> profileIDs, string tag, global::System.Collections.Generic.Dictionary<string, uint> props, bool joinFlag, ushort howmany, byte[] message)
		{
			if (!(_roomID == ""))
			{
				_team = true;
				Search_(profileIDs, tag, props, joinFlag, howmany, message);
			}
		}

		private void Search_(global::System.Collections.Generic.List<string> profileIDs, string tag, global::System.Collections.Generic.Dictionary<string, uint> props, bool joinFlag, ushort howmany, byte[] message)
		{
			byte[] pkt = PackForSearch_(profileIDs, tag, props, joinFlag, howmany, message);
			bool team = _team;
			setupOnReconnEvent(1u, team ? 214u : 201u, team ? this.OnTeamSearchResponse : this.OnSearchResponse);
			Send_(team ? 214u : 201u, pkt);
		}

		public virtual void Commit()
		{
			if (_team)
			{
				if (!(_roomID == "") && !(_teamRoomID == ""))
				{
					Send_(215u, global::System.Text.Encoding.UTF8.GetBytes(_teamRoomID));
				}
				else
				{
					this.OnCommitResponse?.Invoke(success: false, new byte[0]);
				}
			}
		}

		private void CompleteCommit_(string currentRoomID, string newRoomID)
		{
			setupOnReconnEvent(1u, 216u, this.OnCompleteCommit);
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(currentRoomID);
			list.Add(newRoomID);
			Send_(216u, global::Diarkis.Lib.Packet.StringListToBytes(list));
		}

		public virtual bool StartBackfill(string roomID)
		{
			bool waiting = _waiting;
			if (!waiting)
			{
				_waiting = true;
				Send_(211u, PackForAdd_(roomID, global::System.Text.Encoding.UTF8.GetBytes(roomID)));
			}
			return !waiting;
		}

		protected internal void setupOnReconnEvent(uint ver, uint cmd, JoinResponseHandler callback)
		{
			_tcp?.CatchOnReconnect(delegate
			{
				callback?.Invoke(success: true, _memberIDs, new byte[0]);
			}, ver, cmd);
			_udp?.CatchOnReconnect(delegate
			{
				callback?.Invoke(success: true, _memberIDs, new byte[0]);
			}, ver, cmd);
		}

		protected void ClearMatchmaking_(bool halt, byte[] abortMessage)
		{
			Clear_(202u, _uid, halt, abortMessage);
		}

		protected byte[] PackForAdd_(string uid, byte[] metadata)
		{
			byte[] buf = new byte[0];
			byte[] bytes = global::System.BitConverter.GetBytes(_maxMembers);
			global::System.Array.Reverse(bytes);
			byte[] buf2 = global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(buf, bytes), new byte[1] { _reserveOnly ? ((byte)1) : ((byte)0) });
			byte[] bytes2 = global::System.BitConverter.GetBytes(_ttl);
			global::System.Array.Reverse(bytes2);
			byte[] buf3 = global::Diarkis.Lib.Packet.Combine(buf2, bytes2);
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(_mmID);
			list.Add(uid);
			list.Add(_tag);
			byte[] array = global::Diarkis.Lib.Packet.StringListToBytes(list);
			byte[] bytes3 = global::System.BitConverter.GetBytes((ushort)array.Length);
			global::System.Array.Reverse(bytes3);
			byte[] buf4 = global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(buf3, bytes3), array);
			byte[] array2 = new byte[0];
			foreach (global::System.Collections.Generic.KeyValuePair<string, uint> prop in _props)
			{
				byte[] bytes4 = global::System.BitConverter.GetBytes(prop.Value);
				global::System.Array.Reverse(bytes4);
				array2 = global::Diarkis.Lib.Packet.Combine(array2, bytes4);
				byte[] bytes5 = global::System.Text.Encoding.UTF8.GetBytes(prop.Key);
				byte[] bytes6 = global::System.BitConverter.GetBytes((ushort)bytes5.Length);
				global::System.Array.Reverse(bytes6);
				array2 = global::Diarkis.Lib.Packet.Combine(array2, bytes6);
				array2 = global::Diarkis.Lib.Packet.Combine(array2, bytes5);
			}
			byte[] bytes7 = global::System.BitConverter.GetBytes((ushort)array2.Length);
			global::System.Array.Reverse(bytes7);
			return global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(buf4, bytes7), array2), metadata);
		}

		protected byte[] PackForSearch_(global::System.Collections.Generic.List<string> profileIDs, string tag, global::System.Collections.Generic.Dictionary<string, uint> props, bool joinFlag, ushort howmany, byte[] message)
		{
			byte[] bytes = global::System.BitConverter.GetBytes(howmany);
			global::System.Array.Reverse(bytes);
			byte[] packet = new byte[1] { (byte)(joinFlag ? 1 : 0) };
			byte[] array = global::Diarkis.Lib.Packet.StringListToBytes(profileIDs);
			byte[] bytes2 = global::System.BitConverter.GetBytes((ushort)array.Length);
			global::System.Array.Reverse(bytes2);
			byte[] bytes3 = global::System.Text.Encoding.UTF8.GetBytes(tag);
			byte[] bytes4 = global::System.BitConverter.GetBytes((ushort)bytes3.Length);
			global::System.Array.Reverse(bytes4);
			byte[] array2 = new byte[0];
			foreach (global::System.Collections.Generic.KeyValuePair<string, uint> prop in props)
			{
				byte[] bytes5 = global::System.BitConverter.GetBytes(prop.Value);
				global::System.Array.Reverse(bytes5);
				array2 = global::Diarkis.Lib.Packet.Combine(array2, bytes5);
				byte[] bytes6 = global::System.Text.Encoding.UTF8.GetBytes(prop.Key);
				byte[] bytes7 = global::System.BitConverter.GetBytes((ushort)bytes6.Length);
				global::System.Array.Reverse(bytes7);
				array2 = global::Diarkis.Lib.Packet.Combine(array2, bytes7);
				array2 = global::Diarkis.Lib.Packet.Combine(array2, bytes6);
			}
			byte[] bytes8 = global::System.BitConverter.GetBytes((ushort)array2.Length);
			global::System.Array.Reverse(bytes8);
			return global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(global::Diarkis.Lib.Packet.Combine(bytes, packet), bytes2), array), bytes4), bytes3), bytes8), array2), message);
		}

		protected void Clear_(uint cmd, string uid, bool halt, byte[] abortMessage)
		{
			byte[] buf = new byte[1] { halt ? ((byte)1) : ((byte)0) };
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(_mmID);
			list.Add(uid);
			list.Add(global::System.Text.Encoding.UTF8.GetString(abortMessage));
			Send_(cmd, global::Diarkis.Lib.Packet.Combine(buf, global::Diarkis.Lib.Packet.StringListToBytes(list)));
		}

		protected internal void Send_(uint cmd, byte[] pkt)
		{
			_tcp?.Send(1u, cmd, pkt);
			_udp?.RSend(1u, cmd, pkt);
		}

		protected void DispatchEventFromBytesListPayload(byte[] payload, SyncHandler eventCallback)
		{
			global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.Packet.ToBytesList(payload);
			if (list.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				eventCallback(list[num]);
				if (num + 1 >= list.Count)
				{
					break;
				}
				num++;
			}
		}

		protected void DispatchTicketCompleteSuccess_(byte[] payload)
		{
			this.OnTicketComplete(success: true, payload);
		}

		protected void DispatchHostChange_(byte[] payload)
		{
			global::System.Collections.Generic.List<byte[]> list = global::Diarkis.Lib.Packet.ToBytesList(payload);
			if (list.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				string id = global::System.Text.Encoding.UTF8.GetString(list[num]);
				this.OnHostChange(id);
				if (num + 1 >= list.Count)
				{
					break;
				}
				num++;
			}
		}

		private void Setup_()
		{
			global::Diarkis.Tcp tcp = _tcp;
			if (tcp != null)
			{
				tcp.OnResponse += OnResponse_;
				_tcp.OnPush += OnPush_;
			}
			global::Diarkis.Udp udp = _udp;
			if (udp != null)
			{
				udp.OnResponse += OnResponse_;
				_udp.OnPush += OnPush_;
			}
		}

		private void Reset_()
		{
			_roomID = "";
			_reservedRoomID = "";
			_teamRoomID = "";
			_team = false;
		}

		private void OnResponse_(uint ver, uint cmd, uint status, byte[] payload, bool reliable = true)
		{
			if (ver != 1 || (uint)((int)cmd + -200) > 24u)
			{
				return;
			}
			ResponseHandler responseHandler;
			string[] array2;
			JoinResponseHandler joinResponseHandler;
			string text;
			ResponseRoomIDHandler responseRoomIDHandler;
			switch ((int)cmd + -200)
			{
			case 4:
				return;
			case 6:
				return;
			case 10:
				return;
			case 12:
				return;
			case 13:
				return;
			case 18:
				return;
			case 19:
				return;
			case 20:
				return;
			case 21:
				return;
			case 23:
				return;
			case 24:
				responseHandler = this.OnTicketBroadcastResponse;
				if (responseHandler != null)
				{
					goto IL_0cf1;
				}
				return;
			case 22:
				responseHandler = this.OnCancelTicket;
				if (responseHandler == null)
				{
					return;
				}
				goto IL_0cf1;
			case 17:
				responseHandler = this.OnKickResponse;
				if (responseHandler == null)
				{
					return;
				}
				goto IL_0cf1;
			case 16:
				if (status == 1)
				{
					_team = true;
					string[] array3 = global::Diarkis.Lib.Packet.ToStringList(payload);
					_teamRoomID = array3[0];
					array2 = new string[array3.Length + -1];
					int num6 = array3.Length;
					if (num6 >= 2)
					{
						long num7 = 5L;
						uint num8 = (uint)num6;
						long num9 = 0L;
						while (true)
						{
							if ((uint)(num7 + -4L) >= num8)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(num7 + -5L) >= (uint)array2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array2[(nint)num9] = array3[(nint)(num7 + -4L)];
							int num10 = array3.Length;
							if (num7 + -3L >= num10)
							{
								break;
							}
							num7++;
							num8 = (uint)num10;
							num9++;
						}
					}
					goto IL_0ee9;
				}
				joinResponseHandler = this.OnCompleteCommit;
				if (joinResponseHandler == null)
				{
					return;
				}
				goto IL_0f17;
			case 15:
				if (!_team)
				{
					return;
				}
				responseHandler = this.OnCommitResponse;
				if (responseHandler == null)
				{
					return;
				}
				goto IL_0cf1;
			case 14:
				if (!_team)
				{
					return;
				}
				if (status == 1)
				{
					string[] array = global::Diarkis.Lib.Packet.ToStringList(payload);
					_teamRoomID = array[0];
					array2 = new string[array.Length + -1];
					int num = array.Length;
					if (num >= 2)
					{
						long num2 = 5L;
						uint num3 = (uint)num;
						long num4 = 0L;
						while (true)
						{
							if ((uint)(num2 + -4L) >= num3)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(num2 + -5L) >= (uint)array2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array2[(nint)num4] = array[(nint)(num2 + -4L)];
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
					goto IL_0ee9;
				}
				joinResponseHandler = this.OnTeamSearchResponse;
				if (joinResponseHandler == null)
				{
					return;
				}
				goto IL_0f17;
			case 11:
				responseHandler = this.OnBackfillStartResponse;
				if (responseHandler == null)
				{
					return;
				}
				goto IL_0cf1;
			case 9:
				if (!_team)
				{
					return;
				}
				if (status != 1)
				{
					text = "";
				}
				else
				{
					text = global::System.Text.Encoding.UTF8.GetString(payload);
					if (_reserveOnly)
					{
						if (_reservedRoomID == "")
						{
							_reservedRoomID = text;
						}
					}
					else
					{
						_teamRoomID = text;
					}
				}
				responseRoomIDHandler = this.OnHostTeamMatchmakingResponse;
				if (responseRoomIDHandler != null)
				{
					break;
				}
				return;
			case 8:
				responseHandler = this.OnP2PAddressSyncResponse;
				if (responseHandler == null)
				{
					return;
				}
				goto IL_0cf1;
			case 7:
			{
				if (status == 1)
				{
					string[] array4 = global::Diarkis.Lib.Packet.ToStringList(payload);
					ResultItem[] array5 = new ResultItem[array4.Length];
					if (array4.Length >= 1)
					{
						long num11 = 0L;
						int num12 = 0;
						while (true)
						{
							string[] array6 = array4[(nint)num11].Split(',');
							int num13 = array6.Length;
							switch (num13)
							{
							case 0:
								throw new global::System.IndexOutOfRangeException();
							case 1:
								throw new global::System.IndexOutOfRangeException();
							}
							if (2u >= (uint)num13)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							ResultItem resultItem = new ResultItem(array6[0], array6[1], (ushort)short.Parse(array6[2]));
							if (array5 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (resultItem != null && !(resultItem is ResultItem))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array5[(nint)num11] = resultItem;
							if (num12 + 1 >= array4.Length)
							{
								break;
							}
							num11++;
							num12++;
						}
					}
					ResultsHandler resultsHandler = this.OnResultsResponse;
					if (resultsHandler != null)
					{
						if (_team)
						{
							resultsHandler = this.OnTeamResultsResponse;
						}
						resultsHandler(success: true, array5, payload);
					}
					return;
				}
				ResultsHandler resultsHandler2 = this.OnResultsResponse;
				if (resultsHandler2 != null)
				{
					if (_team)
					{
						this.OnTeamResultsResponse(success: false, new ResultItem[0], payload);
					}
					else
					{
						resultsHandler2(success: false, new ResultItem[0], payload);
					}
				}
				return;
			}
			case 5:
				if (status == 1)
				{
					string[] array8 = global::Diarkis.Lib.Packet.ToStringList(payload);
					_roomID = array8[0];
					_reservedRoomID = "";
					array2 = new string[array8.Length + -1];
					int num19 = array8.Length;
					if (num19 >= 2)
					{
						long num20 = 5L;
						uint num21 = (uint)num19;
						long num22 = 0L;
						while (true)
						{
							if ((uint)(num20 + -4L) >= num21)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(num20 + -5L) >= (uint)array2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array2[(nint)num22] = array8[(nint)(num20 + -4L)];
							int num23 = array8.Length;
							if (num20 + -3L >= num23)
							{
								break;
							}
							num20++;
							num21 = (uint)num23;
							num22++;
						}
					}
					goto IL_0ee9;
				}
				joinResponseHandler = this.OnJoinResponse;
				if (joinResponseHandler == null)
				{
					return;
				}
				goto IL_0f17;
			case 3:
				responseHandler = this.OnLeaveResponse;
				if (responseHandler == null)
				{
					return;
				}
				goto IL_0cf1;
			case 2:
				responseHandler = this.OnAbortMatchmakingResponse;
				_waiting = false;
				if (responseHandler == null)
				{
					return;
				}
				goto IL_0cf1;
			case 1:
				if (_team)
				{
					return;
				}
				if (status == 1)
				{
					string[] array7 = global::Diarkis.Lib.Packet.ToStringList(payload);
					_roomID = array7[0];
					array2 = new string[array7.Length + -1];
					int num14 = array7.Length;
					if (num14 >= 2)
					{
						long num15 = 5L;
						uint num16 = (uint)num14;
						long num17 = 0L;
						while (true)
						{
							if ((uint)(num15 + -4L) >= num16)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(num15 + -5L) >= (uint)array2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array2[(nint)num17] = array7[(nint)(num15 + -4L)];
							int num18 = array7.Length;
							if (num15 + -3L >= num18)
							{
								break;
							}
							num15++;
							num16 = (uint)num18;
							num17++;
						}
					}
					goto IL_0ee9;
				}
				joinResponseHandler = this.OnSearchResponse;
				if (joinResponseHandler != null)
				{
					goto IL_0f17;
				}
				return;
			default:
				{
					if (_team)
					{
						return;
					}
					if (status != 1)
					{
						text = "";
					}
					else
					{
						text = global::System.Text.Encoding.UTF8.GetString(payload);
						if (_reserveOnly)
						{
							if (_reservedRoomID == "")
							{
								_reservedRoomID = text;
							}
						}
						else
						{
							_roomID = text;
						}
					}
					responseRoomIDHandler = this.OnHostMatchmakingResponse;
					if (responseRoomIDHandler == null)
					{
						return;
					}
					break;
				}
				IL_0f17:
				joinResponseHandler(success: false, new string[0], payload);
				return;
				IL_0cf1:
				responseHandler(status == 1, payload);
				return;
				IL_0ee9:
				_memberIDs = array2;
				return;
			}
			responseRoomIDHandler(status == 1, text, payload);
		}

		private void OnPush_(uint ver, uint cmd, byte[] payload, bool reliable = true)
		{
			if (ver != 1 || (uint)((int)cmd + -201) > 23u)
			{
				return;
			}
			SyncHandler syncHandler;
			switch ((int)cmd + -201)
			{
			case 4:
				return;
			case 6:
				return;
			case 8:
				return;
			case 9:
				return;
			case 10:
				return;
			case 11:
				return;
			case 12:
				return;
			case 15:
				return;
			case 17:
				return;
			case 21:
				return;
			case 23:
				this.OnTicketBroadcast?.Invoke(payload);
				return;
			case 22:
				_roomID = global::System.Text.Encoding.UTF8.GetString(payload);
				return;
			case 20:
				if (this.OnHostChange != null)
				{
					DispatchHostChange_(payload);
				}
				return;
			case 19:
				this.OnTicketComplete?.Invoke(success: true, payload);
				return;
			case 18:
				_roomID = "";
				this.OnTicketComplete?.Invoke(success: false, payload);
				return;
			case 16:
				this.OnKick?.Invoke(global::System.Text.Encoding.UTF8.GetString(payload));
				return;
			case 14:
			{
				global::System.Collections.Generic.List<byte[]> list2 = global::Diarkis.Lib.Packet.ToBytesList(payload);
				if (list2.Count < 1)
				{
					return;
				}
				int num2 = 0;
				while (true)
				{
					string[] array = global::Diarkis.Lib.Packet.ToStringList(list2[num2]);
					if (array.Length == 1)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					CompleteCommit_(array[0], array[1]);
					if (num2 + 1 >= list2.Count)
					{
						break;
					}
					num2++;
				}
				return;
			}
			case 13:
				if (_team)
				{
					goto IL_05aa;
				}
				return;
			case 7:
			{
				if (this.OnP2PAddressSync == null)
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
					global::Diarkis.Lib.Packet.P2PClientAddr[] p2PClientAddrs = global::Diarkis.Lib.Packet.GetP2PClientAddrs(list[num], _udp.GetAddress());
					this.OnP2PAddressSync(p2PClientAddrs);
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
				return;
			}
			case 5:
			{
				NotificationHandler notificationHandler = this.OnComplete;
				_waiting = false;
				notificationHandler?.Invoke();
				return;
			}
			case 3:
				syncHandler = this.OnMemberSync;
				if (syncHandler == null)
				{
					return;
				}
				break;
			case 2:
				syncHandler = this.OnMemberLeave;
				if (syncHandler == null)
				{
					return;
				}
				break;
			case 1:
				Reset_();
				syncHandler = this.OnDisbandMatchmaking;
				if (syncHandler == null)
				{
					return;
				}
				break;
			default:
				{
					if (!_team)
					{
						goto IL_05aa;
					}
					return;
				}
				IL_05aa:
				syncHandler = this.OnMemberJoin;
				if (syncHandler != null)
				{
					break;
				}
				return;
			}
			DispatchEventFromBytesListPayload(payload, syncHandler);
		}
	}
}
