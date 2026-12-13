using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.Mysekai;

namespace MessagePack.Formatters.Sekai.Mysekai
{
	public sealed class MysekaiHarvestPointFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.MysekaiHarvestPoint>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiHarvestPointFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "playerExp", 0 },
				{ "userEvents", 1 },
				{ "userEventItems", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerExp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEvents"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userEventItems")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.MysekaiHarvestPoint value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.PlayerExp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserEvent>>().Serialize(ref bytes, num, value.UserEvents, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserEventItem>>().Serialize(ref bytes, num, value.UserEventItems, formatterResolver);
		}

		public global::Sekai.Mysekai.MysekaiHarvestPoint Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				return null;
			}
			int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
			int num2 = readSize;
			int playerExp;
			global::System.Collections.Generic.List<global::Sekai.UserEvent> userEvents;
			global::System.Collections.Generic.List<global::Sekai.UserEventItem> userEventItems;
			int num7;
			if (num >= 1)
			{
				int num3 = num2 + offset;
				int num4 = 0;
				playerExp = 0;
				userEvents = null;
				userEventItems = null;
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
									goto IL_0221;
								}
								playerExp = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
							}
							else
							{
								userEvents = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserEvent>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						else
						{
							userEventItems = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.UserEventItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
						}
					}
					IL_0221:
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
				playerExp = 0;
				userEvents = null;
				userEventItems = null;
			}
			readSize = num7 - offset;
			return new global::Sekai.Mysekai.MysekaiHarvestPoint(playerExp, userEvents, userEventItems);
		}
	}
}
