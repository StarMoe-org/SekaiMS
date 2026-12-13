using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MysekaiOptionSettingDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MysekaiOptionSettingData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiOptionSettingDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "MysekaiImageQualityType", 0 },
				{ "MysekaiFpsQualityType", 1 },
				{ "MysekaiConvertFxitureNotificationType", 2 },
				{ "BulkHarvestCheckedTargetIds", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiImageQualityType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiFpsQualityType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiConvertFxitureNotificationType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("BulkHarvestCheckedTargetIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MysekaiOptionSettingData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MysekaiImageQualityType>().Serialize(ref bytes, num, value.MysekaiImageQualityType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MysekaiFpsQualityType>().Serialize(ref bytes, num, value.MysekaiFpsQualityType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.MysekaiConvertFxitureNotificationType>().Serialize(ref bytes, num, value.MysekaiConvertFixtureNotificationType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>>().Serialize(ref bytes, num, value.BulkHarvestCheckedTargetIds, formatterResolver);
		}

		public global::Sekai.MysekaiOptionSettingData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MysekaiOptionSettingData mysekaiOptionSettingData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				mysekaiOptionSettingData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.MysekaiImageQualityType mysekaiImageQualityType;
				global::Sekai.MysekaiFpsQualityType mysekaiFpsQualityType;
				global::Sekai.MysekaiConvertFxitureNotificationType mysekaiConvertFixtureNotificationType;
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> bulkHarvestCheckedTargetIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiImageQualityType = global::Sekai.MysekaiImageQualityType.high;
					mysekaiFpsQualityType = global::Sekai.MysekaiFpsQualityType.high;
					mysekaiConvertFixtureNotificationType = global::Sekai.MysekaiConvertFxitureNotificationType.on;
					bulkHarvestCheckedTargetIds = null;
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
								bulkHarvestCheckedTargetIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								mysekaiConvertFixtureNotificationType = formatterResolver.GetFormatterWithVerify<global::Sekai.MysekaiConvertFxitureNotificationType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								mysekaiFpsQualityType = formatterResolver.GetFormatterWithVerify<global::Sekai.MysekaiFpsQualityType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								mysekaiImageQualityType = formatterResolver.GetFormatterWithVerify<global::Sekai.MysekaiImageQualityType>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiImageQualityType = global::Sekai.MysekaiImageQualityType.high;
					mysekaiFpsQualityType = global::Sekai.MysekaiFpsQualityType.high;
					mysekaiConvertFixtureNotificationType = global::Sekai.MysekaiConvertFxitureNotificationType.on;
					bulkHarvestCheckedTargetIds = null;
				}
				readSize = num7 - offset;
				mysekaiOptionSettingData = new global::Sekai.MysekaiOptionSettingData();
				mysekaiOptionSettingData.MysekaiImageQualityType = mysekaiImageQualityType;
				mysekaiOptionSettingData.MysekaiFpsQualityType = mysekaiFpsQualityType;
				mysekaiOptionSettingData.MysekaiConvertFixtureNotificationType = mysekaiConvertFixtureNotificationType;
				mysekaiOptionSettingData.BulkHarvestCheckedTargetIds = bulkHarvestCheckedTargetIds;
			}
			return mysekaiOptionSettingData;
		}
	}
}
