using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class RoomSyncDataMinimalFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.RoomSyncDataMinimal>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public RoomSyncDataMinimalFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "IsJoin", 0 },
				{ "RoomCreateTime", 1 },
				{ "RoomID", 2 },
				{ "OwnerID", 3 },
				{ "RoomProperty", 4 },
				{ "MySyncPlayer", 5 },
				{ "UserIDs", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsJoin"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomCreateTime"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("OwnerID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomProperty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MySyncPlayer"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UserIDs")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.RoomSyncDataMinimal value, global::MessagePack.IFormatterResolver formatterResolver)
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
			global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.RoomSyncPlayer> formatterWithVerify = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.RoomSyncPlayer>();
			if (formatterWithVerify == null)
			{
				throw new global::System.NullReferenceException();
			}
			num += formatterWithVerify.Serialize(ref bytes, num, value.mySyncPlayer, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.userIds, formatterResolver);
		}

		public global::CP.Realtime.RoomSyncDataMinimal Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string[] userIds;
				global::CP.Realtime.DynamicPropertyPayload playerProperty;
				int index;
				string userId;
				global::System.Collections.Generic.Dictionary<int, byte[]> values;
				byte isRSend;
				string ownerId;
				string roomId;
				uint roomCreateTime;
				bool isJoin;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					userIds = null;
					playerProperty = default;
					index = 0;
					userId = null;
					values = null;
					isRSend = 0;
					ownerId = null;
					roomId = null;
					roomCreateTime = 0u;
					isJoin = false;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								userIds = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
							{
								global::CP.Realtime.RoomSyncPlayer roomSyncPlayer = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.RoomSyncPlayer>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								string userId2 = roomSyncPlayer.userId;
								int index2 = roomSyncPlayer.index;
								playerProperty = roomSyncPlayer.playerProperty;
								index = index2;
								userId = userId2;
								break;
							}
							case 4:
							{
								global::CP.Realtime.DynamicPropertyPayload dynamicPropertyPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								byte isRSend2 = dynamicPropertyPayload.isRSend;
								values = dynamicPropertyPayload.values;
								isRSend = isRSend2;
								break;
							}
							case 3:
								ownerId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								roomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								roomCreateTime = global::MessagePack.MessagePackBinary.ReadUInt32(bytes, num6 + num5, out readSize);
								break;
							default:
								isJoin = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					userIds = null;
					playerProperty = default;
					index = 0;
					userId = null;
					values = null;
					isRSend = 0;
					ownerId = null;
					roomId = null;
					roomCreateTime = 0u;
					isJoin = false;
					num8 = num9;
				}
				readSize = num8 - offset;
				return new global::CP.Realtime.RoomSyncDataMinimal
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
					mySyncPlayer = 
					{
						userId = userId,
						index = index,
						playerProperty = playerProperty
					},
					userIds = userIds
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
