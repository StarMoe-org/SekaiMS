using System;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class InitUserDataPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.InitUserDataPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public InitUserDataPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "MultiPlayVersion", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MultiPlayVersion") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.InitUserDataPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num2 + (num + offset), value.multiPlayVersion, formatterResolver);
		}

		public global::CP.Realtime.InitUserDataPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string multiPlayVersion;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					multiPlayVersion = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value) || value != 0)
						{
							num6 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3));
						}
						else
						{
							multiPlayVersion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							num6 = readSize;
						}
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					multiPlayVersion = null;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.InitUserDataPayload
				{
					multiPlayVersion = multiPlayVersion
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
