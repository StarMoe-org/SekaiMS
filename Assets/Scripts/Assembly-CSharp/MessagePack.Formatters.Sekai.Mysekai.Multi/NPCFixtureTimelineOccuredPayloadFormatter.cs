using System;
using MessagePack.Internal;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class NPCFixtureTimelineOccuredPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public NPCFixtureTimelineOccuredPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "0", 0 },
				{ "1", 1 },
				{ "2", 2 },
				{ "3", 3 },
				{ "4", 4 },
				{ "5", 5 },
				{ "6", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("0"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("5"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("6")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.fixtureAssetBundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.fixtureTimelineAssetName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.fixtureUniqueId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.characterUnitIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData[]>().Serialize(ref bytes, num, value.characterAndLocatorNumbers, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isImmediatelyPlayTimeline);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userId, formatterResolver);
		}

		public global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string fixtureAssetBundleName;
				string fixtureTimelineAssetName;
				string fixtureUniqueId;
				string[] characterUnitIds;
				global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData[] characterAndLocatorNumbers;
				bool isImmediatelyPlayTimeline;
				string userId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					fixtureAssetBundleName = null;
					fixtureTimelineAssetName = null;
					fixtureUniqueId = null;
					characterUnitIds = null;
					characterAndLocatorNumbers = null;
					isImmediatelyPlayTimeline = false;
					userId = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								userId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								isImmediatelyPlayTimeline = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 4:
								characterAndLocatorNumbers = formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								characterUnitIds = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								fixtureUniqueId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								fixtureTimelineAssetName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								fixtureAssetBundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					fixtureAssetBundleName = null;
					fixtureTimelineAssetName = null;
					fixtureUniqueId = null;
					characterUnitIds = null;
					characterAndLocatorNumbers = null;
					isImmediatelyPlayTimeline = false;
					userId = null;
				}
				readSize = num7 - offset;
				return new global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload
				{
					fixtureAssetBundleName = fixtureAssetBundleName,
					fixtureTimelineAssetName = fixtureTimelineAssetName,
					fixtureUniqueId = fixtureUniqueId,
					characterUnitIds = characterUnitIds,
					characterAndLocatorNumbers = characterAndLocatorNumbers,
					isImmediatelyPlayTimeline = isImmediatelyPlayTimeline,
					userId = userId
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
