using System;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class SetTotalPowerLimitPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.SetTotalPowerLimitPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SetTotalPowerLimitPayloadFormatter()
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

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.SetTotalPowerLimitPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.totalPowerUpperLimit, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.totalPowerLowerLimit, formatterResolver);
		}

		public global::CP.Realtime.SetTotalPowerLimitPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? totalPowerLowerLimit;
				int? totalPowerUpperLimit;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					totalPowerLowerLimit = null;
					totalPowerUpperLimit = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						else
						{
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
									goto IL_01d7;
								}
								totalPowerUpperLimit = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							}
							else
							{
								totalPowerLowerLimit = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
							}
						}
						IL_01d7:
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
						continue;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					totalPowerLowerLimit = null;
					totalPowerUpperLimit = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				return new global::CP.Realtime.SetTotalPowerLimitPayload
				{
					totalPowerUpperLimit = totalPowerUpperLimit,
					totalPowerLowerLimit = totalPowerLowerLimit
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
