using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class SearchJoinOrCreateDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.SearchJoinOrCreateData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SearchJoinOrCreateDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "MatchingName", 0 },
				{ "SearchProp", 1 },
				{ "RoomProperty", 2 },
				{ "PlayerProperty", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MatchingName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SearchProp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("RoomProperty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PlayerProperty")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.SearchJoinOrCreateData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.matchingName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, int>>().Serialize(ref bytes, num, value.searchProps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Serialize(ref bytes, num, value.roomProperty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Serialize(ref bytes, num, value.playerProperty, formatterResolver);
		}

		public global::CP.Realtime.SearchJoinOrCreateData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string matchingName;
				global::System.Collections.Generic.Dictionary<string, int> searchProps;
				byte isRSend;
				global::System.Collections.Generic.Dictionary<int, byte[]> values;
				byte isRSend2;
				global::System.Collections.Generic.Dictionary<int, byte[]> values2;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					matchingName = null;
					searchProps = null;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
							{
								global::CP.Realtime.DynamicPropertyPayload dynamicPropertyPayload2 = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								byte isRSend4 = dynamicPropertyPayload2.isRSend;
								values2 = dynamicPropertyPayload2.values;
								isRSend2 = isRSend4;
								break;
							}
							case 2:
							{
								global::CP.Realtime.DynamicPropertyPayload dynamicPropertyPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								byte isRSend3 = dynamicPropertyPayload.isRSend;
								values = dynamicPropertyPayload.values;
								isRSend = isRSend3;
								break;
							}
							case 1:
								searchProps = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								matchingName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					matchingName = null;
					searchProps = null;
					isRSend = 0;
					values = null;
					isRSend2 = 0;
					values2 = null;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.SearchJoinOrCreateData
				{
					matchingName = matchingName,
					searchProps = searchProps,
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
