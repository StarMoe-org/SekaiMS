using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class UpdatedMysekaiSiteLayoutRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.UpdatedMysekaiSiteLayoutRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UpdatedMysekaiSiteLayoutRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "MysekaiSiteID", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiSiteID") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.UpdatedMysekaiSiteLayoutRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num2 + (num + offset), value.mysekaiSiteId);
		}

		public global::Sekai.Mysekai.Multi.UpdatedMysekaiSiteLayoutRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int mysekaiSiteId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					mysekaiSiteId = 0;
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
								mysekaiSiteId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					mysekaiSiteId = 0;
				}
				readSize = num6 - offset;
				return new global::Sekai.Mysekai.Multi.UpdatedMysekaiSiteLayoutRequest
				{
					mysekaiSiteId = mysekaiSiteId
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
