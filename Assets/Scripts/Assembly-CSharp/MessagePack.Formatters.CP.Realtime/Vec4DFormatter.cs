using System;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class Vec4DFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.Vec4D>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public Vec4DFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "X", 0 },
				{ "Y", 1 },
				{ "Z", 2 },
				{ "W", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("X"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Y"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Z"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("W")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.Vec4D value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.x);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.y);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.z);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.w);
		}

		public global::CP.Realtime.Vec4D Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float x;
				float y;
				float z;
				float w;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					x = 0f;
					y = 0f;
					z = 0f;
					w = 0f;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								w = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							case 2:
								z = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							case 1:
								y = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							default:
								x = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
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
					x = 0f;
					y = 0f;
					z = 0f;
					w = 0f;
				}
				readSize = num6 - offset;
				global::CP.Realtime.Vec4D vec4D = default;
				vec4D = new global::CP.Realtime.Vec4D(x, y, z, w);
				return new global::CP.Realtime.Vec4D
				{
					x = x,
					y = y,
					z = z,
					w = w
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
