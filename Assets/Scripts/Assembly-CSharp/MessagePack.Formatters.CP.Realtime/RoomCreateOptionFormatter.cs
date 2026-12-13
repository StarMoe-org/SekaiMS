using System;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class RoomCreateOptionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.RoomCreateOption>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public RoomCreateOptionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "MaxMembers", 0 },
				{ "AllowEmpty", 1 },
				{ "JoinRoom", 2 },
				{ "RoomTTL", 3 },
				{ "Interval", 4 },
				{ "IsPrivate", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MaxMembers"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AllowEmpty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("JoinRoom"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomTTL"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Interval"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsPrivate")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.RoomCreateOption value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.maxMembers);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.allowEmpty);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.joinRoom);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.roomTtl);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.interval);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isPrivate);
		}

		public global::CP.Realtime.RoomCreateOption Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int maxMembers;
				bool allowEmpty;
				bool joinRoom;
				int roomTtl;
				int interval;
				bool isPrivate;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					maxMembers = 0;
					allowEmpty = false;
					joinRoom = false;
					roomTtl = 0;
					interval = 0;
					isPrivate = false;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								isPrivate = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								break;
							case 4:
								interval = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								roomTtl = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								joinRoom = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								break;
							case 1:
								allowEmpty = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num3, out readSize);
								break;
							default:
								maxMembers = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					maxMembers = 0;
					allowEmpty = false;
					joinRoom = false;
					roomTtl = 0;
					interval = 0;
					isPrivate = false;
				}
				readSize = num6 - offset;
				return new global::CP.Realtime.RoomCreateOption
				{
					maxMembers = maxMembers,
					allowEmpty = allowEmpty,
					joinRoom = joinRoom,
					roomTtl = roomTtl,
					interval = interval,
					isPrivate = isPrivate
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
