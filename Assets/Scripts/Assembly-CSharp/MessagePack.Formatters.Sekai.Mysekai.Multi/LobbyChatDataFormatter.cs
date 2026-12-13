using System.Runtime.CompilerServices;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class LobbyChatDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.LobbyChatData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.LobbyChatData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.Message, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.SpeakTime);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.Nickname, formatterResolver);
		}

		public global::Sekai.Mysekai.Multi.LobbyChatData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.Mysekai.Multi.LobbyChatData lobbyChatData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				lobbyChatData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string message;
				long speakTime;
				string nickname;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					message = null;
					speakTime = 0L;
					nickname = null;
					int num5;
					while (true)
					{
						switch (num3)
						{
						case 0:
							message = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
							break;
						default:
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
							break;
						case 1:
							speakTime = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4, out readSize);
							break;
						case 2:
							nickname = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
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
					message = null;
					speakTime = 0L;
					nickname = null;
				}
				readSize = num6 - offset;
				lobbyChatData = new global::Sekai.Mysekai.Multi.LobbyChatData();
				lobbyChatData.Message = message;
				lobbyChatData.SpeakTime = speakTime;
				lobbyChatData.Nickname = nickname;
			}
			return lobbyChatData;
		}
	}
}
