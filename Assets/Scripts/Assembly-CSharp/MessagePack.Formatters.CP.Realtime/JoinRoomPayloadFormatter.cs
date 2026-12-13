using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class JoinRoomPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.JoinRoomPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public JoinRoomPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "RoomCreateTime", 0 },
				{ "RoomID", 1 },
				{ "IsJoined", 2 },
				{ "OwnerID", 3 },
				{ "RoomProperty", 4 },
				{ "PlayerProperty", 5 },
				{ "UserIDs", 6 },
				{ "UserID", 7 },
				{ "PrivateRoomNumber", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomCreateTime"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsJoined"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("OwnerID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomProperty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PlayerProperty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UserIDs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UserID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PrivateRoomNumber")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.JoinRoomPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteUInt32(ref bytes, num, value.roomCreateTime);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.roomId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isJoined);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.ownerId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Serialize(ref bytes, num, value.roomProperty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Serialize(ref bytes, num, value.playerProperty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.userIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.privateRoomNumber);
		}

		public global::CP.Realtime.JoinRoomPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				uint roomCreateTime;
				string roomId;
				bool isJoined;
				string ownerId;
				byte isRSend;
				global::System.Collections.Generic.Dictionary<int, byte[]> values;
				byte isRSend2;
				global::System.Collections.Generic.Dictionary<int, byte[]> values2;
				string[] userIds;
				string userId;
				long privateRoomNumber;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					roomCreateTime = 0u;
					roomId = null;
					isJoined = false;
					ownerId = null;
					isRSend = 0;
					values = null;
					isRSend2 = 0;
					values2 = null;
					userIds = null;
					userId = null;
					privateRoomNumber = 0L;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								privateRoomNumber = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 7:
								userId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								userIds = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
							{
								global::CP.Realtime.DynamicPropertyPayload dynamicPropertyPayload2 = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								byte isRSend4 = dynamicPropertyPayload2.isRSend;
								values2 = dynamicPropertyPayload2.values;
								isRSend2 = isRSend4;
								break;
							}
							case 4:
							{
								global::CP.Realtime.DynamicPropertyPayload dynamicPropertyPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								byte isRSend3 = dynamicPropertyPayload.isRSend;
								values = dynamicPropertyPayload.values;
								isRSend = isRSend3;
								break;
							}
							case 3:
								ownerId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								isJoined = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 1:
								roomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								roomCreateTime = global::MessagePack.MessagePackBinary.ReadUInt32(bytes, num5 + num3, out readSize);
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
					roomCreateTime = 0u;
					roomId = null;
					isJoined = false;
					ownerId = null;
					isRSend = 0;
					values = null;
					isRSend2 = 0;
					values2 = null;
					userIds = null;
					userId = null;
					privateRoomNumber = 0L;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.JoinRoomPayload
				{
					roomCreateTime = roomCreateTime,
					roomId = roomId,
					isJoined = isJoined,
					ownerId = ownerId,
					roomProperty = 
					{
						isRSend = isRSend,
						values = values
					},
					playerProperty = 
					{
						isRSend = isRSend2,
						values = values2
					},
					userIds = userIds,
					userId = userId,
					privateRoomNumber = privateRoomNumber
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
