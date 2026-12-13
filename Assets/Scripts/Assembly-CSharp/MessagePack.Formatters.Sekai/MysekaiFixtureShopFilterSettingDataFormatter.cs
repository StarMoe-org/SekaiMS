using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MysekaiFixtureShopFilterSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MysekaiFixtureShopFilterSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiFixtureShopFilterSettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "PossessionStateFilter", 0 },
				{ "CheckedCharacterIds", 1 },
				{ "SortOrderByAsc", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PossessionStateFilter"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("CheckedCharacterIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SortOrderByAsc")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MysekaiFixtureShopFilterSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.PossessionState>().Serialize(ref bytes, num, value.PossessionStateFilter, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.UnCheckedCharacterIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.SortOrderByAsc);
		}

		public global::Sekai.MysekaiFixtureShopFilterSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MysekaiFixtureShopFilterSettingData mysekaiFixtureShopFilterSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mysekaiFixtureShopFilterSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.PossessionState possessionStateFilter;
				int[] unCheckedCharacterIds;
				bool sortOrderByAsc;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					possessionStateFilter = global::Sekai.PossessionState.All;
					unCheckedCharacterIds = null;
					sortOrderByAsc = false;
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
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
										goto IL_0225;
									}
									possessionStateFilter = formatterResolver.GetFormatterWithVerify<global::Sekai.PossessionState>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
								else
								{
									unCheckedCharacterIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								sortOrderByAsc = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
							}
						}
						IL_0225:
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
					possessionStateFilter = global::Sekai.PossessionState.All;
					unCheckedCharacterIds = null;
					sortOrderByAsc = false;
				}
				readSize = num7 - offset;
				mysekaiFixtureShopFilterSettingData = new global::Sekai.MysekaiFixtureShopFilterSettingData();
				mysekaiFixtureShopFilterSettingData.PossessionStateFilter = possessionStateFilter;
				mysekaiFixtureShopFilterSettingData.UnCheckedCharacterIds = unCheckedCharacterIds;
				mysekaiFixtureShopFilterSettingData.SortOrderByAsc = sortOrderByAsc;
			}
			return mysekaiFixtureShopFilterSettingData;
		}
	}
}
