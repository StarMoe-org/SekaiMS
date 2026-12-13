using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MysekaiMusicRecordSelectLastSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MysekaiMusicRecordSelectLastSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiMusicRecordSelectLastSettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "CategoryTabType", 0 },
				{ "MusicSelectViewMode", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CategoryTabType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MusicSelectViewMode")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MysekaiMusicRecordSelectLastSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CategoryTabType>().Serialize(ref bytes, num, value.CategoryTabType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.MusicListViewMode>().Serialize(ref bytes, num, value.MusicSelectViewMode, formatterResolver);
		}

		public global::Sekai.MysekaiMusicRecordSelectLastSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MysekaiMusicRecordSelectLastSettingData mysekaiMusicRecordSelectLastSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mysekaiMusicRecordSelectLastSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.CategoryTabType categoryTabType;
				global::Sekai.MusicListViewMode musicSelectViewMode;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					categoryTabType = global::Sekai.CategoryTabType.ALL;
					musicSelectViewMode = global::Sekai.MusicListViewMode.List;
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
									goto IL_01e1;
								}
								categoryTabType = formatterResolver.GetFormatterWithVerify<global::Sekai.CategoryTabType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
							else
							{
								musicSelectViewMode = formatterResolver.GetFormatterWithVerify<global::Sekai.MusicListViewMode>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01e1:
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
					categoryTabType = global::Sekai.CategoryTabType.ALL;
					musicSelectViewMode = global::Sekai.MusicListViewMode.List;
				}
				readSize = num7 - offset;
				mysekaiMusicRecordSelectLastSettingData = new global::Sekai.MysekaiMusicRecordSelectLastSettingData();
				mysekaiMusicRecordSelectLastSettingData.CategoryTabType = categoryTabType;
				mysekaiMusicRecordSelectLastSettingData.MusicSelectViewMode = musicSelectViewMode;
			}
			return mysekaiMusicRecordSelectLastSettingData;
		}
	}
}
