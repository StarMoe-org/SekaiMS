using System;
using MessagePack.Internal;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class MysekaiMusicPlayFixtureSettingFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSetting>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiMusicPlayFixtureSettingFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiSiteId", 0 },
				{ "mysekaiMusicRecordId", 1 },
				{ "musicVocalId", 2 },
				{ "isInstrumental", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiMusicRecordId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isInstrumental")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSetting value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiMusicRecordId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicVocalId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isInstrumental);
		}

		public global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSetting Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int mysekaiSiteId;
				int mysekaiMusicRecordId;
				int num3;
				int num6;
				sbyte b;
				sbyte b2;
				if (num >= 1)
				{
					int num2 = readSize + offset;
					mysekaiSiteId = 0;
					mysekaiMusicRecordId = 0;
					num3 = 0;
					bool flag = false;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num2, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								flag = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4 + num2, out readSize);
								break;
							case 2:
								num3 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num2, out readSize);
								break;
							case 1:
								mysekaiMusicRecordId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num2, out readSize);
								break;
							default:
								mysekaiSiteId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num2, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num2);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num2 = num5 + (num4 + num2);
						num += -1;
					}
					readSize = num5 + (num4 + num2) - offset;
					num6 = 0;
					b = (flag ? ((sbyte)1) : ((sbyte)0));
					b2 = 0;
				}
				else
				{
					mysekaiSiteId = 0;
					mysekaiMusicRecordId = 0;
					num6 = 0;
					num3 = 0;
					b = 0;
					b2 = 0;
				}
				return new global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSetting
				{
					mysekaiSiteId = mysekaiSiteId,
					mysekaiMusicRecordId = mysekaiMusicRecordId,
					musicVocalId = (num6 | num3),
					isInstrumental = ((byte)(sbyte)((byte)b | (byte)b2) != 0)
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
