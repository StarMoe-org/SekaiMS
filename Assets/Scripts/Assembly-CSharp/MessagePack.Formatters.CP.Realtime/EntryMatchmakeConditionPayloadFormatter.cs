using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class EntryMatchmakeConditionPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.EntryMatchmakeConditionPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public EntryMatchmakeConditionPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "MatchingName", 0 },
				{ "SearchProps", 1 },
				{ "IsScaleUp", 2 },
				{ "MatchingTTL", 3 },
				{ "AutoRefresh", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MatchingName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SearchProps"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsScaleUp"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MatchingTTL"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AutoRefresh")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.EntryMatchmakeConditionPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.matchingName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>>>().Serialize(ref bytes, num, value.searchProps, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isScaleUp);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.matchingTtl);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.autoRefresh);
		}

		public global::CP.Realtime.EntryMatchmakeConditionPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string matchingName;
				global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>> searchProps;
				bool isScaleUp;
				int matchingTtl;
				bool autoRefresh;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					matchingName = null;
					searchProps = null;
					isScaleUp = false;
					matchingTtl = 0;
					autoRefresh = false;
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
								autoRefresh = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 3:
								matchingTtl = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								isScaleUp = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 1:
								searchProps = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					isScaleUp = false;
					matchingTtl = 0;
					autoRefresh = false;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.EntryMatchmakeConditionPayload
				{
					matchingName = matchingName,
					searchProps = searchProps,
					isScaleUp = isScaleUp,
					matchingTtl = matchingTtl,
					autoRefresh = autoRefresh
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
