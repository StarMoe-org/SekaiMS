using System;
using MessagePack.Internal;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class PlayerFixtureTimelineOccuredPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public PlayerFixtureTimelineOccuredPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "fixtureAssetBundleName", 0 },
				{ "fixtureUniqueId", 1 },
				{ "userId", 2 },
				{ "locateData", 3 },
				{ "isEnd", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fixtureAssetBundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fixtureUniqueId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("locateData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isEnd")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.fixtureAssetBundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.fixtureUniqueId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData>().Serialize(ref bytes, num, value.locateData, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isEnd);
		}

		public global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string fixtureAssetBundleName;
				string fixtureUniqueId;
				string userId;
				int index;
				int slotId;
				string assetName;
				bool isEnd;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					fixtureAssetBundleName = null;
					fixtureUniqueId = null;
					userId = null;
					index = 0;
					slotId = 0;
					assetName = null;
					isEnd = false;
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
								isEnd = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 3:
							{
								global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData fixturePlayerActionLocateData = formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								int index2 = fixturePlayerActionLocateData.index;
								int slotId2 = fixturePlayerActionLocateData.slotId;
								assetName = fixturePlayerActionLocateData.assetName;
								slotId = slotId2;
								index = index2;
								break;
							}
							case 2:
								userId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								fixtureUniqueId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					fixtureUniqueId = null;
					userId = null;
					index = 0;
					slotId = 0;
					assetName = null;
					isEnd = false;
				}
				readSize = num7 - offset;
				return new global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload
				{
					fixtureAssetBundleName = fixtureAssetBundleName,
					fixtureUniqueId = fixtureUniqueId,
					userId = userId,
					locateData = 
					{
						index = index,
						slotId = slotId,
						assetName = assetName
					},
					isEnd = isEnd
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
