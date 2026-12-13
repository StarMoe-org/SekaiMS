using System;
using System.Collections.Generic;
using System.Threading;
using Diarkis.Lib;

namespace Diarkis.Modules
{
	public class RPC
	{
		private Room _room;

		private global::System.Collections.Generic.Dictionary<int, global::System.Action<byte[]>> _callbacks;

		public RPC(Room room)
		{
			_callbacks = new global::System.Collections.Generic.Dictionary<int, global::System.Action<byte[]>>();
			_room = room;
			_room.OnMemberExclusiveBroadcast -= TriggerCallback_;
			_room.OnMemberExclusiveMessage -= TriggerCallback_;
			_room.OnMemberExclusiveBroadcast += TriggerCallback_;
			_room.OnMemberExclusiveMessage += TriggerCallback_;
		}

		public bool Register(int rpcID, global::System.Action<byte[]> callback)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Action<byte[]>> callbacks = _callbacks;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(callbacks, ref lockTaken);
				if (_callbacks.ContainsKey(rpcID))
				{
					return false;
				}
				_callbacks.Add(rpcID, callback);
				return true;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(callbacks);
				}
			}
		}

		public bool RPCAll(int rpcID, byte[] payload, bool reliable = true)
		{
			Room room = _room;
			if (room != null)
			{
				if (room.GetRoomID() == "")
				{
					return false;
				}
				byte[] message = CreateMessage_(rpcID, payload);
				Room room2 = _room;
				room2.ExclusiveBroadcastTo(room2.GetRoomID(), message, reliable);
				return true;
			}
			return false;
		}

		public bool RPCMany(int rpcID, global::System.Collections.Generic.List<string> userIDs, byte[] payload, bool reliable = true)
		{
			Room room = _room;
			if (room != null)
			{
				if (room.GetRoomID() == "")
				{
					return false;
				}
				byte[] message = CreateMessage_(rpcID, payload);
				Room room2 = _room;
				room2.ExclusiveMessageTo(room2.GetRoomID(), userIDs, message, reliable);
				return true;
			}
			return false;
		}

		public bool RPCOne(int rpcID, string userID, byte[] payload, bool reliable = true)
		{
			Room room = _room;
			if (room != null)
			{
				if (room.GetRoomID() == "")
				{
					return false;
				}
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
				list.Add(userID);
				byte[] message = CreateMessage_(rpcID, payload);
				Room room2 = _room;
				room2.ExclusiveMessageTo(room2.GetRoomID(), list, message, reliable);
				return true;
			}
			return false;
		}

		private byte[] CreateMessage_(int rpcID, byte[] payload)
		{
			byte[] bytes = global::System.BitConverter.GetBytes(rpcID);
			global::System.Array.Reverse(bytes);
			return global::Diarkis.Lib.Packet.Combine(bytes, payload);
		}

		private void TriggerCallback_(byte[] msg)
		{
			if (msg.Length < 4)
			{
				return;
			}
			try
			{
				byte[] array = global::Diarkis.Lib.Packet.Slice(msg, 4, 4);
				global::System.Array.Reverse(array);
				int key = global::System.BitConverter.ToInt32(array, 0);
				byte[] obj = global::Diarkis.Lib.Packet.Slice(msg, 8, msg.Length + -8);
				global::System.Collections.Generic.Dictionary<int, global::System.Action<byte[]>> callbacks = _callbacks;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(callbacks, ref lockTaken);
					if (_callbacks.ContainsKey(key))
					{
						_callbacks[key](obj);
					}
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(callbacks);
					}
				}
			}
			catch (global::System.Exception)
			{
			}
		}
	}
}
