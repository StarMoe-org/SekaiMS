using System;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class MatchingMoveOrScaleUpPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.MatchingMoveOrScaleUpPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MatchingMoveOrScaleUpPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "IsMoved", 0 },
				{ "JoinPayload", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsMoved"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("JoinPayload")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.MatchingMoveOrScaleUpPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isMoved);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.JoinRoomPayload> formatterWithVerify = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.JoinRoomPayload>();
			if (formatterWithVerify == null)
			{
				throw new global::System.NullReferenceException();
			}
			return num - offset + formatterWithVerify.Serialize(ref bytes, num, value.joinPayload, formatterResolver);
		}

		public global::CP.Realtime.MatchingMoveOrScaleUpPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long privateRoomNumber;
				string userId;
				string[] userIds;
				global::CP.Realtime.DynamicPropertyPayload playerProperty;
				global::CP.Realtime.DynamicPropertyPayload roomProperty;
				string ownerId;
				bool isJoined;
				string roomId;
				uint roomCreateTime;
				bool isMoved;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					privateRoomNumber = 0L;
					userId = null;
					userIds = null;
					playerProperty = default;
					roomProperty = default;
					ownerId = null;
					isJoined = false;
					roomId = null;
					roomCreateTime = 0u;
					isMoved = false;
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
									goto IL_0273;
								}
								isMoved = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
							}
							else
							{
								global::CP.Realtime.JoinRoomPayload joinRoomPayload = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.JoinRoomPayload>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								uint roomCreateTime2 = joinRoomPayload.roomCreateTime;
								string roomId2 = joinRoomPayload.roomId;
								bool isJoined2 = joinRoomPayload.isJoined;
								string ownerId2 = joinRoomPayload.ownerId;
								global::CP.Realtime.DynamicPropertyPayload roomProperty2 = joinRoomPayload.roomProperty;
								global::CP.Realtime.DynamicPropertyPayload playerProperty2 = joinRoomPayload.playerProperty;
								string[] userIds2 = joinRoomPayload.userIds;
								string userId2 = joinRoomPayload.userId;
								privateRoomNumber = joinRoomPayload.privateRoomNumber;
								userId = userId2;
								userIds = userIds2;
								playerProperty = playerProperty2;
								roomProperty = roomProperty2;
								ownerId = ownerId2;
								isJoined = isJoined2;
								roomId = roomId2;
								roomCreateTime = roomCreateTime2;
							}
						}
						IL_0273:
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
					privateRoomNumber = 0L;
					userId = null;
					userIds = null;
					playerProperty = default;
					roomProperty = default;
					ownerId = null;
					isJoined = false;
					roomId = null;
					roomCreateTime = 0u;
					isMoved = false;
					num8 = num9;
				}
				readSize = num8 - offset;
				return new global::CP.Realtime.MatchingMoveOrScaleUpPayload
				{
					isMoved = isMoved,
					joinPayload = 
					{
						roomCreateTime = roomCreateTime,
						roomId = roomId,
						isJoined = isJoined,
						ownerId = ownerId,
						roomProperty = roomProperty,
						playerProperty = playerProperty,
						userIds = userIds,
						userId = userId,
						privateRoomNumber = privateRoomNumber
					}
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
