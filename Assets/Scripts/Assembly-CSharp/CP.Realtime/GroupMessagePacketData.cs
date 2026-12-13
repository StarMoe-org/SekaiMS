using System;
using System.Text;
using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct GroupMessagePacketData
	{
		[global::MessagePack.KeyAttribute(0)]
		public int id;

		[global::MessagePack.KeyAttribute(1)]
		public string uid;

		[global::MessagePack.KeyAttribute(2)]
		public string groupId;

		[global::MessagePack.KeyAttribute(3)]
		public byte[] payload;

		public T GetObject<T>()
		{
			return global::CP.BinarySerializer.Deserialize<T>(payload);
		}

		public int GetInt()
		{
			return global::System.BitConverter.ToInt32(payload, 0);
		}

		public byte[] GetBytes()
		{
			return payload;
		}

		public string GetString()
		{
			return global::System.Text.Encoding.UTF8.GetString(payload);
		}

		public float GetFloat()
		{
			return global::System.BitConverter.ToSingle(payload, 0);
		}
	}
}
