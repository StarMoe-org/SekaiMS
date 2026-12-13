using System;
using System.Collections.Generic;
using MessagePack.Internal;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class NPCFixtureTimelineOccuredPayloadDictionaryFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayloadDictionary>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public NPCFixtureTimelineOccuredPayloadDictionaryFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "PayloadList", 0 },
				{ "currentSendCharacterId", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PayloadList"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("currentSendCharacterId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayloadDictionary value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload>>().Serialize(ref bytes, num, value.PayloadList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.currentSendCharacterId, formatterResolver);
		}

		public global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayloadDictionary Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? currentSendCharacterId;
				global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload> payloadList;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					currentSendCharacterId = null;
					payloadList = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						else
						{
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
									goto IL_01ca;
								}
								payloadList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							}
							else
							{
								currentSendCharacterId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							}
						}
						IL_01ca:
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
						continue;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					currentSendCharacterId = null;
					payloadList = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				return new global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayloadDictionary
				{
					PayloadList = payloadList,
					currentSendCharacterId = currentSendCharacterId
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
