using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class RoomInitialDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.RoomInitialData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public RoomInitialDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "CreateOption", 0 },
				{ "RoomProperty", 1 },
				{ "PlayerProperty", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CreateOption"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomProperty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PlayerProperty")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.RoomInitialData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.RoomCreateOption> formatterWithVerify = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.RoomCreateOption>();
			if (formatterWithVerify == null)
			{
				throw new global::System.NullReferenceException();
			}
			num += formatterWithVerify.Serialize(ref bytes, num, value.createOption, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Serialize(ref bytes, num, value.roomProperty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Serialize(ref bytes, num, value.playerProperty, formatterResolver);
		}

		public global::CP.Realtime.RoomInitialData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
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
										goto IL_02db;
									}
									global::CP.Realtime.RoomCreateOption roomCreateOption = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.RoomCreateOption>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									int maxMembers2 = roomCreateOption.maxMembers;
									bool allowEmpty2 = roomCreateOption.allowEmpty;
									bool joinRoom2 = roomCreateOption.joinRoom;
									int roomTtl2 = roomCreateOption.roomTtl;
									int interval2 = roomCreateOption.interval;
									isPrivate = roomCreateOption.isPrivate;
									interval = interval2;
									roomTtl = roomTtl2;
									joinRoom = joinRoom2;
									allowEmpty = allowEmpty2;
									maxMembers = maxMembers2;
								}
								else
								{
									global::CP.Realtime.DynamicPropertyPayload dynamicPropertyPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									byte isRSend3 = dynamicPropertyPayload.isRSend;
									values = dynamicPropertyPayload.values;
									isRSend = isRSend3;
								}
							}
							else
							{
								global::CP.Realtime.DynamicPropertyPayload dynamicPropertyPayload2 = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								byte isRSend4 = dynamicPropertyPayload2.isRSend;
								values2 = dynamicPropertyPayload2.values;
								isRSend2 = isRSend4;
							}
						}
						IL_02db:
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
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.RoomInitialData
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
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
