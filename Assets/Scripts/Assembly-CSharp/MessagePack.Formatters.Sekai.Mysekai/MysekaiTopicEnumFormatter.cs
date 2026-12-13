using Sekai.Mysekai;

namespace MessagePack.Formatters.Sekai.Mysekai
{
	public sealed class MysekaiTopicEnumFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.MysekaiTopicEnum>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.MysekaiTopicEnum value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.Mysekai.MysekaiTopicEnum Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.Mysekai.MysekaiTopicEnum)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
