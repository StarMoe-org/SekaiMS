using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class RecreateRoomPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.RecreateRoomPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public RecreateRoomPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "InitialData", 0 },
				{ "AnnounceRoomID", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("InitialData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AnnounceRoomID")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.RecreateRoomPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.RoomInitialData> formatterWithVerify = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.RoomInitialData>();
			if (formatterWithVerify == null)
			{
				throw new global::System.NullReferenceException();
			}
			num += formatterWithVerify.Serialize(ref bytes, num, value.initialData, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.announceRoomId, formatterResolver);
		}

		public global::CP.Realtime.RecreateRoomPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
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
				byte isRSend;
				global::System.Collections.Generic.Dictionary<int, byte[]> values;
				byte isRSend2;
				global::System.Collections.Generic.Dictionary<int, byte[]> values2;
				string announceRoomId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					maxMembers = 0;
					allowEmpty = false;
					joinRoom = false;
					roomTtl = 0;
					interval = 0;
					isPrivate = false;
					isRSend = 0;
					values = null;
					isRSend2 = 0;
					values2 = null;
					announceRoomId = null;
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
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_02be;
								}
								global::CP.Realtime.RoomInitialData roomInitialData = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.RoomInitialData>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								int maxMembers2 = roomInitialData.createOption.maxMembers;
								bool allowEmpty2 = roomInitialData.createOption.allowEmpty;
								bool joinRoom2 = roomInitialData.createOption.joinRoom;
								int roomTtl2 = roomInitialData.createOption.roomTtl;
								int interval2 = roomInitialData.createOption.interval;
								bool isPrivate2 = roomInitialData.createOption.isPrivate;
								byte isRSend3 = roomInitialData.roomProperty.isRSend;
								global::System.Collections.Generic.Dictionary<int, byte[]> values3 = roomInitialData.roomProperty.values;
								byte isRSend4 = roomInitialData.playerProperty.isRSend;
								values2 = roomInitialData.playerProperty.values;
								isRSend2 = isRSend4;
								values = values3;
								isRSend = isRSend3;
								isPrivate = isPrivate2;
								interval = interval2;
								roomTtl = roomTtl2;
								joinRoom = joinRoom2;
								allowEmpty = allowEmpty2;
								maxMembers = maxMembers2;
							}
							else
							{
								announceRoomId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_02be:
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
						continue;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					maxMembers = 0;
					allowEmpty = false;
					joinRoom = false;
					roomTtl = 0;
					interval = 0;
					isPrivate = false;
					isRSend = 0;
					values = null;
					isRSend2 = 0;
					values2 = null;
					announceRoomId = null;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.RecreateRoomPayload
				{
					initialData = 
					{
						createOption = 
						{
							maxMembers = maxMembers,
							allowEmpty = allowEmpty,
							joinRoom = joinRoom,
							roomTtl = roomTtl,
							interval = interval,
							isPrivate = isPrivate
						},
						roomProperty = 
						{
							isRSend = isRSend,
							values = values
						},
						playerProperty = 
						{
							isRSend = isRSend2,
							values = values2
						}
					},
					announceRoomId = announceRoomId
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
