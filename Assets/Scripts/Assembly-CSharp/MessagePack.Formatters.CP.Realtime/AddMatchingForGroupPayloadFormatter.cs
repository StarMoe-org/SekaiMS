using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class AddMatchingForGroupPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.AddMatchingForGroupPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public AddMatchingForGroupPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "GroupID", 0 },
				{ "EntryCondition", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("GroupID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("EntryCondition")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.AddMatchingForGroupPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.groupId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.GroupMatchmakeEntryCondition> formatterWithVerify = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.GroupMatchmakeEntryCondition>();
			if (formatterWithVerify == null)
			{
				throw new global::System.NullReferenceException();
			}
			return num - offset + formatterWithVerify.Serialize(ref bytes, num, value.entryCondition, formatterResolver);
		}

		public global::CP.Realtime.AddMatchingForGroupPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string groupId;
				string matchingName;
				int matchingTtl;
				global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>> searchProps;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					groupId = null;
					matchingName = null;
					matchingTtl = 0;
					searchProps = null;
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
									goto IL_01f2;
								}
								groupId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
							else
							{
								global::CP.Realtime.GroupMatchmakeEntryCondition groupMatchmakeEntryCondition = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.GroupMatchmakeEntryCondition>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								string matchingName2 = groupMatchmakeEntryCondition.matchingName;
								int matchingTtl2 = groupMatchmakeEntryCondition.matchingTtl;
								searchProps = groupMatchmakeEntryCondition.searchProps;
								matchingTtl = matchingTtl2;
								matchingName = matchingName2;
							}
						}
						IL_01f2:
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
					groupId = null;
					matchingName = null;
					matchingTtl = 0;
					searchProps = null;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.AddMatchingForGroupPayload
				{
					groupId = groupId,
					entryCondition = 
					{
						matchingName = matchingName,
						matchingTtl = matchingTtl,
						searchProps = searchProps
					}
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
