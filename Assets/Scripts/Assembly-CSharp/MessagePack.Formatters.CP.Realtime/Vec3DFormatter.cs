using System;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class Vec3DFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.Vec3D>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public Vec3DFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "X", 0 },
				{ "Y", 1 },
				{ "Z", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("X"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Y"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Z")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.Vec3D value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.x);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.y);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.z);
		}

		public global::CP.Realtime.Vec3D Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float x;
				float y;
				float z;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					x = 0f;
					y = 0f;
					z = 0f;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
										goto IL_01da;
									}
									x = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								}
								else
								{
									y = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								}
							}
							else
							{
								z = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
							}
						}
						IL_01da:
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
				}
				readSize = num6 - offset;
				global::CP.Realtime.Vec3D vec3D = default;
				vec3D = new global::CP.Realtime.Vec3D(x, y, z);
				return new global::CP.Realtime.Vec3D
				{
					x = x,
					y = y,
					z = z
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
