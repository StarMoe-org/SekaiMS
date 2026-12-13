using System;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class PeerMessageDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.PeerMessageData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.PeerMessageData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
			int num2 = formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.Multi.PeerMessageData.MessageType>().Serialize(ref bytes, num + offset, value.messageType, formatterResolver);
			return num2 + num + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num2 + (num + offset), value.targetUserId, formatterResolver);
		}

		public global::Sekai.Mysekai.Multi.PeerMessageData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.Mysekai.Multi.PeerMessageData.MessageType messageType;
				string targetUserId;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					messageType = global::Sekai.Mysekai.Multi.PeerMessageData.MessageType.None;
					targetUserId = null;
					int num5;
					while (true)
					{
						switch (num3)
						{
						case 0:
							messageType = formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.Multi.PeerMessageData.MessageType>().Deserialize(bytes, num4, formatterResolver, out readSize);
							break;
						default:
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
							break;
						case 1:
							targetUserId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
							break;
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
					messageType = global::Sekai.Mysekai.Multi.PeerMessageData.MessageType.None;
					targetUserId = null;
				}
				readSize = num6 - offset;
				return new global::Sekai.Mysekai.Multi.PeerMessageData
				{
					messageType = messageType,
					targetUserId = targetUserId
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
