using System;
using System.Text;
using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct MessagePacketData
	{
		[global::MessagePack.KeyAttribute(0)]
		public int id;

		[global::MessagePack.KeyAttribute(1)]
		public string uid;

		[global::MessagePack.KeyAttribute(2)]
		public byte[] payload;

		public T GetObject<T>()
		{
			return global::CP.BinarySerializer.Deserialize<T>(payload);
		}

		public int GetInt()
		{
			return global::System.BitConverter.ToInt32(payload, 0);
		}

		public string GetString()
		{
			return global::System.Text.Encoding.UTF8.GetString(payload);
		}

		public float GetFloat()
		{
			return global::System.BitConverter.ToSingle(payload, 0);
		}

		public byte GetByte()
		{
			return payload[0];
		}

		public bool GetBool()
		{
			return GetByte() != 0;
		}

		public override string ToString()
		{
			return string.Format("Id: {0}, uid: {1}, length: {2}", id, uid, payload.Length);
		}
	}
}
