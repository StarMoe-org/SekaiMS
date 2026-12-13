using System;
using System.Collections.Generic;
using MessagePack.Internal;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class MysekaiNPCAvatarAITalkPayloadDictionaryFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.MysekaiNPCAvatarAITalkPayloadDictionary>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiNPCAvatarAITalkPayloadDictionaryFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "npcAvatarAITalkDictionary", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("npcAvatarAITalkDictionary") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.MysekaiNPCAvatarAITalkPayloadDictionary value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload>>().Serialize(ref bytes, num2 + (num + offset), value.npcAvatarAITalkDictionary, formatterResolver);
		}

		public global::Sekai.Mysekai.Multi.MysekaiNPCAvatarAITalkPayloadDictionary Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload> npcAvatarAITalkDictionary;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					npcAvatarAITalkDictionary = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value) || value != 0)
						{
							num6 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3));
						}
						else
						{
							npcAvatarAITalkDictionary = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							num6 = readSize;
						}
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
					npcAvatarAITalkDictionary = null;
				}
				readSize = num7 - offset;
				return new global::Sekai.Mysekai.Multi.MysekaiNPCAvatarAITalkPayloadDictionary
				{
					npcAvatarAITalkDictionary = npcAvatarAITalkDictionary
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
