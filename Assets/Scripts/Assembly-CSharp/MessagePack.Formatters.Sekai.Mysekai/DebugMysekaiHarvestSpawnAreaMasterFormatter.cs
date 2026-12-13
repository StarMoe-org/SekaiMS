using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.Mysekai;

namespace MessagePack.Formatters.Sekai.Mysekai
{
	public sealed class DebugMysekaiHarvestSpawnAreaMasterFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.DebugMysekaiHarvestSpawnAreaMaster>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DebugMysekaiHarvestSpawnAreaMasterFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "mysekaiSiteHarvestSpawnSpots", 0 },
				{ "mysekaiSiteHarvestUnavailableSpots", 1 },
				{ "mysekaiSiteHarvestZones", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestSpawnSpots"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestUnavailableSpots"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteHarvestZones")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.DebugMysekaiHarvestSpawnAreaMaster value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.MasterMysekaiSiteHarvestSpawnSpot[]>().Serialize(ref bytes, num, value.mysekaiSiteHarvestSpawnSpots, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.MasterMysekaiSiteHarvestUnavailableSpot[]>().Serialize(ref bytes, num, value.mysekaiSiteHarvestUnavailableSpots, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.MasterMysekaiSiteHarvestZone[]>().Serialize(ref bytes, num, value.mysekaiSiteHarvestZones, formatterResolver);
		}

		public global::Sekai.Mysekai.DebugMysekaiHarvestSpawnAreaMaster Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.Mysekai.DebugMysekaiHarvestSpawnAreaMaster debugMysekaiHarvestSpawnAreaMaster;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				debugMysekaiHarvestSpawnAreaMaster = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.Mysekai.MasterMysekaiSiteHarvestSpawnSpot[] mysekaiSiteHarvestSpawnSpots;
				global::Sekai.Mysekai.MasterMysekaiSiteHarvestUnavailableSpot[] mysekaiSiteHarvestUnavailableSpots;
				global::Sekai.Mysekai.MasterMysekaiSiteHarvestZone[] mysekaiSiteHarvestZones;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiSiteHarvestSpawnSpots = null;
					mysekaiSiteHarvestUnavailableSpots = null;
					mysekaiSiteHarvestZones = null;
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
										goto IL_0232;
									}
									mysekaiSiteHarvestSpawnSpots = formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.MasterMysekaiSiteHarvestSpawnSpot[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
								else
								{
									mysekaiSiteHarvestUnavailableSpots = formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.MasterMysekaiSiteHarvestUnavailableSpot[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								mysekaiSiteHarvestZones = formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.MasterMysekaiSiteHarvestZone[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_0232:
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
					mysekaiSiteHarvestSpawnSpots = null;
					mysekaiSiteHarvestUnavailableSpots = null;
					mysekaiSiteHarvestZones = null;
				}
				readSize = num7 - offset;
				debugMysekaiHarvestSpawnAreaMaster = new global::Sekai.Mysekai.DebugMysekaiHarvestSpawnAreaMaster();
				debugMysekaiHarvestSpawnAreaMaster.mysekaiSiteHarvestSpawnSpots = mysekaiSiteHarvestSpawnSpots;
				debugMysekaiHarvestSpawnAreaMaster.mysekaiSiteHarvestUnavailableSpots = mysekaiSiteHarvestUnavailableSpots;
				debugMysekaiHarvestSpawnAreaMaster.mysekaiSiteHarvestZones = mysekaiSiteHarvestZones;
			}
			return debugMysekaiHarvestSpawnAreaMaster;
		}
	}
}
