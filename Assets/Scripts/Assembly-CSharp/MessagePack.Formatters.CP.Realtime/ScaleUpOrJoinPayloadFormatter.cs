using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class ScaleUpOrJoinPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.ScaleUpOrJoinPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public ScaleUpOrJoinPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "PlayerProperty", 0 },
				{ "SearchCondition", 1 },
				{ "Retry", 2 },
				{ "AllowFellow", 3 },
				{ "Count", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("PlayerProperty"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SearchCondition"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Retry"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("AllowFellow"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Count")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.ScaleUpOrJoinPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Serialize(ref bytes, num, value.playerProperty, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.SearchMatchmakeConditionPayload> formatterWithVerify = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.SearchMatchmakeConditionPayload>();
			if (formatterWithVerify == null)
			{
				throw new global::System.NullReferenceException();
			}
			num += formatterWithVerify.Serialize(ref bytes, num, value.searchCondition, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.retry);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.allowFellow);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.count);
		}

		public global::CP.Realtime.ScaleUpOrJoinPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				byte isRSend;
				global::System.Collections.Generic.Dictionary<int, byte[]> values;
				string matchingName;
				global::System.Collections.Generic.Dictionary<string, int> searchProp;
				bool isScaleUp;
				bool retry;
				bool allowFellow;
				int count;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					isRSend = 0;
					values = null;
					matchingName = null;
					searchProp = null;
					isScaleUp = false;
					retry = false;
					allowFellow = false;
					count = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								count = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								allowFellow = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								retry = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 1:
							{
								global::CP.Realtime.SearchMatchmakeConditionPayload searchMatchmakeConditionPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.SearchMatchmakeConditionPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								string matchingName2 = searchMatchmakeConditionPayload.matchingName;
								global::System.Collections.Generic.Dictionary<string, int> searchProp2 = searchMatchmakeConditionPayload.searchProp;
								isScaleUp = searchMatchmakeConditionPayload.isScaleUp;
								searchProp = searchProp2;
								matchingName = matchingName2;
								break;
							}
							default:
							{
								global::CP.Realtime.DynamicPropertyPayload dynamicPropertyPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.DynamicPropertyPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								byte isRSend2 = dynamicPropertyPayload.isRSend;
								values = dynamicPropertyPayload.values;
								isRSend = isRSend2;
								break;
							}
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
					isRSend = 0;
					values = null;
					matchingName = null;
					searchProp = null;
					isScaleUp = false;
					retry = false;
					allowFellow = false;
					count = 0;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.ScaleUpOrJoinPayload
				{
					playerProperty = 
					{
						isRSend = isRSend,
						values = values
					},
					searchCondition = 
					{
						matchingName = matchingName,
						searchProp = searchProp,
						isScaleUp = isScaleUp
					},
					retry = retry,
					allowFellow = allowFellow,
					count = count
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
