using Sekai.Mysekai.ContentList;

namespace MessagePack.Formatters.Sekai.Mysekai.ContentList
{
	public sealed class ContentListTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.ContentList.ContentListType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.ContentList.ContentListType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.Mysekai.ContentList.ContentListType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.Mysekai.ContentList.ContentListType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
