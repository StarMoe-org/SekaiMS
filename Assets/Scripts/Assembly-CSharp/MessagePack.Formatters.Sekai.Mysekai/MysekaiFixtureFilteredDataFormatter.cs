using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.Mysekai;

namespace MessagePack.Formatters.Sekai.Mysekai
{
	public sealed class MysekaiFixtureFilteredDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.MysekaiFixtureFilteredData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiFixtureFilteredDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "UnCheckedCharacterIds", 0 },
				{ "VirtualSingerOutSide", 1 },
				{ "word", 2 },
				{ "tagIds", 3 },
				{ "isNotCreatedFilter", 4 },
				{ "seriesSortOrderBy", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("UnCheckedCharacterIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("VirtualSingerOutSide"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("word"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tagIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isNotCreatedFilter"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seriesSortOrderBy")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.MysekaiFixtureFilteredData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.UnCheckedCharacterIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.VirtualSingerOutSide);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.Word, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.TagIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsNotCreatedFilter);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.SortOrderBy>().Serialize(ref bytes, num, value.SeriesSortOrderBy, formatterResolver);
		}

		public global::Sekai.Mysekai.MysekaiFixtureFilteredData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.Mysekai.MysekaiFixtureFilteredData mysekaiFixtureFilteredData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mysekaiFixtureFilteredData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int[] unCheckedCharacterIds;
				bool virtualSingerOutSide;
				string word;
				int[] tagIds;
				global::Sekai.SortOrderBy seriesSortOrderBy;
				bool isNotCreatedFilter;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					unCheckedCharacterIds = null;
					virtualSingerOutSide = false;
					word = null;
					tagIds = null;
					seriesSortOrderBy = global::Sekai.SortOrderBy.Asc;
					isNotCreatedFilter = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								seriesSortOrderBy = formatterResolver.GetFormatterWithVerify<global::Sekai.SortOrderBy>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								isNotCreatedFilter = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 3:
								tagIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								word = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								virtualSingerOutSide = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							default:
								unCheckedCharacterIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					unCheckedCharacterIds = null;
					virtualSingerOutSide = false;
					word = null;
					tagIds = null;
					seriesSortOrderBy = global::Sekai.SortOrderBy.Asc;
					isNotCreatedFilter = false;
				}
				readSize = num7 - offset;
				mysekaiFixtureFilteredData = new global::Sekai.Mysekai.MysekaiFixtureFilteredData();
				mysekaiFixtureFilteredData.UnCheckedCharacterIds = unCheckedCharacterIds;
				mysekaiFixtureFilteredData.VirtualSingerOutSide = virtualSingerOutSide;
				mysekaiFixtureFilteredData.Word = word;
				mysekaiFixtureFilteredData.TagIds = tagIds;
				mysekaiFixtureFilteredData.SeriesSortOrderBy = seriesSortOrderBy;
				mysekaiFixtureFilteredData.IsNotCreatedFilter = isNotCreatedFilter;
			}
			return mysekaiFixtureFilteredData;
		}
	}
}
