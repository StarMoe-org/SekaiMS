using System;
using System.Runtime.CompilerServices;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class OnlineStatusPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.OnlineStatusPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public OnlineStatusPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "IsOnline", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsOnline") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.OnlineStatusPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num2 + (num + offset), value.isOnline);
		}

		public global::CP.Realtime.OnlineStatusPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isOnline;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					isOnline = false;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value))
						{
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
							if (value == 0)
							{
								isOnline = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								num5 = readSize;
								goto IL_0164;
							}
						}
						num5 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3));
						IL_0164:
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					isOnline = false;
				}
				readSize = num6 - offset;
				return new global::CP.Realtime.OnlineStatusPayload
				{
					isOnline = isOnline
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
