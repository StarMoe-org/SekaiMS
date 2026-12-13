using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.Mysekai.ContentList;

namespace MessagePack.Formatters.Sekai.Mysekai.ContentList
{
	public sealed class ContentSortFilterConfig_MysekaiInventorySortFilterConfigFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.ContentList.ContentSortFilterConfig.MysekaiInventorySortFilterConfig>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public ContentSortFilterConfig_MysekaiInventorySortFilterConfigFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "TabId", 0 },
				{ "FreeWord", 1 },
				{ "SortOrder", 2 },
				{ "SortType", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TabId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FreeWord"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SortOrder"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SortType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.ContentList.ContentSortFilterConfig.MysekaiInventorySortFilterConfig value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.TabId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.FreeWord, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.SortOrderBy>().Serialize(ref bytes, num, value.SortOrder, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.ContentList.SortType>().Serialize(ref bytes, num, value.SortType, formatterResolver);
		}

		public global::Sekai.Mysekai.ContentList.ContentSortFilterConfig.MysekaiInventorySortFilterConfig Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.Mysekai.ContentList.ContentSortFilterConfig.MysekaiInventorySortFilterConfig mysekaiInventorySortFilterConfig;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mysekaiInventorySortFilterConfig = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int tabId;
				string freeWord;
				global::Sekai.SortOrderBy sortOrder;
				global::Sekai.Mysekai.ContentList.SortType sortType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					tabId = 0;
					freeWord = null;
					sortOrder = global::Sekai.SortOrderBy.Asc;
					sortType = global::Sekai.Mysekai.ContentList.SortType.Default;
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
								sortType = formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.ContentList.SortType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								sortOrder = formatterResolver.GetFormatterWithVerify<global::Sekai.SortOrderBy>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								freeWord = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								tabId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					tabId = 0;
					freeWord = null;
					sortOrder = global::Sekai.SortOrderBy.Asc;
					sortType = global::Sekai.Mysekai.ContentList.SortType.Default;
				}
				readSize = num7 - offset;
				mysekaiInventorySortFilterConfig = new global::Sekai.Mysekai.ContentList.ContentSortFilterConfig.MysekaiInventorySortFilterConfig();
				mysekaiInventorySortFilterConfig.TabId = tabId;
				mysekaiInventorySortFilterConfig.FreeWord = freeWord;
				mysekaiInventorySortFilterConfig.SortOrder = sortOrder;
				mysekaiInventorySortFilterConfig.SortType = sortType;
			}
			return mysekaiInventorySortFilterConfig;
		}
	}
}
