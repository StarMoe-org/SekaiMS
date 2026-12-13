using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class RoomSyncPlayerFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.RoomSyncPlayer>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public RoomSyncPlayerFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "UserID", 0 },
				{ "Index", 1 },
				{ "PlayerProperty", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UserID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Index"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PlayerProperty")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.RoomSyncPlayer value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.index);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Serialize(ref bytes, num, value.playerProperty, formatterResolver);
		}

		public global::CP.Realtime.RoomSyncPlayer Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string userId;
				int index;
				byte isRSend;
				global::System.Collections.Generic.Dictionary<int, byte[]> values;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userId = null;
					index = 0;
					isRSend = 0;
					values = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
										goto IL_0228;
									}
									userId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
								else
								{
									index = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
							}
							else
							{
								global::CP.Realtime.DynamicPropertyPayload dynamicPropertyPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								byte isRSend2 = dynamicPropertyPayload.isRSend;
								values = dynamicPropertyPayload.values;
								isRSend = isRSend2;
							}
						}
						IL_0228:
						num6 = readSize;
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
					userId = null;
					index = 0;
					isRSend = 0;
					values = null;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.RoomSyncPlayer
				{
					userId = userId,
					index = index,
					playerProperty = 
					{
						isRSend = isRSend,
						values = values
					}
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
