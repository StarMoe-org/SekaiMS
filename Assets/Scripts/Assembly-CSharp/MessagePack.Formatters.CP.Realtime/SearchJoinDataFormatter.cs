using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class SearchJoinDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.SearchJoinData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SearchJoinDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "IsCreate", 0 },
				{ "EntryCondition", 1 },
				{ "SearchCondition", 2 },
				{ "InitialData", 3 },
				{ "Retry", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsCreate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("EntryCondition"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("SearchCondition"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("InitialData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Retry")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.SearchJoinData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isCreate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.EntryMatchmakeConditionPayload> formatterWithVerify = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.EntryMatchmakeConditionPayload>();
			if (formatterWithVerify == null)
			{
				throw new global::System.NullReferenceException();
			}
			num += formatterWithVerify.Serialize(ref bytes, num, value.entryCondition, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.SearchMatchmakeConditionPayload> formatterWithVerify2 = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.SearchMatchmakeConditionPayload>();
			if (formatterWithVerify2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			num += formatterWithVerify2.Serialize(ref bytes, num, value.searchCondition, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.RoomInitialData> formatterWithVerify3 = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.RoomInitialData>();
			if (formatterWithVerify3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			num += formatterWithVerify3.Serialize(ref bytes, num, value.initialData, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.retry);
		}

		public global::CP.Realtime.SearchJoinData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isCreate;
				string matchingName;
				global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>> searchProps;
				bool isScaleUp;
				int matchingTtl;
				bool autoRefresh;
				string matchingName2;
				global::System.Collections.Generic.Dictionary<string, int> searchProp;
				bool isScaleUp2;
				int maxMembers;
				bool allowEmpty;
				bool joinRoom;
				int roomTtl;
				int interval;
				bool isPrivate;
				byte isRSend;
				global::System.Collections.Generic.Dictionary<int, byte[]> values;
				byte isRSend2;
				global::System.Collections.Generic.Dictionary<int, byte[]> values2;
				bool retry;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					isCreate = false;
					matchingName = null;
					searchProps = null;
					isScaleUp = false;
					matchingTtl = 0;
					autoRefresh = false;
					matchingName2 = null;
					searchProp = null;
					isScaleUp2 = false;
					maxMembers = 0;
					allowEmpty = false;
					joinRoom = false;
					roomTtl = 0;
					interval = 0;
					isPrivate = false;
					isRSend = 0;
					values = null;
					isRSend2 = 0;
					values2 = null;
					retry = false;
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
								retry = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 3:
							{
								global::CP.Realtime.RoomInitialData roomInitialData = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.RoomInitialData>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								int maxMembers2 = roomInitialData.createOption.maxMembers;
								bool allowEmpty2 = roomInitialData.createOption.allowEmpty;
								bool joinRoom2 = roomInitialData.createOption.joinRoom;
								int roomTtl2 = roomInitialData.createOption.roomTtl;
								int interval2 = roomInitialData.createOption.interval;
								bool isPrivate2 = roomInitialData.createOption.isPrivate;
								byte isRSend3 = roomInitialData.roomProperty.isRSend;
								global::System.Collections.Generic.Dictionary<int, byte[]> values3 = roomInitialData.roomProperty.values;
								byte isRSend4 = roomInitialData.playerProperty.isRSend;
								values2 = roomInitialData.playerProperty.values;
								isRSend2 = isRSend4;
								values = values3;
								isRSend = isRSend3;
								isPrivate = isPrivate2;
								interval = interval2;
								roomTtl = roomTtl2;
								joinRoom = joinRoom2;
								allowEmpty = allowEmpty2;
								maxMembers = maxMembers2;
								break;
							}
							case 2:
							{
								global::CP.Realtime.SearchMatchmakeConditionPayload searchMatchmakeConditionPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.SearchMatchmakeConditionPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								string matchingName4 = searchMatchmakeConditionPayload.matchingName;
								global::System.Collections.Generic.Dictionary<string, int> searchProp2 = searchMatchmakeConditionPayload.searchProp;
								isScaleUp2 = searchMatchmakeConditionPayload.isScaleUp;
								searchProp = searchProp2;
								matchingName2 = matchingName4;
								break;
							}
							case 1:
							{
								global::CP.Realtime.EntryMatchmakeConditionPayload entryMatchmakeConditionPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.EntryMatchmakeConditionPayload>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								string matchingName3 = entryMatchmakeConditionPayload.matchingName;
								global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>> searchProps2 = entryMatchmakeConditionPayload.searchProps;
								bool isScaleUp3 = entryMatchmakeConditionPayload.isScaleUp;
								int matchingTtl2 = entryMatchmakeConditionPayload.matchingTtl;
								autoRefresh = entryMatchmakeConditionPayload.autoRefresh;
								matchingTtl = matchingTtl2;
								isScaleUp = isScaleUp3;
								searchProps = searchProps2;
								matchingName = matchingName3;
								break;
							}
							default:
								isCreate = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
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
					isCreate = false;
					matchingName = null;
					searchProps = null;
					isScaleUp = false;
					matchingTtl = 0;
					autoRefresh = false;
					matchingName2 = null;
					searchProp = null;
					isScaleUp2 = false;
					maxMembers = 0;
					allowEmpty = false;
					joinRoom = false;
					roomTtl = 0;
					interval = 0;
					isPrivate = false;
					isRSend = 0;
					values = null;
					isRSend2 = 0;
					values2 = null;
					retry = false;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.SearchJoinData
				{
					isCreate = isCreate,
					entryCondition = 
					{
						matchingName = matchingName,
						searchProps = searchProps,
						isScaleUp = isScaleUp,
						matchingTtl = matchingTtl,
						autoRefresh = autoRefresh
					},
					searchCondition = 
					{
						matchingName = matchingName2,
						searchProp = searchProp,
						isScaleUp = isScaleUp2
					},
					initialData = 
					{
						createOption = 
						{
							maxMembers = maxMembers,
							allowEmpty = allowEmpty,
							joinRoom = joinRoom,
							roomTtl = roomTtl,
							interval = interval,
							isPrivate = isPrivate
						},
						roomProperty = 
						{
							isRSend = isRSend,
							values = values
						},
						playerProperty = 
						{
							isRSend = isRSend2,
							values = values2
						}
					},
					retry = retry
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
