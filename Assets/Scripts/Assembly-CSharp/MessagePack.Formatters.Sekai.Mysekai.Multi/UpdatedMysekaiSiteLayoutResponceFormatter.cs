using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class UpdatedMysekaiSiteLayoutResponceFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.UpdatedMysekaiSiteLayoutResponce>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UpdatedMysekaiSiteLayoutResponceFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "MysekaiOwnerUserID", 0 },
				{ "MysekaiSiteID", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiOwnerUserID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MysekaiSiteID")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.UpdatedMysekaiSiteLayoutResponce value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiOwnerUserId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiSiteId);
		}

		public global::Sekai.Mysekai.Multi.UpdatedMysekaiSiteLayoutResponce Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string mysekaiOwnerUserId;
				int mysekaiSiteId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					mysekaiOwnerUserId = null;
					mysekaiSiteId = 0;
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
							if (value != 0)
							{
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
								if (value != 1)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_01bc;
								}
								mysekaiSiteId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
							}
							else
							{
								mysekaiOwnerUserId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01bc:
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
					mysekaiOwnerUserId = null;
					mysekaiSiteId = 0;
				}
				readSize = num7 - offset;
				return new global::Sekai.Mysekai.Multi.UpdatedMysekaiSiteLayoutResponce
				{
					mysekaiOwnerUserId = mysekaiOwnerUserId,
					mysekaiSiteId = mysekaiSiteId
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
