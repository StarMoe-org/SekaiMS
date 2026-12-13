using System;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class SyncTransformDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.SyncTransformData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SyncTransformDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "ViewID", 0 },
				{ "Flags", 1 },
				{ "Position", 2 },
				{ "Rotate", 3 },
				{ "Scale", 4 },
				{ "Speed", 5 },
				{ "TurnSpeed", 6 },
				{ "B", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ViewID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Flags"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Position"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Rotate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Scale"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Speed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TurnSpeed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("B")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.SyncTransformData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.viewId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteUInt32(ref bytes, num, value.flags);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Serialize(ref bytes, num, value.position, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec4D>().Serialize(ref bytes, num, value.rotate, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Serialize(ref bytes, num, value.scale, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Serialize(ref bytes, num, value.speed, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.turnSpeed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteByte(ref bytes, num, value.behavior);
		}

		public global::CP.Realtime.SyncTransformData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int viewId;
				uint flags;
				float x;
				float y;
				float z;
				float x2;
				float y2;
				float z2;
				float w;
				float x3;
				float y3;
				float z3;
				float x4;
				float y4;
				float z4;
				float turnSpeed;
				byte behavior;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					viewId = 0;
					flags = 0u;
					x = 0f;
					y = 0f;
					z = 0f;
					x2 = 0f;
					y2 = 0f;
					z2 = 0f;
					w = 0f;
					x3 = 0f;
					y3 = 0f;
					z3 = 0f;
					x4 = 0f;
					y4 = 0f;
					z4 = 0f;
					turnSpeed = 0f;
					behavior = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								behavior = global::MessagePack.MessagePackBinary.ReadByte(bytes, num5 + num3, out readSize);
								break;
							case 6:
								turnSpeed = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 5:
							{
								global::CP.Realtime.Vec3D vec3D3 = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								float x8 = vec3D3.x;
								float y8 = vec3D3.y;
								z4 = vec3D3.z;
								y4 = y8;
								x4 = x8;
								break;
							}
							case 4:
							{
								global::CP.Realtime.Vec3D vec3D2 = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								float x7 = vec3D2.x;
								float y7 = vec3D2.y;
								z3 = vec3D2.z;
								y3 = y7;
								x3 = x7;
								break;
							}
							case 3:
							{
								global::CP.Realtime.Vec4D vec4D = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec4D>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								float x6 = vec4D.x;
								float y6 = vec4D.y;
								float z5 = vec4D.z;
								w = vec4D.w;
								z2 = z5;
								y2 = y6;
								x2 = x6;
								break;
							}
							case 2:
							{
								global::CP.Realtime.Vec3D vec3D = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								float x5 = vec3D.x;
								float y5 = vec3D.y;
								z = vec3D.z;
								y = y5;
								x = x5;
								break;
							}
							case 1:
								flags = global::MessagePack.MessagePackBinary.ReadUInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								viewId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					viewId = 0;
					flags = 0u;
					x = 0f;
					y = 0f;
					z = 0f;
					x2 = 0f;
					y2 = 0f;
					z2 = 0f;
					w = 0f;
					x3 = 0f;
					y3 = 0f;
					z3 = 0f;
					x4 = 0f;
					y4 = 0f;
					z4 = 0f;
					turnSpeed = 0f;
					behavior = 0;
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.SyncTransformData
				{
					viewId = viewId,
					flags = flags,
					position = 
					{
						x = x,
						y = y,
						z = z
					},
					rotate = 
					{
						x = x2,
						y = y2,
						z = z2,
						w = w
					},
					scale = 
					{
						x = x3,
						y = y3,
						z = z3
					},
					speed = 
					{
						x = x4,
						y = y4,
						z = z4
					},
					turnSpeed = turnSpeed,
					behavior = behavior
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
