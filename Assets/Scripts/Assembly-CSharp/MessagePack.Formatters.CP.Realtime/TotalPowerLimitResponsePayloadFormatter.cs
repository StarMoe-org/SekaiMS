using System;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class TotalPowerLimitResponsePayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.TotalPowerLimitResponsePayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public TotalPowerLimitResponsePayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "TotalPowerUpperLimit", 0 },
				{ "TotalPowerLowerLimit", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TotalPowerUpperLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TotalPowerLowerLimit")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.TotalPowerLimitResponsePayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<object>().Serialize(ref bytes, num, value.totalPowerUpperLimit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<object>().Serialize(ref bytes, num, value.totalPowerLowerLimit, formatterResolver);
		}

		public global::CP.Realtime.TotalPowerLimitResponsePayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				object totalPowerUpperLimit;
				object totalPowerLowerLimit;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					totalPowerUpperLimit = null;
					totalPowerLowerLimit = null;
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
									goto IL_01bd;
								}
								totalPowerUpperLimit = formatterResolver.GetFormatterWithVerify<object>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
							else
							{
								totalPowerLowerLimit = formatterResolver.GetFormatterWithVerify<object>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01bd:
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
					totalPowerUpperLimit = null;
					totalPowerLowerLimit = null;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.TotalPowerLimitResponsePayload
				{
					totalPowerUpperLimit = totalPowerUpperLimit,
					totalPowerLowerLimit = totalPowerLowerLimit
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
