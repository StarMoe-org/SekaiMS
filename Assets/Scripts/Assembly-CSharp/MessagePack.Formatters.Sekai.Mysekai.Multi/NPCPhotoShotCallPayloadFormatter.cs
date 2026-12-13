using System;
using CP.Realtime;
using MessagePack.Internal;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class NPCPhotoShotCallPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.NPCPhotoShotCallPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public NPCPhotoShotCallPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "characterId", 0 },
				{ "cameraPosition", 1 },
				{ "seqNo", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cameraPosition"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seqNo")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.NPCPhotoShotCallPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Serialize(ref bytes, num, value.cameraPosition, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seqNo);
		}

		public global::Sekai.Mysekai.Multi.NPCPhotoShotCallPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int characterId;
				float x;
				float y;
				float z;
				int seqNo;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					characterId = 0;
					x = 0f;
					y = 0f;
					z = 0f;
					seqNo = 0;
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
										goto IL_0231;
									}
									characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
								else
								{
									global::CP.Realtime.Vec3D vec3D = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
									float x2 = vec3D.x;
									float y2 = vec3D.y;
									z = vec3D.z;
									y = y2;
									x = x2;
								}
							}
							else
							{
								seqNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
							}
						}
						IL_0231:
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
					characterId = 0;
					x = 0f;
					y = 0f;
					z = 0f;
					seqNo = 0;
				}
				readSize = num7 - offset;
				return new global::Sekai.Mysekai.Multi.NPCPhotoShotCallPayload
				{
					characterId = characterId,
					cameraPosition = 
					{
						x = x,
						y = y,
						z = z
					},
					seqNo = seqNo
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
