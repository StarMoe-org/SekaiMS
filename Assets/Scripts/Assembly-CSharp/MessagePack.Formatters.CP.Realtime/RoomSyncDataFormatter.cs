using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class RoomSyncDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.RoomSyncData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public RoomSyncDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "IsJoin", 0 },
				{ "RoomCreateTime", 1 },
				{ "RoomID", 2 },
				{ "OwnerID", 3 },
				{ "RoomProperty", 4 },
				{ "Players", 5 },
				{ "NetworkObjects", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsJoin"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomCreateTime"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("OwnerID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomProperty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Players"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NetworkObjects")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.RoomSyncData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isJoin);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteUInt32(ref bytes, num, value.roomCreateTime);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.roomId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.ownerId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Serialize(ref bytes, num, value.roomProperty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.RoomSyncPlayer[]>().Serialize(ref bytes, num, value.players, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::CP.Realtime.NetworkObject[]>().Serialize(ref bytes, num, value.networkObjects, formatterResolver);
		}

		public global::CP.Realtime.RoomSyncData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isJoin;
				uint roomCreateTime;
				string roomId;
				string ownerId;
				byte isRSend;
				global::System.Collections.Generic.Dictionary<int, byte[]> values;
				global::CP.Realtime.RoomSyncPlayer[] players;
				global::CP.Realtime.NetworkObject[] networkObjects;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					isJoin = false;
					roomCreateTime = 0u;
					roomId = null;
					ownerId = null;
					isRSend = 0;
					values = null;
					players = null;
					networkObjects = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								networkObjects = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.NetworkObject[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								players = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.RoomSyncPlayer[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
							{
								global::CP.Realtime.DynamicPropertyPayload dynamicPropertyPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								byte isRSend2 = dynamicPropertyPayload.isRSend;
								values = dynamicPropertyPayload.values;
								isRSend = isRSend2;
								break;
							}
							case 3:
								ownerId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								roomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								roomCreateTime = global::MessagePack.MessagePackBinary.ReadUInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								isJoin = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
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
					isJoin = false;
					roomCreateTime = 0u;
					roomId = null;
					ownerId = null;
					isRSend = 0;
					values = null;
					players = null;
					networkObjects = null;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.RoomSyncData
				{
					isJoin = isJoin,
					roomCreateTime = roomCreateTime,
					roomId = roomId,
					ownerId = ownerId,
					roomProperty = 
					{
						isRSend = isRSend,
						values = values
					},
					players = players,
					networkObjects = networkObjects
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
