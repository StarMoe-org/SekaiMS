using System;
using CP.Realtime;
using MessagePack.Internal;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class MysekaiPhotoModeTripodSyncDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.MysekaiPhotoModeTripodSyncData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MysekaiPhotoModeTripodSyncDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "0", 0 },
				{ "1", 1 },
				{ "2", 2 },
				{ "3", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("0"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("3")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.MysekaiPhotoModeTripodSyncData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isActive);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.userId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Serialize(ref bytes, num, value.position, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Serialize(ref bytes, num, value.rotation, formatterResolver);
		}

		public global::Sekai.Mysekai.Multi.MysekaiPhotoModeTripodSyncData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isActive;
				string userId;
				float x;
				float y;
				float z;
				float x2;
				float y2;
				float z2;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					isActive = false;
					userId = null;
					x = 0f;
					y = 0f;
					z = 0f;
					x2 = 0f;
					y2 = 0f;
					z2 = 0f;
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
							{
								global::CP.Realtime.Vec3D vec3D2 = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								float x4 = vec3D2.x;
								float y4 = vec3D2.y;
								z2 = vec3D2.z;
								y2 = y4;
								x2 = x4;
								break;
							}
							case 2:
							{
								global::CP.Realtime.Vec3D vec3D = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								float x3 = vec3D.x;
								float y3 = vec3D.y;
								z = vec3D.z;
								y = y3;
								x = x3;
								break;
							}
							case 1:
								userId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								isActive = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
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
					isActive = false;
					userId = null;
					x = 0f;
					y = 0f;
					z = 0f;
					x2 = 0f;
					y2 = 0f;
					z2 = 0f;
				}
				readSize = num7 - offset;
				return new global::Sekai.Mysekai.Multi.MysekaiPhotoModeTripodSyncData
				{
					isActive = isActive,
					userId = userId,
					position = 
					{
						x = x,
						y = y,
						z = z
					},
					rotation = 
					{
						x = x2,
						y = y2,
						z = z2
					}
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
