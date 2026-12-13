using System;
using CP.Realtime;

namespace MessagePack.Formatters.CP.Realtime
{
	public sealed class GroupMessagePacketDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::CP.Realtime.GroupMessagePacketData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::CP.Realtime.GroupMessagePacketData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.uid, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.groupId, formatterResolver);
			return num - offset + formatterResolver.GetFormatterWithVerify<byte[]>().Serialize(ref bytes, num, value.payload, formatterResolver);
		}

		public global::CP.Realtime.GroupMessagePacketData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string uid;
				string groupId;
				byte[] payload;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					id = 0;
					uid = null;
					groupId = null;
					payload = null;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 3u)
						{
							switch (num3)
							{
							case 3:
								payload = formatterResolver.GetFormatterWithVerify<byte[]>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 2:
								groupId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 1:
								uid = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num5 = readSize;
						if (num3 + 1 == num)
						{
							break;
						}
						num3++;
						num4 = num5 + num4;
					}
					num6 = num5 + num4;
				}
				else
				{
					num6 = num2 + offset;
					id = 0;
					uid = null;
					groupId = null;
					payload = null;
				}
				readSize = num6 - offset;
				return new global::CP.Realtime.GroupMessagePacketData
				{
					id = id,
					uid = uid,
					groupId = groupId,
					payload = payload
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
