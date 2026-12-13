using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.Mysekai;

namespace MessagePack.Formatters.Sekai.Mysekai
{
	public sealed class MasterMysekaiSiteHarvestUnavailableSpotFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.MasterMysekaiSiteHarvestUnavailableSpot>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiSiteHarvestUnavailableSpotFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiSiteId", 1 },
				{ "startX", 2 },
				{ "startZ", 3 },
				{ "width", 4 },
				{ "height", 5 }
			};
			____stringByteKeys = new byte[6][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiSiteId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startX"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startZ"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("width"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("height")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.MasterMysekaiSiteHarvestUnavailableSpot value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.startX);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.startZ);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.width);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.height);
		}

		public global::Sekai.Mysekai.MasterMysekaiSiteHarvestUnavailableSpot Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.Mysekai.MasterMysekaiSiteHarvestUnavailableSpot masterMysekaiSiteHarvestUnavailableSpot;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiSiteHarvestUnavailableSpot = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int mysekaiSiteId;
				int startX;
				int startZ;
				int width;
				int height;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					mysekaiSiteId = 0;
					startX = 0;
					startZ = 0;
					width = 0;
					height = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 5u)
						{
							switch (value)
							{
							case 5:
								height = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								width = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								startZ = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								startX = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								mysekaiSiteId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					id = 0;
					mysekaiSiteId = 0;
					startX = 0;
					startZ = 0;
					width = 0;
					height = 0;
				}
				readSize = num6 - offset;
				masterMysekaiSiteHarvestUnavailableSpot = new global::Sekai.Mysekai.MasterMysekaiSiteHarvestUnavailableSpot();
				masterMysekaiSiteHarvestUnavailableSpot.id = id;
				masterMysekaiSiteHarvestUnavailableSpot.mysekaiSiteId = mysekaiSiteId;
				masterMysekaiSiteHarvestUnavailableSpot.startX = startX;
				masterMysekaiSiteHarvestUnavailableSpot.startZ = startZ;
				masterMysekaiSiteHarvestUnavailableSpot.width = width;
				masterMysekaiSiteHarvestUnavailableSpot.height = height;
			}
			return masterMysekaiSiteHarvestUnavailableSpot;
		}
	}
}
