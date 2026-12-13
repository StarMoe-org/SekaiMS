using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class RoomSyncPlayerMaximalFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.RoomSyncPlayerMaximal>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public RoomSyncPlayerMaximalFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "UserID", 0 },
				{ "IsOwner", 1 },
				{ "Index", 2 },
				{ "PlayerProperty", 3 },
				{ "NetworkObjects", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UserID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsOwner"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Index"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PlayerProperty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NetworkObjects")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.RoomSyncPlayerMaximal value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isOwner);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.index);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Serialize(ref bytes, num, value.playerProperty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::CP.Realtime.NetworkObject[]>().Serialize(ref bytes, num, value.networkObjects, formatterResolver);
		}

		public global::CP.Realtime.RoomSyncPlayerMaximal Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string userId;
				bool isOwner;
				int index;
				byte isRSend;
				global::System.Collections.Generic.Dictionary<int, byte[]> values;
				global::CP.Realtime.NetworkObject[] networkObjects;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userId = null;
					isOwner = false;
					index = 0;
					isRSend = 0;
					values = null;
					networkObjects = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								networkObjects = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.NetworkObject[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
							{
								global::CP.Realtime.DynamicPropertyPayload dynamicPropertyPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								byte isRSend2 = dynamicPropertyPayload.isRSend;
								values = dynamicPropertyPayload.values;
								isRSend = isRSend2;
								break;
							}
							case 2:
								index = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								isOwner = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							default:
								userId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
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
					isOwner = false;
					index = 0;
					isRSend = 0;
					values = null;
					networkObjects = null;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.RoomSyncPlayerMaximal
				{
					userId = userId,
					isOwner = isOwner,
					index = index,
					playerProperty = 
					{
						isRSend = isRSend,
						values = values
					},
					networkObjects = networkObjects
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
