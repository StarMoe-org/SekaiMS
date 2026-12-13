using System;
using System.Collections.Generic;
using CP.Realtime;
using MessagePack.Internal;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class NetworkObjectFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.NetworkObject>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public NetworkObjectFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "ViewID", 0 },
				{ "Type", 1 },
				{ "ObjectType", 2 },
				{ "Prefab", 3 },
				{ "ObjectData", 4 },
				{ "Scenes", 5 },
				{ "OwnerUserID", 6 },
				{ "Position", 7 },
				{ "Rotate", 8 },
				{ "Scale", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ViewID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Type"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ObjectType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Prefab"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ObjectData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Scenes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("OwnerUserID"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Position"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Rotate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("Scale")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.NetworkObject value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.viewId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteByte(ref bytes, num, value.type);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteUInt32(ref bytes, num, value.objectType);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.prefab, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<byte[]>().Serialize(ref bytes, num, value.objectData, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<string>>().Serialize(ref bytes, num, value.scenes, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.ownerUserId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Serialize(ref bytes, num, value.position, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec4D>().Serialize(ref bytes, num, value.rotate, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Serialize(ref bytes, num, value.scale, formatterResolver);
		}

		public global::CP.Realtime.NetworkObject Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int viewId;
				byte type;
				uint objectType;
				string prefab;
				byte[] objectData;
				global::System.Collections.Generic.List<string> scenes;
				string ownerUserId;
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
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					viewId = 0;
					type = 0;
					objectType = 0u;
					prefab = null;
					objectData = null;
					scenes = null;
					ownerUserId = null;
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
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
							{
								global::CP.Realtime.Vec3D vec3D2 = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								float x6 = vec3D2.x;
								float y6 = vec3D2.y;
								z3 = vec3D2.z;
								y3 = y6;
								x3 = x6;
								break;
							}
							case 8:
							{
								global::CP.Realtime.Vec4D vec4D = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec4D>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								float x5 = vec4D.x;
								float y5 = vec4D.y;
								float z4 = vec4D.z;
								w = vec4D.w;
								z2 = z4;
								y2 = y5;
								x2 = x5;
								break;
							}
							case 7:
							{
								global::CP.Realtime.Vec3D vec3D = formatterResolver.GetFormatterWithVerify<global::CP.Realtime.Vec3D>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								float x4 = vec3D.x;
								float y4 = vec3D.y;
								z = vec3D.z;
								y = y4;
								x = x4;
								break;
							}
							case 6:
								ownerUserId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 5:
								scenes = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<string>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								objectData = formatterResolver.GetFormatterWithVerify<byte[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								prefab = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								objectType = global::MessagePack.MessagePackBinary.ReadUInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								type = global::MessagePack.MessagePackBinary.ReadByte(bytes, num5 + num3, out readSize);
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
					type = 0;
					objectType = 0u;
					prefab = null;
					objectData = null;
					scenes = null;
					ownerUserId = null;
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
				}
				readSize = num7 - offset;
				return new global::CP.Realtime.NetworkObject
				{
					viewId = viewId,
					type = type,
					objectType = objectType,
					prefab = prefab,
					objectData = objectData,
					scenes = scenes,
					ownerUserId = ownerUserId,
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
					}
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
